using System.Collections.Generic;

using BCMCallLogger.Classes;

namespace BCMCallLogger.Parsing {
    /// <summary>The call log formats that BCM Call Logger can read.</summary>
    public enum LogFormat {
        /// <summary>Not a recognised call log.</summary>
        Unknown,
        /// <summary>An empty (zero-length) file.</summary>
        Empty,
        /// <summary>Norstar / BCM standard MDR format (English, French or Dutch).</summary>
        NorstarStandard,
        /// <summary>Norstar / BCM "real time" format (lines starting with '*'). Incoming calls only.</summary>
        NorstarRealTime,
        /// <summary>Meridian SL-1 format (experimental).</summary>
        SL1,
        /// <summary>Avaya IP Office SMDR CSV format (with a header row).</summary>
        AvayaIPOffice
    }

    /// <summary>The outcome of parsing a single call log file.</summary>
    public sealed class ParseResult {
        public ParseResult( LogFormat format, IList<Call> calls, int itemCount ) {
            Format = format;
            Calls = calls;
            ItemCount = itemCount;
        }

        public LogFormat Format { get; }

        /// <summary>Calls found in the file, in the order they were completed.</summary>
        public IList<Call> Calls { get; }

        /// <summary>Number of log entries read (stored in the files table as number_items).</summary>
        public int ItemCount { get; }

        public static ParseResult Empty( LogFormat format ) {
            return new ParseResult( format, new List<Call>(), 0 );
        }
    }
}
