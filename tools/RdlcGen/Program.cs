// Generates BCM Call Logger's RDLC report definitions (src/BCMCallLogger/Reports/SSRS/*.rdlc).
// The generated .rdlc files are committed and embedded in the app; this tool is only needed to change them.
// Edit this file rather than the .rdlc files, so that the four reports keep a shared style.
//
// Usage, from the repository root:
//   dotnet run --project tools/RdlcGen                 (writes to src/BCMCallLogger/Reports/SSRS)
//   dotnet run --project tools/RdlcGen -- <folder>     (writes to another folder)
// Then rebuild and run the tests. Set BCM_REPORT_PREVIEW to a folder to have ReportTests write PDF previews.
using System.Globalization;
using System.Xml.Linq;

static class G {
    public static readonly XNamespace Ns = "http://schemas.microsoft.com/sqlserver/reporting/2008/01/reportdefinition";
    public static readonly XNamespace Rd = "http://schemas.microsoft.com/SQLServer/reporting/reportdesigner";
    public const string Font = "Segoe UI";
    public const string Text = "#222222";
    public const string Muted = "#666666";
    public const string Accent = "#1F4E79";
    public const string HeaderBg = "#1F4E79";
    public const string GroupBg = "#DCE6F1";
    public const string TotalBg = "#F2F2F2";
    public const string Rule = "#BFBFBF";

    public static readonly (string Label, int Type, string Color)[] Series = { ("Incoming", 0, "#2E75B6"), ("Outgoing", 1, "#ED7D31"), ("Transferred in", 2, "#70AD47") };

    static int counter;
    public static string Name( string prefix ) { return prefix + ( ++counter ); }
    public static void Reset() { counter = 0; }

    public static XElement E( string name, params object[] content ) { return new XElement( Ns + name, content ); }
    public static string Cm( double v ) { return v.ToString( "0.###", CultureInfo.InvariantCulture ) + "cm"; }

    public static object[] Pos( double top, double left, double width, double height ) {
        return new object[] { E( "Top", Cm( top ) ), E( "Left", Cm( left ) ), E( "Height", Cm( height ) ), E( "Width", Cm( width ) ) };
    }

    public static XElement Border( string side, string color, string width = "0.75pt" ) {
        return E( side, E( "Color", color ), E( "Style", "Solid" ), E( "Width", width ) );
    }

    public sealed class Tb {
        public string Value;
        public double Size = 9;
        public bool Bold;
        public string Color = Text;
        public string Align;
        public string Format;
        public string Bg;
        public string BorderBottom;
        public string BorderTop;
        public bool CanGrow = true;
        public object[] Position;
        public string NamePrefix = "Textbox";
        public string VAlign = "Middle";
    }

    public static XElement Textbox( Tb t ) {
        XElement runStyle = E( "Style", E( "FontFamily", Font ), E( "FontSize", t.Size.ToString( CultureInfo.InvariantCulture ) + "pt" ), E( "Color", t.Color ) );
        if ( t.Bold ) runStyle.Add( E( "FontWeight", "Bold" ) );
        if ( t.Format != null ) runStyle.Add( E( "Format", t.Format ) );
        XElement paraStyle = E( "Style" );
        if ( t.Align != null ) paraStyle.Add( E( "TextAlign", t.Align ) );
        XElement boxStyle = E( "Style", E( "Border", E( "Style", "None" ) ) );
        if ( t.BorderBottom != null ) boxStyle.Add( Border( "BottomBorder", t.BorderBottom ) );
        if ( t.BorderTop != null ) boxStyle.Add( Border( "TopBorder", t.BorderTop ) );
        if ( t.Bg != null ) boxStyle.Add( E( "BackgroundColor", t.Bg ) );
        boxStyle.Add( E( "VerticalAlign", t.VAlign ), E( "PaddingLeft", "3pt" ), E( "PaddingRight", "3pt" ), E( "PaddingTop", "1pt" ), E( "PaddingBottom", "1pt" ) );
        return E( "Textbox", new XAttribute( "Name", Name( t.NamePrefix ) ),
            E( "CanGrow", t.CanGrow ? "true" : "false" ),
            E( "KeepTogether", "true" ),
            E( "Paragraphs", E( "Paragraph", E( "TextRuns", E( "TextRun", E( "Value", t.Value ), runStyle ) ), paraStyle ) ),
            t.Position,
            boxStyle );
    }

    public static XElement Cell( XElement textbox, int colSpan = 1 ) {
        XElement contents = E( "CellContents", textbox );
        if ( colSpan > 1 ) contents.Add( E( "ColSpan", colSpan ) );
        return E( "TablixCell", contents );
    }

