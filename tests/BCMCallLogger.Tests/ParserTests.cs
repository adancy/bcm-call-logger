using System;
using System.Globalization;
using System.IO;
using System.Linq;

using BCMCallLogger.Classes;
using BCMCallLogger.Parsing;
using Xunit;

namespace BCMCallLogger.Tests {
    public class LogFormatDetectorTests {
        [Theory]
        [InlineData( TestFiles.NorstarUK, LogFormat.NorstarStandard )]
        [InlineData( TestFiles.NorstarUS, LogFormat.NorstarStandard )]
        [InlineData( TestFiles.NorstarRealTime, LogFormat.NorstarRealTime )]
        [InlineData( TestFiles.SL1, LogFormat.SL1 )]
        [InlineData( TestFiles.IPOffice, LogFormat.AvayaIPOffice )]
        [InlineData( TestFiles.Empty, LogFormat.Empty )]
        [InlineData( TestFiles.NotALog, LogFormat.Unknown )]
        public void DetectsSampleFormats( string file, LogFormat expected ) {
            Assert.Equal( expected, LogFormatDetector.Detect( File.ReadAllLines( TestFiles.Sample( file ) ) ) );
        }

        [Fact]
        public void SeparatorOnlyFileIsNorstarStandard() {
            Assert.Equal( LogFormat.NorstarStandard, LogFormatDetector.Detect( new[] { "----------------------" } ) );
        }
    }

    public class NorstarStandardParserTests {
        [Fact]
        public void DetectsUKDatesFromFileName() {
            string path = TestFiles.Sample( TestFiles.NorstarUK );
            Assert.Equal( "en-GB", NorstarStandardParser.DetectDateFormat( path, File.ReadAllLines( path ) ).Name );
        }

        [Fact]
        public void DetectsUSDatesFromFileName() {
            string path = TestFiles.Sample( TestFiles.NorstarUS );
            Assert.Equal( "en-US", NorstarStandardParser.DetectDateFormat( path, File.ReadAllLines( path ) ).Name );
        }

        [Fact]
        public void ParsesEveryCallIncludingTheLast() {
            ParseResult result = CallLogReader.ReadFile( TestFiles.Sample( TestFiles.NorstarUK ) );

            Assert.Equal( LogFormat.NorstarStandard, result.Format );
            Assert.Equal( 4, result.ItemCount );
            Assert.Equal( 4, result.Calls.Count );

            Call incoming = result.Calls[0];
            Assert.Equal( new DateTime( 2024, 1, 15, 9, 30, 5 ), incoming.CallDateTime );
            Assert.Equal( CallTypes.Incoming, incoming.Type );
            Assert.Equal( CallResults.Released, incoming.Result );
            Assert.Equal( "001", incoming.Line );
            Assert.Equal( "221", incoming.Station );
            Assert.Equal( "01632960001", incoming.CallerId );
            Assert.Equal( "01632960100", incoming.CalledId );
            Assert.Equal( 12, incoming.RingDurationInSecs );
            Assert.Equal( 20, incoming.HoldDurationInSecs );
            Assert.Equal( 150, incoming.CallDurationInSecs );

            Call outgoing = result.Calls[1];
            Assert.Equal( CallTypes.Outgoing, outgoing.Type );
            Assert.Equal( "07700900123", outgoing.CalledId );
            Assert.Equal( "222", outgoing.Station );
            Assert.Equal( 300, outgoing.CallDurationInSecs );

            Call unanswered = result.Calls[2];
            Assert.Equal( CallResults.NoAnswer, unanswered.Result );
            Assert.Equal( "003", unanswered.Line );
            Assert.Equal( "", unanswered.Station );
            Assert.Equal( 30, unanswered.RingDurationInSecs );

            // The final block has no trailing separator; older versions dropped it.
            Call transferred = result.Calls[3];
            Assert.Equal( new DateTime( 2024, 1, 15, 12, 0, 0 ), transferred.CallDateTime );
            Assert.Equal( CallResults.Transferred, transferred.Result );
            Assert.Equal( 70, transferred.CallDurationInSecs );
        }

        [Fact]
        public void ParsesUSDates() {
            ParseResult result = CallLogReader.ReadFile( TestFiles.Sample( TestFiles.NorstarUS ) );
            Assert.Equal( new DateTime( 2024, 1, 16, 8, 0, 0 ), Assert.Single( result.Calls ).CallDateTime );
        }

        [Fact]
        public void ForcedDateFormatOverridesDetection() {
            string path = TestFiles.Sample( TestFiles.NorstarUK );
            Assert.Throws<FormatException>( () => CallLogReader.ReadFile( path, LogFormat.NorstarStandard, CultureInfo.GetCultureInfo( "en-US" ) ) );
        }

        [Fact]
        public void SplitIntoChunksKeepsLinesBetweenSeparators() {
            string[] lines = { "junk", "-------- a", "1", "2", "-------- b", "3" };
            var chunks = NorstarStandardParser.SplitIntoChunks( lines );
            Assert.Equal( 2, chunks.Count );
            Assert.Equal( new[] { "-------- a", "1", "2" }, chunks[0] );
            Assert.Equal( new[] { "-------- b", "3" }, chunks[1] );
        }
    }

