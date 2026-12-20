using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;

using BCMCallLogger.Classes;
using BCMCallLogger.Data;
using BCMCallLogger.Parsing;
using Xunit;

namespace BCMCallLogger.Tests {
    /// <summary>Runs the same database tests against SQLite and against Access (Jet, 32-bit).</summary>
    public abstract class CallDatabaseTests : IDisposable {
        private protected readonly TempFolder Temp = new TempFolder();
        protected abstract string Type { get; }
        protected abstract string CreateDatabase();

        public void Dispose() {
            Temp.Dispose();
        }

        private CallDatabase Open( string path ) {
            return CallDatabase.Open( path, Type );
        }

        private string CreateAndImportAll() {
            string path = CreateDatabase();
            using ( CallDatabase db = Open( path ) ) {
                LogImporter importer = new LogImporter( db );
                foreach ( string file in importer.GetFilesToProcess( TestFiles.SampleLogs ) )
                    importer.ImportFile( file );
            }
            return path;
        }

        [Fact]
        public void NewDatabaseIsEmpty() {
            using ( CallDatabase db = Open( CreateDatabase() ) ) {
                CallSummary summary = db.GetSummary();
                Assert.Equal( 0, summary.FileCount );
                Assert.Equal( 0, summary.CallCount );
                Assert.Empty( db.GetProcessedFileNames() );
                Assert.Equal( 0, db.GetCalls( new CallFilter() ).Rows.Count );
            }
        }

        [Fact]
        public void ImportsSampleLogsOnce() {
            string path = CreateAndImportAll();
            using ( CallDatabase db = Open( path ) ) {
                LogImporter importer = new LogImporter( db );
                // Everything but the unrecognised file is recorded as processed.
                Assert.Equal( new[] { TestFiles.NotALog }, importer.GetFilesToProcess( TestFiles.SampleLogs ).Select( Path.GetFileName ) );
                Assert.True( importer.IsProcessed( TestFiles.Sample( TestFiles.NorstarUK ) ) );

                CallSummary summary = db.GetSummary();
                Assert.Equal( 6, summary.FileCount );
                Assert.Equal( 4 + 1 + 4 + 3 + 4, summary.CallCount );
                Assert.True( summary.IncomingSeconds > 0 );
                Assert.True( summary.OutgoingSeconds > 0 );
            }
        }

        [Fact]
        public void StoresCallDetails() {
            string path = CreateDatabase();
            using ( CallDatabase db = Open( path ) ) {
                new LogImporter( db ).ImportFile( TestFiles.Sample( TestFiles.NorstarUK ) );
                DataTable calls = db.GetCalls( new CallFilter() );
                Assert.Equal( 4, calls.Rows.Count );
                // Newest first: the 09:30 call is last.
                DataRow row = calls.Rows[3];
                Assert.Equal( new DateTime( 2024, 1, 15, 9, 30, 5 ), (DateTime)row["CallDateTime"] );
                Assert.Equal( "001", row["Line"] );
                Assert.Equal( "221", row["Stn"] );
                Assert.Equal( (int)CallTypes.Incoming, (int)row["Type"] );
                Assert.Equal( (int)CallResults.Released, (int)row["Result"] );
                Assert.Equal( "01632960100", row["CalledID"] );
                Assert.Equal( "01632960001", row["CallerID"] );
                Assert.Equal( 12, (int)row["Ring_Duration"] );
                Assert.Equal( 20, (int)row["Hold_Duration"] );
                Assert.Equal( 150, (int)row["Call_Duration"] );
            }
        }

        [Fact]
        public void FiltersCalls() {
            string path = CreateAndImportAll();
            using ( CallDatabase db = Open( path ) ) {
                Assert.Equal( 16, db.GetCalls( new CallFilter() ).Rows.Count );

                DataTable day = db.GetCalls( new CallFilter { From = new DateTime( 2024, 1, 15 ), To = Util.EndOfDay( new DateTime( 2024, 1, 15 ) ) } );
                Assert.Equal( 4, day.Rows.Count );

                DataTable outgoing = db.GetCalls( new CallFilter { CallTypes = "O" } );
                Assert.All( outgoing.Rows.Cast<DataRow>(), r => Assert.Equal( (int)CallTypes.Outgoing, (int)r["Type"] ) );
                Assert.Equal( 3, outgoing.Rows.Count );

                int incoming = db.GetCalls( new CallFilter { CallTypes = "I" } ).Rows.Count;
                int withTransfers = db.GetCalls( new CallFilter { CallTypes = "IT" } ).Rows.Count;
                Assert.Equal( incoming + 2, withTransfers );

                Assert.Equal( 3, db.GetCalls( new CallFilter { Number = "01632960001" } ).Rows.Count );
                Assert.Equal( 3, db.GetCalls( new CallFilter { Station = "221" } ).Rows.Count );
            }
        }

        [Theory]
        [InlineData( "' or '1'='1" )]
        [InlineData( "1'; drop table calls; --" )]
        public void FilterValuesAreNotExecutedAsSql( string hostile ) {
            string path = CreateAndImportAll();
            using ( CallDatabase db = Open( path ) ) {
                Assert.Equal( 0, db.GetCalls( new CallFilter { Number = hostile } ).Rows.Count );
                Assert.Equal( 0, db.GetCalls( new CallFilter { Station = hostile } ).Rows.Count );
                Assert.Equal( 16, db.GetCalls( new CallFilter() ).Rows.Count );
            }
        }

