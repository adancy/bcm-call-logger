using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Reflection;

using Microsoft.Data.Sqlite;

using BCMCallLogger.Classes;
using BCMCallLogger.Parsing;

namespace BCMCallLogger.Data {
    /// <summary>
    /// The call database: a SQLite or Access file, or a custom ODBC / OLE DB connection.
    /// All queries are parameterised.
    /// </summary>
    public sealed class CallDatabase : IDisposable {
        public const string CurrentSchemaVersion = "2.0.0";
        private const string JetProvider = "Microsoft.Jet.OLEDB.4.0";
        private const string SqliteSchemaResource = "BCMCallLogger.Resources.sqlite.sql";

        // Smallest column sizes found in existing databases; longer values are truncated rather than failing the import.
        private const int MaxLineLength = 16;
        private const int MaxNumberLength = 32;
        private const int MaxFileNameLength = 100;

        private readonly DbConnection mConnection;
        private readonly string mType;

        private CallDatabase( DbConnection connection, string type ) {
            mConnection = connection;
            mType = type;
        }

        /// <summary>The database type (see <see cref="DatabaseTypes"/>).</summary>
        public string DatabaseType {
            get { return mType; }
        }

        /// <summary>Opens an existing call database.</summary>
        /// <param name="location">The file path (Access, SQLite) or connection string (ODBC, OLE DB).</param>
        /// <param name="type">One of the <see cref="DatabaseTypes"/> values.</param>
        /// <exception cref="DatabaseException">The database is not set up, missing or cannot be opened.</exception>
        public static CallDatabase Open( string location, string type ) {
            if ( string.IsNullOrWhiteSpace( location ) || location == Settings.NotSet )
                throw new DatabaseException( "No call database has been set up. Use the Settings tab to choose or create one." );
            if ( DatabaseTypes.IsFile( type ) && !File.Exists( location ) )
                throw new DatabaseException( "The call database could not be found: " + location );

            DbConnection connection = CreateConnection( location, type, false );
            try {
                connection.Open();
            } catch ( Exception ex ) when ( ex is DbException || ex is InvalidOperationException || ex is ArgumentException ) {
                connection.Dispose();
                string hint = type == DatabaseTypes.Access && Environment.Is64BitProcess
                    ? " Access databases need the 32-bit build of BCM Call Logger." : "";
                throw new DatabaseException( "Unable to open the call database: " + ex.Message + hint, ex );
            }
            return new CallDatabase( connection, type );
        }

