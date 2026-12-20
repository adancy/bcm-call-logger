-- BCM Call Logger database schema (SQLite), version 2.0.0.
-- Applied automatically when a new SQLite database is created. Statements are separated by semicolons.

CREATE TABLE "calls" (
  "ID" INTEGER PRIMARY KEY AUTOINCREMENT,
  "CallDateTime" DATETIME,
  "Line" VARCHAR(32),
  "Stn" VARCHAR(32),
  "Type" INTEGER DEFAULT 0,
  "Result" INTEGER DEFAULT 0,
  "CalledID" VARCHAR(32),
  "CallerID" VARCHAR(32),
  "Ring_Duration" INTEGER DEFAULT 0,
  "Hold_Duration" INTEGER DEFAULT 0,
  "Call_Duration" INTEGER DEFAULT 0
);
CREATE INDEX "IDX_calldatetime" ON "calls" ("CallDateTime");
CREATE INDEX "IDX_calledid" ON "calls" ("CalledID");
CREATE INDEX "IDX_callerid" ON "calls" ("CallerID");
CREATE INDEX "IDX_line" ON "calls" ("Line");
CREATE INDEX "IDX_result" ON "calls" ("Result");
CREATE INDEX "IDX_stn" ON "calls" ("Stn");
CREATE INDEX "IDX_type" ON "calls" ("Type");

CREATE TABLE "control" (
  "key" VARCHAR(50) PRIMARY KEY,
  "value" VARCHAR(50) NOT NULL
);

CREATE TABLE "files" (
  "id" INTEGER PRIMARY KEY AUTOINCREMENT,
  "filename" VARCHAR(100),
  "modified_date" DATETIME,
  "hash" VARCHAR(32),
  "date_processed" DATETIME,
  "number_items" INTEGER DEFAULT 0
);
CREATE INDEX "IDX_date_processed" ON "files" ("date_processed");
CREATE INDEX "IDX_filename" ON "files" ("filename");

INSERT INTO "control" ("key", "value") VALUES ('version', '2.0.0');
