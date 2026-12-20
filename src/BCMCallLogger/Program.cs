using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

using BCMCallLogger.Classes;
using BCMCallLogger.Data;
using BCMCallLogger.Parsing;

namespace BCMCallLogger
{
    static class Program
    {
        private const int ExitSuccess = 0;
        private const int ExitFailure = 1;

        private const string HelpText =
            "BCM Call Logger. To run in interactive mode do not specify any command line parameters. Valid command line parameters are:\n\n" +
            "/? - Help\n" +
            "/processlogs - Process all new log files and exit\n" +
            "/processlogs /forceuk - As above, reading Norstar dates as UK format (dd/mm/yy)\n" +
            "/processlogs /forceus - As above, reading Norstar dates as US format (mm/dd/yy)\n\n" +
            "The exit code is 0 on success and 1 if any file could not be processed.";

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main( string[] args )
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault( false );
            Util.StartLogging();
            Util.StampLog( "Started BCM Call Logger " + Application.ProductVersion + ". " + ( args.Length > 0 ? "Args are: " + Util.FlattenArray( args ) : "" ), "Message" );

            Settings appSettings = new Settings();
            if ( appSettings.ImportedFromLegacy )
                Util.StampLog( "Imported settings from a previous version.", "Message" );
            UpgradeDatabase( appSettings );

            if ( args.Length == 0 ) {
                AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
                Application.ThreadException += OnGuiUnhandedException;
                frmMain frm = new frmMain();
                frm.appSettings = appSettings;
                Application.Run( frm );
                return ExitSuccess;
            }

            switch ( args[0].ToLowerInvariant() ) {
                case "/processlogs":
                    CultureInfo dateFormat = null;
                    if ( args.Length > 1 ) {
                        if ( args[1].Equals( "/forceuk", StringComparison.OrdinalIgnoreCase ) )
                            dateFormat = CultureInfo.GetCultureInfo( "en-GB" );
                        else if ( args[1].Equals( "/forceus", StringComparison.OrdinalIgnoreCase ) )
                            dateFormat = CultureInfo.GetCultureInfo( "en-US" );
                    }
                    return ProcessLogs( appSettings, dateFormat );
                case "/?":
                    MessageBox.Show( HelpText, "BCM Call Logger" );
                    return ExitSuccess;
                default:
                    MessageBox.Show( "Unknown command line parameter: " + args[0] + "\n\n" + HelpText, "BCM Call Logger" );
                    return ExitFailure;
            }
        }

        /// <summary>Upgrades older Access databases to the current schema. Problems are logged, not fatal.</summary>
        private static void UpgradeDatabase( Settings appSettings ) {
            if ( appSettings.DatabasePath == Settings.NotSet )
                return;
            try {
                using ( CallDatabase db = CallDatabase.Open( appSettings.DatabasePath, appSettings.DatabaseType ) ) {
                    string version = db.UpgradeSchema();
                    if ( version != null && version != CallDatabase.CurrentSchemaVersion )
                        Util.StampLog( "Database schema was version " + version + "; upgraded to " + CallDatabase.CurrentSchemaVersion, "Message" );
                }
            } catch ( Exception ex ) when ( ex is DatabaseException || ex is System.Data.Common.DbException ) {
                Util.StampLog( "Unable to check the database schema: " + ex.Message, "Error" );
            }
        }

        /// <summary>Imports every new log file (the /processlogs command).</summary>
        private static int ProcessLogs( Settings appSettings, CultureInfo dateFormat ) {
            if ( appSettings.DatabasePath == Settings.NotSet || !Directory.Exists( appSettings.LogFilePath ) ) {
                Util.StampLog( "Unable to run unattended log processing because the database or log folder is not set up. Please run BCM Call Logger in interactive mode to set up the system.", "Critical" );
                return ExitFailure;
            }

            int processed = 0;
            int failed = 0;
            try {
                using ( CallDatabase db = CallDatabase.Open( appSettings.DatabasePath, appSettings.DatabaseType ) ) {
                    LogImporter importer = new LogImporter( db );
                    IList<string> files = importer.GetFilesToProcess( appSettings.LogFilePath );
                    foreach ( string file in files ) {
                        try {
                            ParseResult result = importer.ImportFile( file, LogFormat.Unknown, dateFormat );
                            if ( result.Format == LogFormat.Unknown ) {
                                Util.StampLog( "Skipped " + file + ": not a recognised call log format.", "Warning" );
                            } else {
                                processed++;
                                Util.StampLog( "Processed " + file + " (" + result.Format + "): " + result.Calls.Count + " call(s).", "Info" );
                            }
                        } catch ( Exception ex ) when ( IsProcessingError( ex ) ) {
                            failed++;
                            Util.StampLog( "Unable to process " + file + ": " + ex.Message, "Error" );
                        }
                    }
                }
            } catch ( Exception ex ) when ( IsProcessingError( ex ) ) {
                Util.StampLog( "Unable to process logs: " + ex.Message, "Critical" );
                return ExitFailure;
            }

            if ( failed > 0 ) {
                Util.StampLog( "Completed with errors: " + processed + " log file(s) processed, " + failed + " failed.", "Error" );
                return ExitFailure;
            }
            Util.StampLog( processed == 0
                ? "Program completed successfully, although no logs needed to be processed"
                : "Program completed successfully and " + processed + " log file(s) were processed.", "Info" );
            return ExitSuccess;
        }

        private static bool IsProcessingError( Exception ex ) {
            return ex is DatabaseException || ex is System.Data.Common.DbException || ex is IOException
                || ex is UnauthorizedAccessException || ex is FormatException || ex is InvalidOperationException;
        }

        // CLR unhandled exception
        private static void OnUnhandledException( object sender, UnhandledExceptionEventArgs e ) {
            HandleUnhandledException( e.ExceptionObject );
        }

        // Windows Forms unhandled exception
        private static void OnGuiUnhandedException( object sender, System.Threading.ThreadExceptionEventArgs e ) {
            HandleUnhandledException( e.Exception );
        }

        static void HandleUnhandledException( object o ) {
            Exception e = o as Exception;
            if ( e != null ) {
                Util.StampLog( "Unhandled exception: " + e, "Critical" );
                UnhandledExceptionForm frm = new UnhandledExceptionForm();
                frm.mErrorException = e;
                frm.ShowDialog();
            }
            Application.Exit();
        }
    }
}
