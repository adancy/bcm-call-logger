using System.Globalization;
using System.IO;

namespace BCMCallLogger.Parsing {
    /// <summary>Reads a call log file in any supported format.</summary>
    public static class CallLogReader {
        /// <summary>
        /// Parses a call log file.
        /// </summary>
        /// <param name="path">The log file.</param>
        /// <param name="format">The file's format, or <see cref="LogFormat.Unknown"/> to detect it.</param>
        /// <param name="dateFormat">Date format for Norstar standard logs, or null to detect it from the file.</param>
        public static ParseResult ReadFile( string path, LogFormat format = LogFormat.Unknown, CultureInfo dateFormat = null ) {
            if ( !File.Exists( path ) )
                throw new FileNotFoundException( "Unable to find the file to parse", path );

            string[] lines = File.ReadAllLines( path );
            if ( format == LogFormat.Unknown || format == LogFormat.Empty )
                format = LogFormatDetector.Detect( lines );

            switch ( format ) {
                case LogFormat.NorstarStandard:
                    CultureInfo culture = dateFormat ?? NorstarStandardParser.DetectDateFormat( path, lines );
                    return new NorstarStandardParser( culture ).Parse( lines );
                case LogFormat.NorstarRealTime:
                    return new NorstarRealTimeParser().Parse( lines );
                case LogFormat.SL1:
                    return new SL1Parser().Parse( lines, path );
                case LogFormat.AvayaIPOffice:
                    using ( StreamReader reader = File.OpenText( path ) )
                        return new AvayaIPOfficeParser().Parse( reader );
                default:
                    return ParseResult.Empty( format );
            }
        }
    }
}
