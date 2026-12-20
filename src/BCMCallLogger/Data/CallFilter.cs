using System;
using System.Collections.Generic;
using System.Globalization;

namespace BCMCallLogger.Data {
    /// <summary>Which calls to include in a report.</summary>
    public sealed class CallFilter {
        /// <summary>Start of the period (inclusive), or null for no limit.</summary>
        public DateTime? From { get; set; }

        /// <summary>End of the period (inclusive), or null for no limit.</summary>
        public DateTime? To { get; set; }

        /// <summary>"I" incoming, "IT" incoming and transferred, "O" outgoing, or empty for all calls.</summary>
        public string CallTypes { get; set; }

        /// <summary>Only calls to or from this extension, if set.</summary>
        public string Station { get; set; }

        /// <summary>Only calls whose caller or called number contains this text, if set.</summary>
        public string Number { get; set; }

        /// <summary>A one-line description for report headings, e.g. "1 Jan 2024 to 31 Jan 2024 · Incoming calls".</summary>
        public string Describe( CultureInfo culture = null ) {
            culture = culture ?? CultureInfo.CurrentCulture;
            const string DateFormat = "d MMM yyyy";
            List<string> parts = new List<string>();
            if ( From.HasValue && To.HasValue )
                parts.Add( From.Value.ToString( DateFormat, culture ) + " to " + To.Value.ToString( DateFormat, culture ) );
            else if ( From.HasValue )
                parts.Add( "From " + From.Value.ToString( DateFormat, culture ) );
            else if ( To.HasValue )
                parts.Add( "Up to " + To.Value.ToString( DateFormat, culture ) );
            else
                parts.Add( "All dates" );

            switch ( CallTypes ) {
                case "I":
                    parts.Add( "Incoming calls" );
                    break;
                case "IT":
                    parts.Add( "Incoming calls, including transfers" );
                    break;
                case "O":
                    parts.Add( "Outgoing calls" );
                    break;
                default:
                    parts.Add( "All calls" );
                    break;
            }
            if ( !string.IsNullOrWhiteSpace( Station ) )
                parts.Add( "Station " + Station.Trim() );
            if ( !string.IsNullOrWhiteSpace( Number ) )
                parts.Add( "Number containing " + Number.Trim() );
            return string.Join( " \u00B7 ", parts );
        }
    }

    /// <summary>Totals shown on the home page.</summary>
    public sealed class CallSummary {
        public int FileCount { get; set; }
        public int CallCount { get; set; }
        public long IncomingSeconds { get; set; }
        public long OutgoingSeconds { get; set; }
    }
}
