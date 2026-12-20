# Changelog

All notable changes to BCM Call Logger are recorded here. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the project uses [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [2.0.0] - Unreleased

The first open-source release, under the Apache License 2.0. Version 1.3.6 was the last commercial release.

### Upgrading from 1.x

- Settings are imported from version 1.x automatically on first run.
- Access databases from version 1.x are upgraded to the new schema automatically when first opened. Back up your
  `.mdb` file first.
- SQL Server and MySQL databases are used as they are. The automatic upgrade applies only to Access databases.
- There is no installer: unzip the release to a folder and run `BCMCallLogger.exe`. Once version 2 is working you
  can uninstall version 1.x. Update any scheduled task to point to the new location.

### Added

- SQLite databases, with nothing extra to install. New databases are SQLite by default.
- New Overview and Line Summary reports, and rebuilt Extension Summary and Call Detail by Station reports. Reports
  include charts, incoming and outgoing call time with averages, and a description of the period and filters.
- `/processlogs` returns exit code 0 on success and 1 if any file could not be processed, for use in scheduled tasks.

### Changed

- Requires .NET Framework 4.8.1 (previously 2.0/3.5).
- Reports use Microsoft Report Viewer instead of Crystal Reports, so the Crystal runtime is no longer needed.
- Settings and the trace log moved to `%LOCALAPPDATA%\BCM Call Logger`.
- Each log file is imported in a single transaction, so a failure no longer leaves a file half imported but marked
  as processed.
- The database type follows the file extension (`.sqlite`, `.db` or `.mdb`) when creating or opening a database.
- "Last 30 days" now includes today.
- The product is called BCM Call Logger throughout, and support is through GitHub.

### Removed

- Licensing, the 30-day demo and the report watermark.
- The startup check-in to the vendor's website and the update check. The application makes no network connections
  of its own.
- Crystal Reports.

### Fixed

- Norstar standard logs: the last call in each file is no longer lost.
- Norstar real-time logs: transferred calls no longer cause a duplicate-key error.
- Avaya IP Office: choosing the "IP Office SMDR" format now takes effect, and feature-code calls (`#` numbers that
  never rang) are skipped.
- The setup wizard's Cancel button no longer closes the application, and "Run Setup Wizard" no longer crashes.

### Security

- All database queries are parameterised, fixing SQL injection through report filters and searches.
- CSV exports quote values properly and escape spreadsheet formulas.
- The removed check-in had sent a hardware fingerprint over unencrypted HTTP, could disable the application
  remotely, and modified the Windows hosts file.

[Unreleased]: https://github.com/adancy/bcm-call-logger/compare/v2.0.0...HEAD
[2.0.0]: https://github.com/adancy/bcm-call-logger/releases/tag/v2.0.0
