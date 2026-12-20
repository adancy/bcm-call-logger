using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

using BCMCallLogger.Classes;

namespace BCMCallLogger.Parsing {
    /// <summary>
    /// Parses Norstar / BCM standard MDR logs (English, French and Dutch). Each call is a block that
    /// starts with a "--------" header line holding the date, time, line and station, followed by
    /// event lines of the form "HH:MM:SS   KEY               VALUE".
    /// </summary>
    public sealed class NorstarStandardParser {
        private const int LineWidth = 70;

        public NorstarStandardParser( CultureInfo dateFormat ) {
            DateFormat = dateFormat ?? CultureInfo.GetCultureInfo( "en-US" );
        }

        /// <summary>Culture used to read the date in each header line.</summary>
        public CultureInfo DateFormat { get; }

        public ParseResult Parse( string[] lines ) {
            List<string[]> chunks = SplitIntoChunks( lines );
            List<Call> calls = new List<Call>();
            foreach ( string[] chunk in chunks ) {
                Call call = ParseChunk( chunk );
                if ( call != null )
                    calls.Add( call );
            }
            return new ParseResult( LogFormat.NorstarStandard, calls, chunks.Count );
        }

        /// <summary>Splits the file into blocks, each running from a separator line up to the next one.</summary>
        internal static List<string[]> SplitIntoChunks( string[] lines ) {
            List<string[]> chunks = new List<string[]>();
            int start = -1;
            for ( int i = 0; i <= lines.Length; i++ ) {
                bool isSeparator = i < lines.Length && lines[i].StartsWith( "--------" );
                if ( i == lines.Length || isSeparator ) {
                    if ( start != -1 ) {
                        string[] chunk = new string[i - start];
                        Array.Copy( lines, start, chunk, 0, i - start );
                        chunks.Add( chunk );
                    }
                    start = i;
                }
            }
            return chunks;
        }

        private Call ParseChunk( string[] chunk ) {
            CallTypes type = CallTypes.Unknown;
            CallResults result = CallResults.Unknown;
            string line = "", station = "", calledId = "", callerId = "";
            double ringDuration = 0, holdDuration = 0, callDuration = 0;

            // The header line holds the date/time and (optionally) the line and station.
            string header = chunk[0].PadRight( LineWidth );
            // A separator line without a date (e.g. a plain row of dashes) does not start a call.
            if ( header.Substring( 11, 8 ).IndexOfAny( "0123456789".ToCharArray() ) < 0 )
                return null;
            DateTime startDate;
            TimeSpan startTime;
            try {
                startDate = DateTime.Parse( header.Substring( 11, 8 ), DateFormat );
                startTime = TimeSpan.Parse( header.Substring( 22, 8 ), CultureInfo.InvariantCulture );
            } catch ( FormatException fe ) {
                throw new FormatException( "We were unable to determine the date format of a log file entry. We suggest you try specifying a date format using the appropriate radio buttons. If this does not work then please report an issue at https://github.com/adancy/bcm-call-logger/issues, quoting the following information: " + chunk[0], fe );
            }

            string trimmedHeader = header.Trim();
            if ( trimmedHeader.Length > 35 ) {
                string first = header.Substring( 33, 14 );
                if ( first.IndexOf( "LINE = " ) > -1 )
                    line = first.Substring( 7 );
                else if ( first.IndexOf( "LIGNE = " ) > -1 )
                    line = first.Substring( 7 );
                else if ( first.IndexOf( "LIJN = " ) > -1 )
                    line = first.Substring( 6 );
                else if ( first.IndexOf( "STN = " ) > -1 )
                    station = first.Substring( 6 );
                else if ( first.IndexOf( "POSTE = " ) > -1 )
                    station = first.Substring( 8 );
                else if ( first.IndexOf( "TOESTEL = " ) > -1 )
                    station = first.Substring( 10 );
            }
            if ( trimmedHeader.Length > 49 ) {
                string second = header.Substring( 47 );
                if ( second.IndexOf( "STN" ) > -1 )
                    station = second.Substring( 6 ).Trim();
                else if ( second.IndexOf( "POSTE" ) > -1 )
                    station = second.Substring( 8 ).Trim();
                else if ( second.IndexOf( "TOESTEL" ) > -1 )
                    station = second.Substring( 10 ).Trim();
                else if ( second.IndexOf( "  LINE" ) > -1 )
                    line = second.Substring( 8 ).Trim();
                else if ( second.IndexOf( "  LIGNE" ) > -1 )
                    line = second.Substring( 10 ).Trim();
                else if ( second.IndexOf( "  LIJN" ) > -1 )
                    line = second.Substring( 8 ).Trim();
                else if ( second.IndexOf( "LINE" ) > -1 )
                    line = second.Substring( 6 ).Trim();
                else if ( second.IndexOf( "LIGNE" ) > -1 )
                    line = second.Substring( 8 ).Trim();
                else if ( second.IndexOf( "LIJN" ) > -1 )
                    line = second.Substring( 6 ).Trim();
            }

            // The remaining lines are timed events.
            TimeSpan holdStart = TimeSpan.Zero;
            for ( int i = 1; i < chunk.Length; i++ ) {
                string eventLine = chunk[i].PadRight( LineWidth );
                string timeText = eventLine.Substring( 0, 8 );
                TimeSpan eventTime = TimeSpan.Zero;
                if ( timeText.Trim().Length == 8 ) {
                    try {
                        eventTime = TimeSpan.Parse( timeText, CultureInfo.InvariantCulture );
                    } catch ( OverflowException ) {
                        eventTime = new TimeSpan( 23, 59, 59 );
                    } catch ( FormatException ) {
                        eventTime = TimeSpan.Zero;
                    }
                }
                string key = eventLine.Substring( 11, 17 ).Trim();
                string value = eventLine.Substring( 28 ).Trim();
                switch ( key ) {
                    case "CALLING NUMBER":
                    case "NO  DU DEMANDEUR":
                    case "NUMMER BELLER":
                        callerId = value;
                        type = CallTypes.Incoming;
                        break;
                    case "DNIS NUMBER":
                    case "DNIS-NUMMER":
                        calledId = value;
                        break;
                    case "INCOMING CALL":
                    case "APPEL D'ARRIVEE":
                    case "INKOMEND GESPREK":
                        type = CallTypes.Incoming;
                        ringDuration = ParseRingTime( value, ringDuration );
                        break;
                    case "CALL RELEASED":
                    case "APPEL LIBERE":
                    case "GESPREK VERBROKEN":
                        result = CallResults.Released;
                        callDuration = eventTime.TotalSeconds;
                        break;
                    case "OUTGOING CALL":
                    case "APPEL DE DEPART":
                    case "UITGAAND GESPREK":
                        type = CallTypes.Outgoing;
                        break;
                    case "DIGITS DIALED":
                    case "CARACT ENTRES":
                    case "GEKOZEN CIJFERS":
                        calledId = value;
                        break;
                    case "HOLD":
                    case "GARDE":
                    case "WACHTSTAND":
                        holdStart = eventTime;
                        break;
                    case "UNHOLD":
                    case "DESACT GARDE":
                    case "UIT WACHTSTAND HA":
                        if ( holdStart.Ticks > 0 ) {
                            holdDuration += ( eventTime - holdStart ).TotalSeconds;
                            holdStart = TimeSpan.Zero;
                        }
                        break;
                    case "TRANSFERRED":
                    case "TRANSFERE":
                    case "DOORVERBONDEN":
                        result = CallResults.Transferred;
                        if ( holdStart.Ticks > 0 ) {
                            holdDuration += ( eventTime - holdStart ).TotalSeconds;
                            holdStart = TimeSpan.Zero;
                        }
                        callDuration = eventTime.TotalSeconds;
                        break;
                    case "FROM TRANSFER":
                    case "TRANSFERT":
                    case "DOORVERBINDEN VAN":
                        type = CallTypes.FromTransfer;
                        break;
                    case "NO ANSWER":
                    case "NON-REPONSE":
                    case "GEEN GEHOOR":
                        type = CallTypes.Incoming;
                        result = CallResults.NoAnswer;
                        ringDuration = ParseRingTime( value, ringDuration );
                        break;
                }
            }

            if ( type == CallTypes.Unknown )
                return null;

            return new Call {
                CallDateTime = startDate.Date.Add( startTime ),
                Line = line.Trim(),
                Station = station.Trim(),
                Type = type,
                Result = result,
                RingDuration = TimeSpan.FromSeconds( (int)ringDuration ),
                HoldDuration = TimeSpan.FromSeconds( (int)holdDuration ),
                CallDuration = TimeSpan.FromSeconds( (int)callDuration ),
                CallerId = callerId,
                CalledId = calledId
            };
        }