    public static IEnumerable<XElement> SpannedCell( XElement textbox, int colSpan ) {
        yield return Cell( textbox, colSpan );
        for ( int i = 1; i < colSpan; i++ ) yield return E( "TablixCell" );
    }

    public static XElement Row( double height, IEnumerable<XElement> cells ) {
        return E( "TablixRow", E( "Height", Cm( height ) ), E( "TablixCells", cells ) );
    }

    public static XElement Group( string name, string expression ) {
        return E( "Group", new XAttribute( "Name", name ), expression == null ? null : E( "GroupExpressions", E( "GroupExpression", expression ) ) );
    }

    public static XElement Sort( string expression, bool descending = false ) {
        return E( "SortExpressions", E( "SortExpression", E( "Value", expression ), descending ? E( "Direction", "Descending" ) : null ) );
    }

    public static XElement Tablix( string name, double[] widths, IEnumerable<XElement> rows, XElement rowHierarchy, string noRows, object[] position ) {
        return E( "Tablix", new XAttribute( "Name", name ),
            E( "TablixBody",
                E( "TablixColumns", widths.Select( w => E( "TablixColumn", E( "Width", Cm( w ) ) ) ) ),
                E( "TablixRows", rows ) ),
            E( "TablixColumnHierarchy", E( "TablixMembers", widths.Select( _ => E( "TablixMember" ) ) ) ),
            E( "TablixRowHierarchy", rowHierarchy ),
            E( "DataSetName", "dsCalls" ),
            noRows == null ? null : E( "NoRowsMessage", noRows ),
            position,
            E( "Style", E( "Border", E( "Style", "None" ) ), E( "FontFamily", Font ), E( "FontSize", "9pt" ), E( "Color", Muted ) ) );
    }

    public static XElement Member( params object[] content ) { return E( "TablixMember", content ); }

    // ----- Text pieces -----
    public static XElement Header( string text, string align = null ) {
        return Textbox( new Tb { Value = text, Bold = true, Color = "White", Bg = HeaderBg, Align = align, NamePrefix = "Header" } );
    }

    public static XElement Value( string expression, string align = null, bool bold = false, string bg = null, string format = null, string borderTop = null ) {
        return Textbox( new Tb { Value = expression, Align = align, Bold = bold, Bg = bg, Format = format, BorderTop = borderTop, BorderBottom = bg == null && !bold ? "#E6E6E6" : null, NamePrefix = "Value" } );
    }

    public static XElement Heading( string text, double top, double width ) {
        return Textbox( new Tb { Value = text, Size = 11, Bold = true, Color = Accent, BorderBottom = Rule, Position = Pos( top, 0, width, 0.7 ), NamePrefix = "Heading", VAlign = "Bottom" } );
    }

