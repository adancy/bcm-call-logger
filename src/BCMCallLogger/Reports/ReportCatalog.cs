using System;
using System.Data;
using System.IO;
using System.Reflection;

using Microsoft.Reporting.WinForms;

using BCMCallLogger.Data;

namespace BCMCallLogger.Reports {
    /// <summary>The RDLC reports. The numbers match those used by earlier versions.</summary>
    public enum ReportKind {
        CallDetail = 1,
        Overview = 2,
        ExtensionSummary = 3,
        LineSummary = 4
    }

    /// <summary>Loads the embedded RDLC report definitions and binds them to call data.</summary>
    public static class ReportCatalog {
        /// <summary>Name of the dataset every report reads from.</summary>
        public const string DataSetName = "dsCalls";

        public static string Title( ReportKind kind ) {
            switch ( kind ) {
                case ReportKind.CallDetail:
                    return "Call Detail by Station";
                case ReportKind.Overview:
                    return "Overview";
                case ReportKind.ExtensionSummary:
                    return "Extension Summary";
                case ReportKind.LineSummary:
                    return "Line Summary";
                default:
                    throw new ArgumentOutOfRangeException( nameof( kind ) );
            }
        }

        /// <summary>Manifest resource name of the report's RDLC file.</summary>
        public static string ResourceName( ReportKind kind ) {
            if ( !Enum.IsDefined( typeof( ReportKind ), kind ) )
                throw new ArgumentOutOfRangeException( nameof( kind ) );
            return "BCMCallLogger.Reports.SSRS." + kind + ".rdlc";
        }

        /// <summary>Loads the report definition and binds <paramref name="calls"/> (from <see cref="CallDatabase.GetCalls"/>) to it.</summary>
        public static void Load( LocalReport report, ReportKind kind, DataTable calls, CallFilter filter ) {
            using ( Stream definition = Assembly.GetExecutingAssembly().GetManifestResourceStream( ResourceName( kind ) ) ) {
                if ( definition == null )
                    throw new InvalidOperationException( "Report definition not found: " + ResourceName( kind ) );
                report.LoadReportDefinition( definition );
            }
            report.DisplayName = Title( kind );
            report.DataSources.Clear();
            report.DataSources.Add( new ReportDataSource( DataSetName, calls ) );
            report.SetParameters( new ReportParameter( "Period", filter.Describe() ) );
        }
    }
}
