# Third-party notices

BCM Call Logger is licensed under the Apache License 2.0 (see [LICENSE](LICENSE)). It ships with the third-party
components below, which remain under their own licences.

| Component | Version | Licence |
| --- | --- | --- |
| [Microsoft Report Viewer for Windows Forms](https://www.nuget.org/packages/Microsoft.ReportingServices.ReportViewerControl.Winforms) | 150.1652.0 | Microsoft Software License Terms |
| [Microsoft System CLR Types for SQL Server](https://www.nuget.org/packages/Microsoft.SqlServer.Types) | 14.0.314.76 | Microsoft Software License Terms |
| [CsvHelper](https://joshclose.github.io/CsvHelper/) | 33.1.0 | Apache-2.0 (dual licensed MS-PL or Apache-2.0; used under Apache-2.0) |
| [Microsoft.Data.Sqlite](https://learn.microsoft.com/dotnet/standard/data/sqlite/) | 10.0.16 | MIT |
| [SQLitePCLRaw](https://github.com/ericsink/SQLitePCL.raw) | 2.1.14 | Apache-2.0 |
| [SQLite](https://sqlite.org/) (in `e_sqlite3.dll`) | bundled with SQLitePCLRaw | Public domain |
| Microsoft.Bcl.AsyncInterfaces | 8.0.0 | MIT |
| Microsoft.Bcl.HashCode | 1.1.1 | MIT |
| System.Buffers | 4.4.0 | MIT |
| System.Memory | 4.5.3 | MIT |
| System.Numerics.Vectors | 4.4.0 | MIT |
| System.Runtime.CompilerServices.Unsafe | 4.5.3 | MIT |
| System.Threading.Tasks.Extensions | 4.5.4 | MIT |

## Microsoft Report Viewer and System CLR Types for SQL Server

These components are © Microsoft Corporation and are redistributed under the "Distributable Code" terms of their
Microsoft Software License Terms. **By using BCM Call Logger you agree to those terms for these components.** The full
terms, and Microsoft's own third-party notices for Report Viewer, are in the `licenses` folder of each release and in
the NuGet packages:

- `licenses/ReportViewer/License_ReportViewer.rtf` and `licenses/ReportViewer/ThirdPartyNotices_ReportViewer.txt`
- `licenses/SqlServerTypes/`: the licence file included in the Microsoft.SqlServer.Types package. The package's
  published licence is the [Microsoft System CLR Types for Microsoft SQL Server 2017 terms](https://go.microsoft.com/fwlink/?linkid=842810).

BCM Call Logger uses these components only to render reports locally. Connecting BCM Call Logger to a Microsoft SQL
Server database requires your own SQL Server licence.

## Apache License 2.0 components

CsvHelper (Copyright © 2009-2024 Josh Close) and SQLitePCLRaw (Copyright 2014-2023 SourceGear, LLC) are licensed under
the Apache License, Version 2.0, the same licence as BCM Call Logger. The full text is in [LICENSE](LICENSE).

## SQLite

SQLite is in the public domain. See <https://sqlite.org/copyright.html>.

## MIT licence components

Microsoft.Data.Sqlite, Microsoft.Bcl.AsyncInterfaces, Microsoft.Bcl.HashCode, System.Buffers, System.Memory,
System.Numerics.Vectors, System.Runtime.CompilerServices.Unsafe and System.Threading.Tasks.Extensions are licensed
under the MIT licence:

```
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

All rights reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Images

The keypad photograph (`directdial.jpg`) is from a free stock photo site. The application icon
(`bcm-call-logger.ico`) is original to this project.
