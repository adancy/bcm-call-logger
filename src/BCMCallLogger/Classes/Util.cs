using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace BCMCallLogger.Classes {
    public static class Util {
        /// <summary>Path of the program's log file: %LOCALAPPDATA%\BCM Call Logger\BCMCallLogger.log.</summary>
        public static string LogFilePath {
            get { return Path.Combine( Settings.DefaultDirectory, "BCMCallLogger.log" ); }
        }

        /// <summary>Starts writing trace output to the program's log file.</summary>
        public static void StartLogging() {
            try {
                Directory.CreateDirectory( Settings.DefaultDirectory );
                Trace.Listeners.Add( new TextWriterTraceListener( LogFilePath ) );
                Trace.AutoFlush = true;
            } catch ( Exception ex ) when ( ex is IOException || ex is UnauthorizedAccessException ) {
                // Logging is best effort: carry on without a log file.
            }
        }

        public static void StampLog( string mMessage, string mCategory ) {
            Trace.WriteLine(
                DateTime.Now.ToString( "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture ) + "|" + mCategory.PadRight( 10 ) + "|" + mMessage );
            Trace.Flush();
        }

        public static string FlattenArray( object[] mArray ) {
            return string.Join( " ", Array.ConvertAll( mArray, item => Convert.ToString( item, CultureInfo.InvariantCulture ) ) );
        }

        /// <summary>Changes the time component of a date to 23:59:59.</summary>
        public static DateTime EndOfDay( DateTime mDate ) {
            return mDate.Date.AddDays( 1 ).AddSeconds( -1 );
        }

        /// <summary>The end of today (23:59:59).</summary>
        public static DateTime EndOfToday() {
            return EndOfDay( DateTime.Now );
        }

        /// <summary>Formats a number of seconds as "N hours, N mins, N secs."</summary>
        public static string FormatDuration( long totalSeconds ) {
            TimeSpan span = TimeSpan.FromSeconds( totalSeconds );
            long hours = (long)span.TotalHours;
            StringBuilder text = new StringBuilder();
            text.Append( hours ).Append( hours == 1 ? " hour, " : " hours, " );
            text.Append( span.Minutes ).Append( span.Minutes == 1 ? " min, " : " mins, " );
            text.Append( span.Seconds ).Append( span.Seconds == 1 ? " sec." : " secs." );
            return text.ToString();
        }
    }
}