    // ----- Chart -----
    public static XElement Chart( string name, string categoryExpr, string categorySort, string categoryLabel, string chartType, string subtype, object[] position, string categoryTitle, string valueTitle, string intervalCategory = null ) {
        XElement axisStyle = E( "Style", E( "Border", E( "Color", Rule ), E( "Style", "Solid" ) ), E( "FontFamily", Font ), E( "FontSize", "8pt" ), E( "Color", Muted ) );
        Func<string, bool, string, bool, XElement> axis = ( title, grid, interval, reverse ) => E( "ChartAxis", new XAttribute( "Name", "Primary" ),
            new XElement( axisStyle ),
            E( "ChartAxisTitle", E( "Caption", title ), E( "Style", E( "FontFamily", Font ), E( "FontSize", "8pt" ), E( "Color", Muted ) ) ),
            interval == null ? null : E( "Interval", interval ),
            reverse ? E( "Reverse", "true" ) : null,
            E( "ChartMajorGridLines", E( "Enabled", grid ? "True" : "False" ), E( "Style", E( "Border", E( "Color", "#E6E6E6" ), E( "Style", "Solid" ) ) ) ),
            E( "ChartMinorGridLines", E( "Style", E( "Border", E( "Color", "Gainsboro" ), E( "Style", "None" ) ) ) ),
            E( "ChartMajorTickMarks", E( "Enabled", "False" ) ),
            E( "ChartMinorTickMarks", E( "Length", "0.5" ) ),
            E( "CrossAt", "NaN" ), E( "Minimum", "NaN" ), E( "Maximum", "NaN" ),
            E( "IncludeZero", "true" ),
            E( "LabelsAutoFitDisabled", "false" ),
            E( "PreventFontShrink", "true" ),
            E( "PreventFontGrow", "true" ) );

        return E( "Chart", new XAttribute( "Name", name ),
            E( "ChartCategoryHierarchy", E( "ChartMembers", E( "ChartMember",
                Group( name + "_Category", categoryExpr ),
                Sort( categorySort ),
                E( "Label", categoryLabel ) ) ) ),
            E( "ChartSeriesHierarchy", E( "ChartMembers", Series.Select( s => E( "ChartMember", E( "Label", s.Label ) ) ) ) ),
            E( "ChartData", E( "ChartSeriesCollection", Series.Select( s => E( "ChartSeries", new XAttribute( "Name", s.Label.Replace( " ", "" ) ),
                E( "ChartDataPoints", E( "ChartDataPoint",
                    E( "ChartDataPointValues", E( "Y", "=Sum(IIf(Fields!Type.Value = " + s.Type + ", 1, 0))" ) ),
                    E( "ChartDataLabel", E( "Style" ) ),
                    E( "Style", E( "Color", s.Color ) ),
                    E( "ChartMarker", E( "Style" ) ),
                    E( "DataElementOutput", "Output" ) ) ),
                E( "Type", chartType ),
                subtype == null ? null : E( "Subtype", subtype ),
                E( "Style", E( "Color", s.Color ) ),
                E( "ChartEmptyPoints", E( "Style" ), E( "ChartMarker", E( "Style" ) ), E( "ChartDataLabel", E( "Style" ) ) ),
                E( "CustomProperties", E( "CustomProperty", E( "Name", "PointWidth" ), E( "Value", "0.7" ) ) ),
                E( "ValueAxisName", "Primary" ),
                E( "CategoryAxisName", "Primary" ),
                E( "ChartSmartLabel", E( "CalloutLineColor", "Black" ), E( "MinMovingDistance", "0pt" ) ) ) ) ) ),
            E( "ChartAreas", E( "ChartArea", new XAttribute( "Name", "Default" ),
                E( "ChartCategoryAxes", axis( categoryTitle, false, intervalCategory, chartType == "Bar" ) ),
                E( "ChartValueAxes", axis( valueTitle, true, null, false ) ),
                E( "Style", E( "BackgroundColor", "White" ), E( "BackgroundGradientType", "None" ) ) ) ),
            E( "ChartLegends", E( "ChartLegend", new XAttribute( "Name", "Default" ),
                E( "Style", E( "BackgroundGradientType", "None" ), E( "FontFamily", Font ), E( "FontSize", "8pt" ), E( "Color", Muted ) ),
                E( "Position", "TopRight" ),
                E( "Reversed", "False" ),
                E( "ChartLegendTitle", E( "Caption" ), E( "Style", E( "FontSize", "8pt" ), E( "FontWeight", "Bold" ), E( "TextAlign", "Center" ) ) ),
                E( "HeaderSeparatorColor", "Black" ),
                E( "ColumnSeparatorColor", "Black" ) ) ),
            E( "Palette", "BrightPastel" ),
            E( "ChartBorderSkin", E( "Style", E( "BackgroundColor", "Gray" ), E( "BackgroundGradientType", "None" ), E( "Color", "White" ) ) ),
            E( "ChartNoDataMessage", new XAttribute( "Name", "NoDataMessage" ),
                E( "Caption", "No calls to show" ),
                E( "Style", E( "BackgroundGradientType", "None" ), E( "FontFamily", Font ), E( "FontSize", "9pt" ), E( "Color", Muted ), E( "TextAlign", "General" ), E( "VerticalAlign", "Top" ) ) ),
            E( "DataSetName", "dsCalls" ),
            position,
            E( "Style", E( "Border", E( "Style", "None" ) ), E( "BackgroundColor", "White" ), E( "BackgroundGradientType", "None" ) ) );
    }

    // ----- Report -----
    public const string Code = @"
' Shared helpers for BCM Call Logger reports.
Public Function Duration(ByVal seconds As Object) As String
    If seconds Is Nothing OrElse IsDBNull(seconds) Then Return """"
    Dim total As Long = CLng(seconds)
    Return String.Format(""{0}:{1:00}:{2:00}"", total \ 3600, (total Mod 3600) \ 60, total Mod 60)
End Function

Public Function Average(ByVal total As Object, ByVal count As Object) As Object
    If count Is Nothing OrElse IsDBNull(count) OrElse CDbl(count) = 0 Then Return Nothing
    Return CLng(Math.Round(CDbl(total) / CDbl(count)))
End Function

Public Function TypeName(ByVal type As Object) As String
    Select Case CInt(type)
        Case 0 : Return ""Incoming""
        Case 1 : Return ""Outgoing""
        Case 2 : Return ""Transferred in""
        Case Else : Return ""Unknown""
    End Select
End Function

Public Function TypeColor(ByVal type As Object) As String
    Select Case CInt(type)
        Case 0 : Return ""#2E75B6""
        Case 1 : Return ""#ED7D31""
        Case 2 : Return ""#70AD47""
        Case Else : Return ""#A5A5A5""
    End Select
End Function

Public Function ResultName(ByVal result As Object) As String
    Select Case CInt(result)
        Case 0 : Return ""Transferred""
        Case 1 : Return ""Abandoned""
        Case 2 : Return ""Answered""
        Case 3 : Return ""No answer""
        Case Else : Return ""Unknown""
    End Select
End Function

Public Function Label(ByVal value As Object) As String
    If value Is Nothing OrElse IsDBNull(value) OrElse CStr(value).Trim() = """" Then Return ""(none)""
    Return CStr(value)
End Function
";

