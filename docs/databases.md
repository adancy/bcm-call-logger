# Databases

BCM Call Logger stores calls in one of four kinds of database:

| Type | How to set it up | Notes |
| --- | --- | --- |
| SQLite | **Create New** in the setup wizard or on the Settings tab | The default. Nothing else to install. |
| Microsoft Access (`.mdb`) | **Create New** and choose the Access file type, or **Select Existing** | For existing users. Uses the Jet engine built into Windows. |
| Microsoft SQL Server | **Advanced** in the setup wizard, OLE DB or ODBC connection string | Create the database first with `sqlserver.sql`. |
| MySQL / MariaDB | **Advanced** in the setup wizard, ODBC connection string | Create the database first with `mysql.sql`. |

Any other database with an OLE DB or ODBC driver and standard SQL may work, but has not been tested.

> **Use 32-bit drivers.** BCM Call Logger is a 32-bit application, so it can only use 32-bit ODBC and OLE DB
> drivers. On 64-bit Windows, install the 32-bit driver (most installers include both) and, for ODBC data sources,
> use the 32-bit ODBC Data Source Administrator.

## Upgrading from an earlier version

Open your existing database with **Select Existing**. Access databases created by version 1.x are upgraded to the
2.0.0 schema automatically the first time they are opened, in a single transaction. Back up the `.mdb` file first.

Settings from version 1.x are imported automatically the first time version 2 runs.

## Custom connections (SQL Server, MySQL)

Custom connections are for people who are comfortable with connection strings. An incorrect connection string will
stop BCM Call Logger from opening the database until you correct it by running the setup wizard again from the
Settings tab.

The scripts mentioned below are in the application folder, next to `BCMCallLogger.exe`, and in
[`src/BCMCallLogger/Resources`](../src/BCMCallLogger/Resources). They assume a database called `bcmdata`. If you use
another name, edit the script and the connection string to match.

BCM Call Logger needs `SELECT` and `INSERT` permissions on the database's tables. It does not create, alter or delete
anything on these databases.

Using a Microsoft SQL Server database requires a SQL Server licence appropriate to your use (SQL Server Express is
free). BCM Call Logger does not include one.

### Microsoft SQL Server

1. Create an empty database called `bcmdata` and a login with the permissions above.
2. Run `sqlserver.sql` against it in SQL Server Management Studio, or with `sqlcmd`, to create the tables.
3. Install the 32-bit
   [Microsoft OLE DB Driver for SQL Server](https://learn.microsoft.com/sql/connect/oledb/download-oledb-driver-for-sql-server)
   if it is not already installed.
4. In the setup wizard click **Advanced**, choose **OLEDB** and enter a connection string such as:

   ```
   Provider=MSOLEDBSQL;Server=SERVERNAME;Database=bcmdata;Integrated Security=SSPI;
   ```

   or, with a SQL Server login:

   ```
   Provider=MSOLEDBSQL;Server=SERVERNAME;Database=bcmdata;User ID=USER;Password=PASSWORD;
   ```

   Version 19 and later of the driver encrypt connections by default. If the server does not have a trusted
   certificate, add `Use Encryption for Data=Optional;` or install a trusted certificate on the server.

5. Click **Confirm Advanced Settings**, then **Next**.

You can use ODBC instead, for example
`Driver={ODBC Driver 18 for SQL Server};Server=SERVERNAME;Database=bcmdata;Trusted_Connection=yes;`.

### MySQL and MariaDB

1. Run `mysql.sql` to create the `bcmdata` database and its tables.
2. Create a user with the permissions above on `bcmdata`.
3. Install the 32-bit [MySQL Connector/ODBC](https://dev.mysql.com/downloads/connector/odbc/) (or the MariaDB
   Connector/ODBC).
4. In the setup wizard click **Advanced**, choose **ODBC** and enter a connection string such as:

   ```
   Driver={MySQL ODBC 9.1 Unicode Driver};Server=SERVERNAME;Database=bcmdata;Uid=USER;Pwd=PASSWORD;
   ```

   Use the driver name exactly as it appears in the 32-bit ODBC Data Source Administrator.

5. Click **Confirm Advanced Settings**, then **Next**.

### Passwords in connection strings

A connection string with a password is stored as plain text in `%LOCALAPPDATA%\BCM Call Logger\settings.xml`, which
by default only your Windows account and administrators can read. Where possible, use Windows authentication (`Integrated Security=SSPI`)
or an ODBC data source (DSN) instead.

## Schema

All four database types use the same three tables. The SQLite schema, applied when a new SQLite database is created,
is [`sqlite.sql`](../src/BCMCallLogger/Resources/sqlite.sql).

### `calls`: one row per call

| Column | Type | Meaning |
| --- | --- | --- |
| `ID` | integer, auto-increment | Primary key. |
| `CallDateTime` | date/time | When the call started (phone system local time). |
| `Line` | text (32) | The line (trunk) the call used. |
| `Stn` | text (32) | The station (extension). Usually empty for calls nobody answered. |
| `Type` | integer | 0 incoming, 1 outgoing, 2 transferred in (from another station), 3 unknown. |
| `Result` | integer | 0 transferred, 1 abandoned, 2 answered (released), 3 no answer, 4 unknown. |
| `CalledID` | text (32) | The number dialled: the DDI/DNIS number for incoming calls, the digits dialled for outgoing calls. |
| `CallerID` | text (32) | The caller's number for incoming calls, if the network supplied it. |
| `Ring_Duration` | integer | Seconds the call rang before it was answered. |
| `Hold_Duration` | integer | Seconds the call was on hold. |
| `Call_Duration` | integer | Length of the call in seconds. |

There are indexes on `CallDateTime`, `CalledID`, `CallerID`, `Line`, `Result`, `Stn` and `Type`.

### `files`: one row per imported log file

A file whose name is already in this table is not imported again.

| Column | Type | Meaning |
| --- | --- | --- |
| `id` | integer, auto-increment | Primary key. |
| `filename` | text (100) | The log file's name. |
| `modified_date` | date/time | The file's last-modified time when it was imported. |
| `hash` | text (32) | Not used by version 2. Kept for compatibility with older databases. |
| `date_processed` | date/time | When it was imported. |
| `number_items` | integer | The number of log entries read. |

### `control`: settings stored in the database

| Key | Value |
| --- | --- |
| `version` | The schema version, currently `2.0.0`. |
