using System;
using System.IO;

namespace BCMCallLogger.Data {
    /// <summary>The kinds of call database supported, as stored in the settings file.</summary>
    public static class DatabaseTypes {
        /// <summary>A Microsoft Access (.mdb) file opened with the Jet 4.0 provider.</summary>
        public const string Access = "access";
        /// <summary>A SQLite database file. The default for new databases.</summary>
        public const string Sqlite = "sqlite";
        /// <summary>A custom ODBC connection string.</summary>
        public const string Odbc = "odbc";
        /// <summary>A custom OLE DB connection string.</summary>
        public const string OleDb = "oledb";

        /// <summary>True when the database is a local file (Access or SQLite) rather than a connection string.</summary>
        public static bool IsFile( string type ) {
            return type == Access || type == Sqlite;
        }

        /// <summary>Chooses the database type for a file from its extension (.mdb is Access, anything else SQLite).</summary>
        public static string FromFileName( string path ) {
            return string.Equals( Path.GetExtension( path ), ".mdb", StringComparison.OrdinalIgnoreCase ) ? Access : Sqlite;
        }
    }
}
