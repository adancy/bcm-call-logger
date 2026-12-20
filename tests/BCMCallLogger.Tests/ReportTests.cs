using System;
using System.Data;
using System.Globalization;
using System.IO;

using Microsoft.Reporting.WinForms;

using BCMCallLogger.Data;
using BCMCallLogger.Reports;
using Xunit;

namespace BCMCallLogger.Tests {
    public class ReportTests : IDisposable {
        private readonly TempFolder mTemp = new TempFolder();

        public void Dispose() {
            mTemp.Dispose();
        }

        public static TheoryData<ReportKind> AllReports() {
            TheoryData<ReportKind> data = new TheoryData<ReportKind>();
            foreach ( ReportKind kind in Enum.GetValues( typeof( ReportKind ) ) )
                data.Add( kind );
            return data;
        }

        private DataTable SampleCalls( CallFilter filter ) {
            string path = mTemp.File( "calls.sqlite" );
            if ( !File.Exists( path ) ) {
                CallDatabase.CreateSqlite( path );
                using ( CallDatabase db = CallDatabase.Open( path, DatabaseTypes.Sqlite ) ) {
                    LogImporter importer = new LogImporter( db );
                    foreach ( string file in importer.GetFilesToProcess( TestFiles.SampleLogs ) )
                        importer.ImportFile( file );
                }
            }
            using ( CallDatabase db = CallDatabase.Open( path, DatabaseTypes.Sqlite ) )
                return db.GetCalls( filter );
        }

        private static byte[] Render( ReportKind kind, DataTable calls, CallFilter filter ) {
            using ( LocalReport report = new LocalReport() ) {
                ReportCatalog.Load( report, kind, calls, filter );
                string mimeType, encoding, extension;
                string[] streams;
                Warning[] warnings;
                byte[] output = report.Render( "PDF", null, out mimeType, out encoding, out extension, out streams, out warnings );
                foreach ( Warning warning in warnings )
                    Assert.True( warning.Severity != Severity.Error, kind + ": " + warning.Message );
                return output;
            }
        }

        [Theory]
        [MemberData( nameof( AllReports ) )]
        public void RendersWithSampleData( ReportKind kind ) {
            CallFilter filter = new CallFilter();
            byte[] pdf = Render( kind, SampleCalls( filter ), filter );
            Assert.True( pdf.Length > 1000 );

            // Set BCM_REPORT_PREVIEW to a folder to save a PDF of each report (built from the sample logs) for review.
            string previewFolder = Environment.GetEnvironmentVariable( "BCM_REPORT_PREVIEW" );
            if ( !string.IsNullOrEmpty( previewFolder ) ) {
                Directory.CreateDirectory( previewFolder );
                File.WriteAllBytes( Path.Combine( previewFolder, kind + ".pdf" ), pdf );
            }
        }

        [Theory]
        [MemberData( nameof( AllReports ) )]
        public void RendersWithNoCalls( ReportKind kind ) {
            CallFilter filter = new CallFilter { From = new DateTime( 1999, 1, 1 ), To = new DateTime( 1999, 1, 31 ) };
            DataTable calls = SampleCalls( filter );
            Assert.Equal( 0, calls.Rows.Count );
            Assert.True( Render( kind, calls, filter ).Length > 1000 );
        }

        [Theory]
        [InlineData( "I" )]
        [InlineData( "IT" )]
        [InlineData( "O" )]
        public void RendersFilteredData( string callTypes ) {
            CallFilter filter = new CallFilter { CallTypes = callTypes };
            DataTable calls = SampleCalls( filter );
            foreach ( ReportKind kind in Enum.GetValues( typeof( ReportKind ) ) )
                Assert.True( Render( kind, calls, filter ).Length > 1000 );
        }

        [Fact]
        public void EveryReportHasADefinition() {
            foreach ( ReportKind kind in Enum.GetValues( typeof( ReportKind ) ) )
                Assert.NotNull( typeof( ReportCatalog ).Assembly.GetManifestResourceStream( ReportCatalog.ResourceName( kind ) ) );
        }
    }

    public class CallFilterDescriptionTests {
        private static readonly CultureInfo UK = CultureInfo.GetCultureInfo( "en-GB" );

        [Fact]
        public void DescribesEmptyFilter() {
            Assert.Equal( "All dates \u00B7 All calls", new CallFilter().Describe( UK ) );
        }

        [Fact]
        public void DescribesFullFilter() {
            CallFilter filter = new CallFilter {
                From = new DateTime( 2024, 1, 1 ),
                To = new DateTime( 2024, 1, 31, 23, 59, 59 ),
                CallTypes = "IT",
                Station = "221",
                Number = "01632"
            };
            Assert.Equal( "1 Jan 2024 to 31 Jan 2024 \u00B7 Incoming calls, including transfers \u00B7 Station 221 \u00B7 Number containing 01632", filter.Describe( UK ) );
        }
    }
}