        /// <summary>Creates a new, empty SQLite call database.</summary>
        public static void CreateSqlite( string path ) {
            if ( File.Exists( path ) )
                throw new DatabaseException( "A file already exists at " + path );
            using ( DbConnection connection = CreateConnection( path, DatabaseTypes.Sqlite, true ) ) {
                connection.Open();
                using ( DbTransaction transaction = connection.BeginTransaction() ) {
                    foreach ( string statement in ReadSqliteSchema().Split( ';' ) ) {
                        if ( statement.Trim().Length == 0 )
                            continue;
                        using ( DbCommand command = connection.CreateCommand() ) {
                            command.Transaction = transaction;
                            command.CommandText = statement;
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            }
        }

        /// <summary>Creates a new, empty Access call database by copying the bundled template.</summary>
        public static void CreateAccess( string path, string templatePath ) {
            if ( !File.Exists( templatePath ) )
                throw new DatabaseException( "The empty Access database template could not be found: " + templatePath );
            if ( File.Exists( path ) )
                throw new DatabaseException( "A file already exists at " + path );
            File.Copy( templatePath, path );
        }

        private static string ReadSqliteSchema() {
            using ( Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream( SqliteSchemaResource ) )
            using ( StreamReader reader = new StreamReader( stream ) )
                return reader.ReadToEnd();
        }

        private static DbConnection CreateConnection( string location, string type, bool create ) {
            switch ( type ) {
                case DatabaseTypes.Access:
                    OleDbConnectionStringBuilder access = new OleDbConnectionStringBuilder();
                    access.Provider = JetProvider;
                    access.DataSource = location;
                    return new OleDbConnection( access.ConnectionString );
                case DatabaseTypes.Sqlite:
                    SqliteConnectionStringBuilder sqlite = new SqliteConnectionStringBuilder();
                    sqlite.DataSource = location;
                    sqlite.Mode = create ? SqliteOpenMode.ReadWriteCreate : SqliteOpenMode.ReadWrite;
                    return new SqliteConnection( sqlite.ToString() );
                case DatabaseTypes.Odbc:
                    return new OdbcConnection( location );
                case DatabaseTypes.OleDb:
                    return new OleDbConnection( location );
                default:
                    throw new DatabaseException( "Unknown database type: " + type );
            }
        }

        /// <summary>Upgrades old Access databases (schema 1.x) to the current schema. Other databases are left alone.</summary>
        /// <returns>The schema version found before any upgrade, or null if it could not be read.</returns>
        public string UpgradeSchema() {
            if ( mType != DatabaseTypes.Access )
                return null;
            string version;
            using ( DbCommand command = CreateCommand( "select [value] from control where [key] = 'version'" ) )
                version = Convert.ToString( command.ExecuteScalar(), CultureInfo.InvariantCulture );
            if ( version == "1.0.0" || version == "1.4.0" ) {
                using ( DbTransaction transaction = mConnection.BeginTransaction() ) {
                    Execute( transaction, "alter table calls alter column line varchar(16)" );
                    Execute( transaction, "alter table calls alter column stn varchar(16)" );
                    Execute( transaction, "update control set [value] = '" + CurrentSchemaVersion + "' where [key] = 'version'" );
                    transaction.Commit();
                }
            }
            return version;
        }

        /// <summary>Names (upper case) of the log files that have already been imported.</summary>
        public HashSet<string> GetProcessedFileNames() {
            HashSet<string> names = new HashSet<string>( StringComparer.OrdinalIgnoreCase );
            using ( DbCommand command = CreateCommand( "select filename from files" ) )
            using ( DbDataReader reader = command.ExecuteReader() ) {
                while ( reader.Read() ) {
                    if ( !reader.IsDBNull( 0 ) )
                        names.Add( reader.GetString( 0 ) );
                }
            }
            return names;
        }

        /// <summary>Stores the calls from one log file and records the file as processed, in a single transaction.</summary>
        public void ImportFile( string fileName, DateTime lastModified, ParseResult result ) {
            using ( DbTransaction transaction = mConnection.BeginTransaction() ) {
                using ( DbCommand insert = CreateCommand(
                    "insert into calls ( CallDateTime, Line, Stn, Type, Result, CalledID, CallerID, Ring_Duration, Hold_Duration, Call_Duration ) " +
                    "values ( {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9} )", new object[10] ) ) {
                    insert.Transaction = transaction;
                    foreach ( Call call in result.Calls ) {
                        SetValue( insert.Parameters[0], TruncateMilliseconds( call.CallDateTime ) );
                        SetValue( insert.Parameters[1], Truncate( call.Line, MaxLineLength ) );
                        SetValue( insert.Parameters[2], Truncate( call.Station, MaxLineLength ) );
                        SetValue( insert.Parameters[3], (int)call.Type );
                        SetValue( insert.Parameters[4], (int)call.Result );
                        SetValue( insert.Parameters[5], Truncate( call.CalledId, MaxNumberLength ) );
                        SetValue( insert.Parameters[6], Truncate( call.CallerId, MaxNumberLength ) );
                        SetValue( insert.Parameters[7], call.RingDurationInSecs );
                        SetValue( insert.Parameters[8], call.HoldDurationInSecs );
                        SetValue( insert.Parameters[9], call.CallDurationInSecs );
                        insert.ExecuteNonQuery();
                    }
                }
                using ( DbCommand file = CreateCommand(
                    "insert into files ( filename, modified_date, date_processed, number_items ) values ( {0}, {1}, {2}, {3} )",
                    Truncate( Path.GetFileName( fileName ), MaxFileNameLength ), TruncateMilliseconds( lastModified ), TruncateMilliseconds( DateTime.Now ), result.ItemCount ) ) {
                    file.Transaction = transaction;
                    file.ExecuteNonQuery();
                }
                transaction.Commit();
            }
        }

        /// <summary>Returns the calls matching the filter, newest first.</summary>
        /// <remarks>Columns: ID, CallDateTime, Line, Stn, Type, Result, CalledID, CallerID, Ring_Duration, Hold_Duration, Call_Duration.</remarks>
        public DataTable GetCalls( CallFilter filter ) {
            List<object> values = new List<object>();
            System.Text.StringBuilder sql = new System.Text.StringBuilder(
                "select ID, CallDateTime, Line, Stn, Type, Result, CalledID, CallerID, Ring_Duration, Hold_Duration, Call_Duration from calls where 1 = 1" );
            if ( filter.From.HasValue ) {
                sql.Append( " and CallDateTime >= {" + values.Count + "}" );
                values.Add( TruncateMilliseconds( filter.From.Value ) );
            }
            if ( filter.To.HasValue ) {
                sql.Append( " and CallDateTime <= {" + values.Count + "}" );
                values.Add( TruncateMilliseconds( filter.To.Value ) );
            }
            switch ( filter.CallTypes ) {
                case "I":
                    sql.Append( " and Type = 0" );
                    break;
                case "IT":
                    sql.Append( " and (Type = 0 or Type = 2)" );
                    break;
                case "O":
                    sql.Append( " and Type = 1" );
                    break;
            }
            if ( !string.IsNullOrWhiteSpace( filter.Number ) ) {
                sql.Append( " and (CalledID like {" + values.Count + "} or CallerID like {" + ( values.Count + 1 ) + "})" );
                string pattern = "%" + filter.Number.Trim() + "%";
                values.Add( pattern );
                values.Add( pattern );
            }
            if ( !string.IsNullOrWhiteSpace( filter.Station ) ) {
                sql.Append( " and Stn = {" + values.Count + "}" );
                values.Add( filter.Station.Trim() );
            }
            sql.Append( " order by CallDateTime desc" );

            DataTable table = CreateCallsTable();
            using ( DbCommand command = CreateCommand( sql.ToString(), values.ToArray() ) )
            using ( DbDataReader reader = command.ExecuteReader() ) {
                while ( reader.Read() ) {
                    DataRow row = table.NewRow();
                    row["ID"] = ToInt( reader.GetValue( 0 ) );
                    row["CallDateTime"] = ToDateTime( reader.GetValue( 1 ) );
                    row["Line"] = ToText( reader.GetValue( 2 ) );
                    row["Stn"] = ToText( reader.GetValue( 3 ) );
                    row["Type"] = ToInt( reader.GetValue( 4 ) );
                    row["Result"] = ToInt( reader.GetValue( 5 ) );
                    row["CalledID"] = ToText( reader.GetValue( 6 ) );
                    row["CallerID"] = ToText( reader.GetValue( 7 ) );
                    row["Ring_Duration"] = ToInt( reader.GetValue( 8 ) );
                    row["Hold_Duration"] = ToInt( reader.GetValue( 9 ) );
                    row["Call_Duration"] = ToInt( reader.GetValue( 10 ) );
                    table.Rows.Add( row );
                }
            }
            return table;
        }

        /// <summary>Counts of files and calls, and total incoming / outgoing call time.</summary>
        public CallSummary GetSummary() {
            CallSummary summary = new CallSummary();
            using ( DbCommand command = CreateCommand( "select count(*) from files" ) )
                summary.FileCount = ToInt( command.ExecuteScalar() );
            using ( DbCommand command = CreateCommand( "select Type, sum(Call_Duration), count(*) from calls group by Type" ) )
            using ( DbDataReader reader = command.ExecuteReader() ) {
                while ( reader.Read() ) {
                    int type = ToInt( reader.GetValue( 0 ) );
                    long seconds = reader.IsDBNull( 1 ) ? 0 : Convert.ToInt64( reader.GetValue( 1 ), CultureInfo.InvariantCulture );
                    int count = ToInt( reader.GetValue( 2 ) );
                    switch ( (CallTypes)type ) {
                        case CallTypes.Incoming:
                            summary.IncomingSeconds = seconds;
                            summary.CallCount += count;
                            break;
                        case CallTypes.Outgoing:
                            summary.OutgoingSeconds = seconds;
                            summary.CallCount += count;
                            break;
                        case CallTypes.FromTransfer:
                            summary.CallCount += count;
                            break;
                    }
                }
            }
            return summary;
        }

        public void Dispose() {
            mConnection.Dispose();
        }

        private static DataTable CreateCallsTable() {
            DataTable table = new DataTable( "Table" );
            table.Columns.Add( "ID", typeof( int ) );
            table.Columns.Add( "CallDateTime", typeof( DateTime ) );
            table.Columns.Add( "Line", typeof( string ) );
            table.Columns.Add( "Stn", typeof( string ) );
            table.Columns.Add( "Type", typeof( int ) );
            table.Columns.Add( "Result", typeof( int ) );
            table.Columns.Add( "CalledID", typeof( string ) );
            table.Columns.Add( "CallerID", typeof( string ) );
            table.Columns.Add( "Ring_Duration", typeof( int ) );
            table.Columns.Add( "Hold_Duration", typeof( int ) );
            table.Columns.Add( "Call_Duration", typeof( int ) );
            return table;
        }

        private void Execute( DbTransaction transaction, string sql ) {
            using ( DbCommand command = CreateCommand( sql ) ) {
                command.Transaction = transaction;
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Creates a command. Parameter positions are written {0}, {1}... and replaced with the provider's
        /// placeholder syntax ("?" for OLE DB and ODBC, "@pN" for SQLite).
        /// </summary>
        private DbCommand CreateCommand( string sql, params object[] values ) {
            DbCommand command = mConnection.CreateCommand();
            object[] placeholders = new object[values.Length];
            for ( int i = 0; i < values.Length; i++ ) {
                string name = "@p" + i;
                placeholders[i] = mType == DatabaseTypes.Sqlite ? name : "?";
                DbParameter parameter = command.CreateParameter();
                parameter.ParameterName = name;
                command.Parameters.Add( parameter );
                SetValue( parameter, values[i] );
            }
            command.CommandText = values.Length == 0 ? sql : string.Format( CultureInfo.InvariantCulture, sql, placeholders );
            return command;
        }

        private static void SetValue( DbParameter parameter, object value ) {
            parameter.Value = value ?? DBNull.Value;
            if ( value is DateTime ) {
                OleDbParameter oleDb = parameter as OleDbParameter;
                if ( oleDb != null )
                    oleDb.OleDbType = OleDbType.Date; // DBTimeStamp fails in Jet when the value has fractional seconds
                else
                    parameter.DbType = DbType.DateTime;
            }
        }

        private static string Truncate( string value, int length ) {
            if ( value == null )
                return "";
            return value.Length <= length ? value : value.Substring( 0, length );
        }

        private static DateTime TruncateMilliseconds( DateTime value ) {
            return new DateTime( value.Ticks - value.Ticks % TimeSpan.TicksPerSecond, value.Kind );
        }

        private static int ToInt( object value ) {
            return value == null || value is DBNull ? 0 : Convert.ToInt32( value, CultureInfo.InvariantCulture );
        }

        private static string ToText( object value ) {
            return value == null || value is DBNull ? "" : Convert.ToString( value, CultureInfo.InvariantCulture );
        }

        private static object ToDateTime( object value ) {
            if ( value is DateTime )
                return value;
            string text = value as string;
            DateTime parsed;
            if ( text != null && DateTime.TryParse( text, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed ) )
                return parsed;
            return DBNull.Value;
        }
    }
}
