# Security policy

## Supported versions

Security fixes are made in the latest release only.

| Version | Supported |
| --- | --- |
| 2.x | Yes |
| 1.x (the earlier commercial releases) | No |

## Reporting a vulnerability

**Please do not report security problems in public issues.**

Report them privately through GitHub:
[Report a vulnerability](https://github.com/adancy/bcm-call-logger/security/advisories/new) (on the repository's
**Security** tab).

Please include:

- what the problem is and what an attacker could do with it
- the steps or a file needed to reproduce it, with real phone numbers removed
- the BCM Call Logger version, and the database type in use

You should get a reply within 14 days. This is a volunteer project, so fixes may take longer. Once a fix is released,
the advisory will be published and, if you wish, credit you.

## Scope

BCM Call Logger is a desktop application that reads log files from a folder you choose and writes to a database you
choose. Things that are in scope include:

- a log file that causes code execution, a crash that loses data, or writes outside the database
- SQL injection through log contents, filters or searches
- formula injection in CSV exports
- the application sending data anywhere. It should make no network connections other than to a database you
  configure. The only exception is the website link in the About box, which opens your browser when you click it.

Problems in third-party components (for example Microsoft Report Viewer or SQLite) should be reported to their
maintainers. Tell us too if BCM Call Logger needs to update a component.
