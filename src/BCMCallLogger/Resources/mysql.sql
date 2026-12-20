# Dump File
#
# Database is ported from MS Access
#--------------------------------------------------------
# Program Version 4.0.192

CREATE DATABASE IF NOT EXISTS `bcmdata`;
USE `bcmdata`;

#
# Table structure for table 'calls'
#

DROP TABLE IF EXISTS `calls`;

CREATE TABLE `calls` (
  `ID` INTEGER NOT NULL AUTO_INCREMENT, 
  `CallDateTime` DATETIME, 
  `Line` VARCHAR(32), 
  `Stn` VARCHAR(32), 
  `Type` TINYINT DEFAULT 0, 
  `Result` TINYINT DEFAULT 0, 
  `CalledID` VARCHAR(32), 
  `CallerID` VARCHAR(32), 
  `Ring_Duration` INTEGER DEFAULT 0, 
  `Hold_Duration` INTEGER DEFAULT 0, 
  `Call_Duration` INTEGER DEFAULT 0, 
  INDEX (`CalledID`), 
  INDEX (`CallerID`), 
  UNIQUE (`ID`), 
  INDEX (`Line`), 
  PRIMARY KEY (`ID`), 
  INDEX (`Result`), 
  INDEX (`Stn`), 
  INDEX (`Type`)
) ENGINE=myisam DEFAULT CHARSET=utf8;

SET autocommit=1;

#
# Dumping data for table 'calls'
#

# 0 records

#
# Table structure for table 'control'
#

DROP TABLE IF EXISTS `control`;

CREATE TABLE `control` (
  `key` VARCHAR(50) NOT NULL, 
  `value` VARCHAR(50) NOT NULL, 
  INDEX (`key`), 
  PRIMARY KEY (`key`, `value`)
) ENGINE=myisam DEFAULT CHARSET=utf8;

SET autocommit=1;

#
# Dumping data for table 'control'
#

INSERT INTO `control` (`key`, `value`) VALUES ('version', '2.0.0');
# 1 records

#
# Table structure for table 'files'
#

DROP TABLE IF EXISTS `files`;

CREATE TABLE `files` (
  `id` INTEGER NOT NULL AUTO_INCREMENT, 
  `filename` VARCHAR(100), 
  `modified_date` DATETIME, 
  `hash` VARCHAR(32), 
  `date_processed` DATETIME, 
  `number_items` INTEGER DEFAULT 0, 
  INDEX (`date_processed`), 
  INDEX (`id`), 
  PRIMARY KEY (`id`)
) ENGINE=myisam DEFAULT CHARSET=utf8;

SET autocommit=1;

#
# Dumping data for table 'files'
#

# 0 records