    static readonly (string Name, string Type)[] Fields = {
        ("ID", "System.Int32"), ("CallDateTime", "System.DateTime"), ("Line", "System.String"), ("Stn", "System.String"),
        ("Type", "System.Int32"), ("Result", "System.Int32"), ("CalledID", "System.String"), ("CallerID", "System.String"),
        ("Ring_Duration", "System.Int32"), ("Hold_Duration", "System.Int32"), ("Call_Duration", "System.Int32") };

    public static XDocument Report( string title, bool landscape, double bodyHeight, IEnumerable<XElement> items ) {
        double pageWidth = landscape ? 29.7 : 21.0, pageHeight = landscape ? 21.0 : 29.7, margin = 1.5;
        double width = pageWidth - 2 * margin;

        XElement header = E( "PageHeader",
            E( "Height", Cm( 1.9 ) ),
            E( "PrintOnFirstPage", "true" ),
            E( "PrintOnLastPage", "true" ),
            E( "ReportItems",
                Textbox( new Tb { Value = title, Size = 16, Bold = true, Color = Accent, Position = Pos( 0, 0, width * 0.6, 0.9 ), NamePrefix = "Title", VAlign = "Top" } ),
                Textbox( new Tb { Value = "BCM Call Logger", Size = 9, Color = Muted, Align = "Right", Position = Pos( 0, width * 0.6, width * 0.4, 0.9 ), NamePrefix = "Product", VAlign = "Top" } ),
                Textbox( new Tb { Value = "=Parameters!Period.Value", Size = 9, Color = Muted, BorderBottom = Accent, Position = Pos( 0.9, 0, width, 0.7 ), NamePrefix = "Period", VAlign = "Top" } ) ),
            E( "Style", E( "Border", E( "Style", "None" ) ) ) );

        XElement footer = E( "PageFooter",
            E( "Height", Cm( 0.8 ) ),
            E( "PrintOnFirstPage", "true" ),
            E( "PrintOnLastPage", "true" ),
            E( "ReportItems",
                Textbox( new Tb { Value = "=\"Generated \" & Format(Globals!ExecutionTime, \"g\")", Size = 8, Color = Muted, Position = Pos( 0.2, 0, width / 2, 0.6 ), NamePrefix = "Generated" } ),
                Textbox( new Tb { Value = "=\"Page \" & Globals!PageNumber & \" of \" & Globals!TotalPages", Size = 8, Color = Muted, Align = "Right", Position = Pos( 0.2, width / 2, width / 2, 0.6 ), NamePrefix = "PageNumber" } ) ),
            E( "Style", E( "Border", E( "Style", "None" ) ) ) );

        XElement report = new XElement( Ns + "Report",
            new XAttribute( XNamespace.Xmlns + "rd", Rd ),
            E( "AutoRefresh", "0" ),
            E( "Body", E( "ReportItems", items ), E( "Height", Cm( bodyHeight ) ), E( "Style", E( "Border", E( "Style", "None" ) ) ) ),
            E( "Width", Cm( width ) ),
            E( "Page", header, footer,
                E( "PageHeight", Cm( pageHeight ) ), E( "PageWidth", Cm( pageWidth ) ),
                E( "LeftMargin", Cm( margin ) ), E( "RightMargin", Cm( margin ) ), E( "TopMargin", Cm( 1.2 ) ), E( "BottomMargin", Cm( 1.2 ) ),
                E( "Style" ) ),
            E( "ReportParameters", E( "ReportParameter", new XAttribute( "Name", "Period" ),
                E( "DataType", "String" ),
                E( "DefaultValue", E( "Values", E( "Value", "All dates, all calls" ) ) ),
                E( "AllowBlank", "true" ),
                E( "Prompt", "Period" ),
                E( "Hidden", "true" ) ) ),
            E( "Code", Code ),
            E( "Language", "=User!Language" ),
            E( "DataSources", E( "DataSource", new XAttribute( "Name", "callsDataSet" ),
                E( "ConnectionProperties", E( "DataProvider", "System.Data.DataSet" ), E( "ConnectString", "/* Local Connection */" ) ),
                new XElement( Rd + "DataSourceID", "d729423b-22a7-4f97-8bec-7ecdca6c8a65" ) ) ),
            E( "DataSets", E( "DataSet", new XAttribute( "Name", "dsCalls" ),
                E( "Query", E( "DataSourceName", "callsDataSet" ), E( "CommandText", "/* Local Query */" ) ),
                E( "Fields", Fields.Select( f => E( "Field", new XAttribute( "Name", f.Name ), E( "DataField", f.Name ), new XElement( Rd + "TypeName", f.Type ) ) ) ),
                new XElement( Rd + "DataSetInfo",
                    new XElement( Rd + "DataSetName", "callsDataSet" ),
                    new XElement( Rd + "SchemaPath", @"..\..\callsDataSet.xsd" ),
                    new XElement( Rd + "TableName", "calls" ) ) ) ),
            new XElement( Rd + "ReportUnitType", "Cm" ),
            // Derived from the title so that regenerating an unchanged report produces an identical file.
            new XElement( Rd + "ReportID", new Guid( System.Security.Cryptography.MD5.HashData( System.Text.Encoding.UTF8.GetBytes( title ) ) ).ToString() ) );
        return new XDocument( new XDeclaration( "1.0", "utf-8", null ), report );
    }
}

