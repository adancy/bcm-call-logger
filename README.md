# BCM Call Logger

[![Build](https://github.com/adancy/bcm-call-logger/actions/workflows/build.yml/badge.svg)](https://github.com/adancy/bcm-call-logger/actions/workflows/build.yml)
[![Licence: Apache-2.0](https://img.shields.io/badge/licence-Apache--2.0-blue.svg)](LICENSE)

BCM Call Logger reads the call detail logs written by Nortel/Avaya **Business Communications Manager (BCM)**,
**Norstar** and **Avaya IP Office** telephone systems, stores the calls in a database and reports on them. It is a
simple, free alternative to full call accounting packages.

![The BCM Call Logger main window, showing the database and log folder settings and quick statistics for about 2,900 calls](docs/images/main-window.png)

It has two parts:

- **Log processing** turns log files into rows in a database: SQLite by default, Microsoft Access for existing
  users, or Microsoft SQL Server or MySQL through a custom connection string.
- **Reporting** lists, searches and exports calls, and produces printable reports: Overview, Extension Summary,
  Line Summary and Call Detail by Station.

Because the calls end up in an ordinary database, you can also use your own reporting tools and use BCM Call Logger
only to process the logs.

## Supported log formats

| Format | Notes |
| --- | --- |
| Norstar standard ("Norstar All" / "Norstar CLID") | Recommended: the most detailed. English, French and Dutch logs. |
| Norstar real time | Incoming calls only. Dates are always US format. |
| Avaya IP Office SMDR | CSV with a header row. |
| Meridian SL-1 | Experimental. Dates are always US format. |

The format and date format (UK or US) are detected automatically. Both can be set by hand if detection gets them
wrong.

## Requirements

- Windows 10 (21H2 or later), Windows 11, or Windows Server 2022 or later
- [.NET Framework 4.8.1](https://dotnet.microsoft.com/download/dotnet-framework/net481) (included in recent versions
  of Windows)
- Access to the phone system's log files (see [Getting the log files](#getting-the-log-files))

BCM Call Logger is a 32-bit application, so that the Jet database engine built into Windows can open existing
Access databases. If you use a custom ODBC or OLE DB connection, install the **32-bit** driver.

## Installing

1. Download the latest `BCMCallLogger-<version>.zip` from
   [Releases](https://github.com/adancy/bcm-call-logger/releases).
2. Unzip it to a folder of your choice, for example `C:\Program Files (x86)\BCM Call Logger`.
3. Run `BCMCallLogger.exe`.

There is no installer. To remove the application, delete its folder and `%LOCALAPPDATA%\BCM Call Logger` (settings
and the trace log). Your database and log files are wherever you chose to put them.

## Getting started

### Getting the log files

The BCM can make its call logs available in two ways:

- **CDR Push**: the BCM uploads its logs to an FTP server on a schedule (daily is a good choice). Set the FTP
  server's address, user name and password in the BCM's configuration pages or Element Manager.
- **CDR Pull**: a small utility on a PC fetches the logs from the BCM on a schedule.

Either way, the folder the logs arrive in must be visible to the PC running BCM Call Logger, as a local folder,
mapped drive or network share. Set the BCM to produce logs in the **Norstar All** format for the most detail.

BCM Call Logger picks up files named `*Record.2*` (BCM and Norstar logs) and `*.csv` (IP Office SMDR) from the log
folder.

### First run

The first time you run BCM Call Logger, a setup wizard asks for two things:

1. **The database.** Click **Create New** to make a new SQLite database, or **Select Existing** to open a database
   from an earlier version (`.sqlite`, `.db` or `.mdb`). To use SQL Server or MySQL, click **Advanced** (see
   [docs/databases.md](docs/databases.md)).
2. **The log folder** where the phone system's log files arrive.

You can change both later on the **Settings** tab, or run the wizard again from there.

### Processing logs

Open the **Process Call Data** tab. It lists every log file in the log folder that has not been imported yet. Click
**Process Selected** to import them. A typical day's log takes well under a second. Each file is imported only once.

To import a file from somewhere else, such as an archive of old logs, use **Process Individual File**. Leave the
log format and date format on **Auto** unless dates come out wrong.

### Processing logs automatically

To keep the database up to date, run BCM Call Logger from a Windows scheduled task:

```
"C:\Program Files (x86)\BCM Call Logger\BCMCallLogger.exe" /processlogs
```

Schedule it to run at least 30 minutes after the phone system delivers its logs. Other options:

| Command line | Effect |
| --- | --- |
| `/processlogs` | Import every new log file in the log folder, then exit. |
| `/processlogs /forceuk` | As above, reading Norstar dates as UK format (dd/mm/yy). |
| `/processlogs /forceus` | As above, reading Norstar dates as US format (mm/dd/yy). |
| `/?` | Show help. |

The exit code is 0 on success and 1 if any file could not be processed. Details are written to
`%LOCALAPPDATA%\BCM Call Logger\BCMCallLogger.log`. If you use `/forceuk` or `/forceus`, use them only when automatic
date detection gets your logs wrong.

### Reporting

On the **Reporting** tab, choose a time period and the calls to include (all, incoming, incoming including calls
transferred in, or outgoing), then either:

- **Display Calls** to list the matching calls. From the list you can search by number (**Search > Find by
  Number**), right-click a call to see every call to or from that number or station, export to CSV, or print.
- **Display Report** to open one of the reports below. Reports can be printed or exported to PDF, Excel or Word
  from the report window.

| Report | Contents |
| --- | --- |
| Overview | Headline totals, calls per day and by time of day, and a breakdown by call type and result. |
| Extension Summary | Calls, call time and averages for each station, split into incoming and outgoing, with a chart. |
| Line Summary | The same, for each line. |
| Call Detail by Station | Every call, grouped by station, with subtotals and a grand total. |

## Troubleshooting

- **Dates are wrong or a log will not import.** Process the file with **Process Individual File** and set the date
  format to UK or US by hand. For scheduled processing, add `/forceuk` or `/forceus`. Norstar real-time and SL-1 logs
  always use US dates. Only the Norstar All and CLID formats follow the BCM's date setting.
- **A log in another language is not recognised.** English, French and Dutch Norstar logs are supported. Please
  [open an issue](https://github.com/adancy/bcm-call-logger/issues) and attach an anonymised sample.
- **Something else.** Check `%LOCALAPPDATA%\BCM Call Logger\BCMCallLogger.log`, then
  [open an issue](https://github.com/adancy/bcm-call-logger/issues). Remove real phone numbers from anything you
  attach.

## Building from source

You need Visual Studio 2022 (or the Build Tools) with the .NET desktop workload and the .NET Framework 4.8.1
targeting pack.

```
msbuild BCMCallLogger.sln -restore -p:Configuration=Release
dotnet test tests/BCMCallLogger.Tests/BCMCallLogger.Tests.csproj -c Release --no-build
```

See [CONTRIBUTING.md](CONTRIBUTING.md) for the project layout, the report generator and test data tools.

## History

BCM Call Logger was a commercial product until version 1.3.6. Version 2.0 is its first open-source release.

The modernisation for 2.0 was AI-assisted: it was carried out with Anthropic's Claude (using Claude Code), directed and
reviewed by the maintainer. That work included:

- moving to .NET Framework 4.8.1
- removing the licensing and phone-home code
- fixing security issues
- rebuilding the reports
- adding tests, CI and documentation

See [CHANGELOG.md](CHANGELOG.md) for details.

## Licence

BCM Call Logger is licensed under the [Apache License 2.0](LICENSE). Copyright 2009-2026 Andrew Dancy trading as Lothian Productions.

It includes third-party components under their own licences, including Microsoft's Report Viewer. See
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

Nortel, Avaya, Norstar, Business Communications Manager, IP Office, Meridian, Microsoft and other product names are
trademarks of their respective owners. This project is not affiliated with or endorsed by any of them.
