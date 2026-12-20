using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace BCMCallLogger.Classes {
    /// <summary>
    /// User settings, stored as XML in %LOCALAPPDATA%\BCM Call Logger\settings.xml. On first run, settings are
    /// imported from earlier versions of the program (which used .NET user.config files).
    /// </summary>
    public class Settings {
        /// <summary>Value of a path setting that has not been set up yet.</summary>
        public const string NotSet = "n/a";

        private const string FileName = "settings.xml";
        private readonly string mPath;

        /// <summary>Loads the settings from the default location.</summary>
        public Settings() : this( DefaultDirectory, LegacyConfigFiles ) { }

        /// <summary>Loads the settings from <paramref name="directory"/>, importing legacy settings if there are none.</summary>
        internal Settings( string directory, Func<string[]> legacyConfigFiles ) {
            mPath = Path.Combine( directory, FileName );
            DatabasePath = NotSet;
            DatabaseType = Data.DatabaseTypes.Access;
            LogFilePath = NotSet;
            if ( File.Exists( mPath ) ) {
                Load();
            } else if ( ImportLegacy( legacyConfigFiles() ) ) {
                Save();
            }
        }

        /// <summary>Folder for settings and the log file: %LOCALAPPDATA%\BCM Call Logger.</summary>
        public static string DefaultDirectory {
            get {
                return Path.Combine( Environment.GetFolderPath( Environment.SpecialFolder.LocalApplicationData ), "BCM Call Logger" );
            }
        }

        /// <summary>Path of the database file, or the connection string for ODBC / OLE DB databases.</summary>
        public string DatabasePath { get; set; }

        /// <summary>One of the <see cref="Data.DatabaseTypes"/> values.</summary>
        public string DatabaseType { get; set; }

        /// <summary>Folder containing the PBX call log files.</summary>
        public string LogFilePath { get; set; }

        /// <summary>True if settings were imported from an earlier version on this run.</summary>
        public bool ImportedFromLegacy { get; private set; }

        public void Save() {
            Directory.CreateDirectory( Path.GetDirectoryName( mPath ) );
            SettingsFile file = new SettingsFile {
                DatabasePath = DatabasePath,
                DatabaseType = DatabaseType,
                LogFilePath = LogFilePath
            };
            string temp = mPath + ".tmp";
            using ( FileStream stream = File.Create( temp ) )
                new XmlSerializer( typeof( SettingsFile ) ).Serialize( stream, file );
            if ( File.Exists( mPath ) )
                File.Replace( temp, mPath, null );
            else
                File.Move( temp, mPath );
        }

        private void Load() {
            try {
                SettingsFile file;
                using ( FileStream stream = File.OpenRead( mPath ) )
                    file = (SettingsFile)new XmlSerializer( typeof( SettingsFile ) ).Deserialize( stream );
                DatabasePath = Value( file.DatabasePath, NotSet );
                DatabaseType = Value( file.DatabaseType, Data.DatabaseTypes.Access );
                LogFilePath = Value( file.LogFilePath, NotSet );
            } catch ( InvalidOperationException ex ) {
                Trace.WriteLine( "Unable to read settings from " + mPath + ": " + ex.Message );
            }
        }

        /// <summary>Copies settings from the newest user.config written by an earlier version, if there is one.</summary>
        private bool ImportLegacy( string[] configFiles ) {
            string newest = configFiles
                .Where( File.Exists )
                .OrderByDescending( File.GetLastWriteTimeUtc )
                .FirstOrDefault();
            if ( newest == null )
                return false;
            try {
                XmlDocument document = new XmlDocument();
                document.Load( newest );
                DatabasePath = Value( LegacyValue( document, "DatabasePath" ), NotSet );
                DatabaseType = Value( LegacyValue( document, "DatabaseType" ), Data.DatabaseTypes.Access );
                LogFilePath = Value( LegacyValue( document, "LogFilePath" ), NotSet );
                ImportedFromLegacy = true;
                Trace.WriteLine( "Imported settings from " + newest );
                return true;
            } catch ( XmlException ex ) {
                Trace.WriteLine( "Unable to import settings from " + newest + ": " + ex.Message );
                return false;
            }
        }

        private static string LegacyValue( XmlDocument document, string name ) {
            XmlNode node = document.SelectSingleNode( "/configuration/userSettings/*/setting[@name='" + name + "']/value" );
            return node == null ? null : node.InnerText;
        }

        /// <summary>
        /// user.config files written by earlier versions: %LOCALAPPDATA%\&lt;company&gt;\BCMCallLogger.exe_*\&lt;version&gt;\user.config.
        /// </summary>
        private static string[] LegacyConfigFiles() {
            try {
                string root = Environment.GetFolderPath( Environment.SpecialFolder.LocalApplicationData );
                return Directory.GetDirectories( root )
                    .SelectMany( company => SafeGetDirectories( company, "BCMCallLogger.exe_*" ) )
                    .SelectMany( app => SafeGetDirectories( app, "*" ) )
                    .Select( version => Path.Combine( version, "user.config" ) )
                    .ToArray();
            } catch ( Exception ex ) when ( ex is IOException || ex is UnauthorizedAccessException ) {
                return new string[0];
            }
        }

        private static string[] SafeGetDirectories( string path, string pattern ) {
            try {
                return Directory.GetDirectories( path, pattern );
            } catch ( Exception ex ) when ( ex is IOException || ex is UnauthorizedAccessException ) {
                return new string[0];
            }
        }

        private static string Value( string value, string fallback ) {
            return string.IsNullOrEmpty( value ) ? fallback : value;
        }

        /// <summary>The on-disk format of settings.xml.</summary>
        [XmlRoot( "Settings" )]
        public class SettingsFile {
            public string DatabasePath { get; set; }
            public string DatabaseType { get; set; }
            public string LogFilePath { get; set; }
        }
    }
}