static class Reports {
    // Pads values so that "221" sorts before "2201" and "E9" before "E10".
    static string NaturalSort( string field ) { return "=Right(Space(16) & Fields!" + field + ".Value, 16)"; }
    const string Dur = "=Code.Duration({0})";
    static string D( string expr ) { return string.Format( Dur, expr ); }
    const string Incoming = "Fields!Type.Value = 0";
    const string Outgoing = "Fields!Type.Value = 1";
    const string Unanswered = "(Fields!Result.Value = 1 Or Fields!Result.Value = 3)";

    static string CountIf( string cond, string scope = null ) {
        return "Sum(IIf(" + cond + ", 1, 0)" + ( scope == null ? "" : ", \"" + scope + "\"" ) + ")";
    }

    static string SumIf( string cond, string field, string scope = null ) {
        return "Sum(IIf(" + cond + ", Fields!" + field + ".Value, 0)" + ( scope == null ? "" : ", \"" + scope + "\"" ) + ")";
    }

    // ----- Overview -----
    public static XDocument Overview() {
        G.Reset();
        const double W = 18.0;
        List<XElement> items = new List<XElement>();
        string S = "dsCalls";
        (string Label, string Value)[] tiles = {
            ("Total calls", "=Count(Fields!ID.Value, \"dsCalls\")"),
            ("Incoming", "=" + CountIf( Incoming, S )),
            ("Outgoing", "=" + CountIf( Outgoing, S )),
            ("Unanswered", "=" + CountIf( Unanswered, S )),
            ("Transferred in", "=" + CountIf( "Fields!Type.Value = 2", S )),
            ("Total call time", D( "Sum(Fields!Call_Duration.Value, \"dsCalls\")" )),
            ("Average call", D( "Code.Average(Sum(Fields!Call_Duration.Value, \"dsCalls\"), Count(Fields!ID.Value, \"dsCalls\"))" )),
            ("Average ring (incoming)", D( "Code.Average(" + SumIf( Incoming, "Ring_Duration", S ) + ", " + CountIf( Incoming, S ) + ")" )),
        };
        double tileW = W / 4;
        for ( int i = 0; i < tiles.Length; i++ ) {
            double top = ( i / 4 ) * 1.7, left = ( i % 4 ) * tileW;
            items.Add( G.Textbox( new G.Tb { Value = tiles[i].Label, Size = 8, Color = G.Muted, Position = G.Pos( top, left, tileW - 0.2, 0.55 ), NamePrefix = "TileLabel", VAlign = "Bottom" } ) );
            items.Add( G.Textbox( new G.Tb { Value = tiles[i].Value, Size = 16, Bold = true, Color = G.Accent, Format = "#,0", Align = "Left", Position = G.Pos( top + 0.55, left, tileW - 0.2, 0.95 ), NamePrefix = "TileValue", VAlign = "Top" } ) );
        }

        items.Add( G.Heading( "Calls per day", 3.6, W ) );
        items.Add( G.Chart( "chtCallsPerDay", "=Fields!CallDateTime.Value.Date", "=Fields!CallDateTime.Value.Date",
            "=Format(Fields!CallDateTime.Value, \"d MMM\")", "Column", "Stacked", G.Pos( 4.4, 0, W, 6.5 ), "", "Calls" ) );

        items.Add( G.Heading( "Calls by time of day", 11.2, W ) );
        items.Add( G.Chart( "chtCallsByHour", "=Fields!CallDateTime.Value.Hour", "=Fields!CallDateTime.Value.Hour",
            "=Format(Fields!CallDateTime.Value.Hour, \"00\") & \":00\"", "Column", "Stacked", G.Pos( 12.0, 0, W, 5.5 ), "Hour", "Calls", "1" ) );

        items.Add( G.Heading( "Calls by type", 17.8, W ) );
        double[] widths = { 2.4, 1.4, 2.0, 2.0, 2.1, 2.0, 2.1, 2.0, 2.0 };
        string[] headers = { "Type", "Calls", "% of calls", "Answered", "Transferred", "No answer", "Abandoned", "Total time", "Average" };
        Func<bool, string, IEnumerable<XElement>> dataCells = ( total, bg ) => new[] {
            G.Cell( G.Value( total ? "Total" : "=Code.TypeName(Fields!Type.Value)", bold: total, bg: bg ) ),
            G.Cell( G.Value( "=Count(Fields!ID.Value)", "Right", total, bg, "#,0" ) ),
            G.Cell( G.Value( "=Count(Fields!ID.Value) / Count(Fields!ID.Value, \"dsCalls\")", "Right", total, bg, "0.0%" ) ),
            G.Cell( G.Value( "=" + CountIf( "Fields!Result.Value = 2" ), "Right", total, bg, "#,0" ) ),
            G.Cell( G.Value( "=" + CountIf( "Fields!Result.Value = 0" ), "Right", total, bg, "#,0" ) ),
            G.Cell( G.Value( "=" + CountIf( "Fields!Result.Value = 3" ), "Right", total, bg, "#,0" ) ),
            G.Cell( G.Value( "=" + CountIf( "Fields!Result.Value = 1" ), "Right", total, bg, "#,0" ) ),
            G.Cell( G.Value( D( "Sum(Fields!Call_Duration.Value)" ), "Right", total, bg ) ),
            G.Cell( G.Value( D( "Code.Average(Sum(Fields!Call_Duration.Value), Count(Fields!ID.Value))" ), "Right", total, bg ) ),
        };
        XElement[] rows = {
            G.Row( 0.6, headers.Select( ( h, i ) => G.Cell( G.Header( h, i == 0 ? null : "Right" ) ) ) ),
            G.Row( 0.6, dataCells( false, null ) ),
            G.Row( 0.6, dataCells( true, G.TotalBg ) ),
        };
        XElement hierarchy = G.E( "TablixMembers",
            G.Member( G.E( "KeepWithGroup", "After" ) ),
            G.Member( G.Group( "TypeGroup", "=Fields!Type.Value" ), G.Sort( "=Fields!Type.Value" ) ),
            G.Member( G.E( "KeepWithGroup", "Before" ) ) );
        items.Add( G.Tablix( "tblTypes", widths, rows, hierarchy, "No calls match the selected period and filters.", G.Pos( 18.6, 0, W, 1.8 ) ) );

        return G.Report( "Overview", false, 20.6, items );
    }

