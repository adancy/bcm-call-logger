using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

using BCMCallLogger.Classes;

namespace BCMCallLogger.Parsing {
    /// <summary>
    /// Parses Meridian SL-1 call detail records (experimental). Each record is a fixed-width line whose
    /// first character is the record type (N = normal, S = start, E = end) and second character is a space.
    /// </summary>
    /// <remarks>
    /// Columns: 9-15 and 17-23 originating / terminating ID ("DNxxxx" = extension, "Txxx" = trunk/line),
    /// 37-41 date (MM/dd), 43-47 time (HH:mm), 49-56 duration (HH:mm:ss), 58-68 digits dialled.
    /// The records carry no year, so it is taken from the file name (characters 8-11) when possible.
    /// </remarks>
    public sealed class SL1Parser {
        private const int LineWidth = 70;
        private static readonly CultureInfo FormatUS = CultureInfo.GetCultureInfo( "en-US" );

        public ParseResult Parse( string[] lines, string fileName ) {
            string year = YearFromFileName( fileName );
            List<Call> calls = new List<Call>();
            Dictionary<string, Call> inProgress = new Dictionary<string, Call>();
            int items = 0;

            foreach ( string rawLine in lines ) {
                string data = rawLine.PadRight( LineWidth );
                if ( data[1] != ' ' )
                    continue;
                items++;
                if ( data.Trim().Length == 0 || data[0] == ' ' )
                    continue;

                string state = data.Substring( 0, 1 );
                string id1 = data.Substring( 9, 7 ).Trim();
                string id2 = data.Substring( 17, 7 ).Trim();
                CallTypes type = CallTypes.Unknown;
                string line = "";
                string extension = "";
                if ( id1.Length >= 2 ) {
                    if ( id1.StartsWith( "DN" ) ) {
                        type = CallTypes.Outgoing;
                        extension = id1.Substring( 2 );
                    } else if ( id1[0] == 'T' && id1.Length >= 4 ) {
                        line = id1.Substring( 1, 3 );
                    }
                }
                if ( id2.Length >= 2 ) {
                    if ( id2.StartsWith( "DN" ) ) {
                        type = CallTypes.Incoming;
                        extension = id2.Substring( 2 );
                    } else if ( id2[0] == 'T' && id2.Length >= 4 ) {
                        line = id2.Substring( 1, 3 );
                    }
                }

                string date = data.Substring( 37, 5 ).Trim();
                string time = data.Substring( 43, 5 ).Trim();
                string duration = data.Substring( 49, 8 ).Trim();
                string dialled = data.Substring( 58, 11 ).Trim();

                DateTime timestamp;
                if ( !DateTime.TryParse( date + "/" + year + " " + time, FormatUS, DateTimeStyles.None, out timestamp ) )
                    continue;

                switch ( state ) {
                    case "N": {
                        TimeSpan callDuration;
                        if ( !TimeSpan.TryParse( duration, CultureInfo.InvariantCulture, out callDuration ) )
                            callDuration = TimeSpan.Zero;
                        Call call = NewCall( type, line, extension, timestamp, dialled );
                        call.Result = CallResults.Released;
                        call.CallDuration = callDuration;
                        if ( call.Type != CallTypes.Unknown )
                            calls.Add( call );
                        break;
                    }
                    case "S":
                        if ( !inProgress.ContainsKey( line ) )
                            inProgress.Add( line, NewCall( type, line, extension, timestamp, dialled ) );
                        break;
                    case "E": {
                        Call call;
                        if ( inProgress.TryGetValue( line, out call ) ) {
                            call.CallDuration = timestamp - call.CallDateTime;
                            call.Result = CallResults.Released;
                            if ( call.Type != CallTypes.Unknown )
                                calls.Add( call );
                            inProgress.Remove( line );
                        }
                        break;
                    }
                }
            }
            return new ParseResult( LogFormat.SL1, calls, items );
        }

        private static Call NewCall( CallTypes type, string line, string extension, DateTime timestamp, string dialled ) {
            return new Call {
                Type = type,
                Result = CallResults.Unknown,
                Line = line,
                Station = extension,
                CallDateTime = timestamp,
                CallerId = "",
                CalledId = type == CallTypes.Outgoing ? dialled : ""
            };
        }

        internal static string YearFromFileName( string fileName ) {
            string name = Path.GetFileName( fileName ?? "" );
            int year;
            if ( name.Length >= 11 && int.TryParse( name.Substring( 7, 4 ), NumberStyles.None, CultureInfo.InvariantCulture, out year ) && year >= 1990 && year <= 2100 )
                return year.ToString( CultureInfo.InvariantCulture );
            return DateTime.Now.Year.ToString( CultureInfo.InvariantCulture );
        }
    }
}
