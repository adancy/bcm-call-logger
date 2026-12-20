namespace BCMCallLogger.Parsing {
    /// <summary>Works out which format a call log file is in by looking at its contents.</summary>
    public static class LogFormatDetector {
        public static LogFormat Detect( string[] lines ) {
            if ( lines.Length == 0 )
                return LogFormat.Empty;

            // Avaya IP Office SMDR files are CSV with a header row.
            string firstLine = lines[0];
            if ( firstLine.IndexOf( "Party1Name" ) > -1 && firstLine.IndexOf( "Party1Device" ) > -1 )
                return LogFormat.AvayaIPOffice;

            bool hasRealTime = false;
            bool hasNorstarStandard = false;
            bool hasSL1 = false;
            bool hasSeparator = false;
            foreach ( string line in lines ) {
                if ( line.Length == 0 )
                    continue;
                if ( line[0] == '*' ) {
                    hasRealTime = true;
                } else if ( line.IndexOf( "LINE = " ) > -1 || line.IndexOf( "LIGNE = " ) > -1 || line.IndexOf( "LIJN = " ) > -1 ) {
                    hasNorstarStandard = true;
                } else if ( line.Length > 1 ) {
                    switch ( line[0] ) {
                        case 'I':
                        case 'N':
                        case 'S':
                        case 'E':
                        case 'A':
                        case 'C':
                        case 'M':
                        case 'X':
                            hasSL1 = true;
                            break;
                        case '-':
                            if ( line.Length > 8 && line.StartsWith( "--------" ) )
                                hasSeparator = true;
                            break;
                    }
                }
            }

            // Files mixing real-time and standard records are read with the standard parser.
            if ( hasNorstarStandard )
                return LogFormat.NorstarStandard;
            if ( hasRealTime )
                return LogFormat.NorstarRealTime;
            if ( hasSL1 )
                return LogFormat.SL1;
            // A Norstar log containing only separator lines has no calls but is still a valid log.
            if ( hasSeparator )
                return LogFormat.NorstarStandard;
            return LogFormat.Unknown;
        }
    }
}