    // ----- Line / extension summary -----
    public static XDocument Summary( string title, string field, string label, string chartTitle ) {
        G.Reset();
        const double W = 26.7;
        List<XElement> items = new List<XElement>();
        double[] widths = { 2.6, 1.6, 1.9, 1.9, 2.4, 2.2, 2.2, 2.2, 2.2, 1.9, 1.9, 1.9, 1.8 };
        // Grouped headings: Calls (5 columns), Time (3), Average (4). As in the old Crystal report,
        // incoming time and average include calls transferred in.
        (string Text, int Span)[] groups = { ("", 1), ("Calls", 5), ("Time", 3), ("Average", 4) };
        string[] headers = { label, "Total", "Incoming", "Outgoing", "Transferred in", "Unanswered", "Incoming", "Outgoing", "Total", "Incoming", "Outgoing", "Call", "Ring" };
        const string Inbound = "Fields!Type.Value <> 1";
        string avgRing = D( "Code.Average(" + SumIf( Incoming, "Ring_Duration" ) + ", " + CountIf( Incoming ) + ")" );
        Func<bool, string, IEnumerable<XElement>> dataCells = ( total, bg ) => new[] {
            G.Cell( G.Value( total ? "Total" : "=Code.Label(Fields!" + field + ".Value)", bold: total, bg: bg ) ),
            G.Cell( G.Value( "=Count(Fields!ID.Value)", "Right", total, bg, "#,0" ) ),
            G.Cell( G.Value( "=" + CountIf( Incoming ), "Right", total, bg, "#,0" ) ),
            G.Cell( G.Value( "=" + CountIf( Outgoing ), "Right", total, bg, "#,0" ) ),
            G.Cell( G.Value( "=" + CountIf( "Fields!Type.Value = 2" ), "Right", total, bg, "#,0" ) ),
            G.Cell( G.Value( "=" + CountIf( Unanswered ), "Right", total, bg, "#,0" ) ),
            G.Cell( G.Value( D( SumIf( Inbound, "Call_Duration" ) ), "Right", total, bg ) ),
            G.Cell( G.Value( D( SumIf( Outgoing, "Call_Duration" ) ), "Right", total, bg ) ),
            G.Cell( G.Value( D( "Sum(Fields!Call_Duration.Value)" ), "Right", total, bg ) ),
            G.Cell( G.Value( D( "Code.Average(" + SumIf( Inbound, "Call_Duration" ) + ", " + CountIf( Inbound ) + ")" ), "Right", total, bg ) ),
            G.Cell( G.Value( D( "Code.Average(" + SumIf( Outgoing, "Call_Duration" ) + ", " + CountIf( Outgoing ) + ")" ), "Right", total, bg ) ),
            G.Cell( G.Value( D( "Code.Average(Sum(Fields!Call_Duration.Value), Count(Fields!ID.Value))" ), "Right", total, bg ) ),
            G.Cell( G.Value( avgRing, "Right", total, bg ) ),
        };
        XElement[] rows = {
            G.Row( 0.55, groups.SelectMany( g => G.SpannedCell( G.Header( g.Text, "Center" ), g.Span ) ) ),
            G.Row( 0.6, headers.Select( ( h, i ) => G.Cell( G.Header( h, i == 0 ? null : "Right" ) ) ) ),
            G.Row( 0.6, dataCells( false, null ) ),
            G.Row( 0.6, dataCells( true, G.TotalBg ) ),
        };
        XElement hierarchy = G.E( "TablixMembers",
            G.Member( G.E( "KeepWithGroup", "After" ), G.E( "RepeatOnNewPage", "true" ) ),
            G.Member( G.E( "KeepWithGroup", "After" ), G.E( "RepeatOnNewPage", "true" ) ),
            G.Member( G.Group( field + "Group", "=Fields!" + field + ".Value" ), G.Sort( NaturalSort( field ) ) ),
            G.Member( G.E( "KeepWithGroup", "Before" ) ) );
        items.Add( G.Tablix( "tblSummary", widths, rows, hierarchy, "No calls match the selected period and filters.", G.Pos( 0, 0, W, 2.35 ) ) );

        // Heading and chart share a rectangle so the heading never sits alone at the foot of a page.
        items.Add( G.E( "Rectangle", new XAttribute( "Name", "rectChart" ),
            G.E( "ReportItems",
                G.Heading( chartTitle, 0, W ),
                G.Chart( "chtSummary", "=Fields!" + field + ".Value", NaturalSort( field ),
                    "=Code.Label(Fields!" + field + ".Value)", "Bar", "Stacked", G.Pos( 0.8, 0, W, 9.0 ), "", "Calls", "1" ) ),
            G.E( "KeepTogether", "true" ),
            G.Pos( 2.95, 0, W, 9.8 ),
            G.E( "Style", G.E( "Border", G.E( "Style", "None" ) ) ) ) );

        return G.Report( title, true, 12.95, items );
    }