    public class NorstarRealTimeParserTests {
        [Fact]
        public void ParsesIncomingCallsAndTransfers() {
            ParseResult result = CallLogReader.ReadFile( TestFiles.Sample( TestFiles.NorstarRealTime ) );

            Assert.Equal( LogFormat.NorstarRealTime, result.Format );
            Assert.Equal( 10, result.ItemCount );
            Assert.Equal( 4, result.Calls.Count );

            Call answered = result.Calls[0];
            Assert.Equal( new DateTime( 2024, 1, 17, 9, 30, 0 ), answered.CallDateTime );
            Assert.Equal( CallResults.Released, answered.Result );
            Assert.Equal( "221", answered.Station );
            Assert.Equal( "01632960100", answered.CalledId );
            Assert.Equal( 10, answered.RingDurationInSecs );
            Assert.Equal( 120, answered.CallDurationInSecs );

            Assert.Equal( CallResults.NoAnswer, result.Calls[1].Result );
            Assert.Equal( 30, result.Calls[1].RingDurationInSecs );

            Call beforeTransfer = result.Calls[2];
            Assert.Equal( CallResults.Transferred, beforeTransfer.Result );
            Assert.Equal( "222", beforeTransfer.Station );

            Call afterTransfer = result.Calls[3];
            Assert.Equal( CallTypes.FromTransfer, afterTransfer.Type );
            Assert.Equal( CallResults.Released, afterTransfer.Result );
            Assert.Equal( "223", afterTransfer.Station );
            Assert.Equal( 120, afterTransfer.CallDurationInSecs );
        }
    }

    public class SL1ParserTests {
        [Fact]
        public void ParsesNormalAndStartEndRecords() {
            ParseResult result = CallLogReader.ReadFile( TestFiles.Sample( TestFiles.SL1 ) );

            Assert.Equal( LogFormat.SL1, result.Format );
            Assert.Equal( 3, result.Calls.Count );

            Call outgoing = result.Calls[0];
            Assert.Equal( new DateTime( 2024, 1, 18, 9, 30, 0 ), outgoing.CallDateTime );
            Assert.Equal( CallTypes.Outgoing, outgoing.Type );
            Assert.Equal( "2201", outgoing.Station );
            Assert.Equal( "001", outgoing.Line );
            Assert.Equal( "07700900123", outgoing.CalledId );
            Assert.Equal( 150, outgoing.CallDurationInSecs );

            Call incoming = result.Calls[1];
            Assert.Equal( CallTypes.Incoming, incoming.Type );
            Assert.Equal( "2202", incoming.Station );
            Assert.Equal( 60, incoming.CallDurationInSecs );

            Call startEnd = result.Calls[2];
            Assert.Equal( "003", startEnd.Line );
            Assert.Equal( 300, startEnd.CallDurationInSecs );
        }

        [Theory]
        [InlineData( "Record.20240118093000.txt", "2024" )]
        [InlineData( "C:\\logs\\Record.19990101000000", "1999" )]
        public void ReadsYearFromFileName( string fileName, string expected ) {
            Assert.Equal( expected, SL1Parser.YearFromFileName( fileName ) );
        }

        [Fact]
        public void FallsBackToCurrentYear() {
            Assert.Equal( DateTime.Now.Year.ToString( CultureInfo.InvariantCulture ), SL1Parser.YearFromFileName( "calls.txt" ) );
        }
    }

    public class AvayaIPOfficeParserTests {
        [Fact]
        public void ParsesCallsSkippingInternalAndFeatureCodes() {
            ParseResult result = CallLogReader.ReadFile( TestFiles.Sample( TestFiles.IPOffice ) );

            Assert.Equal( LogFormat.AvayaIPOffice, result.Format );
            Assert.Equal( 6, result.ItemCount );
            Assert.Equal( 4, result.Calls.Count );
            Assert.DoesNotContain( result.Calls, c => c.CalledId.StartsWith( "#" ) );
            Assert.DoesNotContain( result.Calls, c => c.CallDateTime == new DateTime( 2024, 1, 19, 9, 45, 0 ) );

            Call incoming = result.Calls[0];
            Assert.Equal( new DateTime( 2024, 1, 19, 9, 30, 0 ), incoming.CallDateTime );
            Assert.Equal( CallTypes.Incoming, incoming.Type );
            Assert.Equal( CallResults.Released, incoming.Result );
            Assert.Equal( "E201", incoming.Station );
            Assert.Equal( "Line 1.1", incoming.Line );
            Assert.Equal( 5, incoming.RingDurationInSecs );
            Assert.Equal( 10, incoming.HoldDurationInSecs );
            Assert.Equal( 130, incoming.CallDurationInSecs );

            Call unanswered = result.Calls[1];
            Assert.Equal( CallTypes.Outgoing, unanswered.Type );
            Assert.Equal( CallResults.Abandoned, unanswered.Result );

            Call transferred = result.Calls.Single( c => c.Result == CallResults.Transferred );
            Assert.Equal( "E202", transferred.Station );
            Call fromTransfer = result.Calls.Single( c => c.Type == CallTypes.FromTransfer );
            Assert.Equal( "E203", fromTransfer.Station );
            Assert.Equal( 90, fromTransfer.CallDurationInSecs );
        }

        [Fact]
        public void IgnoresShortAndMalformedRows() {
            string csv = "CallStart,ConnectedTime,RingTime,Caller,Direction,CalledNumber,DialledNumber,Account,IsInternal,CallID,Continuation,Party1Device,Party1Name,Party2Device,Party2Name,HoldTime,ParkTime\r\n" +
                         "too,short\r\n" +
                         "not a date,00:00:10,1,1,I,2,2,,0,1,0,E1,a,T1,b,0,0\r\n" +
                         "\"2024/01/19 09:30:00\",00:00:10,1,\"01632 960001\",I,2,2,,0,1,0,E1,\"Smith, J\",T1,b,0,0\r\n";
            ParseResult result = new AvayaIPOfficeParser().Parse( new StringReader( csv ) );
            Assert.Equal( 3, result.ItemCount );
            Assert.Equal( "01632 960001", Assert.Single( result.Calls ).CallerId );
        }
    }
}