        [Fact]
        public void LongValuesAreTruncated() {
            string path = CreateDatabase();
            Call call = new Call {
                CallDateTime = new DateTime( 2024, 2, 1, 10, 0, 0, 500 ),
                Line = new string( 'L', 40 ),
                Station = new string( 'S', 40 ),
                CallerId = new string( '1', 60 ),
                CalledId = new string( '2', 60 ),
                Type = CallTypes.Incoming,
                Result = CallResults.Released
            };
            using ( CallDatabase db = Open( path ) ) {
                db.ImportFile( new string( 'f', 150 ), DateTime.Now, new ParseResult( LogFormat.NorstarStandard, new[] { call }, 1 ) );
                DataRow row = db.GetCalls( new CallFilter() ).Rows[0];
                Assert.Equal( 16, ( (string)row["Line"] ).Length );
                Assert.Equal( 32, ( (string)row["CallerID"] ).Length );
                Assert.Equal( new DateTime( 2024, 2, 1, 10, 0, 0 ), (DateTime)row["CallDateTime"] );
                Assert.Equal( 100, db.GetProcessedFileNames().Single().Length );
            }
        }

        [Fact]
        public void OpeningAMissingDatabaseFails() {
            Assert.Throws<DatabaseException>( () => CallDatabase.Open( Temp.File( "missing.db" ), Type ) );
            Assert.Throws<DatabaseException>( () => CallDatabase.Open( Settings.NotSet, Type ) );
        }
    }

    public class SqliteDatabaseTests : CallDatabaseTests {
        protected override string Type {
            get { return DatabaseTypes.Sqlite; }
        }

        protected override string CreateDatabase() {
            string path = Temp.File( "calls.sqlite" );
            CallDatabase.CreateSqlite( path );
            return path;
        }

        [Fact]
        public void CreateRefusesToOverwrite() {
            string path = CreateDatabase();
            Assert.Throws<DatabaseException>( () => CallDatabase.CreateSqlite( path ) );
        }

        [Fact]
        public void UpgradeSchemaIgnoresSqlite() {
            using ( CallDatabase db = CallDatabase.Open( CreateDatabase(), Type ) )
                Assert.Null( db.UpgradeSchema() );
        }
    }

    public class AccessDatabaseTests : CallDatabaseTests {
        private static string Template {
            get { return Path.Combine( AppDomain.CurrentDomain.BaseDirectory, "master.md_" ); }
        }

        protected override string Type {
            get { return DatabaseTypes.Access; }
        }

        protected override string CreateDatabase() {
            string path = Temp.File( "calls.mdb" );
            CallDatabase.CreateAccess( path, Template );
            return path;
        }

        [Fact]
        public void TemplateIsCurrentSchema() {
            using ( CallDatabase db = CallDatabase.Open( CreateDatabase(), Type ) )
                Assert.Equal( CallDatabase.CurrentSchemaVersion, db.UpgradeSchema() );
        }

        [Fact]
        public void UpgradesVersion1Databases() {
            string path = CreateDatabase();
            using ( OleDbConnection connection = new OleDbConnection( "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + path ) ) {
                connection.Open();
                foreach ( string sql in new[] {
                    "alter table calls alter column line varchar(5)",
                    "alter table calls alter column stn varchar(5)",
                    "update control set [value] = '1.0.0' where [key] = 'version'" } ) {
                    using ( OleDbCommand command = new OleDbCommand( sql, connection ) )
                        command.ExecuteNonQuery();
                }
            }

            using ( CallDatabase db = CallDatabase.Open( path, Type ) ) {
                Assert.Equal( "1.0.0", db.UpgradeSchema() );
                Assert.Equal( CallDatabase.CurrentSchemaVersion, db.UpgradeSchema() );
                // A 16 character line name now fits.
                Call call = new Call { CallDateTime = DateTime.Today, Line = "Line 1.1 (Main)", Station = "E201", CallerId = "", CalledId = "" };
                db.ImportFile( "test", DateTime.Now, new ParseResult( LogFormat.AvayaIPOffice, new[] { call }, 1 ) );
                Assert.Equal( "Line 1.1 (Main)", db.GetCalls( new CallFilter() ).Rows[0]["Line"] );
            }
        }
    }

    public class DatabaseTypesTests {
        [Theory]
        [InlineData( "calls.mdb", DatabaseTypes.Access )]
        [InlineData( "CALLS.MDB", DatabaseTypes.Access )]
        [InlineData( "calls.sqlite", DatabaseTypes.Sqlite )]
        [InlineData( "calls.db", DatabaseTypes.Sqlite )]
        public void TypeFollowsExtension( string file, string expected ) {
            Assert.Equal( expected, DatabaseTypes.FromFileName( file ) );
        }

        [Fact]
        public void GetFilesToProcessRejectsMissingFolder() {
            using ( TempFolder temp = new TempFolder() ) {
                string path = temp.File( "calls.sqlite" );
                CallDatabase.CreateSqlite( path );
                using ( CallDatabase db = CallDatabase.Open( path, DatabaseTypes.Sqlite ) )
                    Assert.Throws<DirectoryNotFoundException>( () => new LogImporter( db ).GetFilesToProcess( temp.File( "nope" ) ) );
            }
        }
    }
}
