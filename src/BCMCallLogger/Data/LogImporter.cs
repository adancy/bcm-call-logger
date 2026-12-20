using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

using BCMCallLogger.Parsing;

namespace BCMCallLogger.Data {
    /// <summary>Finds new call log files and imports them into the call database.</summary>
    public sealed class LogImporter {
        /// <summary>File name patterns of call logs picked up from the log folder.</summary>
        public static readonly string[] LogFilePatterns = { "*Record.2*", "*.csv" };

        private readonly CallDatabase mDatabase;

        public LogImporter( CallDatabase database ) {
            mDatabase = database;
        }

        /// <summary>Log files in <paramref name="logFolder"/> that have not been imported yet, in name order.</summary>
        public IList<string> GetFilesToProcess( string logFolder ) {
            if ( !Directory.Exists( logFolder ) )
                throw new DirectoryNotFoundException( "The call log folder could not be found: " + logFolder );
            HashSet<string> processed = mDatabase.GetProcessedFileNames();
            return LogFilePatterns
                .SelectMany( pattern => new DirectoryInfo( logFolder ).GetFiles( pattern ) )
                .GroupBy( file => file.FullName, StringComparer.OrdinalIgnoreCase )
                .Select( group => group.First() )
                .Where( file => !processed.Contains( file.Name ) )
                .OrderBy( file => file.Name, StringComparer.OrdinalIgnoreCase )
                .Select( file => file.FullName )
                .ToList();
        }

        /// <summary>True if a file with this name has already been imported.</summary>
        public bool IsProcessed( string path ) {
            return mDatabase.GetProcessedFileNames().Contains( Path.GetFileName( path ) );
        }

        /// <summary>
        /// Parses a log file and stores its calls. Files in an unrecognised format are not recorded, so they will
        /// be offered again next time.
        /// </summary>
        /// <param name="format">The file's format, or <see cref="LogFormat.Unknown"/> to detect it.</param>
        /// <param name="dateFormat">Date format for Norstar standard logs, or null to detect it.</param>
        public ParseResult ImportFile( string path, LogFormat format = LogFormat.Unknown, CultureInfo dateFormat = null ) {
            ParseResult result = CallLogReader.ReadFile( path, format, dateFormat );
            if ( result.Format != LogFormat.Unknown )
                mDatabase.ImportFile( path, File.GetLastWriteTime( path ), result );
            return result;
        }
    }
}