    // ----- Call detail, grouped by station -----
    public static XDocument CallDetail() {
        G.Reset();
        const double W = 26.7;
        double[] widths = { 3.4, 3.0, 2.6, 2.6, 3.6, 3.6, 2.3, 2.3, 3.3 };
        string[] headers = { "Date / time", "Line", "Type", "Result", "Number called", "Caller number", "Ring", "Hold", "Duration" };
        int n = widths.Length;

        IEnumerable<XElement> SubtotalCells( string label, string bg ) {
            return G.SpannedCell( G.Value( label, bold: true, bg: bg ), 6 ).Concat( new[] {
                G.Cell( G.Value( D( "Sum(Fields!Ring_Duration.Value)" ), "Right", true, bg ) ),
                G.Cell( G.Value( D( "Sum(Fields!Hold_Duration.Value)" ), "Right", true, bg ) ),
                G.Cell( G.Value( D( "Sum(Fields!Call_Duration.Value)" ), "Right", true, bg ) ) } );
        }

        XElement[] rows = {
            G.Row( 0.6, headers.Select( ( h, i ) => G.Cell( G.Header( h, i >= 6 ? "Right" : null ) ) ) ),
            G.Row( 0.65, G.SpannedCell( G.Textbox( new G.Tb {
                Value = "=\"Station \" & Code.Label(Fields!Stn.Value) & \"  (\" & Count(Fields!ID.Value) & IIf(Count(Fields!ID.Value) = 1, \" call)\", \" calls)\")",
                Bold = true, Color = G.Accent, Bg = G.GroupBg, NamePrefix = "StationHeader" } ), n ) ),
            G.Row( 0.55, new[] {
                G.Cell( G.Value( "=Fields!CallDateTime.Value", "Left", format: "g" ) ),
                G.Cell( G.Value( "=Fields!Line.Value" ) ),
                G.Cell( G.Value( "=Code.TypeName(Fields!Type.Value)" ) ),
                G.Cell( G.Value( "=Code.ResultName(Fields!Result.Value)" ) ),
                G.Cell( G.Value( "=Fields!CalledID.Value" ) ),
                G.Cell( G.Value( "=Fields!CallerID.Value" ) ),
                G.Cell( G.Value( D( "Fields!Ring_Duration.Value" ), "Right" ) ),
                G.Cell( G.Value( D( "Fields!Hold_Duration.Value" ), "Right" ) ),
                G.Cell( G.Value( D( "Fields!Call_Duration.Value" ), "Right" ) ) } ),
            G.Row( 0.6, SubtotalCells( "=\"Subtotal for station \" & Code.Label(Fields!Stn.Value)", G.TotalBg ) ),
            G.Row( 0.7, SubtotalCells( "=\"Total: \" & Format(Count(Fields!ID.Value), \"#,0\") & \" calls\"", G.GroupBg ) ),
        };
        XElement hierarchy = G.E( "TablixMembers",
            G.Member( G.E( "KeepWithGroup", "After" ), G.E( "RepeatOnNewPage", "true" ) ),
            G.Member( G.Group( "StationGroup", "=Fields!Stn.Value" ), G.Sort( NaturalSort( "Stn" ) ),
                G.E( "TablixMembers",
                    G.Member( G.E( "KeepWithGroup", "After" ), G.E( "RepeatOnNewPage", "true" ) ),
                    G.Member( G.Group( "Details", null ), G.Sort( "=Fields!CallDateTime.Value", descending: true ) ),
                    G.Member( G.E( "KeepWithGroup", "Before" ) ) ) ),
            G.Member( G.E( "KeepWithGroup", "Before" ) ) );
        List<XElement> items = new List<XElement> {
            G.Tablix( "tblCalls", widths, rows, hierarchy, "No calls match the selected period and filters.", G.Pos( 0, 0, W, 3.1 ) )
        };
        return G.Report( "Call Detail by Station", true, 3.1, items );
    }
}

