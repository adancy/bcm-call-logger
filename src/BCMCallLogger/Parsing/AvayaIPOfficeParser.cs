using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

using CsvHelper;
using CsvHelper.Configuration;

using BCMCallLogger.Classes;

namespace BCMCallLogger.Parsing {
    /// <summary>
    /// Parses Avaya IP Office SMDR CSV files (with a header row). Internal calls are skipped.
    /// </summary>
    /// <remarks>
    /// Fields used: 0 call start, 1 connected time (HH:mm:ss), 2 ring time (s), 3 caller, 4 direction (I/O),
    /// 5 called number, 8 is internal (0/1), 9 call ID, 10 continuation (0/1), 11 party 1 device,
    /// 14 party 2 name, 15 hold time (s), 16 park time (s).
    /// </remarks>
    public sealed class AvayaIPOfficeParser {
        private const int RequiredFields = 17;
        private static readonly string[] DateFormats = { "yyyy/MM/dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss", "yyyy/MM/dd HH:mm", "yyyy-MM-dd HH:mm" };

        public ParseResult Parse( TextReader text ) {
            List<Call> calls = new List<Call>();
            Dictionary<string, Call> continued = new Dictionary<string, Call>();
            int rows = 0;

            CsvConfiguration config = new CsvConfiguration( CultureInfo.InvariantCulture ) {
                HasHeaderRecord = true,
                BadDataFound = null,
                MissingFieldFound = null
            };
            using ( CsvReader reader = new CsvReader( text, config ) ) {
                if ( reader.Read() )
                    reader.ReadHeader();
                while ( reader.Read() ) {
                    rows++;
                    string[] record = reader.Parser.Record;
                    if ( record == null || record.Length < RequiredFields )
                        continue;
                    ParseRecord( record, calls, continued );
                }
            }
            return new ParseResult( LogFormat.AvayaIPOffice, calls, rows );
        }

        private static void ParseRecord( string[] record, List<Call> calls, Dictionary<string, Call> continued ) {
            // Internal (extension to extension) calls are not logged.
            if ( record[8] == "1" )
                return;

            DateTime start;
            if ( !DateTime.TryParseExact( record[0].Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out start )
                 && !DateTime.TryParse( record[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out start ) )
                return;

            TimeSpan connected;
            if ( !TimeSpan.TryParse( record[1], CultureInfo.InvariantCulture, out connected ) )
                connected = TimeSpan.Zero;
            int ring = ParseInt( record[2] );
            int hold = ParseInt( record[15] );
            int park = ParseInt( record[16] );

            CallTypes type = record[4] == "I" ? CallTypes.Incoming : CallTypes.Outgoing;
            string callerId = record[3];
            string calledId = record[5];
            double duration = connected.TotalSeconds + hold + park;

            CallResults result = CallResults.Unknown;
            if ( type == CallTypes.Outgoing ) {
                // Feature codes (dialled numbers starting with '#' that never rang) are not real calls.
                if ( calledId.StartsWith( "#" ) && ring == 0 )
                    return;
                if ( duration == 0 )
                    result = CallResults.Abandoned;
                else if ( connected.TotalSeconds == 0 )
                    result = CallResults.NoAnswer;
                else
                    result = CallResults.Released;
            } else {
                if ( duration == 0 )
                    result = CallResults.NoAnswer;
                else if ( connected.TotalSeconds > 0 )
                    result = CallResults.Released;
            }

            Call call = new Call {
                CallDateTime = start,
                Line = record[14],
                Station = record[11],
                Type = type,
                Result = result,
                RingDuration = TimeSpan.FromSeconds( ring ),
                HoldDuration = TimeSpan.FromSeconds( hold ),
                CallDuration = TimeSpan.FromSeconds( (int)duration ),
                CallerId = callerId,
                CalledId = calledId
            };

            // A record with the same call ID as an earlier continued record is the transferred leg.
            string callId = record[9];
            Call original;
            if ( callId != "" && continued.TryGetValue( callId, out original ) ) {
                original.Result = CallResults.Transferred;
                calls.Add( original );
                call.Type = CallTypes.FromTransfer;
                continued.Remove( callId );
            }

            bool isContinued = record[10] == "1";
            if ( isContinued ) {
                if ( !continued.ContainsKey( callId ) )
                    continued.Add( callId, call );
            } else {
                calls.Add( call );
            }
        }

        private static int ParseInt( string value ) {
            int result;
            return int.TryParse( value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result ) ? result : 0;
        }
    }
}
