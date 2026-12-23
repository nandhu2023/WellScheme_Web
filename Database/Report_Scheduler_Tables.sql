-- Scheduled Report Emailer tables for Beneficiary Console (MySQL / MariaDB)
-- Also auto-created on startup by ReportScheduleDAL.EnsureSchema().

CREATE TABLE IF NOT EXISTS `bc_report_schedules` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(200) NOT NULL,
  `IsEnabled` TINYINT(1) NOT NULL DEFAULT 1,
  `ReportKind` VARCHAR(30) NOT NULL DEFAULT 'member_detail',       -- member_detail | scheme_detail | summary
  `SummaryReportKey` VARCHAR(60) NULL,
  `AttachmentFormat` VARCHAR(20) NOT NULL DEFAULT 'Excel',         -- Excel | Pdf | Both
  `FilterJson` LONGTEXT NULL,
  `DateWindowMode` VARCHAR(30) NOT NULL DEFAULT 'all',             -- all | yesterday | last_7_days | last_30_days | current_fy
  `Frequency` VARCHAR(30) NOT NULL DEFAULT 'Daily',                -- Daily | Weekly | Monthly | IntervalMinutes
  `RunTimeIst` VARCHAR(10) NOT NULL DEFAULT '08:00',               -- HH:mm in IST (+05:30)
  `DayOfWeek` INT NULL,                                            -- 0=Sun .. 6=Sat
  `DayOfMonth` INT NULL,                                           -- 1..28 (or 0 for last day of month)
  `IntervalMinutes` INT NULL,
  `RecipientMode` VARCHAR(30) NOT NULL DEFAULT 'ByRole',           -- ByRole | SpecificUsers | CustomEmails
  `RoleIdsCsv` VARCHAR(500) NULL,
  `UserIdsCsv` VARCHAR(1000) NULL,
  `AdditionalEmailsCsv` TEXT NULL,
  `RespectOfficerScope` TINYINT(1) NOT NULL DEFAULT 1,
  `SkipIfEmpty` TINYINT(1) NOT NULL DEFAULT 0,
  `NextRunUtc` DATETIME NOT NULL,
  `LastRunUtc` DATETIME NULL,
  `LastStatus` VARCHAR(30) NOT NULL DEFAULT 'Pending',
  `LastMessage` VARCHAR(500) NULL,
  `CreatedBy` INT NOT NULL DEFAULT 0,
  `CreatedDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `UpdatedBy` INT NULL,
  `UpdatedDate` DATETIME NULL,
  `DeletedDate` DATETIME NULL,
  PRIMARY KEY (`Id`),
  INDEX `idx_bc_sched_due` (`IsEnabled`, `DeletedDate`, `NextRunUtc`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS `bc_report_schedule_logs` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ScheduleId` INT NOT NULL,
  `RunBatchId` VARCHAR(40) NOT NULL,
  `OfficerUserId` INT NULL,
  `RecipientEmail` VARCHAR(255) NOT NULL,
  `AttachmentFormat` VARCHAR(20) NOT NULL DEFAULT 'Excel',
  `AttachmentFileName` VARCHAR(255) NULL,
  `RowCount` INT NOT NULL DEFAULT 0,
  `Status` VARCHAR(30) NOT NULL,                                   -- Sent | Failed | SkippedEmpty
  `ErrorMessage` TEXT NULL,
  `ExecutedUtc` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  INDEX `idx_bc_sched_logs_sched` (`ScheduleId`, `ExecutedUtc`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
