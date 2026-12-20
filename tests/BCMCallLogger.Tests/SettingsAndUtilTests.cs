using System;
using System.IO;
using System.Windows.Forms;

using BCMCallLogger.Classes;
using BCMCallLogger.Data;
using Xunit;

namespace BCMCallLogger.Tests {
    public class SettingsTests {
        private const string LegacyConfig =
            "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n" +
            "<configuration>\r\n" +
            "  <userSettings>\r\n" +
            "    <BCMCallLogger.Properties.Settings>\r\n" +
            "      <setting name=\"DatabasePath\" serializeAs=\"String\"><value>{0}</value></setting>\r\n" +
            "      <setting name=\"LogFilePath\" serializeAs=\"String\"><value>C:\\Logs</value></setting>\r\n" +
            "    </BCMCallLogger.Properties.Settings>\r\n" +
            "  </userSettings>\r\n" +
            "</configuration>\r\n";

        [Fact]
        public void DefaultsWhenNothingSaved() {
            using ( TempFolder temp = new TempFolder() ) {
                Settings settings = new Settings( temp.Path, () => new string[0] );
                Assert.Equal( Settings.NotSet, settings.DatabasePath );
                Assert.Equal( Settings.NotSet, settings.LogFilePath );
                Assert.False( settings.ImportedFromLegacy );
                Assert.False( File.Exists( temp.File( "settings.xml" ) ) );
            }
        }

        [Fact]
        public void SavesAndReloads() {
            using ( TempFolder temp = new TempFolder() ) {
                Settings settings = new Settings( temp.Path, () => new string[0] );
                settings.DatabasePath = "C:\\Data\\calls.sqlite";
                settings.DatabaseType = DatabaseTypes.Sqlite;
                settings.LogFilePath = "C:\\Logs";
                settings.Save();
                settings.LogFilePath = "D:\\Logs";
                settings.Save();

                Settings reloaded = new Settings( temp.Path, () => throw new InvalidOperationException( "should not look for legacy settings" ) );
                Assert.Equal( "C:\\Data\\calls.sqlite", reloaded.DatabasePath );
                Assert.Equal( DatabaseTypes.Sqlite, reloaded.DatabaseType );
                Assert.Equal( "D:\\Logs", reloaded.LogFilePath );
            }
        }

        [Fact]
        public void ImportsNewestLegacySettings() {
            using ( TempFolder temp = new TempFolder() ) {
                string older = temp.File( "old.config" );
                string newer = temp.File( "new.config" );
                File.WriteAllText( older, string.Format( LegacyConfig, "C:\\Old\\calls.mdb" ) );
                File.WriteAllText( newer, string.Format( LegacyConfig, "C:\\New\\calls.mdb" ) );
                File.SetLastWriteTimeUtc( older, DateTime.UtcNow.AddDays( -1 ) );
                string settingsFolder = Path.Combine( temp.Path, "settings" );

                Settings settings = new Settings( settingsFolder, () => new[] { older, newer, temp.File( "missing.config" ) } );

                Assert.True( settings.ImportedFromLegacy );
                Assert.Equal( "C:\\New\\calls.mdb", settings.DatabasePath );
                // DatabaseType was not saved by early versions; those only supported Access.
                Assert.Equal( DatabaseTypes.Access, settings.DatabaseType );
                Assert.Equal( "C:\\Logs", settings.LogFilePath );
                Assert.True( File.Exists( Path.Combine( settingsFolder, "settings.xml" ) ) );
            }
        }

        [Fact]
        public void IgnoresCorruptLegacySettings() {
            using ( TempFolder temp = new TempFolder() ) {
                string config = temp.File( "user.config" );
                File.WriteAllText( config, "<configuration><userSettings>" );
                Settings settings = new Settings( temp.Path, () => new[] { config } );
                Assert.False( settings.ImportedFromLegacy );
                Assert.Equal( Settings.NotSet, settings.DatabasePath );
            }
        }
    }

    public class UtilTests {
        [Theory]
        [InlineData( 0, "0 hours, 0 mins, 0 secs." )]
        [InlineData( 61, "0 hours, 1 min, 1 sec." )]
        [InlineData( 90061, "25 hours, 1 min, 1 sec." )]
        public void FormatsDurations( long seconds, string expected ) {
            Assert.Equal( expected, Util.FormatDuration( seconds ) );
        }

        [Fact]
        public void EndOfDayIsLastSecond() {
            Assert.Equal( new DateTime( 2024, 1, 15, 23, 59, 59 ), Util.EndOfDay( new DateTime( 2024, 1, 15, 9, 30, 0 ) ) );
        }
    }

    public class CsvExportTests {
        [Fact]
        public void EscapesFormulasAndQuotesButKeepsPhoneNumbers() {
            using ( TempFolder temp = new TempFolder() )
            using ( DataGridView grid = new DataGridView() ) {
                grid.AllowUserToAddRows = false;
                grid.Columns.Add( "number", "Number" );
                grid.Columns.Add( "name", "Name, Full" );
                grid.Rows.Add( "+441632960001", "=HYPERLINK(\"http://example.com\")" );
                grid.Rows.Add( "-1", "@SUM(A1)" );
                grid.Rows.Add( "01632960002", "Say \"hello\"" );

                string path = temp.File( "export.csv" );
                frmReport.ExportGrid( path, grid );
                string[] lines = File.ReadAllLines( path );

                Assert.Equal( "Number,\"Name, Full\"", lines[0] );
                Assert.Equal( "+441632960001,\"'=HYPERLINK(\"\"http://example.com\"\")\"", lines[1] );
                Assert.Equal( "-1,\"'@SUM(A1)\"", lines[2] );
                Assert.Equal( "01632960002,\"Say \"\"hello\"\"\"", lines[3] );
            }
        }
    }
}