        /// <summary>Reads "RINGING m:ss" (or the French/Dutch equivalent) from an event value.</summary>
        private static double ParseRingTime( string value, double current ) {
            if ( value.Length <= 9 )
                return current;
            string ringText = null;
            if ( value.IndexOf( "RINGING" ) > -1 && value.Length >= 12 )
                ringText = value.Substring( 8, 4 );
            else if ( value.IndexOf( "DELAI SONN" ) > -1 && value.Length >= 15 )
                ringText = value.Substring( 11, 4 );
            else if ( value.IndexOf( "BELSIGNAAL" ) > -1 && value.Length >= 15 )
                ringText = value.Substring( 11, 4 );
            TimeSpan ring;
            if ( ringText != null && TimeSpan.TryParse( "0:" + ringText, CultureInfo.InvariantCulture, out ring ) )
                return ring.TotalSeconds;
            return current;
        }

        /// <summary>
        /// Guesses whether a log uses US (MM/dd/yy), UK (dd/MM/yy) or ISO-like (yy/MM/dd) dates by comparing
        /// the header dates with the date in the file name (e.g. "Record.20090115123000").
        /// </summary>
        public static CultureInfo DetectDateFormat( string fileName, string[] lines ) {
            CultureInfo culture = CultureInfo.GetCultureInfo( "en-US" );
            string name = Path.GetFileName( fileName );
            int recordIndex = name.IndexOf( "Record" );
            if ( recordIndex < 0 )
                return culture;
            string fragment = name.Substring( recordIndex + 6 );
            if ( fragment.Length < 15 )
                return culture;

            string shortYear = fragment.Substring( 3, 2 );
            string month = fragment.Substring( 5, 2 );
            string day = fragment.Substring( 7, 2 );
            foreach ( string line in lines ) {
                if ( line.Length >= 19 && line.StartsWith( "--------" ) ) {
                    string test1 = line.Substring( 11, 2 );
                    string test2 = line.Substring( 14, 2 );
                    string test3 = line.Substring( 17, 2 );
                    if ( test1 == day && test2 == month && test1 != test2 ) {
                        culture = CultureInfo.GetCultureInfo( "en-GB" );
                    } else if ( test1 == shortYear && test2 == month && ( test3 == day || test3 == "" ) ) {
                        CultureInfo ymd = new CultureInfo( "en-GB" );
                        ymd.DateTimeFormat.ShortDatePattern = "yy/MM/dd";
                        culture = ymd;
                    }
                }
            }
            return culture;
        }
    }
}
