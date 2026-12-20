using System;
using System.IO;

namespace BCMCallLogger.Tests {
    /// <summary>Paths to the synthetic sample logs, and a disposable temporary folder.</summary>
    internal static class TestFiles {
        public static string SampleLogs {
            get { return Path.Combine( AppDomain.CurrentDomain.BaseDirectory, "SampleLogs" ); }
        }

        public static string Sample( string name ) {
            return Path.Combine( SampleLogs, name );
        }

        public const string NorstarUK = "Record.20240115093000.txt";
        public const string NorstarUS = "Record.20240116080000.txt";
        public const string NorstarRealTime = "Record.20240117093000.txt";
        public const string SL1 = "Record.20240118093000.txt";
        public const string IPOffice = "ipoffice-smdr-20240119.csv";
        public const string Empty = "Record.20240120000000.txt";
        public const string NotALog = "Record.20240121000000.txt";
    }

    internal sealed class TempFolder : IDisposable {
        public TempFolder() {
            Path = System.IO.Path.Combine( System.IO.Path.GetTempPath(), "BCMCallLoggerTests", Guid.NewGuid().ToString( "N" ) );
            Directory.CreateDirectory( Path );
        }

        public string Path { get; }

        public string File( string name ) {
            return System.IO.Path.Combine( Path, name );
        }

        public void Dispose() {
            // SQLite connection pooling can hold the file open briefly after the connection is disposed.
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            try {
                Directory.Delete( Path, true );
            } catch ( IOException ) {
            } catch ( UnauthorizedAccessException ) {
            }
        }
    }
}
