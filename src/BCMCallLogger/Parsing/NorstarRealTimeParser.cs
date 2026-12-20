using System;
using System.Collections.Generic;
using System.Globalization;

using BCMCallLogger.Classes;

namespace BCMCallLogger.Parsing {
    /// <summary>
    /// Parses Norstar / BCM "real time" logs: one fixed-width line per event, starting with '*'.
    /// Only incoming calls are supported by this format.
    /// </summary>
    /// <remarks>
    /// Columns: 1-6 date (MMddyy), 8-13 time (HHmmss), 15-18 line, 23-29 extension, 31-42 caller ID,
    /// 48-62 DNIS, 64 type, 66 state (G = got call, D = DNIS, A = answered, N = not answered,
    /// T = transferred, R = released).
    /// </remarks>
    public sealed class NorstarRealTimeParser {
        private const int LineWidth = 70;
        private static readonly CultureInfo FormatUS = CultureInfo.GetCultureInfo( "en-US" );

        public ParseResult Parse( string[] lines ) {
            List<Call> calls = new List<Call>();
            Dictionary<string, Call> inProgress = new Dictionary<string, Call>();
            int items = 0;

            foreach ( string rawLine in lines ) {
                if ( rawLine.Length == 0 || rawLine[0] != '*' )
                    continue;
                items++;
                string data = rawLine.PadRight( LineWidth );
                string date = data.Substring( 1, 6 ).Trim();
                string time = data.Substring( 8, 6 ).Trim();
                string line = data.Substring( 15, 4 ).Trim();
                string extension = data.Substring( 23, 7 ).Trim();
                string callerId = data.Substring( 31, 12 ).Trim();
                string dnis = data.Substring( 48, 15 ).Trim();
                string state = data.Substring( 66, 1 ).Trim();

                DateTime timestamp;
                if ( !DateTime.TryParseExact( date + " " + time, "MMddyy HHmmss", FormatUS, DateTimeStyles.None, out timestamp ) )
                    continue;

                string key = line + " " + callerId;
                Call call;
                inProgress.TryGetValue( key, out call );
                switch ( state ) {
                    case "G":
                        if ( call == null ) {
                            inProgress[key] = new Call {
                                Type = CallTypes.Incoming,
                                Result = CallResults.Unknown,
                                CallDateTime = timestamp,
                                CallerId = callerId,
                                CalledId = "",
                                Line = line,
                                Station = ""
                            };
                        }
                        break;
                    case "D":
                        if ( call != null )
                            call.CalledId = dnis;
                        break;
                    case "A":
                        if ( call != null ) {
                            call.RingDuration = timestamp - call.CallDateTime;
                            call.Station = extension;
                        }
                        break;
                    case "N":
                        if ( call != null ) {
                            call.RingDuration = timestamp - call.CallDateTime;
                            call.Result = CallResults.NoAnswer;
                            calls.Add( call );
                            inProgress.Remove( key );
                        }
                        break;
                    case "T":
                        if ( call != null ) {
                            call.CallDuration = timestamp - call.CallDateTime;
                            call.Result = CallResults.Transferred;
                            calls.Add( call );
                            // The transferred leg continues as a new call.
                            inProgress[key] = new Call {
                                Type = CallTypes.FromTransfer,
                                Result = CallResults.Unknown,
                                CallDateTime = timestamp,
                                CallerId = callerId,
                                CalledId = call.CalledId,
                                Line = line,
                                Station = extension
                            };
                        }
                        break;
                    case "R":
                        if ( call != null ) {
                            call.CallDuration = timestamp - call.CallDateTime;
                            call.Result = CallResults.Released;
                            calls.Add( call );
                            inProgress.Remove( key );
                        }
                        break;
                }
            }
            return new ParseResult( LogFormat.NorstarRealTime, calls, items );
        }
    }
}