static class Program {
    static void Main( string[] args ) {
        string dir = args.Length > 0 ? args[0] : DefaultOutputFolder();
        if ( !Directory.Exists( dir ) ) {
            Console.Error.WriteLine( "Output folder not found: " + dir );
            Environment.Exit( 1 );
        }
        Save( Reports.Overview(), dir, "Overview.rdlc" );
        Save( Reports.Summary( "Extension Summary", "Stn", "Station", "Calls per station" ), dir, "ExtensionSummary.rdlc" );
        Save( Reports.Summary( "Line Summary", "Line", "Line", "Calls per line" ), dir, "LineSummary.rdlc" );
        Save( Reports.CallDetail(), dir, "CallDetail.rdlc" );
    }

    // The repository's report folder, found by walking up from the current folder to BCMCallLogger.sln.
    static string DefaultOutputFolder() {
        for ( DirectoryInfo d = new DirectoryInfo( Directory.GetCurrentDirectory() ); d != null; d = d.Parent ) {
            if ( File.Exists( Path.Combine( d.FullName, "BCMCallLogger.sln" ) ) )
                return Path.Combine( d.FullName, "src", "BCMCallLogger", "Reports", "SSRS" );
        }
        Console.Error.WriteLine( "Run this from inside the repository, or pass the output folder as an argument." );
        Environment.Exit( 1 );
        return null;
    }

    static void Save( XDocument doc, string dir, string name ) {
        string path = Path.Combine( dir, name );
        using ( var writer = System.Xml.XmlWriter.Create( path, new System.Xml.XmlWriterSettings { Indent = true, IndentChars = "  ", Encoding = new System.Text.UTF8Encoding( true ), NewLineChars = "\r\n" } ) )
            doc.Save( writer );
        Console.WriteLine( "Wrote " + path );
    }
}
