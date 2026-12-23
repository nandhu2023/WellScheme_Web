/*
SQLyog Ultimate v13.1.1 (64 bit)
MySQL - 10.4.32-MariaDB : Database - testscheme
*********************************************************************
*/

/*!40101 SET NAMES utf8 */;

/*!40101 SET SQL_MODE=''*/;

/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
CREATE DATABASE /*!32312 IF NOT EXISTS*/`testscheme` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci */;

USE `testscheme`;

/*Table structure for table `account_applicantdetails` */

DROP TABLE IF EXISTS `account_applicantdetails`;

CREATE TABLE `account_applicantdetails` (
  `ApplicantId` int(11) NOT NULL AUTO_INCREMENT,
  `MobileNumber` text DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`ApplicantId`)
) ENGINE=InnoDB AUTO_INCREMENT=12965 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `account_logindetails` */

DROP TABLE IF EXISTS `account_logindetails`;

CREATE TABLE `account_logindetails` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `UserId` int(11) NOT NULL,
  `UserName` text NOT NULL,
  `Password` text NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=243 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `account_logintracker` */

DROP TABLE IF EXISTS `account_logintracker`;

CREATE TABLE `account_logintracker` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `UserId` int(11) NOT NULL,
  `LoginTime` datetime NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=46534 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `account_user_subtable_code` */

DROP TABLE IF EXISTS `account_user_subtable_code`;

CREATE TABLE `account_user_subtable_code` (
  `SubTable` text NOT NULL,
  `Code` varchar(50) NOT NULL,
  PRIMARY KEY (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `account_user_subtable_value` */

DROP TABLE IF EXISTS `account_user_subtable_value`;

CREATE TABLE `account_user_subtable_value` (
  `UserId` int(11) NOT NULL,
  `Code` text NOT NULL,
  `Value` int(11) NOT NULL,
  KEY `idx_userid_code` (`UserId`,`Code`(100)),
  KEY `idx_value` (`Value`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `account_userdetails` */

DROP TABLE IF EXISTS `account_userdetails`;

CREATE TABLE `account_userdetails` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `FirstName` text NOT NULL,
  `LastName` text NOT NULL,
  `Email` text NOT NULL,
  `PhoneNumber` text NOT NULL,
  `DistrictsIds` text NOT NULL,
  `SchemesIds` text NOT NULL,
  `BankIds` text NOT NULL,
  `BranchIds` text NOT NULL,
  `RoleId` int(11) NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `IsSuperAdmin` bit(1) NOT NULL DEFAULT b'0',
  `JobTitle` varchar(250) DEFAULT NULL,
  `ForgotPasswordOTP` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_roleid` (`RoleId`),
  KEY `idx_deletedby` (`Deletedby`)
) ENGINE=InnoDB AUTO_INCREMENT=243 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `audit_loan_applicationpaymenthistory` */

DROP TABLE IF EXISTS `audit_loan_applicationpaymenthistory`;

CREATE TABLE `audit_loan_applicationpaymenthistory` (
  `Id` int(11) NOT NULL,
  `LoanPaymentMasterId` int(11) DEFAULT NULL,
  `TotalPaymentPayable` decimal(10,2) DEFAULT NULL,
  `ToatalPaid` decimal(10,2) DEFAULT NULL,
  `BalanceAmount` decimal(10,2) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `LoanEMI` decimal(18,2) DEFAULT NULL,
  `PreviousDue` decimal(18,2) DEFAULT NULL,
  `Penalty` decimal(18,2) DEFAULT NULL,
  `PaymentStatus` text DEFAULT NULL,
  `IsPrepayment` bit(1) DEFAULT NULL,
  `PaymentMadeDate` datetime DEFAULT NULL,
  `Document_Saved_FileName` text DEFAULT NULL,
  `Document_Original_FileName` text DEFAULT NULL,
  `Document_FileExtention` text DEFAULT NULL,
  `DDNumber` text DEFAULT NULL,
  `PaymentType` text DEFAULT NULL,
  `TransactionType` varchar(20) DEFAULT NULL,
  `PreviousEmiDues` decimal(18,2) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `audit_loan_applicationpaymentmaster` */

DROP TABLE IF EXISTS `audit_loan_applicationpaymentmaster`;

CREATE TABLE `audit_loan_applicationpaymentmaster` (
  `Id` int(11) NOT NULL,
  `MasterId` int(11) DEFAULT NULL,
  `RunningNumber` int(11) DEFAULT NULL,
  `Prefix` text DEFAULT NULL,
  `Suffix` text DEFAULT NULL,
  `LoanNumber` text DEFAULT NULL,
  `LoanSanctionedAmount` decimal(10,2) DEFAULT NULL,
  `SubsidyAmount` decimal(10,2) DEFAULT NULL,
  `LoanAmount` decimal(10,2) DEFAULT NULL,
  `InterestPercentage` decimal(10,2) DEFAULT NULL,
  `LoanTenureMax` int(11) DEFAULT NULL,
  `LoanPaymentTenureChosen` int(11) DEFAULT NULL,
  `EMIStartsFrom` datetime DEFAULT NULL,
  `LoanScheduledType` text DEFAULT NULL,
  `EMIAmount` decimal(10,2) DEFAULT NULL,
  `TotalPaymentPayable` decimal(10,2) DEFAULT NULL,
  `ToatalPaid` decimal(10,2) DEFAULT NULL,
  `BalanceAmount` decimal(10,2) DEFAULT NULL,
  `EMIClosedDate` datetime DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `TotalInterestAmount` decimal(18,2) DEFAULT NULL,
  `SubsidyPercentage` decimal(18,2) DEFAULT NULL,
  `PenaltyPercentage` decimal(18,2) DEFAULT NULL,
  `PenaltyAmount` decimal(18,2) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `branch_address` */

DROP TABLE IF EXISTS `branch_address`;

CREATE TABLE `branch_address` (
  `bankId` int(11) DEFAULT NULL,
  `branchName` varchar(500) DEFAULT NULL,
  `ifscCode` varchar(150) DEFAULT NULL,
  `districtId` int(11) DEFAULT NULL,
  `address` varchar(500) DEFAULT NULL,
  `email` varchar(200) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `caste_list` */

DROP TABLE IF EXISTS `caste_list`;

CREATE TABLE `caste_list` (
  `id` int(11) NOT NULL,
  `community` varchar(155) NOT NULL,
  `caste_id` int(11) NOT NULL DEFAULT 0,
  `caste` varchar(155) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `config_general` */

DROP TABLE IF EXISTS `config_general`;

CREATE TABLE `config_general` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `ConfigKey` text DEFAULT NULL,
  `ConfigValue` text DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `config_help_document` */

DROP TABLE IF EXISTS `config_help_document`;

CREATE TABLE `config_help_document` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `DocType` varchar(100) DEFAULT NULL,
  `DocTypeId` int(11) DEFAULT NULL,
  `FileType` varchar(100) DEFAULT NULL,
  `DocName` varchar(450) DEFAULT NULL,
  `DocMainType` varchar(450) DEFAULT NULL,
  `OriginalFileName` varchar(450) DEFAULT NULL,
  `SavedFileName` varchar(450) DEFAULT NULL,
  `SavedLocation` varchar(450) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `config_rolemaster` */

DROP TABLE IF EXISTS `config_rolemaster`;

CREATE TABLE `config_rolemaster` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `RoleName` text NOT NULL,
  `RoleCode` text NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `config_scheme_detail_master` */

DROP TABLE IF EXISTS `config_scheme_detail_master`;

CREATE TABLE `config_scheme_detail_master` (
  `SchemeDetailId` int(11) NOT NULL AUTO_INCREMENT,
  `GroupCode` varchar(50) DEFAULT NULL,
  `SchemeCode` varchar(50) DEFAULT NULL,
  `KeyFeature` varchar(350) DEFAULT NULL,
  `AmountAvail` varchar(350) DEFAULT NULL,
  `Subsidy` varchar(350) DEFAULT NULL,
  `Interest` varchar(350) DEFAULT NULL,
  `PaybackPeriod` varchar(350) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`SchemeDetailId`)
) ENGINE=InnoDB AUTO_INCREMENT=41 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `config_scheme_group_master` */

DROP TABLE IF EXISTS `config_scheme_group_master`;

CREATE TABLE `config_scheme_group_master` (
  `GroupId` int(11) NOT NULL AUTO_INCREMENT,
  `GroupCode` varchar(50) DEFAULT NULL,
  `GroupName` varchar(350) DEFAULT NULL,
  `GroupNameTamil` varchar(350) DEFAULT NULL,
  `IconName` varchar(350) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `Detail` varchar(2500) DEFAULT NULL,
  `Benefit` varchar(5000) DEFAULT NULL,
  `DetailTamil` text DEFAULT NULL,
  `BenefitTamil` text DEFAULT NULL,
  `Eligibility` text DEFAULT NULL,
  `EligibilityTamil` text DEFAULT NULL,
  `Documents` text DEFAULT NULL,
  `DocumentsTamil` text DEFAULT NULL,
  PRIMARY KEY (`GroupId`)
) ENGINE=InnoDB AUTO_INCREMENT=20 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `config_scheme_subsidy_configuration` */

DROP TABLE IF EXISTS `config_scheme_subsidy_configuration`;

CREATE TABLE `config_scheme_subsidy_configuration` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) NOT NULL,
  `CommunityId` int(11) NOT NULL,
  `SubsidyCost` decimal(18,2) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `UpdatedBy` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `SubsidyPercentage` decimal(18,2) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=78 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `config_schememaster` */

DROP TABLE IF EXISTS `config_schememaster`;

CREATE TABLE `config_schememaster` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeName` text NOT NULL,
  `SchemeCode` text NOT NULL,
  `SchemesLimitPerYear` int(11) NOT NULL DEFAULT 0,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `SchemeName_Ta` text DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=43 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `config_schemestatusmapping` */

DROP TABLE IF EXISTS `config_schemestatusmapping`;

CREATE TABLE `config_schemestatusmapping` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) NOT NULL,
  `StatusId` int(11) NOT NULL,
  `SortOrder` int(11) NOT NULL,
  `IsApprovalStatus` bit(1) NOT NULL DEFAULT b'0',
  `CanReject` bit(1) NOT NULL DEFAULT b'0',
  `IsChildStatus` bit(1) NOT NULL DEFAULT b'0',
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=738 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `config_statusgroup` */

DROP TABLE IF EXISTS `config_statusgroup`;

CREATE TABLE `config_statusgroup` (
  `StatusCode` varchar(50) NOT NULL,
  `BucketCode` varchar(30) NOT NULL,
  `BucketName` varchar(100) NOT NULL,
  `SortOrder` int(11) NOT NULL DEFAULT 0,
  PRIMARY KEY (`StatusCode`),
  KEY `IX_CSG_Bucket` (`BucketCode`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `config_statusmaster` */

DROP TABLE IF EXISTS `config_statusmaster`;

CREATE TABLE `config_statusmaster` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `StatusName` text NOT NULL,
  `StatusCode` text NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `StatusNameTa` text DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_statuscode` (`StatusCode`(768))
) ENGINE=InnoDB AUTO_INCREMENT=36 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `eseva_request_log` */

DROP TABLE IF EXISTS `eseva_request_log`;

CREATE TABLE `eseva_request_log` (
  `LogId` int(11) NOT NULL AUTO_INCREMENT,
  `ApplicationReferenceNo` varchar(50) DEFAULT NULL,
  `OprCode` varchar(100) DEFAULT NULL,
  `PayMode` varchar(50) DEFAULT NULL,
  `TYPE` varchar(50) DEFAULT NULL,
  `UserCharge` varchar(50) DEFAULT NULL,
  `PaidAmount` varchar(50) DEFAULT NULL,
  `TRANNO` varchar(100) DEFAULT NULL,
  `UserId` varchar(100) DEFAULT NULL,
  `RequestBody` text DEFAULT NULL,
  `RequestDate` datetime NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`LogId`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `esevairefstore` */

DROP TABLE IF EXISTS `esevairefstore`;

CREATE TABLE `esevairefstore` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `UserId` varchar(200) DEFAULT NULL,
  `Password` varchar(200) DEFAULT NULL,
  `OprCode` varchar(200) DEFAULT NULL,
  `UniqueId` varchar(200) DEFAULT NULL,
  `REQID` varchar(200) DEFAULT NULL,
  `ServiceID` varchar(200) DEFAULT NULL,
  `DepartmentID` varchar(200) DEFAULT NULL,
  `CentreCode` varchar(200) DEFAULT NULL,
  `CentreType` varchar(200) DEFAULT NULL,
  `Checksum` varchar(200) DEFAULT NULL,
  `FunctionType` varchar(200) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT current_timestamp(),
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=44 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `export_dump` */

DROP TABLE IF EXISTS `export_dump`;

CREATE TABLE `export_dump` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SavedFileName` varchar(500) DEFAULT NULL,
  `OriginalFileName` varchar(500) DEFAULT NULL,
  `ReportType` varchar(500) DEFAULT NULL,
  `Status` varchar(50) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=31 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `fine_student` */

DROP TABLE IF EXISTS `fine_student`;

CREATE TABLE `fine_student` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `app_id` varchar(155) NOT NULL,
  `ack_no` text NOT NULL,
  `community` varchar(155) NOT NULL,
  `caste` varchar(155) NOT NULL,
  `salutation` varchar(155) NOT NULL,
  `first_name` varchar(155) NOT NULL,
  `last_name` varchar(155) NOT NULL,
  `full_name` varchar(155) NOT NULL,
  `dateofbirth` varchar(155) NOT NULL,
  `age` int(11) NOT NULL DEFAULT 0,
  `gender` varchar(155) NOT NULL,
  `email` varchar(155) NOT NULL,
  `permanent_address` text NOT NULL,
  `permanent_present` text NOT NULL,
  `present_address` text NOT NULL,
  `district` varchar(155) NOT NULL,
  `aadhaar_number` varchar(155) NOT NULL,
  `community_number` varchar(155) NOT NULL,
  `phone` varchar(155) NOT NULL,
  `altphone` varchar(155) NOT NULL,
  `education_qualification` varchar(155) NOT NULL,
  `edu_course_name` varchar(155) NOT NULL,
  `edu_branch_name` varchar(155) NOT NULL,
  `other_degree_name` varchar(155) NOT NULL,
  `other_course_name` varchar(155) NOT NULL,
  `ca_other_course_name` varchar(155) NOT NULL,
  `ca_branch_name` varchar(155) NOT NULL,
  `ca_other_branch_name` varchar(155) NOT NULL,
  `aggregate_ten` int(11) NOT NULL,
  `aggregate_hsc` int(11) NOT NULL,
  `aggregate_degree` int(11) NOT NULL,
  `current_academic` varchar(155) NOT NULL,
  `current_course` varchar(155) NOT NULL,
  `semester_name` varchar(155) NOT NULL,
  `arrear_status` varchar(155) NOT NULL,
  `year_of_passing_2` varchar(155) NOT NULL,
  `year_of_passing` varchar(155) NOT NULL,
  `course_1` varchar(155) NOT NULL,
  `course_2` varchar(155) NOT NULL,
  `university_name` varchar(155) NOT NULL,
  `college_name` varchar(155) NOT NULL,
  `college_city` varchar(155) NOT NULL,
  `college_district` varchar(155) NOT NULL,
  `ojt_centre1` varchar(155) NOT NULL,
  `ojt_centre2` varchar(155) NOT NULL,
  `photo` varchar(155) NOT NULL,
  `community_photo` varchar(155) NOT NULL,
  `degree_photo` varchar(155) NOT NULL,
  `a_date` varchar(155) NOT NULL,
  `a_year` varchar(155) NOT NULL,
  `status` int(11) NOT NULL DEFAULT 0,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

/*Table structure for table `ftps_configuration` */

DROP TABLE IF EXISTS `ftps_configuration`;

CREATE TABLE `ftps_configuration` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `HorsePower` int(11) NOT NULL,
  `Subsidy` float NOT NULL,
  `BeneficiaryContribution` float NOT NULL,
  `TotalAmount` float NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `UpdatedBy` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `DeletedBy` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `infographics` */

DROP TABLE IF EXISTS `infographics`;

CREATE TABLE `infographics` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `NodeName` varchar(400) DEFAULT NULL,
  `ParentNodeId` int(11) DEFAULT NULL,
  `IsLeaf` tinyint(1) DEFAULT NULL,
  `Schemes` text DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `UpdatedBy` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `IsFromGroup` tinyint(1) DEFAULT NULL,
  `GroupId` int(11) DEFAULT NULL,
  `IsParentasLeaf` tinyint(1) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=29 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `loan_applicationpaymenthistory` */

DROP TABLE IF EXISTS `loan_applicationpaymenthistory`;

CREATE TABLE `loan_applicationpaymenthistory` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `LoanPaymentMasterId` int(11) DEFAULT NULL,
  `TotalPaymentPayable` decimal(10,2) DEFAULT NULL,
  `ToatalPaid` decimal(10,2) DEFAULT NULL,
  `BalanceAmount` decimal(10,2) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `LoanEMI` decimal(18,2) DEFAULT NULL,
  `PreviousDue` decimal(18,2) DEFAULT NULL,
  `Penalty` decimal(18,2) DEFAULT NULL,
  `PaymentStatus` text DEFAULT NULL,
  `IsPrepayment` bit(1) DEFAULT NULL,
  `PaymentMadeDate` datetime DEFAULT NULL,
  `Document_Saved_FileName` text DEFAULT NULL,
  `Document_Original_FileName` text DEFAULT NULL,
  `Document_FileExtention` text DEFAULT NULL,
  `DDNumber` text DEFAULT NULL,
  `PaymentType` text DEFAULT NULL,
  `TransactionType` varchar(20) DEFAULT NULL,
  `PreviousEmiDues` decimal(18,2) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `loan_applicationpaymentmaster` */

DROP TABLE IF EXISTS `loan_applicationpaymentmaster`;

CREATE TABLE `loan_applicationpaymentmaster` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `RunningNumber` int(11) DEFAULT NULL,
  `Prefix` text DEFAULT NULL,
  `Suffix` text DEFAULT NULL,
  `LoanNumber` text DEFAULT NULL,
  `LoanSanctionedAmount` decimal(10,2) DEFAULT NULL,
  `SubsidyAmount` decimal(10,2) DEFAULT NULL,
  `LoanAmount` decimal(10,2) DEFAULT NULL,
  `InterestPercentage` decimal(10,2) DEFAULT NULL,
  `LoanTenureMax` int(11) DEFAULT NULL,
  `LoanPaymentTenureChosen` int(11) DEFAULT NULL,
  `EMIStartsFrom` datetime DEFAULT NULL,
  `LoanScheduledType` text DEFAULT NULL,
  `EMIAmount` decimal(10,2) DEFAULT NULL,
  `TotalPaymentPayable` decimal(10,2) DEFAULT NULL,
  `ToatalPaid` decimal(10,2) DEFAULT NULL,
  `BalanceAmount` decimal(10,2) DEFAULT NULL,
  `EMIClosedDate` datetime DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `TotalInterestAmount` decimal(18,2) DEFAULT NULL,
  `SubsidyPercentage` decimal(18,2) DEFAULT NULL,
  `PenaltyPercentage` decimal(18,2) DEFAULT NULL,
  `PenaltyAmount` decimal(18,2) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `loan_applicationpaymentmaster_history` */

DROP TABLE IF EXISTS `loan_applicationpaymentmaster_history`;

CREATE TABLE `loan_applicationpaymentmaster_history` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `LoanPaymentMasterId` int(11) DEFAULT NULL,
  `MasterId` int(11) DEFAULT NULL,
  `RunningNumber` int(11) DEFAULT NULL,
  `Prefix` text DEFAULT NULL,
  `Suffix` text DEFAULT NULL,
  `LoanNumber` text DEFAULT NULL,
  `LoanSanctionedAmount` decimal(10,2) DEFAULT NULL,
  `SubsidyAmount` decimal(10,2) DEFAULT NULL,
  `LoanAmount` decimal(10,2) DEFAULT NULL,
  `InterestPercentage` decimal(10,2) DEFAULT NULL,
  `LoanTenureMax` int(11) DEFAULT NULL,
  `LoanPaymentTenureChosen` int(11) DEFAULT NULL,
  `EMIStartsFrom` datetime DEFAULT NULL,
  `LoanScheduledType` text DEFAULT NULL,
  `EMIAmount` decimal(10,2) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `SubsidyPercentage` decimal(18,2) DEFAULT NULL,
  `PenaltyPercentage` decimal(18,2) DEFAULT NULL,
  `PenaltyAmount` decimal(18,2) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `loan_calculationconfiginrange` */

DROP TABLE IF EXISTS `loan_calculationconfiginrange`;

CREATE TABLE `loan_calculationconfiginrange` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `LoanCalculationConfigurationId` int(11) DEFAULT NULL,
  `LoanAmountRangeFrom` decimal(10,2) DEFAULT NULL,
  `LoanAmountRangeTo` decimal(10,2) DEFAULT NULL,
  `SubsidyPercentage` decimal(10,2) DEFAULT NULL,
  `SubsidyAmount` decimal(10,2) DEFAULT NULL,
  `SubsidyFinalAmount` decimal(10,2) DEFAULT NULL,
  `LoanInterestSCA` decimal(10,2) DEFAULT NULL,
  `LoanInterestBeneficiary` decimal(10,2) DEFAULT NULL,
  `LoanMaxDuration` int(11) DEFAULT NULL,
  `PaymentInterval` text DEFAULT NULL,
  `PenaltyPercentage` decimal(10,2) DEFAULT NULL,
  `PenaltyAmount` decimal(10,2) DEFAULT NULL,
  `PenaltyFinalAmount` decimal(10,2) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `Gender` varchar(20) DEFAULT NULL,
  `LoanMaxApprovalPercentage` decimal(18,2) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=36 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `loan_calculationconfiguration` */

DROP TABLE IF EXISTS `loan_calculationconfiguration`;

CREATE TABLE `loan_calculationconfiguration` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) DEFAULT NULL,
  `CommunityId` int(11) DEFAULT NULL,
  `ValidFrom` datetime DEFAULT NULL,
  `ValidTo` datetime DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=32 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `loan_paymentschedules` */

DROP TABLE IF EXISTS `loan_paymentschedules`;

CREATE TABLE `loan_paymentschedules` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `paymentMasterId` int(11) NOT NULL,
  `EmiDate` datetime DEFAULT NULL,
  `principal` decimal(18,2) DEFAULT NULL,
  `interest` decimal(18,2) DEFAULT NULL,
  `total` decimal(18,2) DEFAULT NULL,
  `balance` decimal(18,2) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `logs` */

DROP TABLE IF EXISTS `logs`;

CREATE TABLE `logs` (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `Exception` text DEFAULT NULL,
  `LogLevel` text DEFAULT NULL,
  `Message` text DEFAULT NULL,
  `MessageTemplate` text DEFAULT NULL,
  `Properties` text DEFAULT NULL,
  `Timestamp` text DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=92875 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `logs_mail_sms` */

DROP TABLE IF EXISTS `logs_mail_sms`;

CREATE TABLE `logs_mail_sms` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `LogType` varchar(100) DEFAULT NULL,
  `Email` varchar(300) DEFAULT NULL,
  `UserRole` varchar(100) DEFAULT NULL,
  `MobileNumber` varchar(100) DEFAULT NULL,
  `MsgSubject` text DEFAULT NULL,
  `MsgBody` text DEFAULT NULL,
  `ApplicationId` int(11) DEFAULT NULL,
  `ApplicationFromStatus` varchar(300) DEFAULT NULL,
  `ApplicationToStatus` varchar(300) DEFAULT NULL,
  `ActionById` varchar(100) DEFAULT NULL,
  `LoggedDate` datetime DEFAULT NULL,
  `Status` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=311881 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `logs_payment` */

DROP TABLE IF EXISTS `logs_payment`;

CREATE TABLE `logs_payment` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `ResponseString` text DEFAULT NULL,
  `PaymentStatus` varchar(25) DEFAULT NULL,
  `ApplicantId` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_approval_comments` */

DROP TABLE IF EXISTS `master_approval_comments`;

CREATE TABLE `master_approval_comments` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `SchemeId` int(11) DEFAULT NULL,
  `Status` varchar(500) DEFAULT NULL,
  `ApprovalComment` varchar(2000) DEFAULT NULL,
  `StatusCodeFrom` varchar(500) DEFAULT NULL,
  `StatusCodeTo` varchar(50) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Reason` text DEFAULT NULL,
  `SavedFileName` text DEFAULT NULL,
  `OriginalFileName` text DEFAULT NULL,
  `FileType` text DEFAULT NULL,
  `ValidationGuid` text DEFAULT NULL,
  `IsBulkApproval` bit(1) DEFAULT b'0',
  PRIMARY KEY (`Id`),
  KEY `idx_master_approval_comments_masterid` (`MasterId`)
) ENGINE=InnoDB AUTO_INCREMENT=50361 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_configuration_bank` */

DROP TABLE IF EXISTS `master_configuration_bank`;

CREATE TABLE `master_configuration_bank` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `BankId` int(11) DEFAULT NULL,
  `BranchId` int(11) DEFAULT NULL,
  `IFSC` varchar(100) DEFAULT NULL,
  `Address` varchar(300) DEFAULT NULL,
  `AddressTa` text DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `DistrictId` int(11) DEFAULT NULL,
  `email` varchar(150) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=10202 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_configuration_category` */

DROP TABLE IF EXISTS `master_configuration_category`;

CREATE TABLE `master_configuration_category` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `Category` text NOT NULL,
  `IsVisible` bit(1) NOT NULL,
  `IsChild` bit(1) NOT NULL,
  `ParentId` int(11) NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `Category_Ta` text DEFAULT NULL,
  `IsDependent` bit(1) NOT NULL DEFAULT b'0',
  `CategoryCode` text DEFAULT NULL,
  `IsGeneralCategory` bit(1) NOT NULL DEFAULT b'1',
  `HasCode` bit(1) NOT NULL DEFAULT b'0',
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=28 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_configuration_dependent_values` */

DROP TABLE IF EXISTS `master_configuration_dependent_values`;

CREATE TABLE `master_configuration_dependent_values` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `CategoryId` int(11) NOT NULL,
  `ConfigurationId` int(11) NOT NULL,
  `IsGeneral` bit(1) NOT NULL,
  `SchemeId` int(11) NOT NULL,
  `Value` text NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `Value_Ta` text DEFAULT NULL,
  `Code` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=67210 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_configuration_document` */

DROP TABLE IF EXISTS `master_configuration_document`;

CREATE TABLE `master_configuration_document` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) NOT NULL,
  `DocumentGroup` text NOT NULL,
  `DocumentCategory` int(11) NOT NULL,
  `IsRequired` bit(1) NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=381 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_configuration_values` */

DROP TABLE IF EXISTS `master_configuration_values`;

CREATE TABLE `master_configuration_values` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `CategoryId` int(11) NOT NULL,
  `Value` text NOT NULL,
  `IsGeneral` bit(1) NOT NULL,
  `SchemeId` int(11) NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `Value_Ta` text NOT NULL,
  `Code` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_master_configuration_values_documentcategoryid_documentid` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=530 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_document_mapping` */

DROP TABLE IF EXISTS `master_document_mapping`;

CREATE TABLE `master_document_mapping` (
  `DocumentCategory` int(11) NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `AcceptedDocument` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_role` */

DROP TABLE IF EXISTS `master_role`;

CREATE TABLE `master_role` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `RoleName` text NOT NULL,
  `RoleNameTa` text NOT NULL,
  `RoleCode` text NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_rolecode` (`RoleCode`(768))
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_roleprivileages` */

DROP TABLE IF EXISTS `master_roleprivileages`;

CREATE TABLE `master_roleprivileages` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `RoleId` int(11) NOT NULL,
  `CanCreate` bit(1) NOT NULL,
  `CanUpdate` bit(1) NOT NULL,
  `CanView` bit(1) NOT NULL,
  `CanDelete` bit(1) NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `StatusId` int(11) DEFAULT NULL,
  `SchemeId` int(11) DEFAULT NULL,
  `CanApprove` bit(1) NOT NULL DEFAULT b'0',
  `CanGetMail` bit(1) DEFAULT NULL,
  `CanGetSMS` bit(1) DEFAULT NULL,
  `CanMakePayment` bit(1) DEFAULT NULL,
  `CanReturn` bit(1) DEFAULT NULL,
  `CanViewForm3` bit(1) DEFAULT b'0',
  `CanEditForm3` bit(1) DEFAULT b'0',
  `CanViewUtilisationCertificate` bit(1) DEFAULT b'0',
  `CanEditUtilisationCertificate` bit(1) DEFAULT b'0',
  PRIMARY KEY (`Id`),
  KEY `idx_schemeid_statusid` (`SchemeId`,`StatusId`),
  KEY `idx_roleid` (`RoleId`),
  KEY `idx_cangetmail_sms` (`CanGetMail`,`CanGetSMS`)
) ENGINE=InnoDB AUTO_INCREMENT=11216 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_schemeconfiguration` */

DROP TABLE IF EXISTS `master_schemeconfiguration`;

CREATE TABLE `master_schemeconfiguration` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) NOT NULL,
  `IsAlreadyAvailed` text NOT NULL,
  `RefNo` text NOT NULL,
  `IsSanitaryWorkerScheme` text NOT NULL,
  `MinimumAge` int(11) NOT NULL,
  `MaximumAge` int(11) NOT NULL,
  `MinimumNoOfMembers` int(11) NOT NULL,
  `MaximumNoOfMembers` int(11) NOT NULL,
  `FinancialYearFrom` datetime NOT NULL,
  `FinancialYearTo` datetime NOT NULL,
  `OverAllLimit` decimal(10,0) NOT NULL,
  `YearlyLimit` decimal(10,0) NOT NULL,
  `SubsidyLimit` decimal(10,0) NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `Casteids` text DEFAULT NULL,
  `Relgionids` text DEFAULT NULL,
  `Genderids` text DEFAULT NULL,
  `Districtids` text DEFAULT NULL,
  `SubsidyPerScheme` decimal(18,2) DEFAULT NULL,
  `IsAutoKickOffLoan` bit(1) DEFAULT NULL,
  `LoanStartsStatus` int(11) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=42 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_schemedistrictwiselimit` */

DROP TABLE IF EXISTS `master_schemedistrictwiselimit`;

CREATE TABLE `master_schemedistrictwiselimit` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) NOT NULL,
  `Limit` decimal(10,0) NOT NULL,
  `DistrictID` int(11) NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=1586 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `master_status` */

DROP TABLE IF EXISTS `master_status`;

CREATE TABLE `master_status` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) NOT NULL,
  `StatusCode` text NOT NULL,
  `StatusStatus` text NOT NULL,
  `StatusStatusTa` text NOT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `report_app_info` */

DROP TABLE IF EXISTS `report_app_info`;

CREATE TABLE `report_app_info` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `MASTERID` int(11) DEFAULT NULL,
  `SchemeId` int(11) DEFAULT NULL,
  `SchemeCode` text DEFAULT NULL,
  `SchemeName` text DEFAULT NULL,
  `TemporaryNumber` text DEFAULT NULL,
  `ApplicationNumber` text DEFAULT NULL,
  `StatusName` text DEFAULT NULL,
  `StatusCode` text DEFAULT NULL,
  `Gen_FirstName` text DEFAULT NULL,
  `Gen_LastName` text DEFAULT NULL,
  `GEN_FATHERSNAME` text DEFAULT NULL,
  `Gen_Caste` text DEFAULT NULL,
  `Gen_SubCaste` text DEFAULT NULL,
  `Gen_Mobile` text DEFAULT NULL,
  `Gen_AlternateMobile` text DEFAULT NULL,
  `Gen_EmalId` text DEFAULT NULL,
  `Gen_EducationalQualification` text DEFAULT NULL,
  `Gen_EducationIds` text DEFAULT NULL,
  `Gen_DifferentialAbilityIds` text DEFAULT NULL,
  `Gen_IsMemberInSGH` text DEFAULT NULL,
  `Gen_DistrictId` text DEFAULT NULL,
  `Gen_TalukId` text DEFAULT NULL,
  `Gen_Village` text DEFAULT NULL,
  `Gen_Street1` text DEFAULT NULL,
  `Gen_Street2` text DEFAULT NULL,
  `Gen_Pincode` text DEFAULT NULL,
  `Gen_LocationId` text DEFAULT NULL,
  `Gen_BlockId` text DEFAULT NULL,
  `Gen_VillagePanchayatId` text DEFAULT NULL,
  `Gen_WardId` text DEFAULT NULL,
  `Gen_AssemblyConstitutionId` text DEFAULT NULL,
  `Gen_AadharNumber` text DEFAULT NULL,
  `Gen_FamilyCardNumber` text DEFAULT NULL,
  `Gen_VoterId` text DEFAULT NULL,
  `Gen_Occupation` text DEFAULT NULL,
  `Gen_AnnualIncome` text DEFAULT NULL,
  `Gen_MunicipalityId` text DEFAULT NULL,
  `Gen_TownPanchayatId` text DEFAULT NULL,
  `Gen_Gender` text DEFAULT NULL,
  `Gen_Religion` text DEFAULT NULL,
  `Gen_IsSanitaryworker` text DEFAULT NULL,
  `Gen_IsAvailedAnyAssistance` text DEFAULT NULL,
  `Gen_RefNo` text DEFAULT NULL,
  `Gen_Age` text DEFAULT NULL,
  `Gen_DateofBirth` text DEFAULT NULL,
  `Gen_NoOfMembersinSHG` text DEFAULT NULL,
  `Gen_Present_DistrictId` text DEFAULT NULL,
  `Gen_Present_TalukId` text DEFAULT NULL,
  `Gen_Present_Village` text DEFAULT NULL,
  `Gen_Present_Street1` text DEFAULT NULL,
  `Gen_Present_Street2` text DEFAULT NULL,
  `Gen_Present_Pincode` text DEFAULT NULL,
  `Gen_SameAsPermenentAddress` text DEFAULT NULL,
  `Gen_PANNumber` text DEFAULT NULL,
  `Gen_ParliamentaryConstitutionId` text DEFAULT NULL,
  `Gen_CorporationId` text DEFAULT NULL,
  `Gen_MakkaludanMudhalvar` text DEFAULT NULL,
  `Gen_LocalBody` text DEFAULT NULL,
  `Cost_Finance_PromotorsCost` text DEFAULT NULL,
  `Cost_Finance_Loan` text DEFAULT NULL,
  `Cost_Finance_Total` text DEFAULT NULL,
  `Cost_BankId` text DEFAULT NULL,
  `Cost_BranchId` text DEFAULT NULL,
  `Cost_IFSC` text DEFAULT NULL,
  `Cost_ProjectOrQuotationAmount` text DEFAULT NULL,
  `Cost_Date` text DEFAULT NULL,
  `Cost_Authority` text DEFAULT NULL,
  `Cost_BranchAddress` text DEFAULT NULL,
  `Cost_CompanyName` text DEFAULT NULL,
  `Cost_CompanyGST` text DEFAULT NULL,
  `Cost_Amount` text DEFAULT NULL,
  `Cost_SubsidyAmount` text DEFAULT NULL,
  `Cost_SubsidyPerScheme` text DEFAULT NULL,
  `Cost_NSDFC` text DEFAULT NULL,
  `Cost_NSTFDC` text DEFAULT NULL,
  `Cost_TINNo` text DEFAULT NULL,
  `Cost_SalesRevenue` text DEFAULT NULL,
  `Cost_ExpenditureForNormalYearOfOpre` text DEFAULT NULL,
  `Cost_SkillRequirement` text DEFAULT NULL,
  `Cost_RawMaterialRequirment` text DEFAULT NULL,
  `Cost_PowerRequirment` text DEFAULT NULL,
  `Cost_AccountNumber` text DEFAULT NULL,
  `Trade_TradeId` text DEFAULT NULL,
  `Trade_DomainId` text DEFAULT NULL,
  `Trade_SubDomainId` text DEFAULT NULL,
  `Trade_SubDomainOthers` text DEFAULT NULL,
  `Trade_ActivityId` text DEFAULT NULL,
  `Trade_ActivityOthers` text DEFAULT NULL,
  `Trade_ProjectCost` text DEFAULT NULL,
  `Trade_CostOfLandBuildingRawMaterial` text DEFAULT NULL,
  `CostOfMachinery` text DEFAULT NULL,
  `Trade_MiscellaneousCost` text DEFAULT NULL,
  `Trade_WorkingCapital` text DEFAULT NULL,
  `Trade_Total` text DEFAULT NULL,
  `TradeLocation_DistrictId` text DEFAULT NULL,
  `Trade_TradeLocation_TalukId` text DEFAULT NULL,
  `Trade_TradeLocation_Village` text DEFAULT NULL,
  `Trade_TradeLocation_Street1` text DEFAULT NULL,
  `Trade_TradeLocation_Street2` text DEFAULT NULL,
  `Trade_TradeLocation_Pincode` text DEFAULT NULL,
  `Trade_SkillRequirement` text DEFAULT NULL,
  `Trade_IsTrainedUnderNSKFDC` text DEFAULT NULL,
  `Trade_BeneficiaryCategory` text DEFAULT NULL,
  `Trade_MSIdNo` text DEFAULT NULL,
  `Trade_RelationWithSafaiKaramachari` text DEFAULT NULL,
  `Trade_PreviousNSKFDCLoanDetails` text DEFAULT NULL,
  `Trade_PreviousNSKFDCLoanAvailedFor` text DEFAULT NULL,
  `Trade_PreviousNSKFDCLoanTradeAndYear` text DEFAULT NULL,
  `Trade_PreviousNSKFDCLoanAmount` text DEFAULT NULL,
  `Trade_NameOfTheOrganizationApplicantWorking` text DEFAULT NULL,
  `Trade_WorkingOrganizationAddress` text DEFAULT NULL,
  `Trade_IsPriorExperienceInRelevantField` text DEFAULT NULL,
  `Trade_CostofFixedAssets` text DEFAULT NULL,
  `Land_DetailsOfLandOwner` text DEFAULT NULL,
  `Land_Taluk` text DEFAULT NULL,
  `Land_Village` text DEFAULT NULL,
  `Land_SurveyNumber` text DEFAULT NULL,
  `Land_Extend` text DEFAULT NULL,
  `Land_DetailsOfDevelopmentActivities` text DEFAULT NULL,
  `Land_OwnerName` text DEFAULT NULL,
  `Land_Street1` text DEFAULT NULL,
  `Land_Street2` text DEFAULT NULL,
  `Land_VillageOrCity` text DEFAULT NULL,
  `Land_OwnerVillage` text DEFAULT NULL,
  `Land_OwnerSurveyNumber` text DEFAULT NULL,
  `Land_OwnerDistrict` text DEFAULT NULL,
  `Land_OwnerTaluk` text DEFAULT NULL,
  `Land_Pincode` text DEFAULT NULL,
  `Land_ProjectCost` text DEFAULT NULL,
  `Land_ClassificationOfLand` text DEFAULT NULL,
  `Power_SurveyNumber` text DEFAULT NULL,
  `Power_LandPattaNo` text DEFAULT NULL,
  `Power_WellOrBoreWell` text DEFAULT NULL,
  `Power_EBRegistrationNumber` text DEFAULT NULL,
  `Power_AreaEBOfficeApplicantRegistered` text DEFAULT NULL,
  `Power_WaitingListNumber` text DEFAULT NULL,
  `Power_ConcernEBOffice` text DEFAULT NULL,
  `Power_EBLoadApplied` text DEFAULT NULL,
  `Power_NameOfTheVillageEBConnection` text DEFAULT NULL,
  `SGH_NameOftheSGH` text DEFAULT NULL,
  `SGH_NoOfMembers` text DEFAULT NULL,
  `SGH_CertificationGrade` text DEFAULT NULL,
  `SGH_DatetofIssue` text DEFAULT NULL,
  `SGH_BankAccountNumber` text DEFAULT NULL,
  `SGH_DateOFOpeningOfBankAccount` text DEFAULT NULL,
  `SGH_IsGroupReccomended` text DEFAULT NULL,
  `SGH_AcitivityforWhichFinancial` text DEFAULT NULL,
  `SGH_SkillRequirement` text DEFAULT NULL,
  `SGH_Year1` text DEFAULT NULL,
  `SGH_Year1NetProfit` text DEFAULT NULL,
  `SGH_Year2` text DEFAULT NULL,
  `SGH_Year2NetProfit` text DEFAULT NULL,
  `SGH_Year3` text DEFAULT NULL,
  `SGH_Year3NetProfit` text DEFAULT NULL,
  `FILTER_UpdatedDate` datetime DEFAULT NULL,
  `FILTER_DistrictId` int(11) DEFAULT NULL,
  `FILTER_StatusId` int(11) DEFAULT NULL,
  `FILTER_BankId` int(11) DEFAULT NULL,
  `FILTER_BranchId` int(11) DEFAULT NULL,
  `FILTER_CreatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`ID`),
  KEY `idx_report_app_info_masterid` (`MASTERID`),
  KEY `idx_report_app_info_filters` (`FILTER_DistrictId`,`SchemeId`,`FILTER_StatusId`,`FILTER_BankId`,`FILTER_BranchId`)
) ENGINE=InnoDB AUTO_INCREMENT=16619 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_callletter` */

DROP TABLE IF EXISTS `scheme_callletter`;

CREATE TABLE `scheme_callletter` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) DEFAULT NULL,
  `DistrictId` int(11) DEFAULT NULL,
  `ApplicationIds` text DEFAULT NULL,
  `MeetingDate` datetime DEFAULT NULL,
  `MeetingTimeFrom` datetime DEFAULT NULL,
  `MeetingTimeTo` datetime DEFAULT NULL,
  `Comments` text DEFAULT NULL,
  `MeetingStatus` text DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=292 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_callletter_applications` */

DROP TABLE IF EXISTS `scheme_callletter_applications`;

CREATE TABLE `scheme_callletter_applications` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `CallLetterId` int(11) DEFAULT NULL,
  `ApplicationId` int(11) DEFAULT NULL,
  `IsSent` bit(1) DEFAULT NULL,
  `IsSelected` bit(1) DEFAULT NULL,
  `IsPresent` bit(1) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=4745 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_callletter_history` */

DROP TABLE IF EXISTS `scheme_callletter_history`;

CREATE TABLE `scheme_callletter_history` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `Action` text DEFAULT NULL,
  `RecordId` int(11) DEFAULT NULL,
  `SchemeId` int(11) DEFAULT NULL,
  `DistrictId` int(11) DEFAULT NULL,
  `ApplicationIds` text DEFAULT NULL,
  `MeetingDate` datetime DEFAULT NULL,
  `MeetingTimeFrom` datetime DEFAULT NULL,
  `MeetingTimeTo` datetime DEFAULT NULL,
  `Comments` text DEFAULT NULL,
  `MeetingStatus` text DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=474 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_document_details` */

DROP TABLE IF EXISTS `scheme_document_details`;

CREATE TABLE `scheme_document_details` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `DocumentCategoryId` int(11) DEFAULT NULL,
  `DocumentId` int(11) DEFAULT NULL,
  `IsRequired` bit(1) DEFAULT NULL,
  `DocOrCertNumber` text DEFAULT NULL,
  `IssueAuthority` text DEFAULT NULL,
  `IssueDate` datetime DEFAULT NULL,
  `OriginalFileName` text DEFAULT NULL,
  `SavedFileName` text DEFAULT NULL,
  `FileType` text DEFAULT NULL,
  `DocumentName` text DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `DocumentGroup` text DEFAULT NULL,
  `MemberId` int(11) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_scheme_document_details_masterid_documentcategoryid` (`MasterId`,`DocumentCategoryId`)
) ENGINE=InnoDB AUTO_INCREMENT=104176 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_edp_costdetails` */

DROP TABLE IF EXISTS `scheme_edp_costdetails`;

CREATE TABLE `scheme_edp_costdetails` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `Finance_PromotorsCost` decimal(10,0) DEFAULT NULL,
  `Finance_Loan` decimal(10,0) DEFAULT NULL,
  `Finance_Total` decimal(10,0) DEFAULT NULL,
  `BankId` int(11) DEFAULT NULL,
  `BranchId` int(11) DEFAULT NULL,
  `IFSC` text DEFAULT NULL,
  `ProjectOrQuotationAmount` decimal(10,0) DEFAULT NULL,
  `Date` datetime DEFAULT NULL,
  `Authority` text DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `BranchAddress` text DEFAULT NULL,
  `CompanyName` text DEFAULT NULL,
  `CompanyGST` text DEFAULT NULL,
  `Amount` text DEFAULT NULL,
  `SubsidyAmount` decimal(18,2) DEFAULT NULL,
  `SubsidyPerScheme` decimal(18,2) DEFAULT NULL,
  `MarginMoneyLoan` varchar(50) DEFAULT NULL,
  `NSDFC` varchar(50) DEFAULT NULL,
  `NSTFDC` varchar(50) DEFAULT NULL,
  `TINNo` varchar(100) DEFAULT NULL,
  `SalesRevenue` varchar(50) DEFAULT NULL,
  `ExpenditureForNormalYearOfOpre` varchar(50) DEFAULT NULL,
  `SkillRequirement` varchar(200) DEFAULT NULL,
  `RawMaterialRequirment` varchar(200) DEFAULT NULL,
  `PowerRequirment` varchar(100) DEFAULT NULL,
  `NSKFDC` varchar(50) DEFAULT NULL,
  `QuotationFile_Saved_FileName` varchar(100) DEFAULT NULL,
  `QuotationFile_Original_FileName` text DEFAULT NULL,
  `QuotationFile_FileExtention` varchar(20) DEFAULT NULL,
  `AccountNumber` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_scheme_edp_costdetails_masterid` (`MasterId`)
) ENGINE=InnoDB AUTO_INCREMENT=13134 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_edu_education_document` */

DROP TABLE IF EXISTS `scheme_edu_education_document`;

CREATE TABLE `scheme_edu_education_document` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `Examination` varchar(200) DEFAULT NULL,
  `BoardOrInstitutionOrUniversity` varchar(200) DEFAULT NULL,
  `DocCertNo` varchar(200) DEFAULT NULL,
  `YearOfPassing` varchar(200) DEFAULT NULL,
  `PercentageOfMark` varchar(200) DEFAULT NULL,
  `Document_Saved_FileName` varchar(100) DEFAULT NULL,
  `Document_Original_FileName` text DEFAULT NULL,
  `Document_FileExtention` varchar(20) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_edu_loan_amount_detail` */

DROP TABLE IF EXISTS `scheme_edu_loan_amount_detail`;

CREATE TABLE `scheme_edu_loan_amount_detail` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `Particulars` varchar(150) DEFAULT NULL,
  `Actual_TuitionFees` decimal(18,2) DEFAULT NULL,
  `Actual_ExaminationFees` decimal(18,2) DEFAULT NULL,
  `Actual_BookOrStationaryOrEquipmentFees` decimal(18,2) DEFAULT NULL,
  `Actual_HostelFees` decimal(18,2) DEFAULT NULL,
  `Actual_MessFees` decimal(18,2) DEFAULT NULL,
  `Actual_OtherFees` decimal(18,2) DEFAULT NULL,
  `Required_TuitionFees` decimal(18,2) DEFAULT NULL,
  `Required_ExaminationFees` decimal(18,2) DEFAULT NULL,
  `Required_BookOrStationaryOrEquipmentFees` decimal(18,2) DEFAULT NULL,
  `Required_HostelFees` decimal(18,2) DEFAULT NULL,
  `Required_MessFees` decimal(18,2) DEFAULT NULL,
  `Required_OtherFees` decimal(18,2) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_edu_uc_details` */

DROP TABLE IF EXISTS `scheme_edu_uc_details`;

CREATE TABLE `scheme_edu_uc_details` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `Document_Saved_FileName` varchar(100) DEFAULT NULL,
  `Document_Original_FileName` text DEFAULT NULL,
  `Document_FileExtention` varchar(20) DEFAULT NULL,
  `UploadComment` text DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_form_3` */

DROP TABLE IF EXISTS `scheme_form_3`;

CREATE TABLE `scheme_form_3` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) DEFAULT NULL,
  `ApplicationId` int(11) DEFAULT NULL,
  `NameAndAddress` text DEFAULT NULL,
  `NameOfTrade` varchar(250) DEFAULT NULL,
  `TAHDCORefNumber` varchar(250) DEFAULT NULL,
  `Subsidy` decimal(18,2) DEFAULT NULL,
  `PromotorContribution` decimal(18,2) DEFAULT NULL,
  `BankLoan` decimal(18,2) DEFAULT NULL,
  `TotalUtilCost` decimal(18,2) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=2297 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_ftps_details` */

DROP TABLE IF EXISTS `scheme_ftps_details`;

CREATE TABLE `scheme_ftps_details` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) NOT NULL,
  `SurveyNumber` text DEFAULT NULL,
  `LandPattaNo` text DEFAULT NULL,
  `WellOrBoreWell` text DEFAULT NULL,
  `EBRegistrationNumber` text DEFAULT NULL,
  `AreaEBOfficeApplicantRegistered` text DEFAULT NULL,
  `WaitingListNumber` text DEFAULT NULL,
  `ConcernEBOffice` text DEFAULT NULL,
  `EBLoadApplied` text DEFAULT NULL,
  `NameOfTheVillageEBConnection` text DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=13134 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_generaldetails` */

DROP TABLE IF EXISTS `scheme_generaldetails`;

CREATE TABLE `scheme_generaldetails` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `FirstName` text DEFAULT NULL,
  `LastName` text DEFAULT NULL,
  `FathersName` text DEFAULT NULL,
  `Caste` int(11) DEFAULT NULL,
  `SubCaste` int(11) DEFAULT NULL,
  `Mobile` text DEFAULT NULL,
  `AlternateMobile` text DEFAULT NULL,
  `EmalId` text DEFAULT NULL,
  `EducationalQualification` int(11) DEFAULT NULL,
  `EducationIds` text DEFAULT NULL,
  `DepartmentName` text DEFAULT NULL,
  `DifferentialAbilityIds` text DEFAULT NULL,
  `IsMemberInSGH` text DEFAULT NULL,
  `DistrictId` int(11) DEFAULT NULL,
  `TalukId` int(11) DEFAULT NULL,
  `Village` text DEFAULT NULL,
  `Street1` text DEFAULT NULL,
  `Street2` text DEFAULT NULL,
  `Pincode` text DEFAULT NULL,
  `LocationId` text DEFAULT NULL,
  `BlockId` int(11) DEFAULT NULL,
  `VillagePanchayatId` int(11) DEFAULT NULL,
  `WardId` int(11) DEFAULT NULL,
  `AssemblyConstitutionId` int(11) DEFAULT NULL,
  `AadharNumber` text DEFAULT NULL,
  `FamilyCardNumber` text DEFAULT NULL,
  `VoterId` text DEFAULT NULL,
  `EBNo` text DEFAULT NULL,
  `Occupation` text DEFAULT NULL,
  `AnnualIncome` decimal(10,0) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `MunicipalityId` int(11) DEFAULT 0,
  `TownPanchayatId` int(11) DEFAULT 0,
  `Gender` int(11) DEFAULT NULL,
  `Religion` int(11) DEFAULT NULL,
  `IsSanitaryworker` bit(1) DEFAULT NULL,
  `IsAvailedAnyAssistance` bit(1) DEFAULT NULL,
  `RefNo` text DEFAULT NULL,
  `Age` int(11) DEFAULT NULL,
  `DateofBirth` datetime DEFAULT NULL,
  `NoOfMembersinSHG` int(11) DEFAULT NULL,
  `Present_DistrictId` int(11) DEFAULT NULL,
  `Present_TalukId` int(11) DEFAULT NULL,
  `Present_Village` text DEFAULT NULL,
  `Present_Street1` text DEFAULT NULL,
  `Present_Street2` text DEFAULT NULL,
  `Present_Pincode` text DEFAULT NULL,
  `SameAsPermenentAddress` bit(1) DEFAULT NULL,
  `PANNumber` varchar(100) DEFAULT NULL,
  `ParliamentaryConstitutionId` int(11) DEFAULT NULL,
  `CorporationId` int(11) DEFAULT NULL,
  `MakkaludanMudhalvar` varchar(100) DEFAULT NULL,
  `LocalBody` varchar(20) CHARACTER SET utf8 COLLATE utf8_general_ci DEFAULT NULL,
  `Tncwwb` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_masterid` (`MasterId`)
) ENGINE=InnoDB AUTO_INCREMENT=13134 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_interest_subsidy` */

DROP TABLE IF EXISTS `scheme_interest_subsidy`;

CREATE TABLE `scheme_interest_subsidy` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `Bank` varchar(250) DEFAULT NULL,
  `BankBranch` varchar(250) DEFAULT NULL,
  `BankIFSC` varchar(250) DEFAULT NULL,
  `BankAccountNumber` varchar(250) DEFAULT NULL,
  `LoanOutstandingPrincipalAmount` decimal(10,2) DEFAULT NULL,
  `LoanInterestPercentage` decimal(10,2) DEFAULT NULL,
  `TotalOutstandingInterestAmount` decimal(10,2) DEFAULT NULL,
  `InterestSubsidyPercentage` decimal(10,2) DEFAULT NULL,
  `FinalSubsidyAmount` decimal(10,2) DEFAULT NULL,
  `RecordStatus` varchar(250) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_lp_details` */

DROP TABLE IF EXISTS `scheme_lp_details`;

CREATE TABLE `scheme_lp_details` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) NOT NULL,
  `DetailsOfLandOwner` text DEFAULT NULL,
  `District` int(11) DEFAULT NULL,
  `Taluk` int(11) DEFAULT NULL,
  `Village` text DEFAULT NULL,
  `SurveyNumber` text DEFAULT NULL,
  `Extend` text DEFAULT NULL,
  `DetailsOfDevelopmentActivities` text DEFAULT NULL,
  `OwnerName` text DEFAULT NULL,
  `Street1` text DEFAULT NULL,
  `Street2` text DEFAULT NULL,
  `VillageOrCity` text DEFAULT NULL,
  `OwnerVillage` text DEFAULT NULL,
  `OwnerSurveyNumber` text DEFAULT NULL,
  `OwnerDistrict` int(11) DEFAULT NULL,
  `OwnerTaluk` int(11) DEFAULT NULL,
  `Pincode` int(11) DEFAULT NULL,
  `ProjectCost` decimal(10,0) DEFAULT NULL,
  `GuidelineValue` decimal(15,2) DEFAULT NULL,
  `MarketValue` decimal(15,2) DEFAULT NULL,
  `FairValue` decimal(15,2) DEFAULT NULL,
  `ForcedValue` decimal(15,2) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `ClassificationOfLand` text DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=13134 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_masterdetails` */

DROP TABLE IF EXISTS `scheme_masterdetails`;

CREATE TABLE `scheme_masterdetails` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) DEFAULT NULL,
  `SchemeCode` text DEFAULT NULL,
  `SchemeName` text DEFAULT NULL,
  `TemporaryPrefix` text DEFAULT NULL,
  `TemporaryRunningNumber` int(11) DEFAULT NULL,
  `Prefix` text DEFAULT NULL,
  `Suffix` text DEFAULT NULL,
  `ApplicationRunningNumber` int(11) DEFAULT NULL,
  `StatusCode` text DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `TemporaryNumber` text DEFAULT NULL,
  `ApplicationNumber` text DEFAULT NULL,
  `ApplicantImage` varchar(250) DEFAULT NULL,
  `ApplicantImageFileType` varchar(100) DEFAULT NULL,
  `ParentId` int(11) DEFAULT NULL,
  `PaymentOrderIdTempLog` varchar(200) DEFAULT NULL,
  `PaymentTempLog` varchar(200) DEFAULT NULL,
  `ValidationGuid` text DEFAULT NULL,
  `IsBulkApproval` bit(1) DEFAULT b'0',
  `IsBulkApprovedBy` int(11) DEFAULT NULL,
  `IsBulkApprovedDate` datetime DEFAULT NULL,
  `SubmittedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_master_id` (`Id`),
  FULLTEXT KEY `idx_scheme_masterdetails_searchable` (`SchemeName`,`ApplicationNumber`)
) ENGINE=InnoDB AUTO_INCREMENT=13134 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_nses_documentdetails` */

DROP TABLE IF EXISTS `scheme_nses_documentdetails`;

CREATE TABLE `scheme_nses_documentdetails` (
  `RId` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `SuretyAadhar_Saved_FileName` varchar(100) DEFAULT NULL,
  `SuretyAadhar_Original_FileName` text DEFAULT NULL,
  `SuretyAadhar_FileExtention` varchar(50) DEFAULT NULL,
  `SuretyPANCard_Saved_FileName` varchar(100) DEFAULT NULL,
  `SuretyPANCard_Original_FileName` text DEFAULT NULL,
  `SuretyPANCard_FileExtention` varchar(50) DEFAULT NULL,
  `SuretyPaySlip_Saved_FileName` varchar(100) DEFAULT NULL,
  `SuretyPaySlip_Original_FileName` text DEFAULT NULL,
  `SuretyPaySlip_FileExtention` varchar(50) DEFAULT NULL,
  `ApplicantAadhar_Saved_FileName` varchar(100) DEFAULT NULL,
  `ApplicantAadhar_Original_FileName` text DEFAULT NULL,
  `ApplicantAadhar_FileExtention` varchar(50) DEFAULT NULL,
  `ApplicantFamilyCard_Saved_FileName` varchar(100) DEFAULT NULL,
  `ApplicantFamilyCard_Original_FileName` text DEFAULT NULL,
  `ApplicantFamilyCard_FileExtention` varchar(50) DEFAULT NULL,
  `ApplicantVoterId_Saved_FileName` varchar(100) DEFAULT NULL,
  `ApplicantVoterId_Original_FileName` text DEFAULT NULL,
  `ApplicantVoterId_FileExtention` varchar(50) DEFAULT NULL,
  `ApplicantPANCard_Saved_FileName` varchar(100) DEFAULT NULL,
  `ApplicantPANCard_Original_FileName` text DEFAULT NULL,
  `ApplicantPANCard_FileExtention` varchar(50) DEFAULT NULL,
  `CoApplicantAadhar_Saved_FileName` varchar(100) DEFAULT NULL,
  `CoApplicantAadhar_Original_FileName` text DEFAULT NULL,
  `CoApplicantAadhar_FileExtention` varchar(50) DEFAULT NULL,
  `CoApplicantFamilyCard_Saved_FileName` varchar(100) DEFAULT NULL,
  `CoApplicantFamilyCard_Original_FileName` text DEFAULT NULL,
  `CoApplicantFamilyCard_FileExtention` varchar(50) DEFAULT NULL,
  `CoApplicantVoterId_Saved_FileName` varchar(100) DEFAULT NULL,
  `CoApplicantVoterId_Original_FileName` text DEFAULT NULL,
  `CoApplicantVoterId_FileExtention` varchar(50) DEFAULT NULL,
  `CoApplicantPANCard_Saved_FileName` varchar(100) DEFAULT NULL,
  `CoApplicantPANCard_Original_FileName` text DEFAULT NULL,
  `CoApplicantPANCard_FileExtention` varchar(50) DEFAULT NULL,
  `AccreditationStatusOfUniversity_Saved_FileName` varchar(100) DEFAULT NULL,
  `AccreditationStatusOfUniversity_Original_FileName` text DEFAULT NULL,
  `AccreditationStatusOfUniversity_FileExtention` varchar(50) DEFAULT NULL,
  `ConfirmationAdmission_Saved_FileName` varchar(100) DEFAULT NULL,
  `ConfirmationAdmission_Original_FileName` text DEFAULT NULL,
  `ConfirmationAdmission_FileExtention` varchar(50) DEFAULT NULL,
  `AccreditationStatusOfTheCourse_Saved_FileName` varchar(100) DEFAULT NULL,
  `AccreditationStatusOfTheCourse_Original_FileName` text DEFAULT NULL,
  `AccreditationStatusOfTheCourse_FileExtention` varchar(50) DEFAULT NULL,
  `BonafideCertificate_Saved_FileName` varchar(100) DEFAULT NULL,
  `BonafideCertificate_Original_FileName` text DEFAULT NULL,
  `BonafideCertificate_FileExtention` varchar(50) DEFAULT NULL,
  `FixedDepositDocument_Saved_FileName` varchar(100) DEFAULT NULL,
  `FixedDepositDocument_Original_FileName` text DEFAULT NULL,
  `FixedDepositDocument_FileExtention` varchar(50) DEFAULT NULL,
  `CollateralSecurityDocument_Saved_FileName` varchar(350) DEFAULT NULL,
  `CollateralSecurityDocument_Original_FileName` text DEFAULT NULL,
  `CollateralSecurityDocument_FileExtention` varchar(50) DEFAULT NULL,
  `InsuranceWithStudent_Saved_FileName` varchar(100) DEFAULT NULL,
  `InsuranceWithStudent_Original_FileName` text DEFAULT NULL,
  `InsuranceWithStudent_FileExtention` varchar(50) DEFAULT NULL,
  `ParentAggrementExecuted_Saved_FileName` varchar(100) DEFAULT NULL,
  `ParentAggrementExecuted_Original_FileName` text DEFAULT NULL,
  `ParentAggrementExecuted_FileExtention` varchar(20) DEFAULT NULL,
  `FeesStructure_Saved_FileName` varchar(100) DEFAULT NULL,
  `FeesStructure_Original_FileName` text DEFAULT NULL,
  `FeesStructure_FileExtention` varchar(20) DEFAULT NULL,
  `LoanRequired_Saved_FileName` varchar(100) DEFAULT NULL,
  `LoanRequired_Original_FileName` text DEFAULT NULL,
  `LoanRequired_FileExtention` varchar(20) DEFAULT NULL,
  PRIMARY KEY (`RId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_nses_particularsofthecourse` */

DROP TABLE IF EXISTS `scheme_nses_particularsofthecourse`;

CREATE TABLE `scheme_nses_particularsofthecourse` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `Study` varchar(250) DEFAULT NULL,
  `WhetherUnder` varchar(100) DEFAULT NULL,
  `Course` int(11) DEFAULT NULL,
  `CourseCategory` int(11) DEFAULT NULL,
  `CourseDuration` varchar(100) DEFAULT NULL,
  `AdmissionOfConfirmationYear` varchar(100) DEFAULT NULL,
  `DateOfCommencementOfCourse` datetime DEFAULT NULL,
  `DateOfCompletionOfCourse` datetime DEFAULT NULL,
  `NameOfTheCollege` varchar(150) DEFAULT NULL,
  `ApprovedBy` varchar(150) DEFAULT NULL,
  `AddressOfTheInstitution` text DEFAULT NULL,
  `SOBHTCCOCGHOIYPOE` text DEFAULT NULL,
  `ExpectedIncomePerMonth` varchar(50) DEFAULT NULL,
  `AnticipatedExpensesPerMonth` varchar(50) DEFAULT NULL,
  `AmountAvailableForRepaymentOfLoanPerMonth` varchar(50) DEFAULT NULL,
  `RelationhipToApplicant` varchar(150) DEFAULT NULL,
  `CoBorrowerssFirstName` varchar(150) DEFAULT NULL,
  `CoBorrowerssLastName` varchar(150) DEFAULT NULL,
  `FatherName` varchar(150) DEFAULT NULL,
  `CoBorrowerssCommunity` int(11) DEFAULT NULL,
  `CoBorrowerssCast` int(11) DEFAULT NULL,
  `CoBorrowerssMobile` varchar(50) DEFAULT NULL,
  `CoBorrowerssEmailId` varchar(150) DEFAULT NULL,
  `CoBorrowerssDOB` varchar(50) DEFAULT NULL,
  `CoBorrowerssAge` varchar(10) DEFAULT NULL,
  `CoBorrowerssGender` varchar(50) DEFAULT NULL,
  `CoBorrowerssStreet1` text DEFAULT NULL,
  `CoBorrowerssStreet2` text DEFAULT NULL,
  `CoBorrowerssVillageOrCity` varchar(150) DEFAULT NULL,
  `CoBorrowerssDistrict` int(11) DEFAULT NULL,
  `CoBorrowerssTaluk` int(11) DEFAULT NULL,
  `CoBorrowerssPincode` varchar(50) DEFAULT NULL,
  `ApplicantOccupation` varchar(50) DEFAULT NULL,
  `ApplicantOccupationOthers` text DEFAULT NULL,
  `SelfEmployedOrProfession` varchar(50) DEFAULT NULL,
  `SelfEmployedOrProfessionOthers` text DEFAULT NULL,
  `Salaried` varchar(50) DEFAULT NULL,
  `SalariedOthers` text DEFAULT NULL,
  `AnnualIncomeFromAllSources` varchar(50) DEFAULT NULL,
  `FamilyMembersIncomeOrEarnings` varchar(50) DEFAULT NULL,
  `NoOfDepends` int(11) DEFAULT NULL,
  `StatusOfCurrentResidence` varchar(100) DEFAULT NULL,
  `PresentBank` varchar(150) DEFAULT NULL,
  `PresentBankBranch` varchar(150) DEFAULT NULL,
  `PresentBankAccountNo` varchar(64) DEFAULT NULL,
  `DetailOdEduLoneIfAnyAvailedAlready` text DEFAULT NULL,
  `Surety_Name` varchar(150) DEFAULT NULL,
  `Surety_Age` int(11) DEFAULT NULL,
  `Surety_DoB` varchar(50) DEFAULT NULL,
  `Surety_Address` varchar(300) DEFAULT NULL,
  `Surety_Mobile` varchar(20) DEFAULT NULL,
  `Surety_Email` varchar(150) DEFAULT NULL,
  `Surety_Employed` varchar(50) DEFAULT NULL,
  `Surety_Designation` varchar(100) DEFAULT NULL,
  `Surety_WorkingAs` varchar(200) DEFAULT NULL,
  `Surety_WorkPlaceAddress` varchar(300) DEFAULT NULL,
  `SuretyAadharNumber` varchar(50) DEFAULT NULL,
  `SuretyPANCardNumber` varchar(50) DEFAULT NULL,
  `ApplicantAadharNumber` varchar(50) DEFAULT NULL,
  `ApplicantFamilyCardNumber` varchar(50) DEFAULT NULL,
  `ApplicantVoterIdNumber` varchar(50) DEFAULT NULL,
  `ApplicantPANCardNumber` varchar(50) DEFAULT NULL,
  `CoApplicantAadharNumber` varchar(50) DEFAULT NULL,
  `CoApplicantFamilyCardNumber` varchar(50) DEFAULT NULL,
  `CoApplicantVoterIdNumber` varchar(50) DEFAULT NULL,
  `CoApplicantPANCardNumber` varchar(50) DEFAULT NULL,
  `FixedDepositOrCollateralSecurity` varchar(100) DEFAULT NULL,
  `Installment` varchar(100) DEFAULT NULL,
  `FDRNo` varchar(100) DEFAULT NULL,
  `NameOfBank` varchar(100) DEFAULT NULL,
  `ValueOfLand` varchar(100) DEFAULT NULL,
  `PropertyTitleToTAHDCORegNo` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_sgh_members` */

DROP TABLE IF EXISTS `scheme_sgh_members`;

CREATE TABLE `scheme_sgh_members` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SGHId` int(11) DEFAULT NULL,
  `MasterId` int(11) DEFAULT NULL,
  `FirstName` varchar(250) DEFAULT NULL,
  `LastName` varchar(250) DEFAULT NULL,
  `FathersName` varchar(250) DEFAULT NULL,
  `DOB` varchar(250) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=4239 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_shg_details` */

DROP TABLE IF EXISTS `scheme_shg_details`;

CREATE TABLE `scheme_shg_details` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) NOT NULL,
  `NameOftheSGH` text DEFAULT NULL,
  `NoOfMembers` int(11) DEFAULT NULL,
  `CertificationGrade` text DEFAULT NULL,
  `DatetofIssue` text DEFAULT NULL,
  `BankAccountNumber` text DEFAULT NULL,
  `DateOFOpeningOfBankAccount` text DEFAULT NULL,
  `IsGroupReccomended` text DEFAULT NULL,
  `AcitivityforWhichFinancial` text DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `SkillRequirement` varchar(200) DEFAULT NULL,
  `Year1` varchar(50) DEFAULT NULL,
  `Year1NetProfit` varchar(50) DEFAULT NULL,
  `Year2` varchar(50) DEFAULT NULL,
  `Year2NetProfit` varchar(50) DEFAULT NULL,
  `Year3` varchar(50) DEFAULT NULL,
  `Year3NetProfit` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=13134 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_termsandconditions` */

DROP TABLE IF EXISTS `scheme_termsandconditions`;

CREATE TABLE `scheme_termsandconditions` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `UserId` int(11) DEFAULT NULL,
  `IsAgreed` bit(1) DEFAULT NULL,
  `AgreedDateTime` datetime DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=13134 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_tradedetails` */

DROP TABLE IF EXISTS `scheme_tradedetails`;

CREATE TABLE `scheme_tradedetails` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `MasterId` int(11) DEFAULT NULL,
  `TradeId` int(11) DEFAULT NULL,
  `DomainId` int(11) DEFAULT NULL,
  `SubDomainId` int(11) DEFAULT NULL,
  `SubDomainOthers` text DEFAULT NULL,
  `ActivityId` int(11) DEFAULT NULL,
  `ActivityOthers` text DEFAULT NULL,
  `ProjectCost` decimal(10,0) DEFAULT NULL,
  `CostOfLandBuildingRawMaterial` decimal(10,0) DEFAULT NULL,
  `CostOfMachinery` decimal(10,0) DEFAULT NULL,
  `MiscellaneousCost` decimal(10,0) DEFAULT NULL,
  `WorkingCapital` decimal(10,0) DEFAULT NULL,
  `Total` decimal(10,0) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `TradeLocation_DistrictId` int(11) DEFAULT NULL,
  `TradeLocation_TalukId` int(11) DEFAULT NULL,
  `TradeLocation_Village` varchar(200) DEFAULT NULL,
  `TradeLocation_Street1` varchar(200) DEFAULT NULL,
  `TradeLocation_Street2` varchar(200) DEFAULT NULL,
  `TradeLocation_Pincode` varchar(20) DEFAULT NULL,
  `SkillRequirement` varchar(350) DEFAULT NULL,
  `IsTrainedUnderNSKFDC` varchar(50) DEFAULT NULL,
  `BeneficiaryCategory` varchar(100) DEFAULT NULL,
  `MSIdNo` varchar(100) DEFAULT NULL,
  `RelationWithSafaiKaramachari` varchar(300) DEFAULT NULL,
  `PreviousNSKFDCLoanDetails` varchar(300) DEFAULT NULL,
  `PreviousNSKFDCLoanAvailedFor` varchar(300) DEFAULT NULL,
  `PreviousNSKFDCLoanTradeAndYear` varchar(200) DEFAULT NULL,
  `PreviousNSKFDCLoanAmount` varchar(50) DEFAULT NULL,
  `NameOfTheOrganizationApplicantWorking` varchar(300) DEFAULT NULL,
  `WorkingOrganizationAddress` varchar(300) DEFAULT NULL,
  `IsPriorExperienceInRelevantField` varchar(300) DEFAULT NULL,
  `CostofFixedAssets` decimal(18,2) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=13134 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `scheme_utilisation_certificate` */

DROP TABLE IF EXISTS `scheme_utilisation_certificate`;

CREATE TABLE `scheme_utilisation_certificate` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `SchemeId` int(11) DEFAULT NULL,
  `ApplicationId` int(11) DEFAULT NULL,
  `NameAndAddress` text DEFAULT NULL,
  `NameOfTrade` varchar(250) DEFAULT NULL,
  `NodalNumber` text DEFAULT NULL,
  `Subsidy` decimal(18,2) DEFAULT NULL,
  `PromotorContribution` decimal(18,2) DEFAULT NULL,
  `BankLoan` decimal(18,2) DEFAULT NULL,
  `TotalAmountReleased` decimal(18,2) DEFAULT NULL,
  `DateOfLoanSanction` datetime DEFAULT NULL,
  `DateOfDisbursement` datetime DEFAULT NULL,
  `DateOfAssetCreated` datetime DEFAULT NULL,
  `DateOfAssetVerified` datetime DEFAULT NULL,
  `LoanAccountNumber` varchar(150) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `Updatedby` int(11) DEFAULT NULL,
  `UpdatedDate` datetime DEFAULT NULL,
  `Deletedby` int(11) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=1212 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/*Table structure for table `tnega_request_log` */

DROP TABLE IF EXISTS `tnega_request_log`;

CREATE TABLE `tnega_request_log` (
  `Id` varchar(50) NOT NULL DEFAULT 'uuid()',
  `UserId` varchar(50) DEFAULT NULL,
  `Password` varchar(255) DEFAULT NULL,
  `OprCode` varchar(50) DEFAULT NULL,
  `UniqueId` varchar(100) DEFAULT NULL,
  `REQID` varchar(100) DEFAULT NULL,
  `ServiceID` varchar(50) DEFAULT NULL,
  `DepartmentID` varchar(50) DEFAULT NULL,
  `CentreCode` varchar(50) DEFAULT NULL,
  `CentreType` varchar(50) DEFAULT NULL,
  `Checksum` varchar(255) DEFAULT NULL,
  `Service` varchar(255) DEFAULT NULL,
  `ServiceCode` varchar(50) DEFAULT NULL,
  `PaidAmount` varchar(50) DEFAULT NULL,
  `UserCharge` varchar(50) DEFAULT NULL,
  `ApplicationReferenceNo` varchar(100) DEFAULT NULL,
  `CustomerName` varchar(255) DEFAULT NULL,
  `CustomerContactNo` varchar(20) DEFAULT NULL,
  `CenterType` varchar(50) DEFAULT NULL,
  `TYPE` varchar(50) DEFAULT NULL,
  `TRANNO` varchar(50) DEFAULT NULL,
  `PayMode` varchar(50) DEFAULT NULL,
  `CreatedBy` varchar(50) DEFAULT NULL,
  `CreatedByUserName` varchar(100) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT current_timestamp(),
  `UpdatedBy` varchar(50) DEFAULT NULL,
  `UpdatedByUserName` varchar(100) DEFAULT NULL,
  `UpdatedByDate` datetime DEFAULT NULL,
  `DeletedBy` varchar(50) DEFAULT NULL,
  `DeletedByUserName` varchar(100) DEFAULT NULL,
  `DeletedDate` datetime DEFAULT NULL,
  `IsActive` tinyint(1) DEFAULT 1,
  `PaymentStatus` varchar(50) DEFAULT NULL,
  `PaidDate` datetime DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

/* Procedure structure for procedure `Account_GetApplicant` */

/*!50003 DROP PROCEDURE IF EXISTS  `Account_GetApplicant` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Account_GetApplicant`(`p_MobileNumber` TEXT, `p_ApplicantId` INT)
BEGIN
	SELECT ApplicantId, MobileNumber FROM account_applicantdetails WHERE MobileNumber=p_MobileNumber OR ApplicantId=p_ApplicantId;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Account_Save` */

/*!50003 DROP PROCEDURE IF EXISTS  `Account_Save` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Account_Save`(`p_MobileNumber` TEXT)
BEGIN
	IF((SELECT COUNT(*) FROM account_applicantdetails WHERE MobileNumber=p_MobileNumber) > 0)
    THEN 
		BEGIN
			SELECT ApplicantId FROM account_applicantdetails WHERE MobileNumber=p_MobileNumber LIMIT 1;
        END;
	ELSE
		BEGIN
			INSERT INTO account_applicantdetails(MobileNumber) VALUES(p_MobileNumber);
			SELECT LAST_INSERT_ID();
        END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Account_ValidateUser` */

/*!50003 DROP PROCEDURE IF EXISTS  `Account_ValidateUser` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Account_ValidateUser`(IN `p_username` TEXT, IN `p_password` TEXT)
BEGIN
	DECLARE ID INT;
    DECLARE IsFirstLogin int;
    SET ID = (ifnull((SELECT UserId FROM account_logindetails WHERE UserName=p_username AND Password = p_password LIMIT 1),0));
    IF(ID>0)
    THEN 
		INSERT INTO account_logintracker(UserId,LoginTime,CreatedBy,CreatedDate)
        VALUES(ID, current_timestamp() ,ID,current_timestamp());
	END IF;
    
    select ID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `CallLetter_Applications_Get` */

/*!50003 DROP PROCEDURE IF EXISTS  `CallLetter_Applications_Get` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `CallLetter_Applications_Get`(`p_Id` INT, `p_CallLetterId` INT, `p_ApplicationId` INT)
BEGIN
    SELECT 
    SCLA.Id,
    SCLA.CallLetterId,
    SCLA.ApplicationId,
    
    SMD.ApplicationNumber,
    CONCAT(SGD.FirstName, " ", SGD.LastName) AS ApplicantName,
    SGD.EmalId,
    SGD.Mobile,
    SGD.AlternateMobile,
    SGD.DistrictId,
    SGD.FirstName,
    SGD.LastName,
    SMD.StatusCode,
    SMD.SchemeId,
    SCL.MeetingDate,
    SCL.MeetingTimeFrom,
    SCL.MeetingTimeTo,
    SCL.Comments,
    
    SCLA.IsSent,
    SCLA.IsSelected,
    SCLA.IsPresent,
    SCLA.CreatedBy,
    SCLA.CreatedDate,
    SCLA.Updatedby,
    SCLA.UpdatedDate,
    SCLA.Deletedby,
    SCLA.DeletedDate
    FROM scheme_callletter_applications SCLA
    INNER JOIN Scheme_CallLetter SCL ON SCL.Id = SCLA.CallLetterId
    INNER JOIN scheme_masterdetails SMD ON SMD.Id = SCLA.ApplicationId
    INNER JOIN scheme_generaldetails SGD ON SGD.MasterId = SCLA.ApplicationId
    WHERE 
    ((SCLA.ApplicationId = p_ApplicationId AND p_ApplicationId > 0) OR (p_ApplicationId = 0 AND 1=1))
    AND
    ((SCLA.CallLetterId = p_CallLetterId AND p_CallLetterId > 0) OR (p_CallLetterId = 0 AND 1=1))
    AND
    ((SCLA.Id = p_Id AND p_Id > 0) OR (p_Id = 0 AND 1=1))
    AND
    Ifnull(SCLA.Deletedby, 0)=0;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `CallLetter_Applications_Get_Form` */

/*!50003 DROP PROCEDURE IF EXISTS  `CallLetter_Applications_Get_Form` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `CallLetter_Applications_Get_Form`(`p_DistrictId` INT, `p_SchemeId` INT)
BEGIN
	DECLARE CLSSID INT;
	DECLARE StatusId_k INT;
	DECLARE StatusCode_k TEXT;
    
    SET CLSSID = (SELECT Id FROM config_statusmaster WHERE StatusCode='CALLLETTERSENT' LIMIT 1);
    
    SET StatusId_k = (SELECT StatusId FROM config_schemestatusmapping WHERE SchemeId=p_SchemeId AND SortOrder=(
		SELECT (cc.SortOrder-1) FROM config_schemestatusmapping cc WHERE cc.StatusId=CLSSID AND cc.SchemeId=p_SchemeId LIMIT 1
    ) LIMIT 1);
    
    SET StatusCode_k = (SELECT StatusCode FROM config_statusmaster WHERE Id=StatusId_k LIMIT 1);
	
    SELECT 
    SMD.Id,
    SMD.ApplicationNumber,
    CONCAT(SGD.FirstName, " ", SGD.LastName) AS ApplicantName,
    SGD.EmalId,
    SGD.Mobile,
    SGD.AlternateMobile
    FROM 
    scheme_masterdetails SMD 
    INNER JOIN scheme_generaldetails SGD ON SGD.MasterId = SMD.Id
    WHERE 
    SGD.DistrictId = p_DistrictId
    AND
    SMD.SchemeId = p_SchemeId
    AND
    (SMD.StatusCode = StatusCode_k OR SMD.StatusCode = 'CALLLETTERSENT')
    AND
    Ifnull(SMD.Deletedby, 0)=0;
END */$$
DELIMITER ;

/* Procedure structure for procedure `CallLetter_Get` */

/*!50003 DROP PROCEDURE IF EXISTS  `CallLetter_Get` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `CallLetter_Get`(`p_Id` INT, `p_SchemeId` INT, `p_DistrictId` INT, `p_UserId` INT)
BEGIN
    SELECT 
    SCL.Id,
    SCL.SchemeId,
    SCL.DistrictId,
    SCL.MeetingDate,
    SCL.MeetingTimeFrom,
    SCL.MeetingTimeTo,
    SCL.Comments,
    SCL.MeetingStatus,
    SCL.CreatedBy,
    SCL.CreatedDate,
    SCL.Updatedby,
    SCL.UpdatedDate,
    SCL.Deletedby,
    SCL.DeletedDate,
    concat(CV.Value) DistrictName,
    concat(CSM.SchemeName) SchemeName
    FROM Scheme_CallLetter SCL 
    INNER JOIN config_schememaster CSM ON CSM.Id = SCL.SchemeId
	INNER JOIN master_configuration_values CV ON CV.Id = SCL.DistrictId AND CV.CategoryId = (SELECT Id FROM master_configuration_category CC WHERE CC.CategoryCode = 'DISTRICT' and IsGeneral = 1 LIMIT 1)
    WHERE 
    ((SCL.DistrictId = p_DistrictId AND p_DistrictId > 0) OR (p_DistrictId = 0 AND SCL.DistrictId IN(
		SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'D'
	)))
    AND
    ((SCL.SchemeId = p_SchemeId AND p_SchemeId > 0) OR (p_SchemeId = 0 AND SCL.SchemeId IN(
		SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'S'
	)))
    AND 
    ((SCL.Id = p_Id AND p_Id > 0) OR (p_Id = 0 AND 1=1))
    AND
    (SCL.MeetingStatus = 'ACTIVE' OR SCL.MeetingStatus = 'CANCELED')
    AND
    Ifnull(SCL.Deletedby, 0)=0;
    
    SELECT 
    SCLA.Id,
    SCLA.CallLetterId,
    SCLA.ApplicationId,
    
    SMD.ApplicationNumber,
    CONCAT(SGD.FirstName, " ", SGD.LastName) AS ApplicantName,
    SGD.EmalId,
    SGD.Mobile,
    SGD.AlternateMobile,
    SGD.DistrictId,
    SGD.FirstName,
    SGD.LastName,
    SMD.StatusCode,
    SMD.SchemeId,
    SCL.MeetingDate,
    SCL.MeetingTimeFrom,
    SCL.MeetingTimeTo,
    SCL.Comments,
    
    SCLA.IsSent,
    SCLA.IsSelected,
    SCLA.IsPresent,
    SCLA.CreatedBy,
    SCLA.CreatedDate,
    SCLA.Updatedby,
    SCLA.UpdatedDate,
    SCLA.Deletedby,
    SCLA.DeletedDate
    FROM scheme_callletter_applications SCLA
    INNER JOIN Scheme_CallLetter SCL ON SCL.Id = SCLA.CallLetterId
    INNER JOIN scheme_masterdetails SMD ON SMD.Id = SCLA.ApplicationId
    INNER JOIN scheme_generaldetails SGD ON SGD.MasterId = SCLA.ApplicationId
    WHERE 
    ((SCL.DistrictId = p_DistrictId AND p_DistrictId > 0) OR (p_DistrictId = 0 AND SCL.DistrictId IN(
		SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'D'
	)))
    AND
    ((SCL.SchemeId = p_SchemeId AND p_SchemeId > 0) OR (p_SchemeId = 0 AND SCL.SchemeId IN(
		SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'S'
	)))
    AND 
    ((SCL.Id = p_Id AND p_Id > 0) OR (p_Id = 0 AND 1=1))
    AND
    Ifnull(SCLA.Deletedby, 0)=0;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId 
    WHERE 
    ifnull(CV.Deletedby,0)= 0 AND 
    CC.CategoryCode = 'DISTRICT' AND 
    IsGeneral = 1 AND
    ((cv.Id = p_DistrictId AND p_DistrictId > 0) OR (p_DistrictId = 0 AND cv.Id IN(
		SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'D'
	)));
    
    SELECT concat(SchemeName) SchemeName, Id FROM config_schememaster
    WHERE 
    ((Id = p_SchemeId AND p_SchemeId > 0) OR (p_SchemeId = 0 AND Id IN(
		SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'S'
	)));
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `CallLetter_Save` */

/*!50003 DROP PROCEDURE IF EXISTS  `CallLetter_Save` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `CallLetter_Save`(`p_Id` INT, `p_SchemeId` INT, `p_DistrictId` INT, `p_ApplicationIds` TEXT, `p_MeetingDate` DATETIME, `p_MeetingTimeFrom` DATETIME, `p_MeetingTimeTo` DATETIME, `p_Comments` TEXT, `p_MeetingStatus` TEXT, `p_SavedBy` INT, `p_SavedDate` DATETIME)
BEGIN
    
    IF (p_Id > 0)
    THEN
		BEGIN
        
			INSERT INTO scheme_callletter_history(Action,RecordId,SchemeId,DistrictId,ApplicationIds,MeetingDate,MeetingTimeFrom,MeetingTimeTo,Comments,MeetingStatus,CreatedBy,CreatedDate) 
			SELECT 'U',Id,SchemeId,DistrictId,ApplicationIds,MeetingDate,MeetingTimeFrom,MeetingTimeTo,Comments,MeetingStatus,p_SavedBy,p_SavedDate FROM scheme_callletter WHERE Id = p_Id;
			
			UPDATE `scheme_callletter`
						SET
						`SchemeId` = p_SchemeId,
                        `DistrictId` = p_DistrictId,
                        `ApplicationIds` = p_ApplicationIds,
                        `MeetingDate` = p_MeetingDate,
                        `MeetingTimeFrom` = p_MeetingTimeFrom,
                        `MeetingTimeTo` = p_MeetingTimeTo,
                        `Comments` = p_Comments,
                        `MeetingStatus` = p_MeetingStatus,
						`Updatedby` = p_SavedBy,
						`UpdatedDate` = p_SavedDate
						WHERE `Id` = p_Id;								
			SELECT p_Id;
        END;
	ELSE
		BEGIN
			INSERT INTO `scheme_callletter`
					(
					`SchemeId`,
					`DistrictId`,
                    `ApplicationIds`,
					`MeetingDate`,
                    `MeetingTimeFrom`,
                    `MeetingTimeTo`,
                    `Comments`,
                    `MeetingStatus`,
					`CreatedBy`,
					`CreatedDate`)
					VALUES
					(
					p_SchemeId,
					p_DistrictId,
                    p_ApplicationIds,
					p_MeetingDate,
					p_MeetingTimeFrom,
					p_MeetingTimeTo,
                    p_Comments,
                    p_MeetingStatus,
                    p_SavedBy,
                    p_SavedDate);
                    
                    SET p_Id = LAST_INSERT_ID();
                    
			INSERT INTO scheme_callletter_history(Action,RecordId,SchemeId,DistrictId,ApplicationIds,MeetingDate,MeetingTimeFrom,MeetingTimeTo,Comments,MeetingStatus,CreatedBy,CreatedDate) VALUES(
            'A',p_Id,p_SchemeId,p_DistrictId,p_ApplicationIds,p_MeetingDate,p_MeetingTimeFrom,p_MeetingTimeTo,p_Comments,p_MeetingStatus,p_SavedBy,p_SavedDate);
			SELECT p_Id;
        END;
	END IF;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Configuration_Dependent_SaveUpdate` */

/*!50003 DROP PROCEDURE IF EXISTS  `Configuration_Dependent_SaveUpdate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Configuration_Dependent_SaveUpdate`(IN `pId` INT, `pCategoryId` INT, `pConfigurationId` INT, `pValue` VARCHAR(200), `pValue_Ta` VARCHAR(200), `pIsGeneral` INT, `pSchemeId` INT, `pSavedBy` INT, `pSavedDate` DATETIME, `pCode` VARCHAR(200))
BEGIN
	IF(pId = 0) THEN
		BEGIN
			
			INSERT INTO master_configuration_dependent_values(
				`CategoryId`,
                `ConfigurationId`,
				`Value`,
                `Value_Ta`,
				`IsGeneral`,
				`SchemeId`,
				`CreatedBy`,
				`CreatedDate`,
                `Code`)
				VALUES(
				pCategoryId,
                pConfigurationId,
				pValue,
                pValue_Ta,
				pIsGeneral,
				pSchemeId,
				pSavedBy,
				pSavedDate,
                pCode
                );
                
                SELECT LAST_INSERT_ID();
			
		END;
	ELSE
		BEGIN
			
			 UPDATE master_configuration_dependent_values
				SET
				`CategoryId` = pCategoryId,
                `ConfigurationId` = pConfigurationId,
				`Value` = pValue ,
                `Value_Ta` = pValue_Ta ,
				`IsGeneral` = pIsGeneral ,
				`SchemeId` = pSchemeId ,
				`Updatedby` = pSavedBy ,
				`UpdatedDate` = pSavedDate,
                `Code` = pCode
				WHERE `Id` = pId;
                
                SELECT pId;
			
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Configuration_SaveUpdate` */

/*!50003 DROP PROCEDURE IF EXISTS  `Configuration_SaveUpdate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Configuration_SaveUpdate`(IN `pId` INT, `pCategoryId` INT, `pValue` VARCHAR(200), `pValue_Ta` VARCHAR(200), `pIsGeneral` INT, `pSchemeId` INT, `pSavedBy` INT, `pCode` VARCHAR(200))
BEGIN
	IF(pId = 0) THEN
		BEGIN
			
			INSERT INTO master_configuration_values(
				`CategoryId`,
				`Value`,
                `Value_Ta`,
				`IsGeneral`,
				`SchemeId`,
				`CreatedBy`,
				`CreatedDate`,
                `Code`)
				VALUES(
				pCategoryId,
				pValue,
                pValue_Ta,
				pIsGeneral,
				pSchemeId,
				pSavedBy,
				curdate(),
                pCode
                );
                
                SELECT LAST_INSERT_ID();
			
		END;
	ELSE
		BEGIN
			
			 UPDATE master_configuration_values
				SET
				`CategoryId` = pCategoryId,
				`Value` = pValue ,
                `Value_Ta` = pValue_Ta ,
				`IsGeneral` = pIsGeneral ,
				`SchemeId` = pSchemeId ,
				`Updatedby` = pSavedBy ,
				`UpdatedDate` = curdate(),
                `Code` = pCode
				WHERE `Id` = pId;
                
                SELECT pId;
			
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `config_general_SaveUpdate` */

/*!50003 DROP PROCEDURE IF EXISTS  `config_general_SaveUpdate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `config_general_SaveUpdate`(IN `pId` INT, `pConfigValue` VARCHAR(250), `pSavedBy` VARCHAR(50))
BEGIN
	UPDATE config_general SET `ConfigValue` = pConfigValue, 
    `Updatedby` = pSavedBy, `UpdatedDate` = curdate() WHERE `Id` = pId;
	SELECT pId;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Config_StatusMapping_Save` */

/*!50003 DROP PROCEDURE IF EXISTS  `Config_StatusMapping_Save` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Config_StatusMapping_Save`(`pShortOrder` INT, `pMappingId` INT, `pStatusId` INT, `pSchemeId` INT)
BEGIN
    IF (pMappingId > 0)
    THEN
		BEGIN
			UPDATE `config_schemestatusmapping`
			SET
			`SchemeId` = pSchemeId,
			`StatusId` = pStatusId,
			`SortOrder` = pShortOrder
			WHERE `Id` = pMappingId;								
			SELECT pMappingId;
        END;
	ELSE
		BEGIN
			INSERT INTO `config_schemestatusmapping`(
					`SchemeId`,
					`StatusId`,
                    `SortOrder`,
					`IsApprovalStatus`,
                    `CanReject`,
                    `IsChildStatus`)
					VALUES
					(
					pSchemeId,
					pStatusId,
                    pShortOrder,
					1,
					0,
					0);
                    
			SET pMappingId = LAST_INSERT_ID();
             
			SELECT pMappingId;
        END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Eligibility_GetSchemedetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Eligibility_GetSchemedetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Eligibility_GetSchemedetails`(`p_Id` INT)
BEGIN
   SELECT Id,SchemeId,IsAlreadyAvailed,RefNo,IsSanitaryWorkerScheme,MinimumAge,MaximumAge,MinimumNoOfMembers,MaximumNoOfMembers,
    FinancialYearFrom,FinancialYearTo ,OverAllLimit,YearlyLimit,SubsidyLimit,Casteids,Relgionids,Genderids,Districtids,
    (SELECT GroupCode FROM config_scheme_detail_master WHERE SchemeCode=(SELECT SchemeCode FROM config_schememaster WHERE Id=ms.SchemeId LIMIT 1) LIMIT 1) as GroupCode,
	(SELECT GroupName FROM config_scheme_group_master WHERE GroupCode = (SELECT GroupCode FROM config_scheme_detail_master WHERE SchemeCode=(SELECT SchemeCode FROM config_schememaster WHERE Id=ms.SchemeId LIMIT 1) LIMIT 1) LIMIT 1) as GroupName,
    (SELECT SchemeCode FROM config_schememaster WHERE Id=ms.SchemeId LIMIT 1) as SchemeCode,
    (SELECT SchemeName FROM config_schememaster WHERE Id=ms.SchemeId LIMIT 1) as SchemeName,
    (SELECT SchemeName_Ta FROM config_schememaster WHERE Id=ms.SchemeId LIMIT 1) as SchemeName_Ta
	from master_schemeconfiguration ms;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Eligibility_IsApplicationCanReceive` */

/*!50003 DROP PROCEDURE IF EXISTS  `Eligibility_IsApplicationCanReceive` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Eligibility_IsApplicationCanReceive`(`p_Id` INT, `pCurrentdate` DATETIME)
BEGIN
	DECLARE pOverAllLimit int default 0;
	DECLARE pYearlyLimit int default 0;
	DECLARE pOVERALLtotal int default 0;
    DECLARE ptotal int default 0;
	DECLARE pStartdate datetime ;
    DECLARE pEnddate datetime ;
    declare FROMDATE varchar(300) ;
    declare TODATE varchar(300) ;
    
    SET FROMDATE=concat( '01,04,',YEAR(CURTIME()));
    SET TODATE=concat( '31,03,',YEAR(CURTIME())+1);
    
    SET pOverAllLimit = IFNULL((SELECT OverAllLimit FROM master_schemeconfiguration WHERE SchemeId =p_Id  and  pCurrentdate
			BETWEEN FinancialYearFrom AND FinancialYearTo limit 1 ),0);
    SET pYearlyLimit = IFNULL((SELECT YearlyLimit FROM master_schemeconfiguration WHERE SchemeId =p_Id  and  pCurrentdate
			BETWEEN FinancialYearFrom AND FinancialYearTo limit 1 ),0);
    SET ptotal = IFNULL((SELECT COUNT(*)  FROM scheme_masterdetails SM
					INNER JOIN master_schemeconfiguration  MS ON MS.SchemeId=SM.SchemeId
					WHERE SM.SchemeId =p_Id  and SM.CreatedDate BETWEEN  CAST(STR_TO_DATE(FROMDATE,'%d,%m,%Y')  AS DATETIME)  AND 
                    CAST(STR_TO_DATE(TODATE,'%d,%m,%Y')  AS DATETIME) 
					),0);
	SET pOVERALLtotal = IFNULL((SELECT COUNT(*)  FROM scheme_masterdetails SM
				INNER JOIN master_schemeconfiguration  MS ON MS.SchemeId=SM.SchemeId
				WHERE SM.SchemeId =p_Id  and CAST(SM.CreatedDate AS DATETIME) BETWEEN  CAST(MS.FinancialYearFrom  AS DATETIME)  AND  CAST(FinancialYearTo AS DATETIME)
				),0);
                
    IF(pYearlyLimit>=ptotal)
    THEN
		
		IF(pOverAllLimit>=pOVERALLtotal)
        THEN
			SELECT 1;
        ELSE
			SELECT -1;
		END IF;
    ELSE 
    SELECT -2;
    END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Eseva_PaymentProcess` */

/*!50003 DROP PROCEDURE IF EXISTS  `Eseva_PaymentProcess` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Eseva_PaymentProcess`(IN `p_ApplicationReferenceNo` VARCHAR(50), IN `p_OprCode` VARCHAR(100), IN `p_PayMode` VARCHAR(50), IN `p_TYPE` VARCHAR(50), IN `p_UserCharge` VARCHAR(50), IN `p_PaidAmount` VARCHAR(50), IN `p_TRANNO` VARCHAR(100), IN `p_UserId` VARCHAR(100))
BEGIN
  DECLARE v_count INT DEFAULT 0;
  DECLARE v_PaymentStatus INT DEFAULT NULL;

  -- 1) Log incoming request
  INSERT INTO `eseva_request_log`
    (`ApplicationReferenceNo`,`OprCode`,`PayMode`,`TYPE`,`UserCharge`,`PaidAmount`,`TRANNO`,`UserId`,`RequestDate`)
  VALUES
    (p_ApplicationReferenceNo, p_OprCode, p_PayMode, p_TYPE, p_UserCharge, p_PaidAmount, p_TRANNO, p_UserId, NOW());

  -- 2) Handle TYPE
  IF UPPER(TRIM(p_TYPE)) = 'CHECKSTATUS' THEN

    SELECT COUNT(*) INTO v_count
    FROM `tnega_request_log`
    WHERE `ApplicationReferenceNo` = p_ApplicationReferenceNo;

    IF v_count = 0 THEN
      -- Not found
      SELECT 1 AS RESCODE, 'Invalid Application' AS RESPMSG, NULL AS EDISTTXNNO, NULL AS RECEIPTDATA;
    ELSE
      SELECT `PaymentStatus` INTO v_PaymentStatus
      FROM `tnega_request_log`
      WHERE `ApplicationReferenceNo` = p_ApplicationReferenceNo
      LIMIT 1;

      IF v_PaymentStatus = 0 THEN
        SELECT 0 AS RESCODE, 'Pending For Payment' AS RESPMSG, p_ApplicationReferenceNo AS EDISTTXNNO, NULL AS RECEIPTDATA;
      ELSEIF v_PaymentStatus = 1 THEN
        SELECT 2 AS RESCODE, 'Already Processed' AS RESPMSG, p_ApplicationReferenceNo AS EDISTTXNNO, NULL AS RECEIPTDATA;
      ELSE
        SELECT 1 AS RESCODE, 'Invalid Application' AS RESPMSG, NULL AS EDISTTXNNO, NULL AS RECEIPTDATA;
      END IF;
    END IF;

  ELSEIF UPPER(TRIM(p_TYPE)) = 'PAYMENTCONFIRMATION' THEN

    SELECT COUNT(*) INTO v_count
    FROM `tnega_request_log`
    WHERE `ApplicationReferenceNo` = p_ApplicationReferenceNo;

    IF v_count = 0 THEN
      -- Not found
      SELECT 1 AS RESCODE, 'Invalid Application' AS RESPMSG, NULL AS EDISTTXNNO, NULL AS RECEIPTDATA;
    ELSE
      SELECT `PaymentStatus` INTO v_PaymentStatus
      FROM `tnega_request_log`
      WHERE `ApplicationReferenceNo` = p_ApplicationReferenceNo
      LIMIT 1;

      IF v_PaymentStatus = 0 THEN
        UPDATE `tnega_request_log`
        SET `PaymentStatus` = 1,
            `PayMode` = p_PayMode,
            `PaidDate` = NOW(),
            `PaidAmount` = p_PaidAmount,
            `UserCharge` = p_UserCharge,
            `TYPE` = p_TYPE,
            `TRANNO` = p_TRANNO
        WHERE `ApplicationReferenceNo` = p_ApplicationReferenceNo;

        SELECT 0 AS RESCODE, 'Success' AS RESPMSG, p_ApplicationReferenceNo AS EDISTTXNNO, NULL AS RECEIPTDATA;
      ELSEIF v_PaymentStatus = 1 THEN
        SELECT 2 AS RESCODE, 'Already Processed' AS RESPMSG, p_ApplicationReferenceNo AS EDISTTXNNO, NULL AS RECEIPTDATA;
      ELSE
        SELECT 1 AS RESCODE, 'Invalid Application' AS RESPMSG, NULL AS EDISTTXNNO, NULL AS RECEIPTDATA;
      END IF;
    END IF;

  ELSE
    SELECT 1 AS RESCODE, 'Invalid TYPE' AS RESPMSG, NULL AS EDISTTXNNO, NULL AS RECEIPTDATA;
  END IF;

END */$$
DELIMITER ;

/* Procedure structure for procedure `Export_Dump_Get` */

/*!50003 DROP PROCEDURE IF EXISTS  `Export_Dump_Get` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Export_Dump_Get`()
BEGIN
	SELECT ED.Id,SavedFileName,OriginalFileName,ReportType,Status, AU.FirstName, AU.LastName, ED.CreatedDate FROM export_dump ED
    JOIN account_userdetails AU ON  AU.Id = ED.CreatedBy
    order by ED.CreatedDate desc
    LIMIT 50;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Export_Dump_Save` */

/*!50003 DROP PROCEDURE IF EXISTS  `Export_Dump_Save` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Export_Dump_Save`(`p_Id` INT, `pSavedFileName` VARCHAR(500), 
`pOriginalFileName` VARCHAR(500), `pReportType` VARCHAR(100), `pStatus` VARCHAR(100),
 `pCreatedBy` VARCHAR(100), `pCreatedDate` DATETIME)
BEGIN
      IF(p_Id > 0)
    THEN
		BEGIN
			UPDATE `export_dump`
			SET
			`SavedFileName` = pSavedFileName,
            `OriginalFileName` = pOriginalFileName,
            `ReportType` = pReportType,
			`Status` = pStatus,
			`CreatedBy` = pCreatedBy,
			`CreatedDate` = pCreatedDate
			WHERE `Id` = p_Id;
            
			SELECT p_Id;
		END;
	ELSE
		BEGIN
			INSERT INTO `export_dump`
			(`SavedFileName`,
            `OriginalFileName`,
            `ReportType`,
			`Status`,
			`CreatedBy`,
			`CreatedDate`)
			VALUES
			(pSavedFileName,
            pOriginalFileName,
            pReportType,
			pStatus,
			pCreatedBy,
			pCreatedDate);
			SELECT LAST_INSERT_ID();
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `ExtAPI_SchemeApplicationDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `ExtAPI_SchemeApplicationDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `ExtAPI_SchemeApplicationDetails`(IN `pDistrictId` VARCHAR(50), IN `pSchemeCode` VARCHAR(100), IN `pStatusFilter` VARCHAR(30), IN `pFinYearFrom` INT, IN `pFinYearTo` INT, IN `pOffset` INT, IN `pNext` INT, IN `pSearchString` VARCHAR(100))
BEGIN
    DECLARE vFrom DATE;
    DECLARE vTo   DATE;

    SET pDistrictId   = IFNULL(pDistrictId, '');
    SET pSchemeCode   = IFNULL(pSchemeCode, '');
    SET pStatusFilter = IFNULL(pStatusFilter, '');
    SET pSearchString = IFNULL(pSearchString, '');
    SET pOffset       = IFNULL(pOffset, 0);
    SET pNext         = IF(IFNULL(pNext,0) <= 0, 10, pNext);

    SET vFrom = IF(IFNULL(pFinYearFrom,0) = 0, DATE('1900-04-01'),
                   STR_TO_DATE(CONCAT(pFinYearFrom, '-04-01'), '%Y-%m-%d'));
    SET vTo   = IF(IFNULL(pFinYearTo,0)   = 0, DATE('2999-03-31'),
                   STR_TO_DATE(CONCAT(pFinYearTo,   '-03-31'), '%Y-%m-%d'));

    -- result set 1 : the page of rows
    SELECT
        M.SCHEMECODE                                   AS SchemeCode,
        M.SCHEMENAME                                   AS SchemeName,
        IFNULL(M.APPLICATIONNUMBER, M.TEMPORARYNUMBER) AS ApplicationId,
        M.STATUSNAME                                   AS ApplicationStatus,
        M.STATUSCODE                                   AS StatusCode,
        IFNULL(SG.BucketName, 'Unmapped')              AS StatusBucket,
        WM.SubmittedDate                               AS SubmittedDate,
        (SELECT DQ.CreatedDate FROM master_approval_comments DQ
          WHERE DQ.MasterId = M.MASTERID
          ORDER BY DQ.CreatedDate DESC LIMIT 1)        AS ApprovedDate,
        M.GEN_FIRSTNAME                 AS FirstName,
        M.GEN_LASTNAME                  AS LastName,
        M.GEN_FATHERSNAME               AS FatherName,
        M.GEN_MOBILE                    AS Mobile,
        M.GEN_ALTERNATEMOBILE           AS AlternateMobile,
        M.GEN_MAKKALUDANMUDHALVAR       AS MakkaludanMudhalvar,
        M.GEN_EMALID                    AS EmailId,
        M.GEN_RELIGION                  AS Religion,
        M.GEN_CASTE                     AS Community,
        M.GEN_SUBCASTE                  AS Caste,
        M.GEN_GENDER                    AS Gender,
        M.GEN_DISTRICTID                AS SchemeAppliedDistrict,
        M.GEN_DATEOFBIRTH               AS DateOfBirth,
        M.GEN_AGE                       AS Age,
        M.GEN_EDUCATIONALQUALIFICATION  AS EducationQualification,
        M.GEN_EDUCATIONIDS              AS EducationQualificationMajor,
        M.GEN_ISMEMBERINSGH             AS IsApplicantMember,
        ''                              AS OtherDepartmentName,
        M.GEN_DIFFERENTIALABILITYIDS    AS DifferentlyAbledDetails,
        M.GEN_ISAVAILEDANYASSISTANCE    AS PastAssistanceFromTAHDCO,
        M.GEN_REFNO                     AS PastTAHDCOAssistanceRefNo,
        M.GEN_STREET1                   AS AddressStreet1,
        M.GEN_STREET2                   AS AddressStreet2,
        M.GEN_VILLAGE                   AS AddressVillageCity,
        M.GEN_DISTRICTID                AS AddressDistrict,
        M.GEN_TALUKID                   AS AddressTaluk,
        M.GEN_PINCODE                   AS AddressPincode,
        M.GEN_LOCATIONID                AS Location,
        M.GEN_VILLAGEPANCHAYATID        AS VillagePanchayatName,
        M.GEN_WARDID                    AS Ward,
        M.GEN_ASSEMBLYCONSTITUTIONID    AS AssembleyConstitution,
        M.GEN_CORPORATIONID             AS Corporation,
        M.GEN_AADHARNUMBER              AS AadhaarNumber,
        M.GEN_FAMILYCARDNUMBER          AS FamilycardNumber,
        M.GEN_VOTERID                   AS VoterId,
        M.GEN_OCCUPATION                AS ApplicantOccupation,
        M.GEN_ANNUALINCOME              AS FamilyAnnualIncome,
        M.Cost_Finance_Loan             AS LoanAmount
    FROM REPORT_APP_INFO M
    INNER JOIN scheme_masterdetails WM ON WM.Id = M.MASTERID
    LEFT JOIN config_statusgroup   SG ON SG.StatusCode = M.STATUSCODE
    WHERE WM.CreatedDate >= vFrom
      AND WM.CreatedDate <  DATE_ADD(vTo, INTERVAL 1 DAY)
      AND (pDistrictId   = '' OR M.FILTER_DISTRICTID = pDistrictId)
      AND (pSchemeCode   = '' OR M.SCHEMECODE        = pSchemeCode)
      AND (pStatusFilter = '' OR SG.BucketCode       = pStatusFilter)
      AND (pSearchString = ''
           OR M.GEN_FIRSTNAME     LIKE CONCAT('%', pSearchString, '%')
           OR M.GEN_LASTNAME      LIKE CONCAT('%', pSearchString, '%')
           OR M.GEN_MOBILE        LIKE CONCAT('%', pSearchString, '%')
           OR M.APPLICATIONNUMBER LIKE CONCAT('%', pSearchString, '%')
           OR M.TEMPORARYNUMBER   LIKE CONCAT('%', pSearchString, '%'))
    ORDER BY M.MASTERID DESC
    LIMIT pOffset, pNext;

    -- result set 2 : total count for pagination (identical WHERE)
    SELECT COUNT(1) AS TotalCount
    FROM REPORT_APP_INFO M
    INNER JOIN scheme_masterdetails WM ON WM.Id = M.MASTERID
    LEFT JOIN config_statusgroup   SG ON SG.StatusCode = M.STATUSCODE
    WHERE WM.CreatedDate >= vFrom
      AND WM.CreatedDate <  DATE_ADD(vTo, INTERVAL 1 DAY)
      AND (pDistrictId   = '' OR M.FILTER_DISTRICTID = pDistrictId)
      AND (pSchemeCode   = '' OR M.SCHEMECODE        = pSchemeCode)
      AND (pStatusFilter = '' OR SG.BucketCode       = pStatusFilter)
      AND (pSearchString = ''
           OR M.GEN_FIRSTNAME     LIKE CONCAT('%', pSearchString, '%')
           OR M.GEN_LASTNAME      LIKE CONCAT('%', pSearchString, '%')
           OR M.GEN_MOBILE        LIKE CONCAT('%', pSearchString, '%')
           OR M.APPLICATIONNUMBER LIKE CONCAT('%', pSearchString, '%')
           OR M.TEMPORARYNUMBER   LIKE CONCAT('%', pSearchString, '%'));
END */$$
DELIMITER ;

/* Procedure structure for procedure `ExtAPI_SchemeSummary` */

/*!50003 DROP PROCEDURE IF EXISTS  `ExtAPI_SchemeSummary` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `ExtAPI_SchemeSummary`(IN `pFinYearFrom` INT, IN `pFinYearTo` INT, IN `pDistrictId` VARCHAR(50))
BEGIN
    DECLARE vFrom DATE;
    DECLARE vTo   DATE;
    SET pDistrictId = IFNULL(pDistrictId, '');
    SET vFrom = IF(IFNULL(pFinYearFrom,0) = 0, DATE('1900-04-01'),
                   STR_TO_DATE(CONCAT(pFinYearFrom, '-04-01'), '%Y-%m-%d'));
    SET vTo   = IF(IFNULL(pFinYearTo,0)   = 0, DATE('2999-03-31'),
                   STR_TO_DATE(CONCAT(pFinYearTo,   '-03-31'), '%Y-%m-%d'));
    SELECT
        M.SCHEMECODE      AS SchemeCode,
        M.SCHEMENAME      AS SchemeName,
        COUNT(M.MASTERID) AS TotalApplications,
        SUM(CASE WHEN SG.BucketCode = 'SAVED'        THEN 1 ELSE 0 END) AS SavedCount,
        SUM(CASE WHEN SG.BucketCode = 'SUBMITTED'    THEN 1 ELSE 0 END) AS SubmittedCount,
        SUM(CASE WHEN SG.BucketCode = 'IN_PROGRESS'  THEN 1 ELSE 0 END) AS InProgressCount,
        SUM(CASE WHEN SG.BucketCode = 'FORWARDED'    THEN 1 ELSE 0 END) AS ForwardedCount,
        SUM(CASE WHEN SG.BucketCode = 'PAYMENT_DONE' THEN 1 ELSE 0 END) AS SchemePaymentCount,
        SUM(CASE WHEN SG.BucketCode = 'REJECTED'     THEN 1 ELSE 0 END) AS RejectedCount,
        SUM(CASE WHEN SG.StatusCode IS NULL          THEN 1 ELSE 0 END) AS UnmappedCount
    FROM REPORT_APP_INFO M
    INNER JOIN scheme_masterdetails WM ON WM.Id = M.MASTERID
    LEFT JOIN config_statusgroup   SG ON SG.StatusCode = M.STATUSCODE
    WHERE WM.CreatedDate >= vFrom
      AND WM.CreatedDate <  DATE_ADD(vTo, INTERVAL 1 DAY)
      AND (pDistrictId = '' OR M.FILTER_DISTRICTID = pDistrictId)
      AND IFNULL(M.SCHEMECODE,'') != ''
    GROUP BY M.SCHEMECODE, M.SCHEMENAME
    ORDER BY M.SCHEMENAME;
END */$$
DELIMITER ;

/* Procedure structure for procedure `ftps_Delete` */

/*!50003 DROP PROCEDURE IF EXISTS  `ftps_Delete` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `ftps_Delete`(IN `pId` INT, IN `pDeletedBy` INT, IN `pDeletedDate` DATETIME)
BEGIN
	UPDATE ftps_configuration SET Deletedby = pDeletedby, DeletedDate = pDeletedDate WHERE Id = pId;
END */$$
DELIMITER ;

/* Procedure structure for procedure `ftps_HorsePower` */

/*!50003 DROP PROCEDURE IF EXISTS  `ftps_HorsePower` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `ftps_HorsePower`()
BEGIN
  SELECT HorsePower FROM ftps_configuration WHERE Ifnull(Deletedby, 0)=0;
END */$$
DELIMITER ;

/* Procedure structure for procedure `ftps_list` */

/*!50003 DROP PROCEDURE IF EXISTS  `ftps_list` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `ftps_list`(IN `pId` INT)
BEGIN
  If(pId = 0) Then
  Begin
  Select * from ftps_configuration WHERE Ifnull(Deletedby, 0)=0;
  End;
  ELSE 
		BEGIN
			SELECT * FROM ftps_configuration WHERE Id=pId AND Ifnull(Deletedby, 0)=0;
		END;
		ENd If;
END */$$
DELIMITER ;

/* Procedure structure for procedure `ftps_save_update` */

/*!50003 DROP PROCEDURE IF EXISTS  `ftps_save_update` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `ftps_save_update`(IN `pId` INT, `pHorsePower` FLOAT, `pSubsidy` FLOAT, `pBeneficiaryContribution` FLOAT, `pTotalAmount` FLOAT, `pCreatedBy` INT, `pCreatedDate` DATETIME)
Begin
	If(pId = 0) then
    Begin
		If Exists(Select 1 from ftps_configuration  WHERE HorsePower = pHorsePower AND IfNull(DeletedBy,'') = '' ) then
			Begin
				Select -1;
			End;
		Else
			Begin
				INSERT INTO ftps_configuration (
				`HorsePower`,
				`Subsidy`,
				`BeneficiaryContribution`,
				`TotalAmount`,
				`CreatedBy`,
				`CreatedDate`
				)
				VALUES (
					pHorsePower,
					pSubsidy,
					pBeneficiaryContribution,
					pTotalAmount,
					pCreatedBy,
					pCreatedDate
				);
				Select LAST_INSERT_ID();  
			End;
		End If;
    end;
    Else 
		Begin
			If Exists(Select 1 from ftps_configuration  WHERE HorsePower = pHorsePower AND IfNull(DeletedBy,'') = '' AND Id != pId ) then
				Begin
					Select '-1';
				End;
			Else
				Begin
					UPDATE ftps_configuration
					SET
						`HorsePower` = pHorsePower,
						`Subsidy` = pSubsidy,
						`BeneficiaryContribution` = pBeneficiaryContribution,
						`TotalAmount` = pTotalAmount,
						`CreatedBy` = pCreatedBy,
						`UpdatedBy` = pCreatedBy,
						`UpdatedDate` = pCreatedDate
					WHERE `Id` = pId;
					Select pId; 
				End;
			End If;
		End;
    End If;
End */$$
DELIMITER ;

/* Procedure structure for procedure `Generate_ApplicationInfoReport` */

/*!50003 DROP PROCEDURE IF EXISTS  `Generate_ApplicationInfoReport` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Generate_ApplicationInfoReport`(IN `pId` INT)
BEGIN
	IF((SELECT COUNT('X') FROM REPORT_APP_INFO WHERE MASTERID = pId)>0)
    THEN
		UPDATE REPORT_APP_INFO AP 
    INNER JOIN SCHEME_MASTERDETAILS M on AP.MASTERID = M.Id
    INNER JOIN CONFIG_STATUSMASTER CSM ON CSM.STATUSCODE =M.STATUSCODE
    INNER JOIN SCHEME_GENERALDETAILS SG ON SG.MASTERID= M.ID
    LEFT JOIN MASTER_CONFIGURATION_VALUES CASTE ON CASTE.ID =SG.CASTE
    LEFT JOIN MASTER_CONFIGURATION_VALUES RELIGION ON RELIGION.ID =SG.RELIGION
    LEFT JOIN MASTER_CONFIGURATION_VALUES GENDER ON GENDER.ID =SG.GENDER
    INNER JOIN MASTER_CONFIGURATION_VALUES EDU ON EDU.ID =SG.EDUCATIONALQUALIFICATION
    LEFT JOIN MASTER_CONFIGURATION_VALUES DIST ON DIST.ID =SG.DISTRICTID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES TAL ON TAL.ID =SG.TALUKID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES BLOCKS ON BLOCKS.ID =SG.BLOCKID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES VILL ON VILL.ID =SG.VILLAGEPANCHAYATID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES ASS ON ASS.ID =SG.ASSEMBLYCONSTITUTIONID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES MUNI ON MUNI.ID =SG.MUNICIPALITYID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES CORP ON MUNI.ID =SG.CORPORATIONID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES TOWN ON TOWN.ID =SG.TOWNPANCHAYATID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES SUBCASTE ON SUBCASTE.ID =SG.SUBCASTE
    LEFT JOIN SCHEME_EDP_COSTDETAILS SC ON SC.MASTERID= M.ID
    LEFT JOIN MASTER_CONFIGURATION_VALUES BANK ON BANK.ID =SC.BANKID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES BRANCH ON BRANCH.ID =SC.BRANCHID
    LEFT JOIN SCHEME_TRADEDETAILS STA ON STA.MASTERID= M.ID
    LEFT JOIN MASTER_CONFIGURATION_VALUES DOMAIN ON DOMAIN.ID =STA.DOMAINID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES SUBDOMAIN ON SUBDOMAIN.ID =STA.SUBDOMAINID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES ACTI ON ACTI.ID =STA.ACTIVITYID
    LEFT JOIN SCHEME_LP_DETAILS SL ON SL.MASTERID= M.ID
    LEFT JOIN MASTER_CONFIGURATION_VALUES LANDCLASS ON LANDCLASS.ID =SL.CLASSIFICATIONOFLAND
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES TALU ON TALU.ID =SL.TALUK
    LEFT JOIN MASTER_CONFIGURATION_VALUES OWNDIST ON OWNDIST.ID =SL.OWNERDISTRICT
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES OWNTAL ON OWNTAL.ID =SL.OWNERTALUK
    LEFT JOIN SCHEME_FTPS_DETAILS SFTPS ON SFTPS.MASTERID= M.ID
    LEFT JOIN SCHEME_SHG_DETAILS SSDH ON  SSDH.MASTERID= M.ID	
    LEFT JOIN SCHEME_NSES_PARTICULARSOFTHECOURSE EDUQ ON EDUQ.MASTERID= M.ID
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES EDUCOAPPCASTE ON EDUCOAPPCASTE.ID =EDUQ.COBORROWERSSCAST
    LEFT JOIN MASTER_CONFIGURATION_VALUES EDUCOAPPRELIGION ON EDUCOAPPRELIGION.ID =EDUQ.COBORROWERSSCOMMUNITY
    LEFT JOIN MASTER_CONFIGURATION_VALUES EDUCODIST ON EDUCODIST.ID = EDUQ.COBORROWERSSDISTRICT
    LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES EDUCOTAL ON EDUCOTAL.ID = EDUQ.COBORROWERSSTALUK
    SET
		AP.SCHEMECODE =M.SCHEMECODE, AP.SCHEMENAME = M.SCHEMENAME, AP.TEMPORARYNUMBER = M.TEMPORARYNUMBER, AP.APPLICATIONNUMBER= M.APPLICATIONNUMBER,  GEN_FATHERSNAME= SG.FATHERSNAME, 
		AP.STATUSNAME= CSM.STATUSNAME,  AP.STATUSCODE= M.STATUSCODE,  GEN_FIRSTNAME= SG.FIRSTNAME,  GEN_LASTNAME = SG.LASTNAME,  GEN_CASTE= CASTE.VALUE, GEN_SUBCASTE = SUBCASTE.VALUE, 
		GEN_MOBILE= SG.MOBILE,  GEN_ALTERNATEMOBILE= SG.ALTERNATEMOBILE,  GEN_EMALID= SG.EMALID,  GEN_EDUCATIONALQUALIFICATION= EDU.VALUE ,  GEN_EDUCATIONIDS = (SELECT GROUP_CONCAT(VALUE) FROM MASTER_CONFIGURATION_DEPENDENT_VALUES WHERE FIND_IN_SET(ID, SG.EDUCATIONIDS)),  GEN_DIFFERENTIALABILITYIDS = (SELECT GROUP_CONCAT(VALUE) FROM MASTER_CONFIGURATION_VALUES WHERE FIND_IN_SET(ID, SG.DIFFERENTIALABILITYIDS)) , 
		GEN_ISMEMBERINSGH = SG.ISMEMBERINSGH,  GEN_DISTRICTID = DIST.VALUE ,  GEN_TALUKID = TAL.VALUE ,  GEN_VILLAGE = SG.VILLAGE ,  GEN_STREET1 = SG.STREET1 ,  GEN_STREET2 = SG.STREET2, 
		GEN_PINCODE = SG.PINCODE,  GEN_LOCATIONID = SG.LOCATIONID ,  GEN_BLOCKID = BLOCKS.VALUE ,  GEN_VILLAGEPANCHAYATID = VILL.VALUE  ,  GEN_WARDID = SG.WARDID  ,  GEN_ASSEMBLYCONSTITUTIONID = ASS.VALUE , 
		GEN_AADHARNUMBER = SG.AADHARNUMBER ,  GEN_FAMILYCARDNUMBER = SG.FAMILYCARDNUMBER,  GEN_VOTERID = SG.VOTERID ,  GEN_OCCUPATION = SG.OCCUPATION,  GEN_ANNUALINCOME = SG.ANNUALINCOME,  GEN_MUNICIPALITYID = MUNI.VALUE , 
		GEN_TOWNPANCHAYATID = TOWN.VALUE ,  GEN_GENDER = GENDER.VALUE ,  GEN_RELIGION = RELIGION.VALUE ,  GEN_ISSANITARYWORKER = ISSANITARYWORKER,  GEN_ISAVAILEDANYASSISTANCE = ISAVAILEDANYASSISTANCE,  GEN_REFNO = REFNO, 
		GEN_AGE = SG.AGE ,  GEN_DATEOFBIRTH = SG.DATEOFBIRTH ,  GEN_NOOFMEMBERSINSHG = NOOFMEMBERSINSHG,  GEN_PRESENT_DISTRICTID = '',  GEN_PRESENT_TALUKID='' ,  GEN_PRESENT_VILLAGE= '', 
		GEN_PRESENT_STREET1= '',  GEN_PRESENT_STREET2='' ,  GEN_PRESENT_PINCODE= '',  GEN_SAMEASPERMENENTADDRESS='' ,  GEN_PANNUMBER= '',  GEN_PARLIAMENTARYCONSTITUTIONID='' , 
		GEN_CORPORATIONID= CORP.VALUE ,  GEN_MAKKALUDANMUDHALVAR = SG.MAKKALUDANMUDHALVAR,  GEN_LOCALBODY = '',  COST_FINANCE_PROMOTORSCOST= SC.FINANCE_PROMOTORSCOST ,  COST_FINANCE_LOAN = SC.FINANCE_LOAN,  COST_FINANCE_TOTAL = SC.FINANCE_TOTAL,
			
		COST_BANKID = BANK.VALUE  ,  COST_BRANCHID = BRANCH.VALUE ,  COST_IFSC = SC.IFSC,  COST_PROJECTORQUOTATIONAMOUNT = SC.PROJECTORQUOTATIONAMOUNT,  COST_DATE = SC.DATE,  COST_AUTHORITY = SC.AUTHORITY , 
		COST_BRANCHADDRESS = SC.BRANCHADDRESS,  COST_COMPANYNAME = SC.COMPANYNAME ,  COST_COMPANYGST = SC.COMPANYGST,  COST_AMOUNT = SC.AMOUNT ,  COST_SUBSIDYAMOUNT = SC.SUBSIDYAMOUNT ,  COST_SUBSIDYPERSCHEME = SUBSIDYPERSCHEME, 
		COST_NSDFC = SC.NSDFC,  COST_NSTFDC = SC.NSTFDC,  COST_TINNO = SC.TINNO ,  COST_SALESREVENUE = SC.SALESREVENUE ,  COST_EXPENDITUREFORNORMALYEAROFOPRE = SC.EXPENDITUREFORNORMALYEAROFOPRE,  COST_SKILLREQUIREMENT = SC.SKILLREQUIREMENT , 

		COST_RAWMATERIALREQUIRMENT = SC.RAWMATERIALREQUIRMENT ,  COST_POWERREQUIRMENT = SC.POWERREQUIRMENT,  COST_ACCOUNTNUMBER = SC.ACCOUNTNUMBER ,  TRADE_TRADEID = STA.TRADEID,  TRADE_DOMAINID = DOMAIN.VALUE ,  TRADE_SUBDOMAINID = SUBDOMAIN.VALUE , 
		TRADE_SUBDOMAINOTHERS = STA.SUBDOMAINOTHERS,  TRADE_ACTIVITYID = ACTI.VALUE ,  TRADE_ACTIVITYOTHERS = STA.ACTIVITYOTHERS,  TRADE_PROJECTCOST = STA.PROJECTCOST ,  TRADE_COSTOFLANDBUILDINGRAWMATERIAL = STA.COSTOFLANDBUILDINGRAWMATERIAL ,  AP.COSTOFMACHINERY = STA.COSTOFMACHINERY, 
		TRADE_MISCELLANEOUSCOST = STA.MISCELLANEOUSCOST,  TRADE_WORKINGCAPITAL = STA.WORKINGCAPITAL ,  TRADE_TOTAL = STA.TOTAL,  AP.TRADELOCATION_DISTRICTID = '',  TRADE_TRADELOCATION_TALUKID= '',  TRADE_TRADELOCATION_VILLAGE
		= '',  TRADE_TRADELOCATION_STREET1 = STA.TRADELOCATION_STREET1 ,  TRADE_TRADELOCATION_STREET2 = STA.TRADELOCATION_STREET2 ,  TRADE_TRADELOCATION_PINCODE = STA.TRADELOCATION_PINCODE,  TRADE_SKILLREQUIREMENT = STA.SKILLREQUIREMENT,  TRADE_ISTRAINEDUNDERNSKFDC = STA.ISTRAINEDUNDERNSKFDC,  TRADE_BENEFICIARYCATEGORY
		= STA.BENEFICIARYCATEGORY ,  TRADE_MSIDNO = MSIDNO,  TRADE_RELATIONWITHSAFAIKARAMACHARI = RELATIONWITHSAFAIKARAMACHARI,  TRADE_PREVIOUSNSKFDCLOANDETAILS = PREVIOUSNSKFDCLOANDETAILS,  TRADE_PREVIOUSNSKFDCLOANAVAILEDFOR = PREVIOUSNSKFDCLOANAVAILEDFOR ,  TRADE_PREVIOUSNSKFDCLOANTRADEANDYEAR = PREVIOUSNSKFDCLOANTRADEANDYEAR,  TRADE_PREVIOUSNSKFDCLOANAMOUNT = PREVIOUSNSKFDCLOANAMOUNT,
			
		TRADE_NAMEOFTHEORGANIZATIONAPPLICANTWORKING = NAMEOFTHEORGANIZATIONAPPLICANTWORKING,  TRADE_WORKINGORGANIZATIONADDRESS = WORKINGORGANIZATIONADDRESS,  TRADE_ISPRIOREXPERIENCEINRELEVANTFIELD = ISPRIOREXPERIENCEINRELEVANTFIELD,  TRADE_COSTOFFIXEDASSETS = STA.COSTOFFIXEDASSETS,  LAND_DETAILSOFLANDOWNER = DETAILSOFLANDOWNER ,  LAND_TALUK
		= TALU.VALUE ,  LAND_VILLAGE = SL.VILLAGE,  LAND_SURVEYNUMBER = SL.SURVEYNUMBER,  LAND_EXTEND = EXTEND,  LAND_DETAILSOFDEVELOPMENTACTIVITIES = DETAILSOFDEVELOPMENTACTIVITIES,  LAND_OWNERNAME = OWNERNAME,  LAND_STREET1
		= SL.STREET1,  LAND_STREET2 = SL.STREET2 ,  LAND_VILLAGEORCITY ='' ,  LAND_OWNERVILLAGE= OWNERVILLAGE,  LAND_OWNERSURVEYNUMBER = OWNERSURVEYNUMBER,  LAND_OWNERDISTRICT = OWNDIST.VALUE  ,  LAND_OWNERTALUK
		= OWNTAL.VALUE ,  LAND_PINCODE = SL.PINCODE  ,  LAND_PROJECTCOST = SL.PROJECTCOST,  LAND_CLASSIFICATIONOFLAND = LANDCLASS.VALUE  ,  POWER_SURVEYNUMBER = SFTPS.SURVEYNUMBER ,  POWER_LANDPATTANO = SFTPS.LANDPATTANO,  POWER_WELLORBOREWELL
		= SFTPS.WELLORBOREWELL,  POWER_EBREGISTRATIONNUMBER = SFTPS.EBREGISTRATIONNUMBER,  POWER_AREAEBOFFICEAPPLICANTREGISTERED = SFTPS.AREAEBOFFICEAPPLICANTREGISTERED,  POWER_WAITINGLISTNUMBER = SFTPS.WAITINGLISTNUMBER ,  POWER_CONCERNEBOFFICE = SFTPS.CONCERNEBOFFICE,  POWER_EBLOADAPPLIED = SFTPS.EBLOADAPPLIED,  POWER_NAMEOFTHEVILLAGEEBCONNECTION
		= SFTPS.NAMEOFTHEVILLAGEEBCONNECTION ,  SGH_NAMEOFTHESGH = SSDH.NAMEOFTHESGH ,  SGH_NOOFMEMBERS = SSDH.NOOFMEMBERS ,  SGH_CERTIFICATIONGRADE = SSDH.CERTIFICATIONGRADE,  SGH_DATETOFISSUE = SSDH.DATETOFISSUE,  SGH_BANKACCOUNTNUMBER = SSDH.BANKACCOUNTNUMBER ,  SGH_DATEOFOPENINGOFBANKACCOUNT
		= SSDH.DATEOFOPENINGOFBANKACCOUNT,  SGH_ISGROUPRECCOMENDED = SSDH.ISGROUPRECCOMENDED ,  SGH_ACITIVITYFORWHICHFINANCIAL = SSDH.ACITIVITYFORWHICHFINANCIAL,  SGH_SKILLREQUIREMENT = SSDH.SKILLREQUIREMENT ,  SGH_YEAR1 = SSDH.YEAR1 ,  SGH_YEAR1NETPROFIT = SSDH.YEAR1NETPROFIT,  SGH_YEAR2 = SSDH.YEAR2, 
		SGH_YEAR2NETPROFIT = SSDH.YEAR2NETPROFIT,  SGH_YEAR3 = SSDH.YEAR3,  SGH_YEAR3NETPROFIT = SSDH.YEAR3NETPROFIT,  FILTER_UPDATEDDATE = M.UPDATEDDATE,  FILTER_DISTRICTID = SG.DISTRICTID ,  FILTER_STATUSID = CSM.ID, 
		FILTER_BANKID = SC.BANKID,  FILTER_BRANCHID = SC.BRANCHID,  FILTER_CREATEDDATE = M.CREATEDDATE
		WHERE AP.MASTERID = pId;
    ELSE
		INSERT INTO REPORT_APP_INFO(
		  MASTERID ,SCHEMEID, SCHEMECODE, SCHEMENAME, TEMPORARYNUMBER, APPLICATIONNUMBER, GEN_FATHERSNAME,
		STATUSNAME, STATUSCODE, GEN_FIRSTNAME, GEN_LASTNAME, GEN_CASTE, GEN_SUBCASTE,
		GEN_MOBILE, GEN_ALTERNATEMOBILE, GEN_EMALID, GEN_EDUCATIONALQUALIFICATION, GEN_EDUCATIONIDS, GEN_DIFFERENTIALABILITYIDS,
		GEN_ISMEMBERINSGH, GEN_DISTRICTID, GEN_TALUKID, GEN_VILLAGE, GEN_STREET1, GEN_STREET2,
		GEN_PINCODE, GEN_LOCATIONID, GEN_BLOCKID, GEN_VILLAGEPANCHAYATID, GEN_WARDID, GEN_ASSEMBLYCONSTITUTIONID,
		GEN_AADHARNUMBER, GEN_FAMILYCARDNUMBER, GEN_VOTERID, GEN_OCCUPATION, GEN_ANNUALINCOME, GEN_MUNICIPALITYID,
		GEN_TOWNPANCHAYATID, GEN_GENDER, GEN_RELIGION, GEN_ISSANITARYWORKER, GEN_ISAVAILEDANYASSISTANCE, GEN_REFNO,
		GEN_AGE, GEN_DATEOFBIRTH, GEN_NOOFMEMBERSINSHG, GEN_PRESENT_DISTRICTID, GEN_PRESENT_TALUKID, GEN_PRESENT_VILLAGE,
		GEN_PRESENT_STREET1, GEN_PRESENT_STREET2, GEN_PRESENT_PINCODE, GEN_SAMEASPERMENENTADDRESS, GEN_PANNUMBER, GEN_PARLIAMENTARYCONSTITUTIONID,
		GEN_CORPORATIONID, GEN_MAKKALUDANMUDHALVAR, GEN_LOCALBODY, COST_FINANCE_PROMOTORSCOST, COST_FINANCE_LOAN, COST_FINANCE_TOTAL,
		COST_BANKID, COST_BRANCHID, COST_IFSC, COST_PROJECTORQUOTATIONAMOUNT, COST_DATE, COST_AUTHORITY,
		COST_BRANCHADDRESS, COST_COMPANYNAME, COST_COMPANYGST, COST_AMOUNT, COST_SUBSIDYAMOUNT, COST_SUBSIDYPERSCHEME,
		COST_NSDFC, COST_NSTFDC, COST_TINNO, COST_SALESREVENUE, COST_EXPENDITUREFORNORMALYEAROFOPRE, COST_SKILLREQUIREMENT,
		COST_RAWMATERIALREQUIRMENT, COST_POWERREQUIRMENT, COST_ACCOUNTNUMBER, TRADE_TRADEID, TRADE_DOMAINID, TRADE_SUBDOMAINID,
		TRADE_SUBDOMAINOTHERS, TRADE_ACTIVITYID, TRADE_ACTIVITYOTHERS, TRADE_PROJECTCOST, TRADE_COSTOFLANDBUILDINGRAWMATERIAL, COSTOFMACHINERY,
		TRADE_MISCELLANEOUSCOST, TRADE_WORKINGCAPITAL, TRADE_TOTAL, TRADELOCATION_DISTRICTID, TRADE_TRADELOCATION_TALUKID, TRADE_TRADELOCATION_VILLAGE
		, TRADE_TRADELOCATION_STREET1, TRADE_TRADELOCATION_STREET2, TRADE_TRADELOCATION_PINCODE, TRADE_SKILLREQUIREMENT, TRADE_ISTRAINEDUNDERNSKFDC, TRADE_BENEFICIARYCATEGORY
		, TRADE_MSIDNO, TRADE_RELATIONWITHSAFAIKARAMACHARI, TRADE_PREVIOUSNSKFDCLOANDETAILS, TRADE_PREVIOUSNSKFDCLOANAVAILEDFOR, TRADE_PREVIOUSNSKFDCLOANTRADEANDYEAR, TRADE_PREVIOUSNSKFDCLOANAMOUNT,
		TRADE_NAMEOFTHEORGANIZATIONAPPLICANTWORKING, TRADE_WORKINGORGANIZATIONADDRESS, TRADE_ISPRIOREXPERIENCEINRELEVANTFIELD, TRADE_COSTOFFIXEDASSETS, LAND_DETAILSOFLANDOWNER, LAND_TALUK
		, LAND_VILLAGE, LAND_SURVEYNUMBER, LAND_EXTEND, LAND_DETAILSOFDEVELOPMENTACTIVITIES, LAND_OWNERNAME, LAND_STREET1
		, LAND_STREET2, LAND_VILLAGEORCITY, LAND_OWNERVILLAGE, LAND_OWNERSURVEYNUMBER, LAND_OWNERDISTRICT, LAND_OWNERTALUK
		, LAND_PINCODE, LAND_PROJECTCOST, LAND_CLASSIFICATIONOFLAND, POWER_SURVEYNUMBER, POWER_LANDPATTANO, POWER_WELLORBOREWELL
		, POWER_EBREGISTRATIONNUMBER, POWER_AREAEBOFFICEAPPLICANTREGISTERED, POWER_WAITINGLISTNUMBER, POWER_CONCERNEBOFFICE, POWER_EBLOADAPPLIED, POWER_NAMEOFTHEVILLAGEEBCONNECTION
		, SGH_NAMEOFTHESGH, SGH_NOOFMEMBERS, SGH_CERTIFICATIONGRADE, SGH_DATETOFISSUE, SGH_BANKACCOUNTNUMBER, SGH_DATEOFOPENINGOFBANKACCOUNT
		, SGH_ISGROUPRECCOMENDED, SGH_ACITIVITYFORWHICHFINANCIAL, SGH_SKILLREQUIREMENT, SGH_YEAR1, SGH_YEAR1NETPROFIT, SGH_YEAR2,
		SGH_YEAR2NETPROFIT, SGH_YEAR3, SGH_YEAR3NETPROFIT, FILTER_UPDATEDDATE, FILTER_DISTRICTID, FILTER_STATUSID, 
		FILTER_BANKID, FILTER_BRANCHID , FILTER_CREATEDDATE
		)
		
		SELECT M.ID, M.SCHEMEID,  M.SCHEMECODE, M.SCHEMENAME, M.TEMPORARYNUMBER, M.APPLICATIONNUMBER, SG.FATHERSNAME,
		 CSM.STATUSNAME, M.STATUSCODE, SG.FIRSTNAME, SG.LASTNAME, CASTE.VALUE , SUBCASTE.VALUE ,
		 SG.MOBILE, SG.ALTERNATEMOBILE, SG.EMALID, EDU.VALUE EDUCATIONALQUALIFICATION, (SELECT GROUP_CONCAT(VALUE) FROM MASTER_CONFIGURATION_DEPENDENT_VALUES WHERE FIND_IN_SET(ID, SG.EDUCATIONIDS)) EDUCATIONIDS,(SELECT GROUP_CONCAT(VALUE) FROM MASTER_CONFIGURATION_VALUES WHERE FIND_IN_SET(ID, SG.DIFFERENTIALABILITYIDS)) DIFFERENTIALABILITYIDS,
		SG.ISMEMBERINSGH,DIST.VALUE GENDISTRICT, TAL.VALUE GENTALUK, SG.VILLAGE GENVILLAGE, SG.STREET1, SG.STREET2,
		SG.PINCODE, SG.LOCATIONID, BLOCKS.VALUE BLOCKS, VILL.VALUE VILLAGEPANCHAYAT , SG.WARDID WARD, ASS.VALUE ASSEMBLYCONSTITUTION,
		SG.AADHARNUMBER, SG.FAMILYCARDNUMBER, SG.VOTERID, SG.OCCUPATION, SG.ANNUALINCOME, MUNI.VALUE MUNICIPALITY,
		 TOWN.VALUE TOWNPANCHAYAT, GENDER.VALUE GENDER, RELIGION.VALUE RELIGION, ISSANITARYWORKER, ISAVAILEDANYASSISTANCE, REFNO,
		 SG.AGE GENAGE, SG.DATEOFBIRTH GENDOB, NOOFMEMBERSINSHG, '', '' , '',
		 '','','','', '', '',
		 CORP.VALUE CORPORATION , SG.MAKKALUDANMUDHALVAR, '', SC.FINANCE_PROMOTORSCOST, SC.FINANCE_LOAN, SC.FINANCE_TOTAL,
		 BANK.VALUE BANK, BRANCH.VALUE BRANCH, SC.IFSC, SC.PROJECTORQUOTATIONAMOUNT, SC.DATE, SC.AUTHORITY,
		SC.BRANCHADDRESS, SC.COMPANYNAME, SC.COMPANYGST, SC.AMOUNT, SC.SUBSIDYAMOUNT, SUBSIDYPERSCHEME,
		SC.NSDFC , SC.NSTFDC, SC.TINNO , SC.SALESREVENUE, SC.EXPENDITUREFORNORMALYEAROFOPRE, SC.SKILLREQUIREMENT ,
		SC.RAWMATERIALREQUIRMENT , SC.POWERREQUIRMENT , SC.ACCOUNTNUMBER , STA.TRADEID, DOMAIN.VALUE DOMAIN, SUBDOMAIN.VALUE SUBDOMAIN,
		STA.SUBDOMAINOTHERS, ACTI.VALUE ACTIVITY, STA.ACTIVITYOTHERS, STA.PROJECTCOST, STA.COSTOFLANDBUILDINGRAWMATERIAL, STA.COSTOFMACHINERY,
		STA.MISCELLANEOUSCOST, STA.WORKINGCAPITAL, STA.TOTAL, '', '','',
		 STA.TRADELOCATION_STREET1, STA.TRADELOCATION_STREET2, STA.TRADELOCATION_PINCODE, STA.SKILLREQUIREMENT, STA.ISTRAINEDUNDERNSKFDC, STA.BENEFICIARYCATEGORY,
		 MSIDNO, RELATIONWITHSAFAIKARAMACHARI, PREVIOUSNSKFDCLOANDETAILS, PREVIOUSNSKFDCLOANAVAILEDFOR, PREVIOUSNSKFDCLOANTRADEANDYEAR, PREVIOUSNSKFDCLOANAMOUNT,
		 NAMEOFTHEORGANIZATIONAPPLICANTWORKING, WORKINGORGANIZATIONADDRESS, ISPRIOREXPERIENCEINRELEVANTFIELD, STA.COSTOFFIXEDASSETS, DETAILSOFLANDOWNER, TALU.VALUE TALUK,
		 SL.VILLAGE, SL.SURVEYNUMBER, EXTEND, DETAILSOFDEVELOPMENTACTIVITIES, OWNERNAME, SL.STREET1,
		 SL.STREET2,'', OWNERVILLAGE, OWNERSURVEYNUMBER, OWNDIST.VALUE OWNERDISTRICT, OWNTAL.VALUE OWNERTALUK,
		 SL.PINCODE LANDPINCODE , SL.PROJECTCOST, LANDCLASS.VALUE CLASSIFICATIONOFLAND , SFTPS.SURVEYNUMBER, SFTPS.LANDPATTANO, SFTPS.WELLORBOREWELL,
		 SFTPS.EBREGISTRATIONNUMBER, SFTPS.AREAEBOFFICEAPPLICANTREGISTERED, SFTPS.WAITINGLISTNUMBER, SFTPS.CONCERNEBOFFICE, SFTPS.EBLOADAPPLIED, SFTPS.NAMEOFTHEVILLAGEEBCONNECTION ,
		  SSDH.NAMEOFTHESGH, SSDH.NOOFMEMBERS, SSDH.CERTIFICATIONGRADE, SSDH.DATETOFISSUE, SSDH.BANKACCOUNTNUMBER, SSDH.DATEOFOPENINGOFBANKACCOUNT
		, SSDH.ISGROUPRECCOMENDED, SSDH.ACITIVITYFORWHICHFINANCIAL, SSDH.SKILLREQUIREMENT, SSDH.YEAR1, SSDH.YEAR1NETPROFIT, SSDH.YEAR2,
		SSDH.YEAR2NETPROFIT, SSDH.YEAR3, SSDH.YEAR3NETPROFIT, M.UPDATEDDATE, SG.DISTRICTID, CSM.ID, 
		SC.BankId, SC.BRANCHID ,  M.CREATEDDATE 

		FROM SCHEME_MASTERDETAILS M
		INNER JOIN CONFIG_STATUSMASTER CSM ON CSM.STATUSCODE =M.STATUSCODE
		INNER JOIN SCHEME_GENERALDETAILS SG ON SG.MASTERID= M.ID
		LEFT JOIN MASTER_CONFIGURATION_VALUES CASTE ON CASTE.ID =SG.CASTE
		LEFT JOIN MASTER_CONFIGURATION_VALUES RELIGION ON RELIGION.ID =SG.RELIGION
		LEFT JOIN MASTER_CONFIGURATION_VALUES GENDER ON GENDER.ID =SG.GENDER
		INNER JOIN MASTER_CONFIGURATION_VALUES EDU ON EDU.ID =SG.EDUCATIONALQUALIFICATION
		LEFT JOIN MASTER_CONFIGURATION_VALUES DIST ON DIST.ID =SG.DISTRICTID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES TAL ON TAL.ID =SG.TALUKID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES BLOCKS ON BLOCKS.ID =SG.BLOCKID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES VILL ON VILL.ID =SG.VILLAGEPANCHAYATID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES ASS ON ASS.ID =SG.ASSEMBLYCONSTITUTIONID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES MUNI ON MUNI.ID =SG.MUNICIPALITYID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES CORP ON MUNI.ID =SG.CORPORATIONID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES TOWN ON TOWN.ID =SG.TOWNPANCHAYATID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES SUBCASTE ON SUBCASTE.ID =SG.SUBCASTE
		LEFT JOIN SCHEME_EDP_COSTDETAILS SC ON SC.MASTERID= M.ID
		LEFT JOIN MASTER_CONFIGURATION_VALUES BANK ON BANK.ID =SC.BANKID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES BRANCH ON BRANCH.ID =SC.BRANCHID
		LEFT JOIN SCHEME_TRADEDETAILS STA ON STA.MASTERID= M.ID
		LEFT JOIN MASTER_CONFIGURATION_VALUES DOMAIN ON DOMAIN.ID =STA.DOMAINID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES SUBDOMAIN ON SUBDOMAIN.ID =STA.SUBDOMAINID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES ACTI ON ACTI.ID =STA.ACTIVITYID
		LEFT JOIN SCHEME_LP_DETAILS SL ON SL.MASTERID= M.ID
		LEFT JOIN MASTER_CONFIGURATION_VALUES LANDCLASS ON LANDCLASS.ID =SL.CLASSIFICATIONOFLAND
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES TALU ON TALU.ID =SL.TALUK
		LEFT JOIN MASTER_CONFIGURATION_VALUES OWNDIST ON OWNDIST.ID =SL.OWNERDISTRICT
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES OWNTAL ON OWNTAL.ID =SL.OWNERTALUK
		LEFT JOIN SCHEME_FTPS_DETAILS SFTPS ON SFTPS.MASTERID= M.ID
		LEFT JOIN SCHEME_SHG_DETAILS SSDH ON  SSDH.MASTERID= M.ID		
		LEFT JOIN SCHEME_NSES_PARTICULARSOFTHECOURSE EDUQ ON EDUQ.MASTERID= M.ID
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES EDUCOAPPCASTE ON EDUCOAPPCASTE.ID =EDUQ.COBORROWERSSCAST
		LEFT JOIN MASTER_CONFIGURATION_VALUES EDUCOAPPRELIGION ON EDUCOAPPRELIGION.ID =EDUQ.COBORROWERSSCOMMUNITY
		LEFT JOIN MASTER_CONFIGURATION_VALUES EDUCODIST ON EDUCODIST.ID = EDUQ.COBORROWERSSDISTRICT
		LEFT JOIN MASTER_CONFIGURATION_DEPENDENT_VALUES EDUCOTAL ON EDUCOTAL.ID = EDUQ.COBORROWERSSTALUK
		WHERE M.ID = pId;
    END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `GetCallLetter_Statuses` */

/*!50003 DROP PROCEDURE IF EXISTS  `GetCallLetter_Statuses` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `GetCallLetter_Statuses`(p_DistrictId INT, p_SchemeId INT)
BEGIN
	DECLARE CLSSID INT;
	DECLARE StatusId_k INT;
    
    SET CLSSID = (SELECT Id FROM config_statusmaster WHERE StatusCode='CALLLETTERSENT' LIMIT 1);
    
    SET StatusId_k = (SELECT StatusId FROM config_schemestatusmapping WHERE SchemeId=p_SchemeId AND SortOrder=(
		SELECT (cc.SortOrder-1) FROM config_schemestatusmapping cc WHERE cc.StatusId=CLSSID AND cc.SchemeId=p_SchemeId LIMIT 1
    ) LIMIT 1);
    
    SELECT StatusCode FROM config_statusmaster WHERE Id in (CLSSID, StatusId_k);
END */$$
DELIMITER ;

/* Procedure structure for procedure `GetSchemeSubsidyConfiguration` */

/*!50003 DROP PROCEDURE IF EXISTS  `GetSchemeSubsidyConfiguration` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `GetSchemeSubsidyConfiguration`(`pSchemeId` INT, `pCommunityId` INT)
BEGIN
	SELECT CC.Id,CC.SchemeId,CC.CommunityId,CC.SubsidyCost, CC.SubsidyPercentage, CS.SchemeName, MC.Value FROM config_scheme_subsidy_configuration CC
    INNER JOIN config_schememaster CS ON CS.Id= CC.SchemeId
    INNER JOIN master_configuration_values MC ON MC.Id = CC.CommunityId
    WHERE ((CC.SchemeId = pSchemeId  AND pSchemeId>0) or pSchemeId=0) and
			((CC.CommunityId = pCommunityId  AND pCommunityId>0) or pCommunityId=0) ;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Infographics_Delete` */

/*!50003 DROP PROCEDURE IF EXISTS  `Infographics_Delete` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Infographics_Delete`(`pId` TEXT)
BEGIN
	DELETE FROM infographics WHERE ID IN (
    SELECT Id FROM (
	select in1.Id  from infographics in1
	left join infographics in2 on in2.ParentNodeId = in1.Id
	left join infographics in3 on in3.ParentNodeId = in2.Id
	where in1.Id=pId
	UNION
	select in2.Id  from infographics in1
	left join infographics in2 on in2.ParentNodeId = in1.Id
	left join infographics in3 on in3.ParentNodeId = in2.Id
	where in1.Id=pId
	UNION
	select in3.Id  from infographics in1
	left join infographics in2 on in2.ParentNodeId = in1.Id
	left join infographics in3 on in3.ParentNodeId = in2.Id
	where in1.Id=pId) as T
    );
	SELECT 1;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Infographics_GetidstoDelete` */

/*!50003 DROP PROCEDURE IF EXISTS  `Infographics_GetidstoDelete` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Infographics_GetidstoDelete`(`pId` INT)
BEGIN
	SELECT id,Schemes, ParentNodeId FROM  (SELECT * FROM infographics ORDER BY ParentNodeId, id) tablename, (SELECT @pv :=pId) initialisation
			WHERE   find_in_set(ParentNodeId, @pv) > 0 AND     @pv := concat(@pv, ',', id);
END */$$
DELIMITER ;

/* Procedure structure for procedure `Infographics_getList` */

/*!50003 DROP PROCEDURE IF EXISTS  `Infographics_getList` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Infographics_getList`(`pId` INT, `pParentNodeId` INT)
BEGIN
	SELECT Id, NodeName,
    ParentNodeId,
    (select NodeName from Infographics where Id=ig.ParentNodeId limit 1) as ParentNodeName,
    IsLeaf,Schemes,IsFromGroup,IsParentasLeaf FROM Infographics ig
    WHERE (Id = pId  OR pId=0 ) AND  (ParentNodeId = pParentNodeId  OR pParentNodeId=0 );
END */$$
DELIMITER ;

/* Procedure structure for procedure `Infographics_SaveChild` */

/*!50003 DROP PROCEDURE IF EXISTS  `Infographics_SaveChild` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Infographics_SaveChild`(`pId` INT, `pNodeName` VARCHAR(400), `pParentNodeId` INT, `pIsLeaf` BOOL, `pIsParentasLeaf` BOOL, `pIsFromGroup` BOOL, `pSchemes` TEXT, `pSavedBy` INT, `pSavedDate` DATETIME)
BEGIN
	IF(pIsFromGroup= TRUE)
    THEN
		UPDATE Infographics SET IsLeaf=pIsLeaf,IsParentasLeaf=pIsParentasLeaf,Schemes=pSchemes,
		UpdatedBy =pSavedBy ,UpdatedDate= pSavedDate
		WHERE Id = pParentNodeId;
		SELECT pId;
	ELSE IF((SELECT COUNT('X') FROM Infographics WHERE NodeName=pNodeName AND Id != pId)>0 )
    THEN 
		SELECT -2;
	ELSE IF(pId=0)
    THEN
		INSERT INTO Infographics(NodeName,ParentNodeId,IsLeaf,Schemes, CreatedBy,CreatedDate) 
        VALUES(pNodeName,pParentNodeId,pIsLeaf,pSchemes,pSavedBy,pSavedDate);
		SELECT @@iDENTITY;
	ELSE 
		UPDATE Infographics SET NodeName=pNodeName,ParentNodeId=pParentNodeId,IsLeaf=pIsLeaf,Schemes=pSchemes,
        UpdatedBy =pSavedBy ,UpdatedDate= pSavedDate
        WHERE Id = pId;
        SELECT pId;
	END IF;
	END IF;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_DeleteLoanDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_DeleteLoanDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_DeleteLoanDetails`(`pId` INT, `ptype` TEXT, `pDeletedBy` INT, `pDeletedDate` DATETIME)
BEGIN
	
    IF(ptype='CONFIG')
    THEN
		UPDATE loan_calculationconfiguration SET Deletedby =pDeletedBy, DeletedDate=pDeletedDate WHERE  Id = pId;
    ELSE
		UPDATE loan_calculationconfiginrange SET Deletedby =pDeletedBy, DeletedDate=pDeletedDate WHERE  Id = pId;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_GetLoanApplicationById` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_GetLoanApplicationById` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_GetLoanApplicationById`(`pLoanId` INT, `pmasterId` INT)
BEGIN
	IF(pLoanId=0)
    THEN
		SELECT la.`Id`,    la.`MasterId`,     la.`RunningNumber`,     la.`Prefix`,     la.`Suffix`,    `LoanNumber`,    `LoanSanctionedAmount`,
		`SubsidyAmount`,    `LoanAmount`,    `InterestPercentage`,    `LoanTenureMax`,    `LoanPaymentTenureChosen`,
		`EMIStartsFrom`,    `LoanScheduledType`,    `EMIAmount`,    `TotalPaymentPayable`,    `ToatalPaid`,    `BalanceAmount`,    `EMIClosedDate`,
		 la.`CreatedBy`,     la.`CreatedDate`,    la.`Updatedby`,     la.`UpdatedDate`,       `TotalInterestAmount`
		,ApplicationRunningNumber,sg.Caste, Mobile,EmalId,sm.SchemeId, 0 HistoryCount,sm.ApplicationNumber,sg.FirstName  ,
		sg.LastName ,( select case when sm.SchemeCode = 'NSES' then  sum(Actual_TuitionFees + 
		Actual_ExaminationFees + 
		Actual_BookOrStationaryOrEquipmentFees +  
		Actual_HostelFees +  
		Actual_MessFees + 
		Actual_OtherFees) else sc.Finance_Loan end   as actualFees from scheme_masterdetails sm
        left join scheme_edu_loan_amount_detail la   on la.MasterId = sm.id 
        left join scheme_edp_costdetails sc on sc.MasterId = sm.id where sm.Id=pMasterId   or sm.ParentId =pmasterId
        group by sc.MasterId,Finance_Loan,SchemeCode )  actualFees,
		( select case when sm.SchemeCode = 'NSES' then  sum(Required_TuitionFees +
		Required_ExaminationFees +
		Required_BookOrStationaryOrEquipmentFees +
		Required_HostelFees + 
		Required_MessFees +
		Required_OtherFees) else sc.Finance_Loan end   as LoanFees from scheme_masterdetails sm
        left join scheme_edu_loan_amount_detail la   on la.MasterId = sm.id 
        left join scheme_edp_costdetails sc on sc.MasterId = sm.id  where sm.Id=pMasterId   or sm.ParentId =pmasterId
         group by sc.MasterId,Finance_Loan,SchemeCode)LoanFees
        FROM  scheme_masterdetails sm
        inner join scheme_generaldetails sg on sg.MasterId = sm.id
        left join `loan_applicationpaymentmaster` la on la.MasterId = sm.id where sm.id = pmasterId;
	ELSE
    SELECT la.`Id`,    la.`MasterId`,     la.`RunningNumber`,     la.`Prefix`,     la.`Suffix`,    `LoanNumber`,    `LoanSanctionedAmount`,
		`SubsidyAmount`,    `LoanAmount`,    `InterestPercentage`,    `LoanTenureMax`,    `LoanPaymentTenureChosen`,
		`EMIStartsFrom`,    `LoanScheduledType`,    `EMIAmount`,    `TotalPaymentPayable`,    `ToatalPaid`,    `BalanceAmount`,    `EMIClosedDate`,
		 la.`CreatedBy`,     la.`CreatedDate`,    la.`Updatedby`,     la.`UpdatedDate`,       `TotalInterestAmount`
		,ApplicationRunningNumber,sg.Caste, Mobile,EmalId,sm.SchemeId,
        (select count(lp.id) from loan_applicationpaymenthistory lp where LoanPaymentMasterId = la.id) as HistoryCount,sm.ApplicationNumber,sg.FirstName  ,
		sg.LastName,( select case when sm.SchemeCode = 'NSES' then sum(Actual_TuitionFees + 
		Actual_ExaminationFees + 
		Actual_BookOrStationaryOrEquipmentFees +  
		Actual_HostelFees +  
		Actual_MessFees + 
		Actual_OtherFees) else sc.Finance_Loan end as actualFees from scheme_masterdetails sm
        left join scheme_edu_loan_amount_detail la   on la.MasterId = sm.id 
        left join scheme_edp_costdetails sc on sc.MasterId = sm.id where sm.Id=pMasterId   or sm.ParentId =pmasterId 
        group by sc.MasterId,Finance_Loan,SchemeCode )  actualFees,
		( select  case when sm.SchemeCode = 'NSES' then sum(Required_TuitionFees +
		Required_ExaminationFees +
		Required_BookOrStationaryOrEquipmentFees +
		Required_HostelFees + 
		Required_MessFees +
		Required_OtherFees) else sc.Finance_Loan end  as LoanFees from scheme_masterdetails sm
        left join scheme_edu_loan_amount_detail la   on la.MasterId = sm.id 
        left join scheme_edp_costdetails sc on sc.MasterId = sm.id  where sm.Id=pMasterId   or sm.ParentId =pmasterId 
        group by sc.MasterId,Finance_Loan,SchemeCode )LoanFees
        FROM  `loan_applicationpaymentmaster`  la
        inner join scheme_masterdetails sm on la.MasterId = sm.id
        inner join scheme_generaldetails sg on sg.MasterId = sm.id
		where la.Id=pLoanId;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_GetLoanById` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_GetLoanById` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_GetLoanById`(`pLoanId` INT)
BEGIN
	SELECT sg.id,sg.MasterId,sg.RunningNumber,sg.Prefix,sg.Suffix,LoanNumber,LoanSanctionedAmount,SubsidyAmount,LoanAmount,InterestPercentage,LoanTenureMax,
    LoanPaymentTenureChosen,EMIStartsFrom,LoanScheduledType,EMIAmount,TotalPaymentPayable,ToatalPaid,BalanceAmount,EMIClosedDate,TotalInterestAmount,
    sm.ApplicationNumber, sm.SchemeName, sd.FirstName, sd.LastName, sd.Mobile,sg.SubsidyPercentage,sg.PenaltyPercentage,sg.PenaltyAmount,
    sm.SchemeId
    FROM loan_applicationpaymentmaster sg
	INNER JOIN scheme_masterdetails sm on sm.Id =sg.MasterId
    INNER JOIN scheme_generaldetails sd on sd.MasterId=sm.Id
    where sg.Id=pLoanId;
    
    select Id,LoanPaymentMasterId,TotalPaymentPayable,ToatalPaid,BalanceAmount,CreatedBy,CreatedDate,
    LoanEMI,PreviousDue,Penalty,PaymentStatus,IsPrepayment,PaymentMadeDate
    from loan_applicationpaymenthistory
    where LoanPaymentMasterId=pLoanId;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_GetLoanCofigListBySchemeId` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_GetLoanCofigListBySchemeId` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_GetLoanCofigListBySchemeId`(`pSchemeId` INT)
BEGIN
	SELECT sg.Id, sg.SchemeId ,comm.Value Community ,CommunityId ,ValidFrom , ValidTo FROM loan_calculationconfiguration sg
	INNER JOIN master_configuration_values comm on comm.Id =sg.CommunityId 
    WHERE sg.SchemeId=pSchemeId AND IFNULL(sg.Deletedby,0)=0
    ORDER BY ValidFrom DESC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_GetLoanCongirationBySchemeId` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_GetLoanCongirationBySchemeId` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_GetLoanCongirationBySchemeId`(`pSchemeId` INT)
BEGIN
	SELECT lc.`Id`,    lc.`SchemeId`,    lc.`CommunityId`,    lc.`ValidFrom`,    lc.`ValidTo`
    FROM  `loan_calculationconfiguration` lc
    where SchemeId=pSchemeId and ifnull(lc.Deletedby,0)=0 ;
 
    SELECT cc.`LoanCalculationConfigurationId`,    cc.`LoanAmountRangeFrom`,    cc.`LoanAmountRangeTo`,    cc.`SubsidyPercentage`,    cc.`SubsidyAmount`,
    cc.`SubsidyFinalAmount`,    cc.`LoanInterestSCA`,    cc.`LoanInterestBeneficiary`,    cc.`LoanMaxDuration`,    cc.`PaymentInterval`,
    cc.`PenaltyPercentage`,    cc.`PenaltyAmount`,   cc.`PenaltyFinalAmount`
    FROM  `loan_calculationconfiginrange` cc 
    inner join  `loan_calculationconfiguration` cv  on cv.Id=cc.LoanCalculationConfigurationId
    where cv.SchemeId=pSchemeId and ifnull(cc.Deletedby,0)=0 and ifnull(cv.Deletedby,0)=0 ;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_GetLoanList` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_GetLoanList` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_GetLoanList`()
BEGIN
	SELECT sg.MasterId,sg.RunningNumber,sg.Prefix,sg.Suffix,LoanNumber,LoanSanctionedAmount,SubsidyAmount,LoanAmount,InterestPercentage,LoanTenureMax,
    LoanPaymentTenureChosen,EMIStartsFrom,LoanScheduledType,EMIAmount,TotalPaymentPayable,ToatalPaid,BalanceAmount,EMIClosedDate,
    sm.ApplicationNumber, sm.SchemeName, sd.FathersName, sd.LastName
    FROM loan_applicationpaymentmaster sg
	INNER JOIN scheme_masterdetails sm on sm.Id =sg.MasterId
    INNER JOIN scheme_generaldetails sd on sd.MasterId=sm.Id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_GetLoanRangeCofigListByLoanCofigId` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_GetLoanRangeCofigListByLoanCofigId` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_GetLoanRangeCofigListByLoanCofigId`(`pLoanCalculationConfigurationId` INT)
BEGIN
	SELECT s.Id, cs.SchemeCode,LoanCalculationConfigurationId,LoanAmountRangeFrom ,LoanAmountRangeTo ,SubsidyPercentage,SubsidyAmount,SubsidyFinalAmount ,
	LoanInterestSCA ,LoanInterestBeneficiary ,LoanMaxDuration ,PaymentInterval ,PenaltyPercentage ,PenaltyAmount ,PenaltyFinalAmount ,
     Gender,LoanMaxApprovalPercentage
	FROM loan_calculationconfiginrange S
    INNER JOIN loan_calculationconfiguration D ON D.ID= S.LoanCalculationConfigurationId
    INNER JOIN config_schememaster CS ON cs.id = d.SchemeId
    WHERE LoanCalculationConfigurationId=pLoanCalculationConfigurationId  AND IFNULL(s.Deletedby,0)=0
    ORDER BY LoanAmountRangeFrom DESC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_GetLoanRequestedAmount` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_GetLoanRequestedAmount` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_GetLoanRequestedAmount`(`pMasterId` INT)
BEGIN
	select sum(Actual_TuitionFees + 
		Actual_ExaminationFees + 
		Actual_BookOrStationaryOrEquipmentFees +  
		Actual_HostelFees +  
		Actual_MessFees + 
		Actual_OtherFees) as actualFees,
		sum(Required_TuitionFees +
		Required_ExaminationFees +
		Required_BookOrStationaryOrEquipmentFees +
		Required_HostelFees + 
		Required_MessFees +
		Required_OtherFees) as LoanFees 
	from scheme_edu_loan_amount_detail la
        inner join scheme_masterdetails sm on la.MasterId = sm.id where sm.Id=pMasterId   or sm.ParentId =pmasterId;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_GetValidFromToExists` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_GetValidFromToExists` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_GetValidFromToExists`(`pId` INT, `pSchemeId` INT, `pCommunityId` INT, `pValidFrom` DATETIME, `pValidTo` DATETIME)
BEGIN
	IF ((
     SELECT  count('X')  FROM loan_calculationconfiguration  
    WHERE SchemeId=pSchemeId  and id!=pId AND   CommunityId=pCommunityId  and ifnull(Deletedby,0)=0 and
    (CAST(pValidFrom AS DATETIME) between CAST( validfrom  AS DATETIME) and CAST(validto AS DATETIME)  or 
    CAST(pValidTo AS DATETIME) between CAST( validfrom  AS DATETIME) and CAST(validto AS DATETIME)  or 
     CAST( validfrom  AS DATETIME)  between CAST(pValidFrom AS DATETIME) and CAST(pValidTo AS DATETIME)   or
     CAST( validto  AS DATETIME)  between CAST(pValidFrom AS DATETIME) and CAST(pValidTo AS DATETIME) ))>0)
    THEN
    BEGIN
		SELECT 1;
    END;
    ELSE BEGIN
		SELECT 0;
    END;
    END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_GetValidRangeChoosen` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_GetValidRangeChoosen` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_GetValidRangeChoosen`(`pId` INT, `pLoanCalculationConfigurationIdId` INT, `pGender` VARCHAR(20), `pRangeFrom` DECIMAL, `pRangeTo` DECIMAL)
BEGIN
	IF EXISTS(
     SELECT 'X' FROM loan_calculationconfiginrange S
    INNER JOIN loan_calculationconfiguration D ON D.ID= S.LoanCalculationConfigurationId
    INNER JOIN config_schememaster CS ON cs.id = d.SchemeId 
    WHERE LoanCalculationConfigurationId=pLoanCalculationConfigurationIdId  and S.id!=pId 
    and ( (CS.SchemeCode = 'er' AND s.Gender =pGender) OR  CS.SchemeCode != 'er')
    and ifnull(S.Deletedby,0)=0 and    
    (CAST(pRangeFrom AS decimal) between CAST( LoanAmountRangeFrom  AS decimal) and CAST(LoanAmountRangeTo AS decimal)  or 
    CAST(pRangeTo AS decimal) between CAST( LoanAmountRangeFrom  AS decimal) and CAST(LoanAmountRangeTo AS decimal)  or 
     CAST( LoanAmountRangeFrom  AS decimal)  between CAST(pRangeFrom AS decimal) and CAST(pRangeTo AS decimal)   or
     CAST( LoanAmountRangeTo  AS decimal)  between CAST(pRangeFrom AS decimal) and CAST(pRangeTo AS decimal))
    )
    THEN
    BEGIN
		SELECT 1;
    END;
    ELSE BEGIN
		SELECT 0;
    END;
    END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_SaveApplication` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_SaveApplication` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_SaveApplication`(`pId` INT, `pMasterId` INT, `pSchemeId` INT, `pCommunityId` INT, `pRunningNumber` INT, `pPrefix` TEXT, `pSuffix` TEXT, `pLoanNumber` TEXT, `pLoanSanctionedAmount` DECIMAL(10,2), `pSubsidyAmount` DECIMAL(10,2), `pLoanAmount` DECIMAL(10,2), `pInterestPercentage` DECIMAL(10,2), `pLoanTenureMax` INT, `pLoanPaymentTenureChosen` INT, `pEMIStartsFrom` DATETIME, `pLoanScheduledType` TEXT, `pEMIAmount` DECIMAL(10,2), `pTotalPaymentPayable` DECIMAL(10,2), `pToatalPaid` DECIMAL(10,2), `pBalanceAmount` DECIMAL(10,2), `pTotalInterestAmount` DECIMAL(10,2), `pSavedBy` INT, `pSavedDate` DATETIME, `pSubsidyPercentage` DECIMAL(10,2), `pPenaltyPercentage` DECIMAL(10,2), `pPenaltyAmount` DECIMAL(10,2))
BEGIN 
	DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
		ROLLBACK;
        SELECT 0;
    END;
    START TRANSACTION;
    BEGIN
		declare pprunningNumber int;
		declare ppLoanNumber text;
		declare loanid int;
		set pprunningNumber = (SELECT ifnull( max(RunningNumber),0)  FROM loan_applicationpaymentmaster  ORDER BY RunningNumber DESC LIMIT 1 );
		set ppLoanNumber= CONCAT('LN', pprunningNumber + 1 );
        set loanid = (select ifnull((select Id from loan_applicationpaymentmaster where MasterId=pMasterId),0));
        
		if(pId=0 and loanid=0)
		then
			INSERT INTO  `loan_applicationpaymentmaster`(`Id`,`MasterId`,`RunningNumber`,`Prefix`,`Suffix`,`LoanNumber`,`LoanSanctionedAmount`,`SubsidyAmount`,
			`LoanAmount`,`InterestPercentage`,`LoanTenureMax`,`LoanPaymentTenureChosen`,`EMIStartsFrom`,`LoanScheduledType`,`EMIAmount`,`TotalPaymentPayable`,
			`ToatalPaid`,`BalanceAmount`,`CreatedBy`,`CreatedDate`,`TotalInterestAmount`,SubsidyPercentage,PenaltyPercentage,PenaltyAmount)
			VALUES
			(pId,pMasterId,pprunningNumber + 1,'LN',pSuffix,ppLoanNumber,pLoanSanctionedAmount,pSubsidyAmount,
			pLoanAmount,pInterestPercentage,pLoanTenureMax,pLoanPaymentTenureChosen,pEMIStartsFrom,pLoanScheduledType,
			pEMIAmount,pTotalPaymentPayable,pToatalPaid,pTotalPaymentPayable,pSavedBy,pSavedDate,pTotalInterestAmount,pSubsidyPercentage,pPenaltyPercentage,pPenaltyAmount);
			SELECT LAST_INSERT_ID();
		else
			UPDATE `loan_applicationpaymentmaster` SET  `MasterId` = pMasterId,`LoanSanctionedAmount` = pLoanSanctionedAmount,
			`SubsidyAmount` = pSubsidyAmount,`LoanAmount` = pLoanAmount,`InterestPercentage` = pInterestPercentage,
			`LoanTenureMax` = pLoanTenureMax,`LoanPaymentTenureChosen` =pLoanPaymentTenureChosen,`EMIStartsFrom` =pEMIStartsFrom,
			`LoanScheduledType` =pLoanScheduledType,`EMIAmount` = pEMIAmount,`TotalPaymentPayable` =pTotalPaymentPayable,
			`ToatalPaid` = pToatalPaid,`BalanceAmount` = pTotalPaymentPayable, `Updatedby` =pSavedBy,`UpdatedDate` = pSavedDate,
			`TotalInterestAmount` = pTotalInterestAmount,SubsidyPercentage=pSubsidyPercentage,PenaltyPercentage=pPenaltyPercentage,PenaltyAmount=pPenaltyAmount
			WHERE `Id` = pId;
			select pId;
		end if;
	END;
	COMMIT;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_SaveBulkPayment` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_SaveBulkPayment` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_SaveBulkPayment`(`pId` INT, `pToatalPaid` DECIMAL(10,2), `pSavedBy` INT, `pPaymentType` VARCHAR(100), `pPaymentMadeDate` DATETIME, `pSavedDate` DATETIME, `pDocument_Saved_FileName` TEXT, `pDocument_Original_FileName` TEXT, `pDocument_FileExtention` TEXT, `pDDNumber` TEXT, `pType` TEXT, `pPreviousEmiDues` DECIMAL(10,2), `pPreviousDue` DECIMAL(10,2), `pLoanEMI` DECIMAL(10,2), `pPenalty` DECIMAL(10,2))
BEGIN
	
	DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
		ROLLBACK;
		SELECT 0;
    END;
    START TRANSACTION;
    BEGIN
		DECLARE pBalanceAmount DECIMAL(18,2);
		DECLARE ppTotalPaymentPayable DECIMAL(18,2);
		DECLARE finalBalance DECIMAL(18,2);
        
		SET ppTotalPaymentPayable = (SELECT TotalPaymentPayable FROM loan_applicationpaymentmaster   WHERE Id = pId);
		SET pBalanceAmount = (SELECT BalanceAmount FROM loan_applicationpaymentmaster   WHERE Id = pId);
		set finalBalance = pBalanceAmount - (pLoanEMI + pPreviousEmiDues);
		
		INSERT INTO loan_applicationpaymenthistory(LoanPaymentMasterId, TotalPaymentPayable ,ToatalPaid ,BalanceAmount ,
		PaymentStatus ,IsPrepayment,PaymentMadeDate, CreatedBy,CreatedDate,Document_Saved_FileName,
		Document_Original_FileName,Document_FileExtention,PaymentType,DDNumber, TransactionType,LoanEMI ,PreviousDue ,Penalty,PreviousEmiDues) 
		VALUES (pId, pBalanceAmount,pToatalPaid ,pBalanceAmount-(pPreviousEmiDues+pLoanEMI) ,
		'SUCCESS' ,CASE WHEN pPaymentType='BULK' THEN 1 else 0 end,pPaymentMadeDate, pSavedBy,pSavedDate,pDocument_Saved_FileName,
        pDocument_Original_FileName,pDocument_FileExtention,pType,pDDNumber,pPaymentType,pLoanEMI ,pPreviousDue ,pPenalty,pPreviousEmiDues);	
		SELECT LAST_INSERT_ID();
		
		UPDATE loan_applicationpaymentmaster SET ToatalPaid =ppTotalPaymentPayable - finalBalance, BalanceAmount=finalBalance
	   , EMIClosedDate= (case when finalBalance <=0 then pSavedDate else null end)
	   WHERE Id = pId;
	END;
	COMMIT;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_SaveEMIPayment` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_SaveEMIPayment` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_SaveEMIPayment`(`pId` INT, `pToatalPaid` DECIMAL(10,2), `pBalanceAmount` DECIMAL(10,2), `pLoanEMI` DECIMAL(10,2), `pPreviousDue` DECIMAL(10,2), `pPenalty` DECIMAL(10,2), `pSavedBy` INT, `pPaymentMadeDate` DATETIME, `pSavedDate` DATETIME, `pPreviousEmiDues` DECIMAL(10,2))
BEGIN	
	DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
		ROLLBACK;
		SELECT 0;
    END;
    START TRANSACTION;
    BEGIN
		DECLARE ppTotalPaymentPayable DECIMAL(18,2);
		DECLARE ppBalanceAmount DECIMAL(18,2);
		DECLARE finalBalance DECIMAL(18,2);
		SET ppTotalPaymentPayable = (SELECT TotalPaymentPayable FROM loan_applicationpaymentmaster   WHERE Id = pId);
		SET ppBalanceAmount = (SELECT BalanceAmount FROM loan_applicationpaymentmaster   WHERE Id = pId);
		set finalBalance = ppBalanceAmount - (pLoanEMI + pPreviousEmiDues);
	   
		
		INSERT INTO loan_applicationpaymenthistory(LoanPaymentMasterId, TotalPaymentPayable ,ToatalPaid ,BalanceAmount ,
		LoanEMI ,PreviousDue ,Penalty ,PaymentStatus ,IsPrepayment,PaymentMadeDate, CreatedBy,CreatedDate,TransactionType,PreviousEmiDues) 
		VALUES (pId, ppBalanceAmount ,pToatalPaid ,finalBalance ,
		pLoanEMI ,pPreviousDue ,pPenalty ,'SUCCESS' ,0,pPaymentMadeDate, pSavedBy,pSavedDate,'REGULAR',pPreviousEmiDues);	
		SELECT LAST_INSERT_ID();
		
		 UPDATE loan_applicationpaymentmaster SET ToatalPaid =ppTotalPaymentPayable-finalBalance, BalanceAmount=finalBalance
		, EMIClosedDate= (case when finalBalance <=0 then pSavedDate else null end)
		WHERE Id = pId;
	END;
	COMMIT;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_SaveLoanCofiguration` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_SaveLoanCofiguration` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_SaveLoanCofiguration`(`pId` INT, `pSchemeId` INT, `pCommunityId` INT, `pValidFrom` DATETIME, `pValidTo` DATETIME, `pSavedBy` INT, `pSavedDate` DATETIME)
BEGIN	
	DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
		ROLLBACK;
        SELECT 0;
    END;
    START TRANSACTION;
    BEGIN
		IF(pId=0)
		THEN
		BEGIN
			INSERT INTO loan_calculationconfiguration(SchemeId ,CommunityId ,ValidFrom , ValidTo,CreatedBy,CreatedDate) VALUES
			(pSchemeId,pCommunityId,pValidFrom,pValidTo,pSavedBy,pSavedDate);	
			SELECT LAST_INSERT_ID();
		END;
		ELSE    
		BEGIN
			UPDATE loan_calculationconfiguration SET SchemeId =pSchemeId ,CommunityId=pCommunityId ,ValidFrom =pValidFrom, ValidTo=pValidTo, 
			Updatedby=pSavedBy,UpdatedDate=pSavedDate
			WHERE ID=pId;
			SELECT pId;
		END;
		END IF;
	END;
	COMMIT;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_SaveLoanCofigurationInRange` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_SaveLoanCofigurationInRange` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_SaveLoanCofigurationInRange`(`pId` INT, `pLoanCalculationConfigurationId` INT, `pLoanAmountRangeFrom` DECIMAL(10,2), `pLoanAmountRangeTo` DECIMAL(10,2), `pSubsidyPercentage` DECIMAL(10,2), `pSubsidyAmount` DECIMAL(10,2), `pSubsidyFinalAmount` DECIMAL(10,2), `pLoanInterestSCA` DECIMAL(10,2), `pLoanInterestBeneficiary` DECIMAL(10,2), `pLoanMaxDuration` INT, `pPaymentInterval` TEXT, `pPenaltyPercentage` DECIMAL(10,2), `pPenaltyAmount` DECIMAL(10,2), `pPenaltyFinalAmount` DECIMAL(10,0), `pSavedBy` INT, `pSavedDate` DATETIME, `pGender` VARCHAR(20), `pLoanMaxApprovalPercentage` DECIMAL(10,0))
BEGIN
	DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
		ROLLBACK;
        SELECT 0;
    END;
    START TRANSACTION;
    BEGIN
		IF(pId=0)
		THEN
		BEGIN
			INSERT INTO loan_calculationconfiginrange(LoanCalculationConfigurationId, LoanAmountRangeFrom ,LoanAmountRangeTo ,SubsidyPercentage ,
			SubsidyAmount ,SubsidyFinalAmount ,LoanInterestSCA ,LoanInterestBeneficiary ,LoanMaxDuration , PaymentInterval , PenaltyPercentage ,
			PenaltyAmount ,PenaltyFinalAmount,CreatedBy,CreatedDate, Gender,LoanMaxApprovalPercentage) 
			VALUES
			(pLoanCalculationConfigurationId, pLoanAmountRangeFrom ,pLoanAmountRangeTo ,pSubsidyPercentage ,
			pSubsidyAmount ,pSubsidyFinalAmount ,pLoanInterestSCA ,pLoanInterestBeneficiary ,pLoanMaxDuration , pPaymentInterval , pPenaltyPercentage ,
			pPenaltyAmount ,pPenaltyFinalAmount,pSavedBy,pSavedDate,pGender,pLoanMaxApprovalPercentage);	
			SELECT LAST_INSERT_ID();
		END;
		ELSE    
		BEGIN
			UPDATE loan_calculationconfiginrange SET LoanCalculationConfigurationId=pLoanCalculationConfigurationId, LoanAmountRangeFrom =pLoanAmountRangeFrom
			,LoanAmountRangeTo=pLoanAmountRangeTo ,SubsidyPercentage =pSubsidyPercentage,
			SubsidyAmount =pSubsidyAmount ,SubsidyFinalAmount=pSubsidyFinalAmount ,LoanInterestSCA =pLoanInterestSCA,
			LoanInterestBeneficiary =pLoanInterestBeneficiary,LoanMaxDuration =pLoanMaxDuration, PaymentInterval =pPaymentInterval, PenaltyPercentage =pPenaltyPercentage,
			PenaltyAmount=pPenaltyAmount ,PenaltyFinalAmount =pPenaltyFinalAmount,Updatedby=pSavedBy,UpdatedDate=pSavedDate,
            Gender=pGender,LoanMaxApprovalPercentage=pLoanMaxApprovalPercentage
			WHERE ID=pId;
			SELECT pId;
		END;
		END IF;
	END;
	COMMIT;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Loan_UpdatePaymentStatus` */

/*!50003 DROP PROCEDURE IF EXISTS  `Loan_UpdatePaymentStatus` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Loan_UpdatePaymentStatus`(`pHistoryId` INT, `pPaymentStatus` TEXT, `pSavedBy` INT, `pSavedDate` DATETIME)
BEGIN
	DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
		ROLLBACK;
		SELECT 0;
    END;
    START TRANSACTION;
    BEGIN
		DECLARE pBalance decimal(18,2);
		DECLARE pEmi decimal(18,2);
		DECLARE pPreviousEmiDues decimal(18,2);
		DECLARE ppTotalPaymentPayable decimal(18,2);
		DECLARE pid int;
		DECLARE ptype varchar(20);
		
		set pid = (select LoanPaymentMasterId from loan_applicationpaymenthistory WHERE Id = pHistoryId);
		set pPreviousEmiDues = (select PreviousEmiDues from loan_applicationpaymenthistory WHERE Id = pHistoryId);
		set pEmi = (select LoanEMI from loan_applicationpaymenthistory WHERE Id = pHistoryId);
		set pBalance = (select BalanceAmount from loan_applicationpaymentmaster WHERE Id = pid);
		set ppTotalPaymentPayable = (select TotalPaymentPayable from loan_applicationpaymentmaster WHERE Id = pid);
		
		UPDATE  loan_applicationpaymentmaster set ToatalPaid =ppTotalPaymentPayable-pBalance-pPreviousEmiDues-pEmi ,
        BalanceAmount= pBalance+pPreviousEmiDues+pEmi,EMIClosedDate=null  WHERE Id = pid;
		UPDATE loan_applicationpaymenthistory SET PaymentStatus = pPaymentStatus, CreatedBy=pSavedBy,CreatedDate=pSavedDate
		WHERE Id = pHistoryId;    
		
		select 1;
	END;
	COMMIT;
END */$$
DELIMITER ;

/* Procedure structure for procedure `logs_Mail_SMS_Get` */

/*!50003 DROP PROCEDURE IF EXISTS  `logs_Mail_SMS_Get` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `logs_Mail_SMS_Get`(`p_Id` INT, `p_LogType` VARCHAR(100), `p_Email` VARCHAR(300), `p_MobileNumber` VARCHAR(100), `p_ApplicationId` INT, `p_ActionById` VARCHAR(100))
BEGIN
      SELECT `Id`,
			`LogType`,
            `Email`,
            `MobileNumber`,
			`MsgSubject`,
			`MsgBody`,
			`ApplicationId`,
			`ApplicationFromStatus`,
            `ApplicationToStatus`,
			`ActionById`,
			`LoggedDate`,
            `Status`,
            `UserRole` FROM logs_Mail_SMS
            WHERE 
            ((Id = p_Id AND p_Id != 0) OR (p_Id = 0)) AND
			((LogType = p_LogType AND p_LogType != '') OR (p_LogType = '')) AND
			((Email = p_Email AND p_Email != '') OR (p_Email = '')) AND
			((MobileNumber = p_MobileNumber AND p_MobileNumber != '') OR (p_MobileNumber = '')) AND
            ((ApplicationId = p_ApplicationId AND p_ApplicationId != 0) OR (p_ApplicationId = 0)) AND
            ((ActionById = p_ActionById AND p_ActionById != '') OR (p_ActionById = ''));
END */$$
DELIMITER ;

/* Procedure structure for procedure `logs_Mail_SMS_Save` */

/*!50003 DROP PROCEDURE IF EXISTS  `logs_Mail_SMS_Save` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `logs_Mail_SMS_Save`(`p_Id` INT, `p_LogType` VARCHAR(100), `p_Email` VARCHAR(300), `p_UserRole` VARCHAR(100), `p_MobileNumber` VARCHAR(100), `p_MsgSubject` TEXT, `p_MsgBody` TEXT, `p_ApplicationId` INT, `p_ApplicationFromStatus` VARCHAR(300), `p_ApplicationToStatus` VARCHAR(300), `p_ActionById` VARCHAR(100), `p_LoggedDate` DATETIME, `p_Status` VARCHAR(100))
BEGIN
      IF(p_Id > 0)
    THEN
		BEGIN
			UPDATE `logs_Mail_SMS`
			SET
			`LogType` = p_LogType,
            `Email` = p_Email,
            `MobileNumber` = p_MobileNumber,
			`MsgSubject` = p_MsgSubject,
			`MsgBody` = p_MsgBody,
			`ApplicationId` = p_ApplicationId,
			`ApplicationFromStatus` = p_ApplicationFromStatus,
            `ApplicationToStatus` = p_ApplicationToStatus,
			`ActionById` = p_ActionById,
			`LoggedDate` = p_LoggedDate,
            `Status` = p_Status,
            `UserRole` = p_UserRole
			WHERE `Id` = p_Id;
            
			SELECT pId;
		END;
	ELSE
		BEGIN
			INSERT INTO `logs_Mail_SMS`
			(`LogType`,
            `Email`,
            `MobileNumber`,
			`MsgSubject`,
			`MsgBody`,
			`ApplicationId`,
			`ApplicationFromStatus`,
            `ApplicationToStatus`,
			`ActionById`,
			`LoggedDate`,
            `Status`,
            `UserRole`)
			VALUES
			(p_LogType,
            p_Email,
            p_MobileNumber,
			p_MsgSubject,
			p_MsgBody,
			p_ApplicationId,
			p_ApplicationFromStatus,
            p_ApplicationToStatus,
			p_ActionById,
			p_LoggedDate,
            p_Status,
            p_UserRole);
			SELECT LAST_INSERT_ID();
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ApplicationDocuments` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ApplicationDocuments` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ApplicationDocuments`(`P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT)
BEGIN
select m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(M.ApplicationNumber,'')='' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber, m.StatusCode, csm.StatusName,CASE WHEN MemberId>0 THEN 'MEMBER' ELSE DocumentGroup END DocumentGroup, 
docct.Value DocumentCategory ,doc.Value Document ,CASE WHEN IsRequired=1 THEN  'YES' ELSE 'NO'END IsRequired,DocOrCertNumber
,IssueAuthority,IssueDate,OriginalFileName,SavedFileName,FileType
FROM scheme_document_details sd
inner join scheme_masterdetails m ON m.Id=sd.MasterId
inner join scheme_generaldetails sg on sg.MasterId= m.Id
left join scheme_edp_costdetails sc on sc.MasterId= m.Id
inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
left join master_configuration_values docct on docct.Id =sd.DocumentCategoryId
left join master_configuration_values doc on doc.Id =sd.DocumentId
where  ((CASE WHEN m.StatusCode='SAVED' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
		case when p_DistrictIds !="" then FIND_IN_SET(sg.DistrictId,p_DistrictIds) else 1=1 end and  
	   case when p_SchemeIds !="" then FIND_IN_SET(m.SchemeId,p_SchemeIds) else 1=1  end and 
		case when p_StatusIds !="" then FIND_IN_SET(csm.Id,p_StatusIds)  else 1=1 end and 
        case when p_BankIds !="" then FIND_IN_SET(sc.BankId,p_BankIds)  else 1=1 end and  
        case when p_BranchIds !="" then  FIND_IN_SET(sc.BranchId,p_BranchIds)  else 1=1 end and
        m.CreatedDate between P_from and p_to 
        
order by m.id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ApplicationDocuments_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ApplicationDocuments_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ApplicationDocuments_Paging`(
    IN `P_from` DATETIME, 
    IN `p_to` DATETIME, 
    IN `p_DistrictIds` TEXT, 
    IN `p_SchemeIds` TEXT, 
    IN `p_StatusIds` TEXT, 
    IN `p_BankIds` TEXT, 
    IN `p_BranchIds` TEXT, 
    IN `pOffset` INT, 
    IN `pNext` INT, 
    IN `pOrderByColumn` VARCHAR(50), 
    IN `pOrderDirection` VARCHAR(50), 
    IN `pSearchString` VARCHAR(50)
)
BEGIN
    -- Prepare filters
    SET @districtIds = IF(p_DistrictIds != '', CONCAT('(', p_DistrictIds, ')'), NULL);
    SET @schemeIds = IF(p_SchemeIds != '', CONCAT('(', p_SchemeIds, ')'), NULL);
    SET @statusIds = IF(p_StatusIds != '', CONCAT('(', p_StatusIds, ')'), NULL);
    SET @bankIds = IF(p_BankIds != '', CONCAT('(', p_BankIds, ')'), NULL);
    SET @branchIds = IF(p_BranchIds != '', CONCAT('(', p_BranchIds, ')'), NULL);

    -- Query to fetch paginated records
    SET @STATEMENT = CONCAT('
        SELECT * FROM (
            SELECT 
                m.id, m.SchemeCode, m.SchemeName,
                CASE WHEN IFNULL(m.ApplicationNumber, '''') = '''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
                m.StatusCode, M.TemporaryNumber, 
                (SELECT StatusName FROM config_statusmaster cs WHERE cs.StatusCode = m.StatusCode) StatusName,
                CASE WHEN MemberId > 0 THEN ''MEMBER'' ELSE DocumentGroup END DocumentGroup, 
                docct.Value DocumentCategory, doc.Value Document,
                CASE WHEN IsRequired = 1 THEN ''YES'' ELSE ''NO'' END IsRequired,
                DocOrCertNumber, IssueAuthority, IssueDate, OriginalFileName, SavedFileName, FileType, 
                M.SubmittedDate
            FROM scheme_document_details sd
            INNER JOIN scheme_masterdetails m ON m.Id = sd.MasterId
            INNER JOIN report_app_info ri ON ri.MASTERID = sd.MasterId
            INNER JOIN scheme_edp_costdetails sc ON sc.MasterId = m.Id
            INNER JOIN master_configuration_values docct ON docct.Id = sd.DocumentCategoryId
            INNER JOIN master_configuration_values doc ON doc.Id = sd.DocumentId
            WHERE NOT (m.StatusCode = ''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7) ',
            IF(@districtIds IS NOT NULL, CONCAT(' AND ri.FILTER_DistrictId IN ', @districtIds), ''),
            IF(@schemeIds IS NOT NULL, CONCAT(' AND ri.SchemeId IN ', @schemeIds), ''),
            IF(@statusIds IS NOT NULL, CONCAT(' AND ri.FILTER_StatusId IN ', @statusIds), ''),
            IF(@bankIds IS NOT NULL, CONCAT(' AND ri.FILTER_BankId IN ', @bankIds), ''),
            IF(@branchIds IS NOT NULL, CONCAT(' AND ri.FILTER_BranchId IN ', @branchIds), ''),
            ' AND m.CreatedDate BETWEEN ''', P_from, ''' AND ''', P_to, ''' ',
        ') AS T WHERE (', IF(pSearchString != '', CONCAT(
                'T.SchemeName LIKE ''%', pSearchString, '%'' OR ',
                'T.TemporaryNumber LIKE ''%', pSearchString, '%'' OR ',
                'T.DocumentGroup LIKE ''%', pSearchString, '%'' OR ',
                'T.DocumentCategory LIKE ''%', pSearchString, '%'' OR ',
                'T.DocOrCertNumber LIKE ''%', pSearchString, '%'' OR ',
                'T.ApplicationNumber LIKE ''%', pSearchString, '%'' '
            ), '1 = 1'), ') ',
            'ORDER BY id desc', 
            ' LIMIT ', pOffset, ', ', pNext
        );

    -- Execute the query
    PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;

    -- Query to get total record count
    SET @STATEMENT1 = CONCAT('
        SELECT COUNT(*) AS csd FROM (
            SELECT  
                m.id, m.SchemeName,
                CASE WHEN IFNULL(m.ApplicationNumber, '''') = '''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
                M.TemporaryNumber, 
                (SELECT StatusName FROM config_statusmaster cs WHERE cs.StatusCode = m.StatusCode) StatusName,
                CASE WHEN MemberId > 0 THEN ''MEMBER'' ELSE DocumentGroup END DocumentGroup, 
                docct.Value DocumentCategory, doc.Value Document, DocOrCertNumber
            FROM scheme_document_details sd
            INNER JOIN scheme_masterdetails m ON m.Id = sd.MasterId
            INNER JOIN report_app_info ri ON ri.MASTERID = sd.MasterId
            INNER JOIN scheme_edp_costdetails sc ON sc.MasterId = m.Id
            INNER JOIN master_configuration_values docct ON docct.Id = sd.DocumentCategoryId
            INNER JOIN master_configuration_values doc ON doc.Id = sd.DocumentId
            WHERE NOT (m.StatusCode = ''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7) ',
            IF(@districtIds IS NOT NULL, CONCAT(' AND ri.FILTER_DistrictId IN ', @districtIds), ''),
            IF(@schemeIds IS NOT NULL, CONCAT(' AND ri.SchemeId IN ', @schemeIds), ''),
            IF(@statusIds IS NOT NULL, CONCAT(' AND ri.FILTER_StatusId IN ', @statusIds), ''),
            IF(@bankIds IS NOT NULL, CONCAT(' AND ri.FILTER_BankId IN ', @bankIds), ''),
            IF(@branchIds IS NOT NULL, CONCAT(' AND ri.FILTER_BranchId IN ', @branchIds), ''),
            ' AND m.CreatedDate BETWEEN ''', P_from, ''' AND ''', P_to, ''' ',
        ') AS T WHERE (', IF(pSearchString != '', CONCAT(
                'T.SchemeName LIKE ''%', pSearchString, '%'' OR ',
                'T.TemporaryNumber LIKE ''%', pSearchString, '%'' OR ',
                'T.DocumentGroup LIKE ''%', pSearchString, '%'' OR ',
                'T.DocumentCategory LIKE ''%', pSearchString, '%'' OR ',
                'T.DocOrCertNumber LIKE ''%', pSearchString, '%'' OR ',
                'T.ApplicationNumber LIKE ''%', pSearchString, '%'' '
            ), '1 = 1'), ') ');

    -- Execute the count query
    PREPARE STATEMENT1 FROM @STATEMENT1;
    EXECUTE STATEMENT1;
    DEALLOCATE PREPARE STATEMENT1;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ApplicationInfo` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ApplicationInfo` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ApplicationInfo`(`P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT)
BEGIN
	SELECT m.id,m.SchemeCode,m.SchemeName, CASE WHEN  ifnull(M.ApplicationNumber,'')='' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber, m.StatusCode, csm.StatusName,
	sg.FirstName,sg.LastName,sg.FathersName, caste.Value caste,subcaste.Value subcaste, sg.Mobile,sg.AlternateMobile,sg.EmalId,
	edu.Value  EducationalQualification,(select GROUP_CONCAT(value) from master_configuration_dependent_values where FIND_IN_SET(id,sg.EducationIds)) EducationIds,
	sg.DepartmentName,(select GROUP_CONCAT(value) from master_configuration_values where FIND_IN_SET(id,sg.DifferentialAbilityIds)) DifferentialAbilityIds,
	sg.IsMemberInSGH,dist.Value gendistrict,tal.Value gentaluk,sg.Village genvillage,sg.Street1,sg.Street2,sg.Pincode,sg.LocationId,blocks.Value Blocks,
	vill.Value Villagepanchayat ,sg.WardId ward,ass.Value assemblyconstitution,sg.AadharNumber,sg.FamilyCardNumber,sg.VoterId,sg.EBNo,sg.Occupation,sg.AnnualIncome,
    sg.MakkaludanMudhalvar,
	muni.Value Municipality, town.Value TownPanchayat, corp.Value Corporation
	,EmalId,religion.Value religion,gender.Value gender,IsAvailedAnyAssistance,RefNo,sg.Age genAge,sg.DateofBirth genDOB,NoOfMembersinSHG,SubsidyPerScheme
	,sc.Finance_PromotorsCost,sc.Finance_Loan,sc.Finance_Total,bank.Value Bank,branch.Value Branch,sc.IFSC,sc.ProjectOrQuotationAmount,
		sc.Date,sc.Authority,sc.CompanyGST,sc.Amount,sc.BranchAddress,sc.MarginMoneyLoan ,sc.NSDFC ,sc.NSTFDC,sc.TINNo ,sc.SalesRevenue,
        sc.ExpenditureForNormalYearOfOpre,  sc.RawMaterialRequirment ,sc.PowerRequirment ,sc.NSKFDC
	,sta.TradeId,domain.Value Domain,subdomain.Value SubDomain,acti.Value Activity,sta.SubDomainOthers,sta.ActivityOthers,sta.ProjectCost,
	sta.CostOfLandBuildingRawMaterial,sta.CostOfMachinery,sta.MiscellaneousCost,sta.WorkingCapital,sta.Total,sta.CostofFixedAssets,
    IsPriorExperienceInRelevantField,IsTrainedUnderNSKFDC ,BeneficiaryCategory ,MSIdNo ,RelationWithSafaiKaramachari ,PreviousNSKFDCLoanDetails ,
	PreviousNSKFDCLoanAvailedFor ,PreviousNSKFDCLoanTradeAndYear , PreviousNSKFDCLoanAmount ,NameOfTheOrganizationApplicantWorking ,
	WorkingOrganizationAddress
	,DetailsOfLandOwner,landclass.Value ClassificationOfLand , talu.Value Taluk,sl.Village,sl.SurveyNumber,Extend,DetailsOfDevelopmentActivities,OwnerName,
	sl.Street1,sl.Street2,OwnerVillage,sl.ProjectCost,OwnerSurveyNumber,owndist.Value OwnerDistrict,owntal.Value OwnerTaluk,sl.Pincode landpincode
	,sftps.SurveyNumber,sftps.LandPattaNo,sftps.WellOrBoreWell,sftps.EBRegistrationNumber,sftps.AreaEBOfficeApplicantRegistered,
	sftps.WaitingListNumber,sftps.ConcernEBOffice,sftps.EBLoadApplied,sftps.NameOfTheVillageEBConnection ,
	RelationhipToApplicant,CoBorrowerssFirstName,CoBorrowerssLastName ,FatherName,
	eduCoAppreligion.Value  CoBorrowerssCommunity,  eduCoAppcaste.Value CoBorrowerssCast , 
	CoBorrowerssMobile ,CoBorrowerssEmailId ,CoBorrowerssDOB ,CoBorrowerssAge , CoBorrowerssGender ,CoBorrowerssStreet1  ,CoBorrowerssStreet2  ,CoBorrowerssVillageOrCity ,
	eduCodist.Value CoBorrowerssDistrict ,eduCotal.Value CoBorrowerssTaluk , 
	CoBorrowerssPincode,CoApplicantAadharNumber,CoApplicantFamilyCardNumber,CoApplicantVoterIdNumber , CoApplicantPANCardNumber,FixedDepositOrCollateralSecurity
	,ssdh.SkillRequirement ,ssdh.Year1 ,ssdh.Year1NetProfit ,ssdh.Year2 ,ssdh.Year2NetProfit ,ssdh.Year3 ,ssdh.Year3NetProfit
    
	FROM scheme_masterdetails m
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join master_configuration_values caste on caste.Id =sg.Caste
	left join master_configuration_values religion on religion.Id =sg.Religion
	left join master_configuration_values gender on gender.Id =sg.gender
	inner join master_configuration_values edu on edu.Id =sg.EducationalQualification
	left join master_configuration_values dist on dist.Id =sg.DistrictId
	left join master_configuration_dependent_values tal on tal.Id =sg.TalukId
	left join master_configuration_dependent_values blocks on blocks.Id =sg.BlockId
	left join master_configuration_dependent_values vill on vill.Id =sg.VillagePanchayatId
	left join master_configuration_dependent_values ass on ass.Id =sg.AssemblyConstitutionId
	left join master_configuration_dependent_values muni on muni.Id =sg.MunicipalityId
	left join master_configuration_dependent_values corp on muni.Id =sg.CorporationId
	left join master_configuration_dependent_values town on town.Id =sg.TownPanchayatId
	left join master_configuration_dependent_values subcaste on subcaste.Id =sg.SubCaste
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	left join master_configuration_values bank on bank.Id =sc.BankId
	left join master_configuration_dependent_values branch on branch.Id =sc.BranchId
	left join scheme_tradedetails sta on sta.MasterId= m.Id
	left join master_configuration_values domain on domain.Id =sta.DomainId
	left join master_configuration_dependent_values subdomain on subdomain.Id =sta.SubDomainId
	left join master_configuration_dependent_values acti on acti.Id =sta.ActivityId
	left join scheme_lp_details sl on sl.MasterId= m.Id
	left join master_configuration_values landclass on landclass.Id =sl.ClassificationOfLand
	left join master_configuration_dependent_values talu on talu.Id =sl.Taluk
	left join master_configuration_values owndist on owndist.Id =sl.OwnerDistrict
	left join master_configuration_dependent_values owntal on owntal.Id =sl.OwnerTaluk
	left join scheme_ftps_details sftps on sftps.MasterId= m.Id
    left join scheme_shg_details ssdh on  ssdh.MasterId= m.Id
	left join scheme_nses_particularsofthecourse eduq on eduq.MasterId= m.Id
	left join master_configuration_dependent_values eduCoAppcaste on eduCoAppcaste.Id =eduq.CoBorrowerssCast
	left join master_configuration_values eduCoAppreligion on eduCoAppreligion.Id =eduq.CoBorrowerssCommunity
	left join master_configuration_values eduCodist on eduCodist.Id = eduq.CoBorrowerssDistrict
	left join master_configuration_dependent_values eduCotal on eduCotal.Id = eduq.CoBorrowerssTaluk
	where  ((CASE WHEN m.StatusCode='SAVED' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when p_DistrictIds !="" then FIND_IN_SET(sg.DistrictId,p_DistrictIds) else 1=1 end and  
		    case when p_SchemeIds !="" then FIND_IN_SET(m.SchemeId,p_SchemeIds) else 1=1  end and 
			case when p_StatusIds !="" then FIND_IN_SET(csm.Id,p_StatusIds)  else 1=1 end and 
			case when p_BankIds !="" then FIND_IN_SET(sc.BankId,p_BankIds)  else 1=1 end and  
			case when p_BranchIds !="" then  FIND_IN_SET(sc.BranchId,p_BranchIds)  else 1=1 end and
			m.CreatedDate between P_from and p_to 
	order by m.id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ApplicationInfoReport` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ApplicationInfoReport` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ApplicationInfoReport`(IN `P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT, `pOffset` INT, `pNext` INT, `pOrderByColumn` VARCHAR(50), `pOrderDirection` VARCHAR(50), `pSearchString` VARCHAR(50))
BEGIN
	SET @STATEMENT = CONCAT('SELECT @a:=@a+1 `S No`,  M.SCHEMENAME `Scheme Name`, M.SCHEMECODE `Scheme Code` ,  M.TEMPORARYNUMBER `Acknowledgement Number`,
    M.APPLICATIONNUMBER `Application Number`, 
    (CASE WHEN M.STATUSCODE=''REJECTED'' THEN 
        IFNULL((SELECT 
            CASE 
                WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE ''%Bank%'' THEN ''Rejected by Bank''
                WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE ''%DM%'' THEN ''Rejected by DM''
                WHEN (SELECT CONCAT(ud.FirstName,'' '',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE ''%DM%'' THEN ''Rejected by DM''
                WHEN (SELECT CONCAT(ud.FirstName,'' '',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE ''%LDM%'' THEN ''Rejected by Bank''
                WHEN (SELECT CONCAT(ud.FirstName,'' '',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE ''%Bank%'' THEN ''Rejected by Bank''
                ELSE ''Rejected''
            END
         FROM master_approval_comments mac
         WHERE mac.MasterId = M.MASTERID AND mac.Status=''REJECTED''
         ORDER BY mac.Id DESC LIMIT 1), ''Rejected'')
    ELSE M.STATUSNAME END) `Application Status`, Wm.SubmittedDate `Application Submitted Date`,
    (SELECT CreatedDate FROM master_approval_comments Dq WHERE Dq.MasterId = M.MASTERID ORDER BY Dq.CreatedDate DESC LIMIT 1) `Application Approved Date`,   
    (CASE WHEN ((SELECT COUNT(1) FROM scheme_form_3 D WHERE D.ApplicationId = M.MASTERID AND D.Deletedby IS NULL) > 0) THEN ''YES'' ELSE ''NO'' END) `Form 3 Status`,
    GEN_FIRSTNAME  `First Name` , GEN_LASTNAME `Last Name`, M.GEN_FATHERSNAME `Fathers Name`, GEN_MOBILE `Mobile`,   
     GEN_ALTERNATEMOBILE `Alternate Mobile`, GEN_EMALID `Email Id`,Gen_Religion `Religion`, GEN_CASTE `Community`, GEN_SUBCASTE `Caste`, 
     GEN_GENDER `Gender`,  Gen_DistrictId `Scheme Applied District`,GEN_DATEOFBIRTH `Date Of Birth`, GEN_AGE `Age`, 
     GEN_EDUCATIONALQUALIFICATION `Educational Qualification`, GEN_EDUCATIONIDS `Educational Qualification Major`, GEN_ISMEMBERINSGH `IApplicant Member`,
     GEN_DIFFERENTIALABILITYIDS `Differently Abled`, GEN_ISAVAILEDANYASSISTANCE `Past Assistance From Tahdco`, 
    GEN_REFNO `Refnumber`,GEN_STREET1 `Address1`, GEN_STREET2 `Address2`, GEN_VILLAGE `Village`, 
    Gen_DistrictId `District`,GEN_TALUKID `Taluk`, GEN_PINCODE `Pincode`, GEN_LOCATIONID `Location`, 
    GEN_BLOCKID `Block`, GEN_VILLAGEPANCHAYATID `Village Panchayat`, GEN_WARDID `Ward`, GEN_ASSEMBLYCONSTITUTIONID `Assembly Consitution`,
    GEN_AADHARNUMBER `Aadhar Number`,GEN_CORPORATIONID `Corporation`, GEN_FAMILYCARDNUMBER `Family CardNumber`, GEN_VOTERID `VoterID`, 
    GEN_OCCUPATION `Applicant Occupation`, GEN_ANNUALINCOME `Family Income`, GEN_MUNICIPALITYID `Municipality`,
    GEN_TOWNPANCHAYATID `Town Panchayat`, GEN_MAKKALUDANMUDHALVAR `Makkaludan Mudhalvar`, TRADE_DOMAINID  `Domain Name`, 
    TRADE_SUBDOMAINID `Sub Domain Name`, TRADE_SUBDOMAINOTHERS `Sub-Domain Others`, TRADE_ACTIVITYID `Activity`,
    TRADE_ACTIVITYOTHERS `Activity Others`,TRADE_TRADELOCATION_STREET1 `Trade Address1`, TRADE_TRADELOCATION_STREET2 `Trade Address2`,
    TRADE_TRADELOCATION_VILLAGE `Trade Village`, TRADELOCATION_DISTRICTID `Trade District`, TRADE_TRADELOCATION_TALUKID `Trade Taluk`,
    TRADE_TRADELOCATION_PINCODE `Trade Pincode`, LAND_DETAILSOFDEVELOPMENTACTIVITIES `Details Of Development Activities`, LAND_EXTEND `Extend`,
    LAND_OWNERNAME `Seller Name`,LAND_DETAILSOFLANDOWNER `Land Details`, LAND_CLASSIFICATIONOFLAND `Land Classification`, 
     LAND_STREET1 `Land Address1` , LAND_STREET2 `Land Address2`, LAND_VILLAGE `Land Vllage`, LAND_TALUK `Land Taluk`, 
     LAND_PINCODE `Land Pincode`,LAND_SURVEYNUMBER `Survey Number`, POWER_WELLORBOREWELL `Well Or BoreWell`
    , POWER_EBREGISTRATIONNUMBER `Eb Registration Number`,POWER_WAITINGLISTNUMBER `Eb Registration Waiting ListNumber`, 
    POWER_AREAEBOFFICEAPPLICANTREGISTERED `Area EB Office Applicant Registered`,POWER_CONCERNEBOFFICE `Eb Registration Concerned EB Office`, 
    POWER_EBLOADAPPLIED `EB Load Applied`, POWER_NAMEOFTHEVILLAGEEBCONNECTION `Name Of the Village EB Connction Req`, 
    SGH_NAMEOFTHESGH `SGH Name`, SGH_NOOFMEMBERS `SGH No Of Members`, SGH_CERTIFICATIONGRADE `SGH Certification`, 
    SGH_DATETOFISSUE `SGH Certification Date of Issue`, SGH_BANKACCOUNTNUMBER `SGH Accoount Number`,
    SGH_DATEOFOPENINGOFBANKACCOUNT `SGH Accoount Open Date`, SGH_ISGROUPRECCOMENDED `SGHIs Reccomended for Finance Assist`,
    SGH_ACITIVITYFORWHICHFINANCIAL `SGH Activity Finance Assist`,  SGH_YEAR1 `SHG Profitability 1styear`, SGH_YEAR1NETPROFIT `SHG NetProfit 1styear`,
    SGH_YEAR2 `SHG Profitability 2styear`, SGH_YEAR2NETPROFIT `SHG NetProfit 2styear`, SGH_YEAR3 `SHG Profitability 3rdyear`, 
    SGH_YEAR3NETPROFIT `SHG NetProfit 3rdyear`, TRADE_PROJECTCOST `Project Cost`,LAND_PROJECTCOST `Land Project Cost`, TRADE_COSTOFLANDBUILDINGRAWMATERIAL `Cost Of LAnd Building`, 
    COSTOFMACHINERY `Cost Of Machinery`, TRADE_COSTOFFIXEDASSETS `Cost of FixedAssets`, TRADE_MISCELLANEOUSCOST `Cost Of Miscilleneous`, 
    TRADE_WORKINGCAPITAL `Working Capital`, TRADE_TOTAL `Total`,COST_FINANCE_PROMOTORSCOST `Promoters Contribution`,
    COST_SUBSIDYAMOUNT `Tahdco Subsidy` ,COST_FINANCE_LOAN `Bank Loan Others`, COST_FINANCE_TOTAL `Finance Totalrs`,
    COST_BANKID `Name Of the Bank`, COST_IFSC `Branch IFSC Code`,COST_BRANCHID `Name Of the Branch`, COST_BRANCHADDRESS `Branch Address`,
    COST_PROJECTORQUOTATIONAMOUNT `Quotation Amount`, COST_DATE `Quotation Date`, COST_AUTHORITY `Quotation Authority`,
    COST_COMPANYNAME `Company Name`, COST_COMPANYGST `Company GST`,COST_TINNO `Quotation TIN No`, COST_AMOUNT `Margin Money loan`, 
        
    COST_SALESREVENUE `Sale Revenue`, COST_EXPENDITUREFORNORMALYEAROFOPRE `Expenditure for year`, COST_SKILLREQUIREMENT `Skill requirement`,
    COST_RAWMATERIALREQUIRMENT `Raw Material requirment`, COST_POWERREQUIRMENT `Power requirement`, 
    TRADE_ISTRAINEDUNDERNSKFDC `Trained_under_NSKFDC_Scheme`, TRADE_BENEFICIARYCATEGORY `Beneficiary_Category` , TRADE_MSIDNO `MS Id`, 
    TRADE_RELATIONWITHSAFAIKARAMACHARI `Relation_with_Safai_KaramachariManual_Scavenger`, TRADE_PREVIOUSNSKFDCLOANDETAILS `Previous_NSKFDC_Loan_Details`, TRADE_PREVIOUSNSKFDCLOANAVAILEDFOR `Previous_NSKFDC_Loan_availed_for_`,
    TRADE_PREVIOUSNSKFDCLOANTRADEANDYEAR `Previous_NSKFDC_Loan_Trade_and_year`, TRADE_PREVIOUSNSKFDCLOANAMOUNT `Previous_NSKFDC_Loan_amount`,
    TRADE_NAMEOFTHEORGANIZATIONAPPLICANTWORKING `Name_of_the_Organization_applicant_working`, TRADE_WORKINGORGANIZATIONADDRESS `Working_Organization_Address`,
    TRADE_ISPRIOREXPERIENCEINRELEVANTFIELD `Prior_experience_in_relevant_field`,  FILTER_UPDATEDDATE, FILTER_CREATEDDATE
    FROM REPORT_APP_INFO M
    inner join scheme_masterdetails Wm ON Wm.Id=m.MasterId,(SELECT @a:= 0) AS a
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.FILTER_UPDATEDDATE) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(m.FILTER_DISTRICTID,''',p_DistrictIds,''') else 1=1 end and  
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(m.FILTER_STATUSID,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(m.FILTER_BANKID,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(m.FILTER_BRANCHID,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR m.TemporaryNumber LIKE ''%',pSearchString,'%'' OR m.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			m.GEN_FIRSTNAME LIKE ''%',pSearchString,'%'' OR m.GEN_LASTNAME LIKE ''%',pSearchString,'%'' OR 
			m.GEN_MOBILE LIKE ''%',pSearchString,'%'' OR m.GEN_ALTERNATEMOBILE LIKE ''%',pSearchString,'%'' else 1=1 end and
			m.FILTER_CREATEDDATE between ''',P_from,''' and ''',p_to,''' 
	order by m.MASTERID LIMIT ',pOffset ,' , ',pNext );
	PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ApplicationInfo_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ApplicationInfo_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ApplicationInfo_Paging`(in 
`P_from` DATETIME,
`p_to` DATETIME, 
`p_DistrictIds` TEXT, 
`p_SchemeIds` TEXT, 
`p_StatusIds` TEXT, 
`p_BankIds` TEXT, 
`p_BranchIds` TEXT,
pOffset int,
pNext int,
pOrderByColumn VARCHAR(50),
pOrderDirection VARCHAR(50),
pSearchString VARCHAR(50))
BEGIN
	SET @STATEMENT = CONCAT('SELECT 
	m.id,m.SchemeCode,m.SchemeName, CASE WHEN  ifnull(M.ApplicationNumber,'''')='''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
    m.StatusCode,  csm.StatusName,
    sg.Caste sgcasteId ,sg.SubCaste sgSubCasteId, sg.Gender sggenderId, sg.Religion sgreligionId,sg.EducationalQualification sgeducationalQualificationID
    ,sg.DistrictId sgDistrictId,sg.TalukId sgTalukId, sg.BlockId sgBlockId,sg.VillagePanchayatId sgVillagePanchayatId, sg.Village sgVillage 
    ,sg.AssemblyConstitutionId sgAssemblyConstitutionId	,sg.MunicipalityId sgMunicipalityId,sg.TownPanchayatId sgTownPanchayatId, 
    sg.CorporationId sgCorporationId, sg.FirstName,sg.LastName,sg.FathersName, sg.Mobile,sg.AlternateMobile
    , EducationIds,
	sg.DepartmentName,  DifferentialAbilityIds,
	sg.IsMemberInSGH,sg.Village genvillage,sg.Street1,sg.Street2,sg.Pincode,sg.LocationId,
	sg.WardId ward,sg.AadharNumber,sg.FamilyCardNumber,sg.VoterId,sg.EBNo,sg.Occupation,sg.AnnualIncome,
    sg.MakkaludanMudhalvar	,EmalId,IsAvailedAnyAssistance,RefNo,sg.Age genAge,sg.DateofBirth genDOB,NoOfMembersinSHG,SubsidyPerScheme,
    
	sc.BankId scBankId ,sc.BranchId scBranchId
	,sc.Finance_PromotorsCost,sc.Finance_Loan,sc.Finance_Total,sc.IFSC,sc.ProjectOrQuotationAmount,
		sc.Date,sc.Authority,sc.CompanyGST,sc.Amount,sc.BranchAddress,sc.MarginMoneyLoan ,sc.NSDFC ,sc.NSTFDC,sc.TINNo ,sc.SalesRevenue,
        sc.ExpenditureForNormalYearOfOpre,  sc.RawMaterialRequirment ,sc.PowerRequirment ,sc.NSKFDC
	,sta.TradeId, sta.DomainId staDomainId,sta.SubDomainId staSubDomainId,sta.ActivityId staActivityId,
    sta.SubDomainOthers,sta.ActivityOthers,sta.ProjectCost,sta.TradeLocation_DistrictId staTradeLocation_DistrictId,
    sta.TradeLocation_TalukId staTradeLocation_TalukId,sta.TradeLocation_Village staTradeLocation_Village,
	sta.CostOfLandBuildingRawMaterial,sta.CostOfMachinery,sta.MiscellaneousCost,sta.WorkingCapital,sta.Total,sta.CostofFixedAssets,
    IsPriorExperienceInRelevantField,IsTrainedUnderNSKFDC ,BeneficiaryCategory ,MSIdNo ,RelationWithSafaiKaramachari ,PreviousNSKFDCLoanDetails ,
	PreviousNSKFDCLoanAvailedFor ,PreviousNSKFDCLoanTradeAndYear , PreviousNSKFDCLoanAmount ,NameOfTheOrganizationApplicantWorking ,
	WorkingOrganizationAddress,
	sl.ClassificationOfLand slClassificationOfLandId,sl.Taluk slTalukId,sl.OwnerDistrict slOwnerDistrict, sl.OwnerTaluk slOwnerTaluk
	,DetailsOfLandOwner,sl.Village,sl.SurveyNumber,Extend,DetailsOfDevelopmentActivities,OwnerName,
	sl.Street1,sl.Street2,OwnerVillage,sl.ProjectCost,OwnerSurveyNumber,sl.Pincode landpincode
	,sftps.SurveyNumber,sftps.LandPattaNo,sftps.WellOrBoreWell,sftps.EBRegistrationNumber,sftps.AreaEBOfficeApplicantRegistered,
	sftps.WaitingListNumber,sftps.ConcernEBOffice,sftps.EBLoadApplied,sftps.NameOfTheVillageEBConnection ,
    
	eduq.CoBorrowerssCast eduqCoBorrowerssCasteId, eduq.CoBorrowerssCommunity eduqCoBorrowerssCommunityId,
    eduq.CoBorrowerssDistrict eduqCoBorrowerssDistrictId, eduq.CoBorrowerssTaluk eduqCoBorrowerssTalukId, 
	RelationhipToApplicant,CoBorrowerssFirstName,CoBorrowerssLastName ,FatherName,
	CoBorrowerssMobile ,CoBorrowerssEmailId ,CoBorrowerssDOB ,CoBorrowerssAge , CoBorrowerssGender ,CoBorrowerssStreet1  ,CoBorrowerssStreet2  ,CoBorrowerssVillageOrCity ,
	CoBorrowerssPincode,CoApplicantAadharNumber,CoApplicantFamilyCardNumber,CoApplicantVoterIdNumber , CoApplicantPANCardNumber,FixedDepositOrCollateralSecurity
	
	,ssdh.SkillRequirement ,ssdh.Year1 ,ssdh.Year1NetProfit ,ssdh.Year2 ,ssdh.Year2NetProfit ,ssdh.Year3 ,ssdh.Year3NetProfit
    
	FROM scheme_masterdetails m
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	left join scheme_tradedetails sta on sta.MasterId= m.Id
	left join scheme_lp_details sl on sl.MasterId= m.Id
	left join scheme_ftps_details sftps on sftps.MasterId= m.Id
    left join scheme_shg_details ssdh on  ssdh.MasterId= m.Id
	left join scheme_nses_particularsofthecourse eduq on eduq.MasterId= m.Id
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			sg.FirstName LIKE ''%',pSearchString,'%'' OR sg.LastName LIKE ''%',pSearchString,'%'' OR 
			sg.Mobile LIKE ''%',pSearchString,'%'' OR sg.AlternateMobile LIKE ''%',pSearchString,'%'' else 1=1 end and
			m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
	order by m.id LIMIT ',pOffset ,' , ',pNext );
	PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;
    
	SET @STATEMENT1 = CONCAT('SELECT  COUNT(''c'')  as csd
	FROM scheme_masterdetails m
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR  M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 	
			sg.FirstName LIKE ''%',pSearchString,'%'' OR sg.LastName LIKE ''%',pSearchString,'%'' OR 
			sg.Mobile LIKE ''%',pSearchString,'%'' OR sg.AlternateMobile LIKE ''%',pSearchString,'%'' else 1=1 end and
			m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
	order by m.id ');
    
	PREPARE STATEMENT1 FROM @STATEMENT1;
    EXECUTE STATEMENT1;
    DEALLOCATE PREPARE STATEMENT1;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ApplicationInfo_Paging1` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ApplicationInfo_Paging1` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ApplicationInfo_Paging1`(IN `P_from` DATETIME, IN `p_to` DATETIME, IN `p_DistrictIds` TEXT, IN `p_CommunityIds` TEXT, IN `p_SchemeIds` TEXT, IN `p_StatusIds` TEXT, IN `p_BankIds` TEXT, IN `p_BranchIds` TEXT, IN `pOffset` INT, IN `pNext` INT, IN `pOrderByColumn` VARCHAR(50), IN `pOrderDirection` VARCHAR(50), IN `pSearchString` VARCHAR(50))
BEGIN
	SET @STATEMENT = CONCAT('SELECT 
	MASTERID,M.SchemeId , M.SCHEMECODE, M.SCHEMENAME, M.TEMPORARYNUMBER, M.APPLICATIONNUMBER, M.GEN_FATHERSNAME,
    (CASE WHEN M.STATUSCODE=''REJECTED'' THEN 
        IFNULL((SELECT 
            CASE 
                WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE ''%Bank%'' THEN ''Rejected by Bank''
                WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE ''%DM%'' THEN ''Rejected by DM''
                WHEN (SELECT CONCAT(ud.FirstName,'' '',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE ''%DM%'' THEN ''Rejected by DM''
                WHEN (SELECT CONCAT(ud.FirstName,'' '',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE ''%LDM%'' THEN ''Rejected by Bank''
                WHEN (SELECT CONCAT(ud.FirstName,'' '',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE ''%Bank%'' THEN ''Rejected by Bank''
                ELSE ''Rejected''
            END
         FROM master_approval_comments mac
         WHERE mac.MasterId = M.MASTERID AND mac.Status=''REJECTED''
         ORDER BY mac.Id DESC LIMIT 1), ''Rejected'')
    ELSE M.STATUSNAME END) AS STATUSNAME, M.STATUSCODE, GEN_FIRSTNAME, GEN_LASTNAME, GEN_CASTE, GEN_SUBCASTE,
    GEN_MOBILE, GEN_ALTERNATEMOBILE, GEN_EMALID, GEN_EDUCATIONALQUALIFICATION, GEN_EDUCATIONIDS, GEN_DIFFERENTIALABILITYIDS,
    GEN_ISMEMBERINSGH, GEN_DISTRICTID, GEN_TALUKID, GEN_VILLAGE, GEN_STREET1, GEN_STREET2,
    GEN_PINCODE, GEN_LOCATIONID, GEN_BLOCKID, GEN_VILLAGEPANCHAYATID, GEN_WARDID, GEN_ASSEMBLYCONSTITUTIONID,
    GEN_AADHARNUMBER, GEN_FAMILYCARDNUMBER, GEN_VOTERID, GEN_OCCUPATION, GEN_ANNUALINCOME, GEN_MUNICIPALITYID,
    GEN_TOWNPANCHAYATID, GEN_GENDER, GEN_RELIGION, GEN_ISSANITARYWORKER, GEN_ISAVAILEDANYASSISTANCE, GEN_REFNO,
    GEN_AGE, GEN_DATEOFBIRTH, GEN_NOOFMEMBERSINSHG, GEN_PRESENT_DISTRICTID, GEN_PRESENT_TALUKID, GEN_PRESENT_VILLAGE,
    GEN_PRESENT_STREET1, GEN_PRESENT_STREET2, GEN_PRESENT_PINCODE, GEN_SAMEASPERMENENTADDRESS, GEN_PANNUMBER, GEN_PARLIAMENTARYCONSTITUTIONID,
    GEN_CORPORATIONID, GEN_MAKKALUDANMUDHALVAR, GEN_LOCALBODY, COST_FINANCE_PROMOTORSCOST, COST_FINANCE_LOAN, COST_FINANCE_TOTAL,
    COST_BANKID, COST_BRANCHID, COST_IFSC, COST_PROJECTORQUOTATIONAMOUNT, COST_DATE, COST_AUTHORITY,
    COST_BRANCHADDRESS, COST_COMPANYNAME, COST_COMPANYGST, COST_AMOUNT, COST_SUBSIDYAMOUNT, COST_SUBSIDYPERSCHEME,
    COST_NSDFC, COST_NSTFDC, COST_TINNO, COST_SALESREVENUE, COST_EXPENDITUREFORNORMALYEAROFOPRE, COST_SKILLREQUIREMENT,
    COST_RAWMATERIALREQUIRMENT, COST_POWERREQUIRMENT, COST_ACCOUNTNUMBER, TRADE_TRADEID, TRADE_DOMAINID, TRADE_SUBDOMAINID,
    TRADE_SUBDOMAINOTHERS, TRADE_ACTIVITYID, TRADE_ACTIVITYOTHERS, TRADE_PROJECTCOST, TRADE_COSTOFLANDBUILDINGRAWMATERIAL, COSTOFMACHINERY,
    TRADE_MISCELLANEOUSCOST, TRADE_WORKINGCAPITAL, TRADE_TOTAL, TRADELOCATION_DISTRICTID, TRADE_TRADELOCATION_TALUKID, TRADE_TRADELOCATION_VILLAGE
    , TRADE_TRADELOCATION_STREET1, TRADE_TRADELOCATION_STREET2, TRADE_TRADELOCATION_PINCODE, TRADE_SKILLREQUIREMENT, TRADE_ISTRAINEDUNDERNSKFDC, TRADE_BENEFICIARYCATEGORY
    , TRADE_MSIDNO, TRADE_RELATIONWITHSAFAIKARAMACHARI, TRADE_PREVIOUSNSKFDCLOANDETAILS, TRADE_PREVIOUSNSKFDCLOANAVAILEDFOR, TRADE_PREVIOUSNSKFDCLOANTRADEANDYEAR, TRADE_PREVIOUSNSKFDCLOANAMOUNT,
    TRADE_NAMEOFTHEORGANIZATIONAPPLICANTWORKING, TRADE_WORKINGORGANIZATIONADDRESS, TRADE_ISPRIOREXPERIENCEINRELEVANTFIELD, TRADE_COSTOFFIXEDASSETS, LAND_DETAILSOFLANDOWNER, LAND_TALUK
    , LAND_VILLAGE, LAND_SURVEYNUMBER, LAND_EXTEND, LAND_DETAILSOFDEVELOPMENTACTIVITIES, LAND_OWNERNAME, LAND_STREET1
    , LAND_STREET2, LAND_VILLAGEORCITY, LAND_OWNERVILLAGE, LAND_OWNERSURVEYNUMBER, LAND_OWNERDISTRICT, LAND_OWNERTALUK
    , LAND_PINCODE, LAND_PROJECTCOST, LAND_CLASSIFICATIONOFLAND, POWER_SURVEYNUMBER, POWER_LANDPATTANO, POWER_WELLORBOREWELL
    , POWER_EBREGISTRATIONNUMBER, POWER_AREAEBOFFICEAPPLICANTREGISTERED, POWER_WAITINGLISTNUMBER, POWER_CONCERNEBOFFICE, POWER_EBLOADAPPLIED, POWER_NAMEOFTHEVILLAGEEBCONNECTION
    , SGH_NAMEOFTHESGH, SGH_NOOFMEMBERS, SGH_CERTIFICATIONGRADE, SGH_DATETOFISSUE, SGH_BANKACCOUNTNUMBER, SGH_DATEOFOPENINGOFBANKACCOUNT
    , SGH_ISGROUPRECCOMENDED, SGH_ACITIVITYFORWHICHFINANCIAL, SGH_SKILLREQUIREMENT, SGH_YEAR1, SGH_YEAR1NETPROFIT, SGH_YEAR2,
    SGH_YEAR2NETPROFIT, SGH_YEAR3, SGH_YEAR3NETPROFIT, FILTER_UPDATEDDATE, FILTER_DISTRICTID, FILTER_STATUSID, 
    FILTER_BANKID, FILTER_BRANCHID , FILTER_CREATEDDATE, Wm.SubmittedDate, 
    (SELECT CreatedDate FROM master_approval_comments Dq WHERE Dq.MasterId = M.MASTERID ORDER BY Dq.CreatedDate DESC LIMIT 1) ApprovedDate ,  
    (SELECT COUNT(''X'') FROM scheme_form_3 D WHERE D.ApplicationId = M.MASTERID AND D.Deletedby IS NULL) FORM3COUNT
    FROM REPORT_APP_INFO M
    inner join scheme_masterdetails Wm ON Wm.Id=m.MasterId
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.FILTER_UPDATEDDATE) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(m.FILTER_DISTRICTID,''',p_DistrictIds,''') else 1=1 end and
case when ''',p_CommunityIds,''' != '''' then FIND_IN_SET(m.GEN_CASTE, (SELECT GROUP_CONCAT(Value) FROM master_configuration_values WHERE FIND_IN_SET(Id, ''',p_CommunityIds,'''))) else 1=1 end and
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(m.FILTER_STATUSID,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(m.FILTER_BANKID,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(m.FILTER_BRANCHID,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR m.TemporaryNumber LIKE ''%',pSearchString,'%'' OR m.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			m.GEN_FIRSTNAME LIKE ''%',pSearchString,'%'' OR m.GEN_LASTNAME LIKE ''%',pSearchString,'%'' OR 
			m.GEN_MOBILE LIKE ''%',pSearchString,'%'' OR m.GEN_ALTERNATEMOBILE LIKE ''%',pSearchString,'%'' else 1=1 end and
			m.FILTER_CREATEDDATE between ''',P_from,''' and ''',p_to,''' 
	order by m.MASTERID LIMIT ',pOffset ,' , ',pNext );
	PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;
    
	SET @STATEMENT1 = CONCAT('SELECT  COUNT(''c'')  as csd
	 FROM REPORT_APP_INFO M
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.FILTER_UPDATEDDATE) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(m.FILTER_DISTRICTID,''',p_DistrictIds,''') else 1=1 end and
case when ''',p_CommunityIds,''' != '''' then FIND_IN_SET(m.GEN_CASTE, (SELECT GROUP_CONCAT(Value) FROM master_configuration_values WHERE FIND_IN_SET(Id, ''',p_CommunityIds,'''))) else 1=1 end and
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(m.FILTER_STATUSID,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(m.FILTER_BANKID,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(m.FILTER_BRANCHID,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR m.TemporaryNumber LIKE ''%',pSearchString,'%'' OR m.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			m.GEN_FIRSTNAME LIKE ''%',pSearchString,'%'' OR m.GEN_LASTNAME LIKE ''%',pSearchString,'%'' OR 
			m.GEN_MOBILE LIKE ''%',pSearchString,'%'' OR m.GEN_ALTERNATEMOBILE LIKE ''%',pSearchString,'%'' else 1=1 end and
			m.FILTER_CREATEDDATE between ''',P_from,''' and ''',p_to,'''
	order by m.id ');
    
	PREPARE STATEMENT1 FROM @STATEMENT1;
    EXECUTE STATEMENT1;
    DEALLOCATE PREPARE STATEMENT1;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ApplicationSGHMembers` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ApplicationSGHMembers` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ApplicationSGHMembers`(`P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT)
BEGIN
	select m.id,m.SchemeCode,m.SchemeName,CASE WHEN ifnull(M.ApplicationNumber,'')='' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber, m.StatusCode, csm.StatusName,
	sd.FirstName, sd.LastName, sd.FathersName, sd.DOB from scheme_sgh_members sd
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	where  ((CASE WHEN m.StatusCode='SAVED' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
	    case when p_DistrictIds !="" then FIND_IN_SET(sg.DistrictId,p_DistrictIds) else 1=1 end and  
	    case when p_SchemeIds !="" then FIND_IN_SET(m.SchemeId,p_SchemeIds) else 1=1  end and 
		case when p_StatusIds !="" then FIND_IN_SET(csm.Id,p_StatusIds)  else 1=1 end and 
        case when p_BankIds !="" then FIND_IN_SET(sc.BankId,p_BankIds)  else 1=1 end and  
        case when p_BranchIds !="" then  FIND_IN_SET(sc.BranchId,p_BranchIds)  else 1=1 end and
        m.CreatedDate between P_from and p_to 
order by m.id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ApplicationSGHMembers_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ApplicationSGHMembers_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ApplicationSGHMembers_Paging`(IN `P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT, `pOffset` INT, `pNext` INT, `pOrderByColumn` VARCHAR(50), `pOrderDirection` VARCHAR(50), `pSearchString` VARCHAR(50))
BEGIN

	SET @STATEMENT = CONCAT('SELECT 
    m.id,m.SchemeCode,m.SchemeName,CASE WHEN ifnull(M.ApplicationNumber,'''')='''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
    m.StatusCode, csm.StatusName,
	sd.FirstName, sd.LastName, sd.FathersName, sd.DOB , M.SubmittedDate
    from scheme_sgh_members sd
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	inner join scheme_edp_costdetails sc on sc.MasterId= m.Id
    where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
				case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
				case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
				case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
				case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
				case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			sd.FirstName LIKE ''%',pSearchString,'%'' OR sd.LastName LIKE ''%',pSearchString,'%'' else 1=1 end and
				m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
		order by m.id LIMIT ',pOffset ,' , ',pNext );
	PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;
    
    
	SET @STATEMENT1 = CONCAT('SELECT  COUNT(''c'')  as csd
    from scheme_sgh_members sd
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	inner join scheme_edp_costdetails sc on sc.MasterId= m.Id
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			sd.FirstName LIKE ''%',pSearchString,'%'' OR sd.LastName LIKE ''%',pSearchString,'%'' else 1=1 end and
			m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
	order by m.id ');
    
	PREPARE STATEMENT1 FROM @STATEMENT1;
    EXECUTE STATEMENT1;
    DEALLOCATE PREPARE STATEMENT1;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ApplicationStatus` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ApplicationStatus` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ApplicationStatus`(`P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT)
BEGIN
	select  m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(M.ApplicationNumber,'')='' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber, m.StatusCode, csm.StatusName,csmfrom.StatusName fromstatus,csmto.StatusName tostatus,
	Status,sd.CreatedDate,au.FirstName,au.LastName,JobTitle,OriginalFileName,ApprovalComment ,reason.Value Reason from master_approval_comments sd
	inner join account_userdetails au on au.Id=sd.CreatedBy
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	left join config_statusmaster csmfrom on csmfrom.StatusCode =sd.StatusCodeFrom
	left join config_statusmaster csmto on csmto.StatusCode =sd.StatusCodeTo
	left join master_configuration_values reason on reason.Id =sd.Reason
	
	where  ((CASE WHEN m.StatusCode='SAVED' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when p_DistrictIds !="" then FIND_IN_SET(sg.DistrictId,p_DistrictIds) else 1=1 end and  
		    case when p_SchemeIds !="" then FIND_IN_SET(m.SchemeId,p_SchemeIds) else 1=1  end and 
			case when p_StatusIds !="" then FIND_IN_SET(csm.Id,p_StatusIds)  else 1=1 end and 
			case when p_BankIds !="" then FIND_IN_SET(sc.BankId,p_BankIds)  else 1=1 end and  
			case when p_BranchIds !="" then  FIND_IN_SET(sc.BranchId,p_BranchIds)  else 1=1 end and
			m.CreatedDate between P_from and p_to 
	order by m.id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ApplicationStatus_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ApplicationStatus_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ApplicationStatus_Paging`(
    IN `P_from` DATETIME, 
    IN `P_to` DATETIME, 
    IN `p_DistrictIds` TEXT, 
    IN `p_SchemeIds` TEXT, 
    IN `p_StatusIds` TEXT, 
    IN `p_BankIds` TEXT, 
    IN `p_BranchIds` TEXT, 
    IN `pOffset` INT, 
    IN `pNext` INT, 
    IN `pOrderByColumn` VARCHAR(50), 
    IN `pOrderDirection` VARCHAR(50), 
    IN `pSearchString` VARCHAR(50)
)
BEGIN
    -- Convert CSV strings to table-compatible lists
    SET @districtIds = IF(p_DistrictIds != '', CONCAT('(', p_DistrictIds, ')'), NULL);
    SET @schemeIds = IF(p_SchemeIds != '', CONCAT('(', p_SchemeIds, ')'), NULL);
    SET @statusIds = IF(p_StatusIds != '', CONCAT('(', p_StatusIds, ')'), NULL);
    SET @bankIds = IF(p_BankIds != '', CONCAT('(', p_BankIds, ')'), NULL);
    SET @branchIds = IF(p_BranchIds != '', CONCAT('(', p_BranchIds, ')'), NULL);

    -- Main Query for Data Retrieval
    SET @STATEMENT = CONCAT(
        'SELECT m.id, m.SchemeCode, m.SchemeName, 
                CASE WHEN IFNULL(M.ApplicationNumber,'''')='''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END AS ApplicationNumber,
                m.StatusCode, M.TemporaryNumber, 
                cs1.StatusName AS StatusName,
                cs2.StatusName AS fromstatus,
                cs3.StatusName AS tostatus,
                sd.CreatedDate, au.FirstName, au.LastName, au.JobTitle, sd.status,
                sd.OriginalFileName, sd.ApprovalComment, reason.Value AS Reason, M.SubmittedDate
        FROM master_approval_comments sd
        INNER JOIN account_userdetails au ON au.Id = sd.CreatedBy
        INNER JOIN report_app_info ri ON ri.MASTERID = sd.MasterId
        INNER JOIN scheme_masterdetails m ON m.Id = sd.MasterId
        LEFT JOIN master_configuration_values reason ON reason.Id = sd.Reason
        LEFT JOIN config_statusmaster cs1 ON cs1.StatusCode = m.StatusCode
        LEFT JOIN config_statusmaster cs2 ON cs2.StatusCode = sd.StatusCodeFrom
        LEFT JOIN config_statusmaster cs3 ON cs3.StatusCode = sd.StatusCodeTo
        WHERE NOT (m.StatusCode = ''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7) ',
        IF(@districtIds IS NOT NULL, CONCAT(' AND ri.FILTER_DistrictId IN ', @districtIds), ''),
        IF(@schemeIds IS NOT NULL, CONCAT(' AND ri.SchemeId IN ', @schemeIds), ''),
        IF(@statusIds IS NOT NULL, CONCAT(' AND ri.FILTER_StatusId IN ', @statusIds), ''),
        IF(@bankIds IS NOT NULL, CONCAT(' AND ri.FILTER_BankId IN ', @bankIds), ''),
        IF(@branchIds IS NOT NULL, CONCAT(' AND ri.FILTER_BranchId IN ', @branchIds), ''),
        ' AND m.CreatedDate BETWEEN ''', P_from, ''' AND ''', P_to, ''' ',
        IF(pSearchString != '', CONCAT(' AND (m.SchemeName LIKE ''%', pSearchString, '%'' OR 
                                        M.TemporaryNumber LIKE ''%', pSearchString, '%'' OR 
                                        cs1.StatusName LIKE ''%', pSearchString, '%'' OR 
                                        cs2.StatusName LIKE ''%', pSearchString, '%'' OR 
                                        cs3.StatusName LIKE ''%', pSearchString, '%'' OR 
                                        M.ApplicationNumber LIKE ''%', pSearchString, '%'' ) '), ''),
        ' ORDER BY m.id desc',
        ' LIMIT ', pOffset, ', ', pNext
    );

    PREPARE stmt FROM @STATEMENT;
    EXECUTE stmt;
    DEALLOCATE PREPARE stmt;

    -- Count Query for Pagination
    SET @STATEMENT1 = CONCAT(
        'SELECT COUNT(*) AS csd
        FROM master_approval_comments sd
        INNER JOIN account_userdetails au ON au.Id = sd.CreatedBy
        INNER JOIN report_app_info ri ON ri.MASTERID = sd.MasterId
        INNER JOIN scheme_masterdetails m ON m.Id = sd.MasterId
        LEFT JOIN master_configuration_values reason ON reason.Id = sd.Reason
        LEFT JOIN config_statusmaster cs1 ON cs1.StatusCode = m.StatusCode
        LEFT JOIN config_statusmaster cs2 ON cs2.StatusCode = sd.StatusCodeFrom
        LEFT JOIN config_statusmaster cs3 ON cs3.StatusCode = sd.StatusCodeTo
        WHERE NOT (m.StatusCode = ''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7) ',
        IF(@districtIds IS NOT NULL, CONCAT(' AND ri.FILTER_DistrictId IN ', @districtIds), ''),
        IF(@schemeIds IS NOT NULL, CONCAT(' AND ri.SchemeId IN ', @schemeIds), ''),
        IF(@statusIds IS NOT NULL, CONCAT(' AND ri.FILTER_StatusId IN ', @statusIds), ''),
        IF(@bankIds IS NOT NULL, CONCAT(' AND ri.FILTER_BankId IN ', @bankIds), ''),
        IF(@branchIds IS NOT NULL, CONCAT(' AND ri.FILTER_BranchId IN ', @branchIds), ''),
        ' AND m.CreatedDate BETWEEN ''', P_from, ''' AND ''', P_to, ''' ',
        IF(pSearchString != '', CONCAT(' AND (m.SchemeName LIKE ''%', pSearchString, '%'' OR 
                                        M.TemporaryNumber LIKE ''%', pSearchString, '%'' OR 
                                        cs1.StatusName LIKE ''%', pSearchString, '%'' OR 
                                        cs2.StatusName LIKE ''%', pSearchString, '%'' OR 
                                        cs3.StatusName LIKE ''%', pSearchString, '%'' OR 
                                        M.ApplicationNumber LIKE ''%', pSearchString, '%'' ) '), '')
    );

    PREPARE stmt1 FROM @STATEMENT1;
    EXECUTE stmt1;
    DEALLOCATE PREPARE stmt1;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_ChartDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_ChartDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_ChartDetails`(`P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT)
BEGIN
	select s.id, s.SchemeCode, s.SchemeName,m.YearlyLimit,sm.id masterid , sm.CreatedDate, ed.Finance_Loan, ed.SubsidyPerScheme SubsidyAmount, M.SubsidyLimit
	,comm.Value Community ,dis.Value District  ,sg.DistrictId,sg.Caste
	from config_schememaster s
	inner join master_schemeconfiguration m on s.Id=m.SchemeId
	inner join scheme_masterdetails sm on sm.SchemeId=m.SchemeId
	inner join config_statusmaster csm on csm.StatusCode =sm.StatusCode
	left join scheme_edp_costdetails ed on ed.MasterId=sm.id
	left join scheme_generaldetails sg on sg.MasterId=sm.id
	left join master_configuration_values comm on comm.Id =sg.Caste
	left join master_configuration_values dis on dis.Id =sg.DistrictId
	
	where  ((CASE WHEN sm.StatusCode='SAVED' AND DATEDIFF(CURDATE(), sm.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when p_DistrictIds !="" then FIND_IN_SET(sg.DistrictId,p_DistrictIds) else 1=1 end and  
		    case when p_SchemeIds !="" then FIND_IN_SET(s.id,p_SchemeIds) else 1=1  end and 
			case when p_StatusIds !="" then FIND_IN_SET(csm.Id,p_StatusIds)  else 1=1 end and 
			case when p_BankIds !="" then FIND_IN_SET(ed.BankId,p_BankIds)  else 1=1 end and  
			case when p_BranchIds !="" then  FIND_IN_SET(ed.BranchId,p_BranchIds)  else 1=1 end 
	order by m.id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_EducationFeesandLoan` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_EducationFeesandLoan` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_EducationFeesandLoan`(`P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT)
BEGIN
	select  m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(M.ApplicationNumber,'')='' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
	 m.StatusCode, csm.StatusName , Particulars ,Actual_TuitionFees ,Actual_ExaminationFees ,Actual_BookOrStationaryOrEquipmentFees ,Actual_HostelFees ,
	Actual_MessFees ,Actual_OtherFees ,Required_TuitionFees ,Required_ExaminationFees ,Required_BookOrStationaryOrEquipmentFees ,Required_HostelFees ,
	Required_MessFees ,Required_OtherFees
	 from scheme_edu_loan_amount_detail sd
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	
	where  ((CASE WHEN m.StatusCode='SAVED' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when p_DistrictIds !="" then FIND_IN_SET(sg.DistrictId,p_DistrictIds) else 1=1 end and  
		   case when p_SchemeIds !="" then FIND_IN_SET(m.SchemeId,p_SchemeIds) else 1=1  end and 
			m.CreatedDate between P_from and p_to 
	order by m.id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_EducationFeesandLoan_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_EducationFeesandLoan_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_EducationFeesandLoan_Paging`(IN `P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT, `pOffset` INT, `pNext` INT, `pOrderByColumn` VARCHAR(50), `pOrderDirection` VARCHAR(50), `pSearchString` VARCHAR(50))
BEGIN
	SET @STATEMENT = CONCAT('SELECT 
	  m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(M.ApplicationNumber,'''')='''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
	 m.StatusCode, csm.StatusName , Particulars ,Actual_TuitionFees ,Actual_ExaminationFees ,Actual_BookOrStationaryOrEquipmentFees ,Actual_HostelFees ,
	Actual_MessFees ,Actual_OtherFees ,Required_TuitionFees ,Required_ExaminationFees ,Required_BookOrStationaryOrEquipmentFees ,Required_HostelFees ,
	Required_MessFees ,Required_OtherFees, M.SubmittedDate
	 from scheme_edu_loan_amount_detail sd
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
    where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
				case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
				case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
				case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
				case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
				case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			csm.StatusName LIKE ''%',pSearchString,'%'' OR Particulars LIKE ''%',pSearchString,'%''  else 1=1 end and
				m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
		order by m.id LIMIT ',pOffset ,' , ',pNext );
	PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;
    
    
	SET @STATEMENT1 = CONCAT('SELECT  COUNT(''c'')  as csd
    from scheme_edu_loan_amount_detail sd
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			csm.StatusName LIKE ''%',pSearchString,'%'' OR Particulars LIKE ''%',pSearchString,'%''  else 1=1 end and
			m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
	order by m.id ');
    
	PREPARE STATEMENT1 FROM @STATEMENT1;
    EXECUTE STATEMENT1;
    DEALLOCATE PREPARE STATEMENT1;

END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_EduChartDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_EduChartDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_EduChartDetails`(`P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT)
BEGIN 
	select v.MasterId, m.CreatedDate, particulars, sum(Actual_TuitionFees +
		Actual_ExaminationFees +
		Actual_BookOrStationaryOrEquipmentFees  +
		Actual_HostelFees +
		Actual_MessFees  +
		Actual_OtherFees) actual , sum(Required_TuitionFees  +
		Required_ExaminationFees   +
		Required_BookOrStationaryOrEquipmentFees   +
		Required_HostelFees  +
		Required_MessFees   +
		Required_OtherFees) loan 
	from scheme_edu_loan_amount_detail v
	inner join loan_applicationpaymentmaster sd on v.MasterId = sd.Id
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	
	where  ((CASE WHEN m.StatusCode='SAVED' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when p_DistrictIds !="" then FIND_IN_SET(sg.DistrictId,p_DistrictIds) else 1=1 end and  
		   case when p_SchemeIds !="" then FIND_IN_SET(m.SchemeId,p_SchemeIds) else 1=1  end and 
			m.CreatedDate between P_from and p_to 
	group by v.MasterId,particulars
	order by m.id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_Form3_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_Form3_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_Form3_Paging`(IN `P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT, `pOffset` INT, `pNext` INT, `pOrderByColumn` VARCHAR(50), `pOrderDirection` VARCHAR(50), `pSearchString` VARCHAR(50))
BEGIN
	SET @STATEMENT = CONCAT('SELECT 
		m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(m.ApplicationNumber , '''') = '''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
        m.StatusCode, csm.StatusName,  sd.NameAndAddress, sd.NameOfTrade, sd.TAHDCORefNumber, sd.Subsidy, sd.PromotorContribution, 
		 sd.BankLoan,  sd.TotalUtilCost , M.SubmittedDate
		FROM scheme_form_3 sd
		inner join scheme_masterdetails m ON m.Id=sd.ApplicationId
		inner join scheme_generaldetails sg on sg.MasterId= m.Id
		inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
		inner join scheme_edp_costdetails sc on sc.MasterId= m.Id
		where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
				case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
				case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
				case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
				case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
				case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
                CASE WHEN ''',pSearchString,'''!='''' then 
					m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR
                    M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 	
					csm.StatusName LIKE ''%',pSearchString,'%'' OR 	
					sd.NameAndAddress LIKE ''%',pSearchString,'%'' OR 	
					sd.NameOfTrade LIKE ''%',pSearchString,'%''  OR 	
					sd.TAHDCORefNumber LIKE ''%',pSearchString,'%''else 1=1 end and
				m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
		order by m.id LIMIT ',pOffset ,' , ',pNext );
	PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;
	
    
	SET @STATEMENT1 = CONCAT('SELECT  COUNT(''c'')  as csd
		FROM scheme_form_3 sd
		inner join scheme_masterdetails m ON m.Id=sd.ApplicationId
		inner join scheme_generaldetails sg on sg.MasterId= m.Id
		inner join scheme_edp_costdetails sc on sc.MasterId= m.Id
		inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
                CASE WHEN ''',pSearchString,'''!='''' then 
					m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR
                    M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 	
					csm.StatusName LIKE ''%',pSearchString,'%'' OR
					sd.NameAndAddress LIKE ''%',pSearchString,'%'' OR 	
					sd.NameOfTrade LIKE ''%',pSearchString,'%''  OR 	
					sd.TAHDCORefNumber LIKE ''%',pSearchString,'%''  else 1=1 end and
			m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
	order by m.id ');
    
	PREPARE STATEMENT1 FROM @STATEMENT1;
    EXECUTE STATEMENT1;
    DEALLOCATE PREPARE STATEMENT1;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_getConfigValues` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_getConfigValues` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_getConfigValues`()
BEGIN
	SELECT id,Value  FROM master_configuration_dependent_values;
	SELECT  id,Value  FROM master_configuration_values;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_LoanApplications` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_LoanApplications` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_LoanApplications`(`P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT)
BEGIN
select m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(M.ApplicationNumber,'')='' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
 m.StatusCode, csm.StatusName, LoanNumber , LoanSanctionedAmount ,sd.SubsidyAmount ,LoanAmount ,InterestPercentage ,LoanTenureMax , LoanPaymentTenureChosen , 
EMIStartsFrom , LoanScheduledType , EMIAmount ,TotalPaymentPayable ,ToatalPaid ,BalanceAmount ,EMIClosedDate , sd.TotalInterestAmount ,
SubsidyPercentage ,PenaltyPercentage ,PenaltyAmount  ,ParentId
from loan_applicationpaymentmaster sd
inner join scheme_masterdetails m ON m.Id=sd.MasterId
inner join scheme_generaldetails sg on sg.MasterId= m.Id
left join scheme_edp_costdetails sc on sc.MasterId= m.Id
inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	where  ((CASE WHEN m.StatusCode='SAVED' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
		case when p_DistrictIds !="" then FIND_IN_SET(sg.DistrictId,p_DistrictIds) else 1=1 end and  
	   case when p_SchemeIds !="" then FIND_IN_SET(m.SchemeId,p_SchemeIds) else 1=1  end and 
        m.CreatedDate between P_from and p_to 
		order by m.id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_LoanApplications_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_LoanApplications_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_LoanApplications_Paging`(IN `P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT, `pOffset` INT, `pNext` INT, `pOrderByColumn` VARCHAR(50), `pOrderDirection` VARCHAR(50), `pSearchString` VARCHAR(50))
BEGIN
	SET @STATEMENT = CONCAT('SELECT  m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(M.ApplicationNumber,'''')='''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
	 m.StatusCode, csm.StatusName, LoanNumber , LoanSanctionedAmount ,sd.SubsidyAmount ,LoanAmount ,InterestPercentage ,LoanTenureMax , LoanPaymentTenureChosen , 
	EMIStartsFrom , LoanScheduledType , EMIAmount ,TotalPaymentPayable ,ToatalPaid ,BalanceAmount ,EMIClosedDate , sd.TotalInterestAmount ,
	SubsidyPercentage ,PenaltyPercentage ,PenaltyAmount  ,ParentId, M.SubmittedDate
	from loan_applicationpaymentmaster sd
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
    where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
				case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
				case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
				case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
				case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
				case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
				CASE WHEN ''',pSearchString,'''!='''' then 
				m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
				csm.StatusName LIKE ''%',pSearchString,'%'' else 1=1 end and
				m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
		order by m.id LIMIT ',pOffset ,' , ',pNext );
	PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;
    
    
	SET @STATEMENT1 = CONCAT('SELECT  COUNT(''c'')  as csd
    from loan_applicationpaymentmaster sd
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
			CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			csm.StatusName LIKE ''%',pSearchString,'%'' else 1=1 end and
			m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
	order by m.id ');
    
	PREPARE STATEMENT1 FROM @STATEMENT1;
    EXECUTE STATEMENT1;
    DEALLOCATE PREPARE STATEMENT1;


END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_Loan_payments` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_Loan_payments` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_Loan_payments`(`P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT)
BEGIN 
	select m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(M.ApplicationNumber,'')='' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
	 m.StatusCode, csm.StatusName, LoanNumber , LoanSanctionedAmount ,sd.SubsidyAmount ,LoanAmount ,InterestPercentage ,LoanTenureMax , LoanPaymentTenureChosen , 
	EMIStartsFrom,sd.ToatalPaid Amountpaidtilnow ,TotalInterestAmount, LoanScheduledType ,PaymentMadeDate,v.ToatalPaid,v.BalanceAmount,ifnull( PaymentType,'ONLINE')PaymentType
	from  audit_loan_applicationpaymenthistory v
	inner join loan_applicationpaymentmaster sd on v.LoanPaymentMasterId = sd.Id
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	
	where  ((CASE WHEN m.StatusCode='SAVED' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when p_DistrictIds !="" then FIND_IN_SET(sg.DistrictId,p_DistrictIds) else 1=1 end and  
		   case when p_SchemeIds !="" then FIND_IN_SET(m.SchemeId,p_SchemeIds) else 1=1  end and 
			m.CreatedDate between P_from and p_to 
	order by m.Id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_Loan_payments_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_Loan_payments_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_Loan_payments_Paging`(IN `P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT, `pOffset` INT, `pNext` INT, `pOrderByColumn` VARCHAR(50), `pOrderDirection` VARCHAR(50), `pSearchString` VARCHAR(50))
BEGIN 
	SET @STATEMENT = CONCAT('SELECT 
		m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(M.ApplicationNumber,'''')='''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
	 m.StatusCode, csm.StatusName, LoanNumber , LoanSanctionedAmount ,sd.SubsidyAmount ,LoanAmount ,InterestPercentage ,LoanTenureMax , LoanPaymentTenureChosen , 
	EMIStartsFrom,sd.ToatalPaid Amountpaidtilnow ,TotalInterestAmount, LoanScheduledType ,PaymentMadeDate,v.ToatalPaid,v.BalanceAmount,ifnull( PaymentType,''ONLINE'')PaymentType
	, M.SubmittedDate from  audit_loan_applicationpaymenthistory v
	inner join loan_applicationpaymentmaster sd on v.LoanPaymentMasterId = sd.Id
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
    where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
				case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
				case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
				case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
				case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
				case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			csm.StatusName LIKE ''%',pSearchString,'%'' OR LoanNumber LIKE ''%',pSearchString,'%''
             OR LoanPaymentTenureChosen LIKE ''%',pSearchString,'%'' OR PaymentType LIKE ''%',pSearchString,'%''
            else 1=1 end and
				m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
		order by m.id LIMIT ',pOffset ,' , ',pNext );
	PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;
    
    
	SET @STATEMENT1 = CONCAT('SELECT  COUNT(''c'')  as csd
    from  audit_loan_applicationpaymenthistory v
	inner join loan_applicationpaymentmaster sd on v.LoanPaymentMasterId = sd.Id
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			csm.StatusName LIKE ''%',pSearchString,'%'' OR LoanNumber LIKE ''%',pSearchString,'%''
             OR LoanPaymentTenureChosen LIKE ''%',pSearchString,'%'' OR PaymentType LIKE ''%',pSearchString,'%''
            else 1=1 end and
			m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
	order by m.id ');
    
	PREPARE STATEMENT1 FROM @STATEMENT1;
    EXECUTE STATEMENT1;
    DEALLOCATE PREPARE STATEMENT1;

END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_Loan_schedules` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_Loan_schedules` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_Loan_schedules`(`P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT)
BEGIN 
	select m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(M.ApplicationNumber,'')='' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
	 m.StatusCode, csm.StatusName, LoanNumber , LoanSanctionedAmount ,sd.SubsidyAmount ,LoanAmount ,InterestPercentage ,LoanTenureMax , LoanPaymentTenureChosen , 
	EMIStartsFrom , LoanScheduledType ,EmiDate,principal,interest,total,balance,TotalInterestAmount
	from  loan_paymentschedules v
	inner join loan_applicationpaymentmaster sd on v.paymentMasterId = sd.Id
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	
	where  ((CASE WHEN m.StatusCode='SAVED' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
		   case when p_DistrictIds !="" then FIND_IN_SET(sg.DistrictId,p_DistrictIds) else 1=1 end and  
		   case when p_SchemeIds !="" then FIND_IN_SET(m.SchemeId,p_SchemeIds) else 1=1  end and 
			m.CreatedDate between P_from and p_to 
	order by m.id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_Loan_schedules_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_Loan_schedules_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_Loan_schedules_Paging`(IN `P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT, `pOffset` INT, `pNext` INT, `pOrderByColumn` VARCHAR(50), `pOrderDirection` VARCHAR(50), `pSearchString` VARCHAR(50))
BEGIN 
	SET @STATEMENT = CONCAT('SELECT 
    m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(M.ApplicationNumber,'''')='''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
	 m.StatusCode, csm.StatusName, LoanNumber , LoanSanctionedAmount ,sd.SubsidyAmount ,LoanAmount ,InterestPercentage ,LoanTenureMax , LoanPaymentTenureChosen , 
	EMIStartsFrom , LoanScheduledType ,EmiDate,principal,interest,total,balance,TotalInterestAmount, M.SubmittedDate
	from  loan_paymentschedules v
	inner join loan_applicationpaymentmaster sd on v.paymentMasterId = sd.Id
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
    where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
				case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
				case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
				case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
				case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
				case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			csm.StatusName LIKE ''%',pSearchString,'%'' OR LoanNumber LIKE ''%',pSearchString,'%''
             OR LoanPaymentTenureChosen LIKE ''%',pSearchString,'%'' else 1=1 end and
				m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
		order by m.id LIMIT ',pOffset ,' , ',pNext );
	PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;
    
    
	SET @STATEMENT1 = CONCAT('SELECT  COUNT(''c'')  as csd
   from  loan_paymentschedules v
	inner join loan_applicationpaymentmaster sd on v.paymentMasterId = sd.Id
	inner join scheme_masterdetails m ON m.Id=sd.MasterId
	inner join scheme_generaldetails sg on sg.MasterId= m.Id
	inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	left join scheme_edp_costdetails sc on sc.MasterId= m.Id
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
            CASE WHEN ''',pSearchString,'''!='''' then 
			m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 
			csm.StatusName LIKE ''%',pSearchString,'%'' OR LoanNumber LIKE ''%',pSearchString,'%''
             OR LoanPaymentTenureChosen LIKE ''%',pSearchString,'%'' else 1=1 end and
			m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
	order by m.id ');
    
	PREPARE STATEMENT1 FROM @STATEMENT1;
    EXECUTE STATEMENT1;
    DEALLOCATE PREPARE STATEMENT1;

END */$$
DELIMITER ;

/* Procedure structure for procedure `Report_UCDocuments_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Report_UCDocuments_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Report_UCDocuments_Paging`(IN `P_from` DATETIME, `p_to` DATETIME, `p_DistrictIds` TEXT, `p_SchemeIds` TEXT, `p_StatusIds` TEXT, `p_BankIds` TEXT, `p_BranchIds` TEXT, `pOffset` INT, `pNext` INT, `pOrderByColumn` VARCHAR(50), `pOrderDirection` VARCHAR(50), `pSearchString` VARCHAR(50))
BEGIN
	SET @STATEMENT = CONCAT('SELECT 
		m.id,m.SchemeCode,m.SchemeName,CASE WHEN  ifnull(m.ApplicationNumber , '''') = '''' THEN M.TemporaryNumber ELSE m.ApplicationNumber END ApplicationNumber,
        m.StatusCode, csm.StatusName, sd.NameAndAddress, sd.NameOfTrade, sd.NodalNumber, sd.Subsidy, sd.PromotorContribution, sd.BankLoan, 
		sd.TotalAmountReleased, sd.DateOfLoanSanction, sd.DateOfDisbursement, sd.DateOfAssetCreated, sd.DateOfAssetVerified,
        sd.LoanAccountNumber, M.SubmittedDate 
		FROM scheme_utilisation_certificate sd
		inner join scheme_masterdetails m ON m.Id=sd.ApplicationId
		inner join scheme_generaldetails sg on sg.MasterId= m.Id
		inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
		inner join scheme_edp_costdetails sc on sc.MasterId= m.Id
		where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
				case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
				case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
				case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
				case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
				case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
                CASE WHEN ''',pSearchString,'''!='''' then 
					m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR
                    M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 	
					csm.StatusName LIKE ''%',pSearchString,'%'' OR
					sd.NameAndAddress LIKE ''%',pSearchString,'%'' OR 	
					sd.NameOfTrade LIKE ''%',pSearchString,'%''  OR 	
					sd.NodalNumber LIKE ''%',pSearchString,'%'' else 1=1 end and
				m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
		order by m.id LIMIT ',pOffset ,' , ',pNext );
	PREPARE STATEMENT FROM @STATEMENT;
    EXECUTE STATEMENT;
    DEALLOCATE PREPARE STATEMENT;
	
    
	SET @STATEMENT1 = CONCAT('SELECT  COUNT(''c'')  as csd
		FROM scheme_utilisation_certificate sd
		inner join scheme_masterdetails m ON m.Id=sd.ApplicationId
		inner join scheme_generaldetails sg on sg.MasterId= m.Id
		inner join scheme_edp_costdetails sc on sc.MasterId= m.Id
		inner join config_statusmaster csm on csm.StatusCode =m.StatusCode
	where  ((CASE WHEN m.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), m.UpdatedDate) > 7 THEN 1 ELSE 0 END)=0) and
			case when ''',p_DistrictIds,''' != '''' then FIND_IN_SET(sg.DistrictId,''',p_DistrictIds,''') else 1=1 end and  
		    case when ''',p_SchemeIds,''' != '''' then FIND_IN_SET(m.SchemeId,''',p_SchemeIds,''') else 1=1  end and 
			case when ''',p_StatusIds,''' != '''' then FIND_IN_SET(csm.Id,''',p_StatusIds,''')  else 1=1 end and 
			case when ''',p_BankIds,''' != '''' then FIND_IN_SET(sc.BankId,''',p_BankIds,''')  else 1=1 end and  
			case when ''',p_BranchIds,''' != '''' then  FIND_IN_SET(sc.BranchId,''',p_BranchIds,''')  else 1=1 end and
                CASE WHEN ''',pSearchString,'''!='''' then 
					m.SchemeName LIKE ''%',pSearchString,'%''  OR M.TemporaryNumber LIKE ''%',pSearchString,'%'' OR
                    M.ApplicationNumber LIKE ''%',pSearchString,'%'' OR 	
					csm.StatusName LIKE ''%',pSearchString,'%''  OR
					sd.NameAndAddress LIKE ''%',pSearchString,'%'' OR 	
					sd.NameOfTrade LIKE ''%',pSearchString,'%''  OR 	
					sd.NodalNumber LIKE ''%',pSearchString,'%'' else 1=1 end and
			m.CreatedDate between ''',P_from,''' and ''',p_to,''' 
	order by m.id ');
    
	PREPARE STATEMENT1 FROM @STATEMENT1;
    EXECUTE STATEMENT1;
    DEALLOCATE PREPARE STATEMENT1;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `SaveSchemeSubsidyConfiguration` */

/*!50003 DROP PROCEDURE IF EXISTS  `SaveSchemeSubsidyConfiguration` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `SaveSchemeSubsidyConfiguration`(IN `pId` INT, `pSubsidyCost` DECIMAL(18,2), `pSubsidyPercentage` DECIMAL(18,2), `pSavedBy` INT)
BEGIN
	IF(pId > 0) THEN
		BEGIN
			UPDATE `config_scheme_subsidy_configuration`
			SET `SubsidyCost` = pSubsidyCost,
			`UpdatedBy` = pSavedBy,
			`UpdatedDate` =  curdate(),
            `SubsidyPercentage` = pSubsidyPercentage
			WHERE `Id` = pId;
			SELECT pId;
		END;
	ELSE
		BEGIN
			SELECT 0;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Save_DocumentMapping` */

/*!50003 DROP PROCEDURE IF EXISTS  `Save_DocumentMapping` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Save_DocumentMapping`(`pDocumentCategory` INT, `pAcceptedDocuments` TEXT, `pSavedBy` INT, `pSavedDate` DATETIME)
BEGIN
	
	declare val int;
    set val= IFNULL((SELECT ifnull(DocumentCategory,0) FROM master_document_mapping 
				WHERE ifnull(Deletedby,0)=0 and DocumentCategory=pDocumentCategory ),0);
	IF(val>0)
    then 
    begin
		update master_document_mapping set AcceptedDocument=pAcceptedDocuments where DocumentCategory=pDocumentCategory;
        
			SELECT val;
    end;
    else
    begin
		insert into master_document_mapping(DocumentCategory, AcceptedDocument,CreatedBy,CreatedDate) values
        (pDocumentCategory,pAcceptedDocuments,pSavedBy,pSavedDate);
        
			SELECT LAST_INSERT_ID();
    end;
    end if;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_checkApplicationDuplicate` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_checkApplicationDuplicate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_checkApplicationDuplicate`(`pValidationGuid` text)
BEGIN	
		IF((SELECT COUNT('C') FROM scheme_masterdetails WHERE ValidationGuid = pValidationGuid)>0)
		THEN
			SELECT Id FROM scheme_masterdetails WHERE ValidationGuid = pValidationGuid limit 1;
        ELSE
			SELECT 0;
		END IF; 
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_CheckApplicationExist` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_CheckApplicationExist` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_CheckApplicationExist`(`p_SchemeId` INT, `p_UserId` INT, `p_ApplicationId` INT, `p_MobileNumber` TEXT, `p_AadharNumber` TEXT, `p_FamilyCardNumber` TEXT)
BEGIN
	IF(p_ApplicationId > 0)
    THEN 
		BEGIN
				IF((
					SELECT COUNT(*) FROM scheme_generaldetails sg
					INNER JOIN scheme_masterdetails smd ON smd.Id=sg.MasterId
					WHERE (
					(Mobile=p_MobileNumber AND p_MobileNumber != '') OR 
					(AadharNumber=p_AadharNumber AND p_AadharNumber != '') OR 
					(FamilyCardNumber=p_FamilyCardNumber AND p_FamilyCardNumber != '')
					) AND 
					-- (((smd.Id NOT IN(p_ApplicationId,0,null) OR smd.ParentId NOT IN(p_ApplicationId,0,null)) AND p_ApplicationId > 0)) AND
                    smd.Id != p_ApplicationId AND smd.ParentId != p_ApplicationId AND
					((CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) = 0)
					AND smd.StatusCode != 'REJECTED'
				) > 0)
				THEN
					BEGIN
						SELECT 1;
					END;
				ELSE 
					BEGIN
						SELECT 0;
					END;
				END IF;
        END;
	ELSE
		BEGIN
				IF((
					SELECT COUNT(*) FROM scheme_generaldetails sg
					INNER JOIN scheme_masterdetails smd ON smd.Id=sg.MasterId
					WHERE (
					(Mobile=p_MobileNumber AND p_MobileNumber != '') OR 
					(AadharNumber=p_AadharNumber AND p_AadharNumber != '') OR 
					(FamilyCardNumber=p_FamilyCardNumber AND p_FamilyCardNumber != '')
					) AND 
					((CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) = 0)
					AND smd.StatusCode != 'REJECTED'
				) > 0)
				THEN
					BEGIN
						SELECT 1;
					END;
				ELSE 
					BEGIN
						SELECT 0;
					END;
				END IF;
        END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_checkApprovalDuplicate` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_checkApprovalDuplicate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_checkApprovalDuplicate`(`pValidationGuid` text)
BEGIN	
		IF((SELECT COUNT('C') FROM master_approval_comments WHERE ValidationGuid = pValidationGuid)>0)
		THEN
			SELECT 1;
        ELSE
			SELECT 0;
		END IF; 
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_CreateEDUDetailRecord` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_CreateEDUDetailRecord` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_CreateEDUDetailRecord`(`p_MasterId` INT)
BEGIN
    INSERT INTO scheme_nses_DocumentDetails(MasterId) VALUES(p_MasterId);
    INSERT INTO Scheme_NSES_ParticularsOfTheCourse(MasterId) VALUE(p_MasterId);
	SELECT LAST_INSERT_ID();
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Create_EDU_Documents_Record` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Create_EDU_Documents_Record` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Create_EDU_Documents_Record`(`p_MasterId` INT)
BEGIN
	INSERT INTO Scheme_EDU_Education_document(MasterId,Examination) VALUES
    (p_MasterId, '10 th'),
    (p_MasterId, '11 th'),
    (p_MasterId, '12 th'),
    (p_MasterId, 'Diploma'),
    (p_MasterId, 'UG'),
    (p_MasterId, 'PG'),
    (p_MasterId, 'Scholarship, Prize Category');
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_EDU_CopyDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_EDU_CopyDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_EDU_CopyDetails`(`pParentMasterId` INT, `pChildMasterId` INT)
BEGIN
	UPDATE scheme_masterdetails sm_t, (SELECT * FROM scheme_masterdetails WHERE Id = pParentMasterId LIMIT 1) sm_t2
			SET sm_t.ApplicantImage = sm_t2.ApplicantImage, sm_t.ApplicantImageFileType = sm_t2.ApplicantImageFileType WHERE sm_t.Id = pChildMasterId;
	UPDATE scheme_nses_DocumentDetails t, (SELECT * FROM scheme_nses_DocumentDetails WHERE MasterId = pParentMasterId LIMIT 1) t1
        
			SET 
            
            t.SuretyAadhar_Saved_FileName = t1.SuretyAadhar_Saved_FileName,
            t.SuretyAadhar_Original_FileName = t1.SuretyAadhar_Original_FileName,
            t.SuretyAadhar_FileExtention = t1.SuretyAadhar_FileExtention,
            
            t.SuretyPANCard_Saved_FileName = t1.SuretyPANCard_Saved_FileName,
            t.SuretyPANCard_Original_FileName = t1.SuretyPANCard_Original_FileName,
            t.SuretyPANCard_FileExtention = t1.SuretyPANCard_FileExtention,
            
            t.SuretyPaySlip_Saved_FileName = t1.SuretyPaySlip_Saved_FileName,
            t.SuretyPaySlip_Original_FileName = t1.SuretyPaySlip_Original_FileName,
            t.SuretyPaySlip_FileExtention = t1.SuretyPaySlip_FileExtention,
            
            t.ApplicantAadhar_Saved_FileName = t1.ApplicantAadhar_Saved_FileName,
            t.ApplicantAadhar_Original_FileName = t1.ApplicantAadhar_Original_FileName,
            t.ApplicantAadhar_FileExtention = t1.ApplicantAadhar_FileExtention,
            
            t.ApplicantFamilyCard_Saved_FileName = t1.ApplicantFamilyCard_Saved_FileName,
            t.ApplicantFamilyCard_Original_FileName = t1.ApplicantFamilyCard_Original_FileName,
            t.ApplicantFamilyCard_FileExtention = t1.ApplicantFamilyCard_FileExtention,
            
            t.ApplicantVoterId_Saved_FileName = t1.ApplicantVoterId_Saved_FileName,
            t.ApplicantVoterId_Original_FileName = t1.ApplicantVoterId_Original_FileName,
            t.ApplicantVoterId_FileExtention = t1.ApplicantVoterId_FileExtention,
            
            t.ApplicantPANCard_Saved_FileName = t1.ApplicantPANCard_Saved_FileName,
            t.ApplicantPANCard_Original_FileName = t1.ApplicantPANCard_Original_FileName,
            t.ApplicantPANCard_FileExtention = t1.ApplicantPANCard_FileExtention,
            
            t.CoApplicantAadhar_Saved_FileName = t1.CoApplicantAadhar_Saved_FileName,
            t.CoApplicantAadhar_Original_FileName = t1.CoApplicantAadhar_Original_FileName,
            t.CoApplicantAadhar_FileExtention = t1.CoApplicantAadhar_FileExtention,
            
            t.CoApplicantFamilyCard_Saved_FileName = t1.CoApplicantFamilyCard_Saved_FileName,
            t.CoApplicantFamilyCard_Original_FileName = t1.CoApplicantFamilyCard_Original_FileName,
            t.CoApplicantFamilyCard_FileExtention = t1.CoApplicantFamilyCard_FileExtention,
            
            t.CoApplicantVoterId_Saved_FileName = t1.CoApplicantVoterId_Saved_FileName,
            t.CoApplicantVoterId_Original_FileName = t1.CoApplicantVoterId_Original_FileName,
            t.CoApplicantVoterId_FileExtention = t1.CoApplicantVoterId_FileExtention,
            
            t.CoApplicantPANCard_Saved_FileName = t1.CoApplicantPANCard_Saved_FileName,
            t.CoApplicantPANCard_Original_FileName = t1.CoApplicantPANCard_Original_FileName,
            t.CoApplicantPANCard_FileExtention = t1.CoApplicantPANCard_FileExtention,
            
            t.AccreditationStatusOfUniversity_Saved_FileName = t1.AccreditationStatusOfUniversity_Saved_FileName,
            t.AccreditationStatusOfUniversity_Original_FileName = t1.AccreditationStatusOfUniversity_Original_FileName,
            t.AccreditationStatusOfUniversity_FileExtention = t1.AccreditationStatusOfUniversity_FileExtention,
            
            t.ConfirmationAdmission_Saved_FileName = t1.ConfirmationAdmission_Saved_FileName,
            t.ConfirmationAdmission_Original_FileName = t1.ConfirmationAdmission_Original_FileName,
            t.ConfirmationAdmission_FileExtention = t1.ConfirmationAdmission_FileExtention,
            
            t.AccreditationStatusOfTheCourse_Saved_FileName = t1.AccreditationStatusOfTheCourse_Saved_FileName,
            t.AccreditationStatusOfTheCourse_Original_FileName = t1.AccreditationStatusOfTheCourse_Original_FileName,
            t.AccreditationStatusOfTheCourse_FileExtention = t1.AccreditationStatusOfTheCourse_FileExtention,
            
            t.BonafideCertificate_Saved_FileName = t1.BonafideCertificate_Saved_FileName,
            t.BonafideCertificate_Original_FileName = t1.BonafideCertificate_Original_FileName,
            t.BonafideCertificate_FileExtention = t1.BonafideCertificate_FileExtention,
            
            t.FixedDepositDocument_Saved_FileName = t1.FixedDepositDocument_Saved_FileName,
            t.FixedDepositDocument_Original_FileName = t1.FixedDepositDocument_Original_FileName,
            t.FixedDepositDocument_FileExtention = t1.FixedDepositDocument_FileExtention,
            
            t.CollateralSecurityDocument_Saved_FileName = t1.CollateralSecurityDocument_Saved_FileName,
            t.CollateralSecurityDocument_Original_FileName = t1.CollateralSecurityDocument_Original_FileName,
            t.CollateralSecurityDocument_FileExtention = t1.CollateralSecurityDocument_FileExtention,
            
            t.InsuranceWithStudent_Saved_FileName = t1.InsuranceWithStudent_Saved_FileName,
            t.InsuranceWithStudent_Original_FileName = t1.InsuranceWithStudent_Original_FileName,
            t.InsuranceWithStudent_FileExtention = t1.InsuranceWithStudent_FileExtention,
            
            t.ParentAggrementExecuted_Saved_FileName = t1.ParentAggrementExecuted_Saved_FileName,
            t.ParentAggrementExecuted_Original_FileName = t1.ParentAggrementExecuted_Original_FileName,
            t.ParentAggrementExecuted_FileExtention = t1.ParentAggrementExecuted_FileExtention
            
			WHERE t.MasterId = pChildMasterId;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Form_3_Get` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Form_3_Get` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Form_3_Get`(IN `pId` INT, `pApplicationId` INT)
BEGIN
	SELECT 
    `Id`,`SchemeId`,`ApplicationId`,`NameAndAddress`,`NameOfTrade`,`TAHDCORefNumber`,
    `Subsidy`,`PromotorContribution`,`BankLoan`,`TotalUtilCost`,
	`CreatedBy`,`CreatedDate`, `Updatedby`, `UpdatedDate`
    FROM Scheme_Form_3 WHERE 
    ((pId != 0 AND Id = pId) OR (pId = 0 AND 1 = 1)) AND
    ((pApplicationId != 0 AND ApplicationId = pApplicationId) OR (pApplicationId = 0 AND 1 = 1))
    AND IFNULL(Deletedby,'')='';
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Form_3_SaveUpdate` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Form_3_SaveUpdate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Form_3_SaveUpdate`(IN `pId` INT, `pSchemeId` INT, `pApplicationId` INT, `pNameAndAddress` VARCHAR(200), `pNameOfTrade` VARCHAR(250), `pTAHDCORefNumber` VARCHAR(250), `pSubsidy` INT, `pPromotorContribution` INT, `pBankLoan` INT, `pTotalUtilCost` INT, `pSavedBy` INT)
BEGIN
	IF(pId = 0) THEN
		BEGIN
			
			INSERT INTO Scheme_Form_3(
            `SchemeId`,`ApplicationId`,`NameAndAddress`,`NameOfTrade`,`TAHDCORefNumber`,
            `Subsidy`,`PromotorContribution`,`BankLoan`,`TotalUtilCost`,
            `CreatedBy`,`CreatedDate`)
			VALUES(
            pSchemeId,pApplicationId,pNameAndAddress,pNameOfTrade,pTAHDCORefNumber,
            pSubsidy,pPromotorContribution,pBankLoan,pTotalUtilCost,
            pSavedBy,curdate());
                
			SELECT LAST_INSERT_ID();
		END;
	ELSE
		BEGIN
			
			 UPDATE Scheme_Form_3 SET `SchemeId` = pSchemeId, `ApplicationId` = pApplicationId , `NameAndAddress` = pNameAndAddress ,
			 `NameOfTrade` = pNameOfTrade , `TAHDCORefNumber` = pTAHDCORefNumber , `Subsidy` = pSubsidy , `PromotorContribution` = pPromotorContribution,
             `BankLoan` = pBankLoan , `TotalUtilCost` = pTotalUtilCost , `Updatedby` = pSavedBy , `UpdatedDate` = curdate()
			 WHERE `Id` = pId;
                
			 SELECT pId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetApplicationsByFilter` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetApplicationsByFilter` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetApplicationsByFilter`(p_MobileNumber TEXT, p_Name TEXT, p_Status TEXT)
BEGIN
    SELECT 
    smd.Id AS RecordId,
    smd.ParentId,
    (case when ifnull(smd.ApplicationNumber,'')='' then  smd.TemporaryNumber else smd.ApplicationNumber end) AS RecordNumber, 
    cscm.SchemeName AS Scheme, 
    cscm.SchemeCode as SchemeCode,
    cscm.Id AS SchemeId,
    sgd.Mobile as Mobile,
    sgd.AlternateMobile as AlternateMobile,
    csm.StatusCode AS StatusCode,
    csm.StatusName AS Status, 
    smd.CreatedDate AS Date, 
    sgd.FirstName AS FirstName, 
    sgd.LastName AS LastName,
    t_dist.Value AS DistrictName,
    (CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) AS 'IsExpired' 
    FROM scheme_masterdetails smd 
	INNER JOIN config_statusmaster csm ON csm.StatusCode = smd.StatusCode
	INNER JOIN config_schememaster cscm ON cscm.Id = smd.SchemeId
	INNER JOIN scheme_generaldetails sgd ON sgd.MasterId = smd.Id
    INNER JOIN master_configuration_values t_dist on t_dist.Id = sgd.DistrictId
	WHERE 
    ((((sgd.Mobile = p_MobileNumber OR sgd.AlternateMobile = p_MobileNumber) 
		AND p_MobileNumber <> "") OR (p_MobileNumber = "")) AND
    (((sgd.FirstName REGEXP p_Name OR sgd.LastName REGEXP p_Name) AND p_Name <> "") OR (p_Name = "")) AND
    ((csm.StatusName = p_Status AND p_Status <> "") OR (p_Status = "")))
    ORDER BY smd.Id ASC;   
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetApprovalHistory` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetApprovalHistory` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetApprovalHistory`(IN `pMasterId` INT)
BEGIN
	SELECT 
    Id, 
    MasterId,
    SchemeId,
    CASE 
    WHEN Status = 'REJECTED' THEN 
        CASE 
            -- 1. 'From' காலம்ல Bank / DM இருக்கானு செக் பண்றது
            WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE '%Bank%' THEN 'REJECTED BY BANK'
            WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE '%DM%' THEN 'REJECTED BY DM'
            
            -- 2. 'From' ல இல்லைனா, 'Action By' (User Name) ல DM / Bank இருக்கானு செக் பண்றது
            WHEN (SELECT CONCAT(ud.FirstName , ' ' , ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE '%DM%' THEN 'REJECTED BY DM'
            WHEN (SELECT CONCAT(ud.FirstName , ' ' , ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE '%Bank%' THEN 'REJECTED BY BANK'
            WHEN (SELECT CONCAT(ud.FirstName , ' ' , ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE '%LDM%' THEN 'REJECTED BY BANK'
            
            -- 3. எதுவுமே இல்லைனா சாதாரணமா REJECTED
            ELSE 'REJECTED'
        END
    ELSE Status
END AS Status,
    ApprovalComment,
    (SELECT CONCAT(cs.StatusName , "/" , cs.StatusNameTa) FROM config_statusmaster cs WHERE cs.StatusCode=StatusCodeFrom LIMIT 1) AS StatusCodeFrom,
    (SELECT CONCAT(cs.StatusName , "/" , cs.StatusNameTa) FROM config_statusmaster cs WHERE cs.StatusCode=StatusCodeTo LIMIT 1) AS StatusCodeTo,
    CreatedBy,
    CreatedDate, 
    Reason,
    SavedFileName,
    OriginalFileName,
    FileType,
    (SELECT CONCAT(ud.FirstName , " " , ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) AS UserFirstAndLastName
    FROM master_approval_comments mac WHERE MasterId=pMasterId ORDER BY Id ASC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetByNumber` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetByNumber` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetByNumber`(`p_ApplicationNumber` TEXT, `p_MobileNumber` TEXT)
BEGIN
    SELECT 
    smd.Id AS RecordId,
    smd.ParentId,
    (case when ifnull(smd.ApplicationNumber,'')='' then  smd.TemporaryNumber else smd.ApplicationNumber end) AS RecordNumber, 
    cscm.SchemeName AS Scheme, 
    cscm.SchemeName_Ta AS SchemeTa,
    cscm.SchemeCode as SchemeCode,
    cscm.Id AS SchemeId,
    csm.StatusCode AS StatusCode,
    csm.StatusName AS Status, 
    csm.StatusNameTa AS StatusTa,
    smd.CreatedDate AS Date, 
    sgd.FirstName AS FirstName, 
    sgd.LastName AS LastName,
    (select ifnull(id,0) from loan_applicationpaymentmaster where MasterId = smd.Id ) LoanId,
    (CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) AS 'IsExpired' 
    FROM scheme_masterdetails smd 
	INNER JOIN config_statusmaster csm ON csm.StatusCode = smd.StatusCode
	INNER JOIN config_schememaster cscm ON cscm.Id = smd.SchemeId
	INNER JOIN scheme_generaldetails sgd ON sgd.MasterId = smd.Id
	WHERE 
    (((smd.ApplicationNumber = p_ApplicationNumber AND p_ApplicationNumber <> "") OR (p_ApplicationNumber = "")) OR
    ((smd.TemporaryNumber = p_ApplicationNumber AND p_ApplicationNumber <> "") OR (p_ApplicationNumber = "")) OR
    ((sgd.EmalId = p_ApplicationNumber AND p_ApplicationNumber <> "") OR (p_ApplicationNumber = "")) OR
    ((sgd.Mobile = p_ApplicationNumber AND p_ApplicationNumber <> "") OR (p_ApplicationNumber = "")))
    AND 
    sgd.Mobile = p_MobileNumber
    ORDER BY smd.Id ASC;   
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetCostDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetCostDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetCostDetails`(`p_Id` INT)
BEGIN
	SELECT sc.ID, sm.Id MasterId, Finance_Loan, sg.Caste  FROM  scheme_masterdetails sm
    inner join scheme_edp_costdetails sc on sc.MasterId = sm.Id
    inner join scheme_generaldetails sg on sg.MasterId  = sm.Id
    WHERE sm.Id = p_Id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetCount` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetCount` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetCount`(`p_SchemeId` TEXT, `p_UserId` INT, `p_DistrictId` INT, `p_From_Year` DATETIME, `p_To_Year` DATETIME)
BEGIN
	DECLARE RoleId_x INT;
	SET RoleId_x = (SELECT RoleId FROM account_userdetails WHERE Id = p_UserId LIMIT 1);
    
    select s.Id,StatusName, StatusCode,StatusNameTa, min(s.SortOrder) as SortOrder, count(recid) Count
    from ( 
    
    SELECT distinct csm.Id ,  csm.StatusName, csm.StatusCode, csm.StatusNameTa ,sgd.id recid, cssm.SortOrder
    FROM config_SchemeStatusMapping cssm 
	INNER JOIN config_statusmaster csm ON csm.Id = cssm.StatusId
	LEFT JOIN scheme_masterdetails smd ON smd.StatusCode = csm.StatusCode AND (p_SchemeId='' OR (p_SchemeId !='' and FIND_IN_SET(smd.SchemeId , p_SchemeId)))
    AND smd.CreatedDate > p_From_Year AND smd.CreatedDate < p_To_Year AND
    (CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) = 0
    AND
    csm.StatusCode IN(
		SELECT StatusCode FROM config_statusmaster WHERE Id IN(
			SELECT StatusId FROM master_roleprivileages mp WHERE mp.RoleId = RoleId_x AND mp.CanView = 1  AND 
			(p_SchemeId='' OR (p_SchemeId !='' and FIND_IN_SET(SchemeId , p_SchemeId)))
        )
    )
    
	LEFT JOIN scheme_generaldetails sgd ON sgd.MasterId = smd.Id AND
	((sgd.DistrictId = p_DistrictId AND p_DistrictId > 0) OR (p_DistrictId = 0 AND sgd.DistrictId IN(
		SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'D' -- D ==> 'District'
	)))
    WHERE 
    (p_SchemeId='' OR (p_SchemeId !='' and FIND_IN_SET(cssm.SchemeId , p_SchemeId)))
    
    
    ) as s
    left join config_SchemeStatusMapping cssm on cssm.Id = s.Id
	GROUP BY s.Id,StatusName,StatusCode,StatusNameTa, s.SortOrder;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetCount_New` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetCount_New` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetCount_New`(
`p_SchemeId` TEXT, `p_StatusCode` TEXT, 
`p_DistrictId` TEXT, `p_From_Year` DATETIME, 
`p_To_Year` DATETIME,
`pUserId` INT,
`pRoleId` INT)
BEGIN
	DECLARE uBankIds TEXT; 
    DECLARE uBranchIds TEXT; 
    DECLARE schemeIdWithBanks TEXT;
    DECLARE schemeIdWithoutBanks TEXT;
    
    SET uBankIds = (SELECT BankIds FROM account_userdetails WHERE Id = pUserId);
    SET uBranchIds = (SELECT BranchIds FROM account_userdetails WHERE Id = pUserId);

    SELECT GROUP_CONCAT(DISTINCT  id SEPARATOR ',') INTO schemeIdWithBanks FROM config_schememaster WHERE SchemeCode in 
    ('CM-ARISE','EDP','SEPY', 'SEPY-C', 'PM-AJAY', 'LPS','NNMT', 'PMA','FPI', 'PM-AJAY-GROUP');

    SELECT GROUP_CONCAT(DISTINCT  id SEPARATOR ',') INTO schemeIdWithoutBanks FROM config_schememaster WHERE SchemeCode in 
    ('NMNT-O', 'FTPS');

	select sm.SchemeId, sm.SchemeCode, sm.StatusCode, count(sm.StatusCode) as Count
	from scheme_masterdetails sm 
	INNER JOIN scheme_generaldetails sg ON sg.MasterId = sm.Id
    INNER JOIN config_statusmaster csm ON csm.StatusCode = sm.StatusCode
    INNER JOIN master_roleprivileages up ON up.StatusId = csm.Id AND up.SchemeId = sm.SchemeId AND up.CanView = 1 AND up.RoleId = pRoleId
    INNER JOIN scheme_edp_costdetails scd ON scd.MasterId = sm.Id 
	WHERE

    (CASE 
        WHEN (sm.StatusCode='SAVED' AND (IFNULL(scd.BankId, 0)=0 OR IFNULL(scd.BranchId, 0)=0)) THEN 1
        WHEN (IFNULL(scd.BankId, 0)>0 AND FIND_IN_SET(scd.BankId, uBankIds) AND FIND_IN_SET(sm.SchemeId, schemeIdWithBanks)) THEN 1
        WHEN (IFNULL(scd.BranchId, 0)>0 AND FIND_IN_SET(scd.BranchId, uBranchIds) AND FIND_IN_SET(sm.SchemeId, schemeIdWithBanks)) THEN 1
        WHEN (IFNULL(scd.BankId, 0)=0 AND FIND_IN_SET(sm.SchemeId, schemeIdWithoutBanks)) THEN 1
        WHEN (IFNULL(scd.BranchId, 0)=0 AND FIND_IN_SET(sm.SchemeId, schemeIdWithoutBanks)) THEN 1
        ELSE 0 END
    )=1 AND
    
	(sm.CreatedDate BETWEEN  p_From_Year AND p_To_Year) AND 
	(CASE WHEN sm.StatusCode='SAVED' AND DATEDIFF(CURDATE(), sm.UpdatedDate) > 7 THEN 1 ELSE 0 END) = 0
	AND FIND_IN_SET(sg.DistrictId , p_DistrictId)
	AND FIND_IN_SET(sm.SchemeId , p_SchemeId)
	-- AND FIND_IN_SET(sm.StatusCode , p_StatusCode)
	group by StatusCode, SchemeId, SchemeCode

	UNION ALL

	SELECT sm.SchemeId, sm.SchemeCode,
		CASE 
			WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE '%Bank%' THEN 'REJECTEDBYBANK'
			WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE '%DM%' THEN 'REJECTEDBYDM'
			WHEN (SELECT CONCAT(ud.FirstName,' ',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE '%DM%' THEN 'REJECTEDBYDM'
			WHEN (SELECT CONCAT(ud.FirstName,' ',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE '%LDM%' THEN 'REJECTEDBYBANK'
			WHEN (SELECT CONCAT(ud.FirstName,' ',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE '%Bank%' THEN 'REJECTEDBYBANK'
			ELSE 'REJECTED'
		END AS StatusCode,
		count(*) as Count
	FROM scheme_masterdetails sm 
	INNER JOIN scheme_generaldetails sg ON sg.MasterId = sm.Id
	INNER JOIN scheme_edp_costdetails scd ON scd.MasterId = sm.Id 
	INNER JOIN master_approval_comments mac ON mac.MasterId = sm.Id
	INNER JOIN (
		SELECT MasterId, MAX(Id) AS MaxId FROM master_approval_comments WHERE Status = 'REJECTED' GROUP BY MasterId
	) latest ON latest.MasterId = mac.MasterId AND latest.MaxId = mac.Id
	INNER JOIN config_statusmaster csm2 ON csm2.StatusCode = 
		CASE 
			WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE '%Bank%' THEN 'REJECTEDBYBANK'
			WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE '%DM%' THEN 'REJECTEDBYDM'
			WHEN (SELECT CONCAT(ud.FirstName,' ',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE '%DM%' THEN 'REJECTEDBYDM'
			WHEN (SELECT CONCAT(ud.FirstName,' ',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE '%LDM%' THEN 'REJECTEDBYBANK'
			WHEN (SELECT CONCAT(ud.FirstName,' ',ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE '%Bank%' THEN 'REJECTEDBYBANK'
			ELSE 'REJECTED'
		END
	INNER JOIN master_roleprivileages up2 ON up2.StatusId = csm2.Id AND up2.SchemeId = sm.SchemeId AND up2.CanView = 1 AND up2.RoleId = pRoleId
	WHERE sm.StatusCode = 'REJECTED'
	AND (CASE 
        WHEN (sm.StatusCode='SAVED' AND (IFNULL(scd.BankId, 0)=0 OR IFNULL(scd.BranchId, 0)=0)) THEN 1
        WHEN (IFNULL(scd.BankId, 0)>0 AND FIND_IN_SET(scd.BankId, uBankIds) AND FIND_IN_SET(sm.SchemeId, schemeIdWithBanks)) THEN 1
        WHEN (IFNULL(scd.BranchId, 0)>0 AND FIND_IN_SET(scd.BranchId, uBranchIds) AND FIND_IN_SET(sm.SchemeId, schemeIdWithBanks)) THEN 1
        WHEN (IFNULL(scd.BankId, 0)=0 AND FIND_IN_SET(sm.SchemeId, schemeIdWithoutBanks)) THEN 1
        WHEN (IFNULL(scd.BranchId, 0)=0 AND FIND_IN_SET(sm.SchemeId, schemeIdWithoutBanks)) THEN 1
        ELSE 0 END
    )=1 
	AND (sm.CreatedDate BETWEEN  p_From_Year AND p_To_Year)
	AND FIND_IN_SET(sg.DistrictId , p_DistrictId)
	AND FIND_IN_SET(sm.SchemeId , p_SchemeId)
	GROUP BY StatusCode, sm.SchemeId, sm.SchemeCode

	order by SchemeId;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetDocumetListbyId` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetDocumetListbyId` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetDocumetListbyId`(p_Id TEXT)
BEGIN
	SELECT SD.OriginalFileName , SD.SavedFileName  FROM scheme_document_details SD 
    WHERE SD.MasterId = p_Id and sd.SavedFileName is not null and sd.OriginalFileName is not null;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetEDUDetail` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetEDUDetail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetEDUDetail`(`p_MasterId` INT)
BEGIN
	IF (p_MasterId > 0)
		THEN 
			BEGIN
				SELECT * FROM Scheme_NSES_ParticularsOfTheCourse snsedu
				INNER JOIN scheme_nses_DocumentDetails snsedudd ON snsedudd.MasterId=snsedu.MasterId
				WHERE snsedu.MasterId = p_MasterId;
			END;
		ELSE
			BEGIN
				SELECT * FROM Scheme_NSES_ParticularsOfTheCourse;
			END;
    END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetInterestSubsidyById` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetInterestSubsidyById` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetInterestSubsidyById`(`p_Id` INT)
BEGIN
	SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'BANK' and IsGeneral = 1;
    SELECT 
    smd.Id AS RecordId, 
    (case when ifnull(smd.ApplicationNumber,'')='' then  smd.TemporaryNumber else smd.ApplicationNumber end) AS RecordNumber, 
    cscm.SchemeName AS Scheme, 
    cscm.SchemeName_Ta AS SchemeTa,
    csm.StatusName AS Status, 
    csm.StatusNameTa AS StatusTa, 
    smd.CreatedDate AS Date, 
    smd.UpdatedDate AS UpdatedDate, 
    sgd.FirstName AS FirstName, 
    sgd.LastName AS LastName,
    sgd.DistrictId AS DistrictId,
    (SELECT Value FROM master_configuration_values WHERE Id=sgd.DistrictId LIMIT 1) AS District,
    cscm.Id AS SchemeId,
    cscm.SchemeCode AS SchemeCode,
    smd.ParentId,
    (CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) AS 'IsExpired',
    smd.StatusCode,
    scd.Finance_PromotorsCost,
    scd.Finance_Loan,
    scd.Finance_Total,
    scd.SubsidyAmount,
    scd.Amount,
    sis.Id as SI_Id,
	sis.MasterId as SI_MasterId,
	sis.Bank as SI_Bank,
	sis.BankBranch as SI_BankBranch,
	sis.BankIFSC as SI_BankIFSC,
	sis.BankAccountNumber as SI_BankAccountNumber,
	sis.LoanOutstandingPrincipalAmount as SI_LoanOutstandingPrincipalAmount,
	sis.LoanInterestPercentage as SI_LoanInterestPercentage,
	sis.TotalOutstandingInterestAmount as SI_TotalOutstandingInterestAmount,
    sis.InterestSubsidyPercentage as SI_InterestSubsidyPercentage,
    sis.FinalSubsidyAmount as SI_FinalSubsidyAmount,
	sis.RecordStatus as SI_RecordStatus,
	sis.CreatedBy as SI_CreatedBy,
	sis.CreatedDate as SI_CreatedDate,
	sis.Updatedby as SI_Updatedby,
	sis.UpdatedDate as SI_UpdatedDate,
    (select Value from master_configuration_values WHERE Id = sis.Bank LIMIT 1) AS SI_Bank_Text,
    (select Value from master_configuration_dependent_values WHERE Id = sis.BankBranch LIMIT 1) AS SI_BankBranch_Text
    FROM scheme_masterdetails smd 
    INNER JOIN config_statusmaster csm ON csm.StatusCode = smd.StatusCode
	INNER JOIN config_schememaster cscm ON cscm.Id = smd.SchemeId
	INNER JOIN scheme_generaldetails sgd ON sgd.MasterId = smd.Id
    INNER JOIN scheme_edp_costdetails scd ON scd.MasterId = smd.Id
    LEFT JOIN scheme_interest_subsidy sis ON sis.MasterId = smd.Id
	WHERE 
	smd.Id = p_Id
    ORDER BY smd.Id ASC; 
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetInterestSubsidyList` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetInterestSubsidyList` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetInterestSubsidyList`(`p_SchemeId` INT, `p_DistrictId` INT, `p_From_date` DATETIME, `p_To_date` DATETIME, `p_Status` INT)
BEGIN
    SELECT 
    smd.Id AS RecordId, 
    (case when ifnull(smd.ApplicationNumber,'')='' then  smd.TemporaryNumber else smd.ApplicationNumber end) AS RecordNumber, 
    cscm.SchemeName AS Scheme, 
    cscm.SchemeName_Ta AS SchemeTa,
    csm.StatusName AS Status, 
    csm.StatusNameTa AS StatusTa, 
    smd.CreatedDate AS Date, 
    smd.UpdatedDate AS UpdatedDate, 
    sgd.FirstName AS FirstName, 
    sgd.LastName AS LastName,
    sgd.DistrictId AS DistrictId,
    (SELECT Value FROM master_configuration_values WHERE Id=sgd.DistrictId LIMIT 1) AS District,
    cscm.Id AS SchemeId,
    cscm.SchemeCode AS SchemeCode,
    smd.ParentId,
    (CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) AS 'IsExpired',
    smd.StatusCode,
    scd.Finance_PromotorsCost,
    scd.Finance_Loan,
    scd.Finance_Total,
    scd.SubsidyAmount,
    scd.Amount,
    sis.Id as SI_Id,
	sis.MasterId as SI_MasterId,
	sis.Bank as SI_Bank,
	sis.BankBranch as SI_BankBranch,
	sis.BankIFSC as SI_BankIFSC,
	sis.BankAccountNumber as SI_BankAccountNumber,
	sis.LoanOutstandingPrincipalAmount as SI_LoanOutstandingPrincipalAmount,
	sis.LoanInterestPercentage as SI_LoanInterestPercentage,
	sis.TotalOutstandingInterestAmount as SI_TotalOutstandingInterestAmount,
    sis.InterestSubsidyPercentage as SI_InterestSubsidyPercentage,
    sis.FinalSubsidyAmount as SI_FinalSubsidyAmount,
	sis.RecordStatus as SI_RecordStatus,
	sis.CreatedBy as SI_CreatedBy,
	sis.CreatedDate as SI_CreatedDate,
	sis.Updatedby as SI_Updatedby,
	sis.UpdatedDate as SI_UpdatedDate,
    (select Value from master_configuration_values WHERE Id = sis.Bank LIMIT 1) AS SI_Bank_Text,
    (select Value from master_configuration_dependent_values WHERE Id = sis.BankBranch LIMIT 1) AS SI_BankBranch_Text
    FROM scheme_masterdetails smd 
    INNER JOIN config_statusmaster csm ON csm.StatusCode = smd.StatusCode
	INNER JOIN config_schememaster cscm ON cscm.Id = smd.SchemeId
	INNER JOIN scheme_generaldetails sgd ON sgd.MasterId = smd.Id
    INNER JOIN scheme_edp_costdetails scd ON scd.MasterId = smd.Id
    LEFT JOIN scheme_interest_subsidy sis ON sis.MasterId = smd.Id
	WHERE 
	((sgd.DistrictId = p_DistrictId AND p_DistrictId > 0) OR (p_DistrictId = 0 AND 1=1 ))
	AND
	((smd.SchemeId = p_SchemeId AND p_SchemeId > 0) OR (p_SchemeId = 0 AND 1=1))
    AND
    ((csm.Id = p_Status AND p_Status > 0) OR (p_Status = 0 AND 1=1))
	AND 
    smd.CreatedDate > p_From_date AND smd.CreatedDate < p_To_date
    
    ORDER BY smd.Id ASC; 
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetList` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetList` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetList`(`p_SchemeId` TEXT, `p_UserId` INT, `p_DistrictId` INT, `p_From_Year` DATETIME, `p_To_Year` DATETIME, `p_Status` INT, `p_ApplicationNumber` TEXT, `pIsExpired` BIT)
BEGIN
	DECLARE RoleId_x INT;
	SET RoleId_x = (SELECT RoleId FROM account_userdetails WHERE Id = p_UserId LIMIT 1);
	
    SELECT 
    smd.Id AS RecordId, 
    (case when ifnull(smd.ApplicationNumber,'')='' then  smd.TemporaryNumber else smd.ApplicationNumber end) AS RecordNumber, 
    cscm.SchemeName AS Scheme, 
    cscm.SchemeName_Ta AS SchemeTa,
    csm.StatusName AS Status, 
    csm.StatusNameTa AS StatusTa, 
    smd.CreatedDate AS Date, 
    sgd.FirstName AS FirstName, 
    sgd.LastName AS LastName,
    sgd.DistrictId AS DistrictId,
    cscm.Id AS SchemeId,
    cscm.SchemeCode AS SchemeCode,
    smd.ParentId,
    (select ifnull(id,0) from loan_applicationpaymentmaster where MasterId = smd.Id ) LoanId  ,
    
    (SELECT CanUpdate FROM master_roleprivileages WHERE RoleId=RoleId_x AND SchemeId=cscm.Id AND StatusId = csm.Id LIMIT 1) AS CanUpdate,
	(SELECT CanView FROM master_roleprivileages WHERE RoleId=RoleId_x AND SchemeId=cscm.Id AND StatusId = csm.Id LIMIT 1) AS CanView,
	(SELECT CanDelete FROM master_roleprivileages WHERE RoleId=RoleId_x AND SchemeId=cscm.Id AND StatusId = csm.Id LIMIT 1) AS CanDelete,
	(SELECT CanApprove FROM master_roleprivileages WHERE RoleId=RoleId_x AND SchemeId=cscm.Id AND StatusId = csm.Id LIMIT 1) AS CanApprove,
    (SELECT CanMakePayment FROM master_roleprivileages WHERE RoleId=RoleId_x AND SchemeId=cscm.Id AND StatusId = csm.Id LIMIT 1) AS CanMakePayment,
    (CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) AS 'IsExpired',
    smd.StatusCode
    
    FROM scheme_masterdetails smd 
	INNER JOIN config_statusmaster csm ON csm.StatusCode = smd.StatusCode
    AND
    ((csm.Id = p_Status AND p_Status > 0) OR (p_Status = 0 AND csm.Id IN(
		SELECT StatusId FROM master_roleprivileages WHERE RoleId = RoleId_x AND CanView = 1 AND 
			(p_SchemeId='' OR (p_SchemeId !='' and FIND_IN_SET(SchemeId , p_SchemeId)))
    )))
    
	INNER JOIN config_schememaster cscm ON cscm.Id = smd.SchemeId
	INNER JOIN scheme_generaldetails sgd ON sgd.MasterId = smd.Id
	WHERE 
	((sgd.DistrictId = p_DistrictId AND p_DistrictId > 0) OR (p_DistrictId = 0 AND sgd.DistrictId IN(
		SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'D' -- D ==> 'District'
	)))
	AND
	((FIND_IN_SET(smd.SchemeId , p_SchemeId) AND p_SchemeId != '') OR (p_SchemeId = '' AND smd.SchemeId IN(
		SELECT Value FROM account_user_SubTable_Value WHERE UserId = p_UserId AND Code = 'S' -- S ==> 'Scheme'
	))) 
    AND
    ((smd.ApplicationNumber = p_ApplicationNumber AND p_ApplicationNumber <> "") OR (p_ApplicationNumber = ""))
    AND smd.CreatedDate > p_From_Year AND smd.CreatedDate < p_To_Year
    AND ((pIsExpired = 1 AND (CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) = 1) 
		  OR
	     (pIsExpired = 0 AND (CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) = 0))
    ORDER BY smd.Id ASC; 
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetList_Paging` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetList_Paging` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetList_Paging`(IN `pType` VARCHAR(50), IN `pOffset` INT, IN `pNext` INT, IN `pOrderByColumn` VARCHAR(50), IN `pOrderDirection` VARCHAR(150), IN `pSearchString` VARCHAR(50), IN `p_SchemeId` TEXT, IN `p_DistrictId` TEXT, IN `p_StatusCode` TEXT, IN `p_From_Year` DATETIME, IN `p_To_Year` DATETIME, IN `pUserId` INT, IN `pRoleId` INT, IN `pIsExpired` VARCHAR(10))
BEGIN
    DECLARE uBankIds TEXT;
    DECLARE uBranchIds TEXT;
    DECLARE schemeIdWithBanks TEXT;
    DECLARE schemeIdWithoutBanks TEXT;

    -- Get BankIds and BranchIds based on UserId
    SELECT BankIds INTO uBankIds FROM account_userdetails WHERE Id = pUserId LIMIT 1;
    SELECT BranchIds INTO uBranchIds FROM account_userdetails WHERE Id = pUserId LIMIT 1;
    
   SELECT GROUP_CONCAT(DISTINCT  id SEPARATOR ',') INTO schemeIdWithBanks FROM config_schememaster WHERE SchemeCode in 
    ('CM-ARISE','EDP','SEPY', 'SEPY-C', 'PM-AJAY', 'LPS','NNMT', 'PMA','FPI', 'PM-AJAY-GROUP');

    SELECT GROUP_CONCAT(DISTINCT  id SEPARATOR ',') INTO schemeIdWithoutBanks FROM config_schememaster WHERE SchemeCode in 
    ('NMNT-O', 'FTPS');

    -- Prepare the base query with conditions
    SET @sql = CONCAT(
        'SELECT 
            smd.Id AS RecordId, 
            IFNULL(NULLIF(smd.ApplicationNumber, ''''), smd.TemporaryNumber) AS RecordNumber, 
            cscm.SchemeName AS Scheme, 
            cscm.SchemeName_Ta AS SchemeTa, 
            (CASE WHEN smd.StatusCode = "REJECTED" THEN 
                IFNULL((SELECT 
                    CASE 
                        WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE "%Bank%" THEN "Rejected by Bank"
                        WHEN (SELECT cs.StatusName FROM config_statusmaster cs WHERE cs.StatusCode = mac.StatusCodeFrom LIMIT 1) LIKE "%DM%" THEN "Rejected by DM"
                        WHEN (SELECT CONCAT(ud.FirstName," ",ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE "%DM%" THEN "Rejected by DM"
                        WHEN (SELECT CONCAT(ud.FirstName," ",ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE "%LDM%" THEN "Rejected by Bank"
                        WHEN (SELECT CONCAT(ud.FirstName," ",ud.LastName) FROM account_userdetails ud WHERE ud.Id=mac.CreatedBy) LIKE "%Bank%" THEN "Rejected by Bank"
                        ELSE "Rejected"
                    END
                 FROM master_approval_comments mac
                 WHERE mac.MasterId = smd.Id AND mac.Status="REJECTED"
                 ORDER BY mac.Id DESC LIMIT 1), "Rejected")
            ELSE csm.StatusName END) AS Status, 
            csm.StatusNameTa AS StatusTa,
            COALESCE(smd.UpdatedDate, smd.CreatedDate) AS Date,
            CONCAT(sgd.FirstName, '' '', sgd.LastName) AS FirstName, 
            sgd.LastName AS LastName,
            sgd.DistrictId AS DistrictId,
            cscm.Id AS SchemeId,
            cscm.SchemeCode AS SchemeCode,
            smd.ParentId,
            (SELECT IFNULL(id, 0) FROM loan_applicationpaymentmaster WHERE MasterId = smd.Id) AS LoanId, 
            IF(DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 AND smd.StatusCode = ''SAVED'', 1, 0) AS IsExpired,
            smd.StatusCode,
            dcc.Value AS DistrictName,
            COALESCE(smd.IsBulkApprovedBy, AC.CreatedBy) AS IsBulkApprovedBy,
            COALESCE(smd.IsBulkApprovedDate, AC.CreatedDate) AS IsBulkApprovedDate,
            smd.IsBulkApproval,
            COALESCE(CONCAT(udd.FirstName, '' '', udd.LastName), AC.LastApprovedByName) AS IsBulkApprovedByName,
            smd.SubmittedDate
        FROM scheme_masterdetails smd
        INNER JOIN config_statusmaster csm ON csm.StatusCode = smd.StatusCode
        INNER JOIN master_roleprivileages up ON up.StatusId = csm.Id AND up.SchemeId = smd.SchemeId AND up.CanView = 1 AND up.RoleId = ', pRoleId, '
        INNER JOIN config_schememaster cscm ON cscm.Id = smd.SchemeId
        INNER JOIN scheme_generaldetails sgd ON sgd.MasterId = smd.Id
        INNER JOIN master_configuration_values dcc ON dcc.Id = sgd.DistrictId
        INNER JOIN scheme_edp_costdetails scd ON scd.MasterId = smd.Id
        LEFT JOIN account_userdetails udd ON udd.Id = smd.IsBulkApprovedBy
        LEFT JOIN (
            SELECT * FROM (SELECT  cc.CreatedDate, cc.CreatedBy,  cc.MasterId,
            ROW_NUMBER() OVER (PARTITION BY cc.MasterId) AS rowNum,
            CONCAT(ccu.FirstName, '' '', ccu.LastName) AS LastApprovedByName
            FROM master_approval_comments cc
            INNER JOIN account_userdetails ccu ON ccu.Id = cc.CreatedBy
            ORDER BY cc.CreatedDate DESC) AS V 
            WHERE V.rowNum = 1
        ) AS AC ON AC.MasterId = smd.Id
        WHERE (CASE WHEN smd.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) = ',pIsExpired,' AND 1 = 1'
    );

    -- Apply dynamic conditions based on input parameters
    IF p_SchemeId IS NOT NULL AND p_SchemeId != '' THEN
        SET @sql = CONCAT(@sql, ' AND FIND_IN_SET(smd.SchemeId, "', p_SchemeId, '")');
    END IF;

    IF p_DistrictId IS NOT NULL AND p_DistrictId != '' THEN
        SET @sql = CONCAT(@sql, ' AND FIND_IN_SET(sgd.DistrictId, "', p_DistrictId, '")');
    END IF;

    IF p_StatusCode IS NOT NULL AND p_StatusCode != '' THEN
        SET @sql = CONCAT(@sql, ' AND FIND_IN_SET(smd.StatusCode, "', p_StatusCode, '")');
    END IF;

     IF p_From_Year IS NOT NULL AND p_To_Year IS NOT NULL THEN
         SET @sql = CONCAT(@sql, ' AND smd.CreatedDate BETWEEN "', p_From_Year, '" AND "', p_To_Year, '"');
     END IF;

    IF pSearchString IS NOT NULL AND pSearchString != '' THEN
        SET @sql = CONCAT(@sql, ' AND (
            smd.ApplicationNumber LIKE "%', pSearchString, '%" OR 
            smd.TemporaryNumber LIKE "%', pSearchString, '%" OR 
            cscm.SchemeName LIKE "%', pSearchString, '%" OR 
            csm.StatusName LIKE "%', pSearchString, '%" OR 
            sgd.FirstName LIKE "%', pSearchString, '%" OR 
            sgd.LastName LIKE "%', pSearchString, '%" OR 
            dcc.Value LIKE "%', pSearchString, '%" 
        )');
    END IF;

    -- Add user-specific conditions (BankId and BranchId filtering)
    SET @sql = CONCAT(@sql, '
        AND (CASE 
            WHEN (smd.StatusCode="SAVED" AND (IFNULL(scd.BankId, 0)=0 || IFNULL(scd.BranchId, 0)=0)) THEN 1
            WHEN (IFNULL(scd.BankId, 0)>0 AND FIND_IN_SET(scd.BankId, "', uBankIds, '") AND FIND_IN_SET(smd.SchemeId, "', schemeIdWithBanks, '")) THEN 1
            WHEN (IFNULL(scd.BranchId, 0)>0 AND FIND_IN_SET(scd.BranchId, "', uBranchIds, '") AND FIND_IN_SET(smd.SchemeId, "', schemeIdWithBanks, '")) THEN 1
            WHEN (IFNULL(scd.BankId, 0)=0 AND FIND_IN_SET(smd.SchemeId, "', schemeIdWithoutBanks, '")) THEN 1
            WHEN (IFNULL(scd.BranchId, 0)=0 AND FIND_IN_SET(smd.SchemeId, "', schemeIdWithoutBanks, '")) THEN 1
        ELSE 0 END
    )=1
    ');

    -- Apply sorting and limit based on inputs
    SET @sql = CONCAT(@sql , pOrderDirection, ' LIMIT ', pOffset, ', ', pNext);
	
    -- INSERT INTO `logs` ( `Exception`,`LogLevel`,`Message`,`Timestamp`)
	-- VALUES('EXception','Info',@sql,now());

	
    -- Execute the final dynamic query
    PREPARE stmt FROM @sql;
    EXECUTE stmt;
    DEALLOCATE PREPARE stmt;

    -- Prepare and execute the count query
    SET @count_sql = CONCAT(
        'SELECT COUNT(*) AS csd
        FROM scheme_masterdetails smd
        INNER JOIN config_statusmaster csm ON csm.StatusCode = smd.StatusCode
        INNER JOIN master_roleprivileages up ON up.StatusId = csm.Id AND up.SchemeId = smd.SchemeId AND up.CanView = 1 AND up.RoleId = ', pRoleId, '
        INNER JOIN config_schememaster cscm ON cscm.Id = smd.SchemeId
        INNER JOIN scheme_generaldetails sgd ON sgd.MasterId = smd.Id
        INNER JOIN master_configuration_values dcc ON dcc.Id = sgd.DistrictId
        INNER JOIN scheme_edp_costdetails scd ON scd.MasterId = smd.Id
        WHERE (CASE WHEN smd.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) = ',pIsExpired,' AND 1 = 1'
    );

    -- Apply conditions for the count query
    IF p_SchemeId IS NOT NULL AND p_SchemeId != '' THEN
        SET @count_sql = CONCAT(@count_sql, ' AND FIND_IN_SET(smd.SchemeId, "', p_SchemeId, '")');
    END IF;

    IF p_DistrictId IS NOT NULL AND p_DistrictId != '' THEN
        SET @count_sql = CONCAT(@count_sql, ' AND FIND_IN_SET(sgd.DistrictId, "', p_DistrictId, '")');
    END IF;

    IF p_StatusCode IS NOT NULL AND p_StatusCode != '' THEN
        SET @count_sql = CONCAT(@count_sql, ' AND FIND_IN_SET(smd.StatusCode, "', p_StatusCode, '")');
    END IF;

    IF p_From_Year IS NOT NULL AND p_To_Year IS NOT NULL THEN
        SET @count_sql = CONCAT(@count_sql, ' AND smd.CreatedDate BETWEEN "', p_From_Year, '" AND "', p_To_Year, '"');
     END IF;

    IF pSearchString IS NOT NULL AND pSearchString != '' THEN
        SET @count_sql = CONCAT(@count_sql, ' AND (
            smd.ApplicationNumber LIKE "%', pSearchString, '%" OR 
            smd.TemporaryNumber LIKE "%', pSearchString, '%" OR 
            cscm.SchemeName LIKE "%', pSearchString, '%" OR 
            csm.StatusName LIKE "%', pSearchString, '%" OR 
            sgd.FirstName LIKE "%', pSearchString, '%" OR 
            sgd.LastName LIKE "%', pSearchString, '%" OR 
            dcc.Value LIKE "%', pSearchString, '%" 
        )');
    END IF;

    -- Add user-specific conditions (BankId and BranchId filtering)
    SET @count_sql = CONCAT(@count_sql, '
        AND (CASE 
            WHEN (smd.StatusCode="SAVED" AND (IFNULL(scd.BankId, 0)=0 || IFNULL(scd.BranchId, 0)=0)) THEN 1
            WHEN (IFNULL(scd.BankId, 0)>0 AND FIND_IN_SET(scd.BankId, "', uBankIds, '") AND FIND_IN_SET(smd.SchemeId, "', schemeIdWithBanks, '")) THEN 1
            WHEN (IFNULL(scd.BranchId, 0)>0 AND FIND_IN_SET(scd.BranchId, "', uBranchIds, '") AND FIND_IN_SET(smd.SchemeId, "', schemeIdWithBanks, '")) THEN 1
            WHEN (IFNULL(scd.BankId, 0)=0 AND FIND_IN_SET(smd.SchemeId, "', schemeIdWithoutBanks, '")) THEN 1
            WHEN (IFNULL(scd.BranchId, 0)=0 AND FIND_IN_SET(smd.SchemeId, "', schemeIdWithoutBanks, '")) THEN 1
        ELSE 0 END
    )=1
    ');

    -- Execute the count query
    PREPARE count_stmt FROM @count_sql;
    EXECUTE count_stmt;
    DEALLOCATE PREPARE count_stmt;

END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetLoanMaxApprovalPercentage` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetLoanMaxApprovalPercentage` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetLoanMaxApprovalPercentage`(`pSchemeCode` VARCHAR(50), `pLoanAmount` DECIMAL)
BEGIN
	select IFNULL(MAX(lcr.LoanMaxApprovalPercentage),0) from loan_calculationconfiguration lc 
    inner join loan_calculationconfiginrange lcr on lcr.LoanCalculationConfigurationId=lc.Id
    where 
    lc.SchemeId = (SELECT Id FROM config_schememaster WHERE SchemeCode=pSchemeCode LIMIT 1) and 
    lcr.LoanAmountRangeFrom <= pLoanAmount and 
    lcr.LoanAmountRangeTo >= pLoanAmount and
    lc.ValidFrom <= NOW() and
    lc.ValidTo >= NOW()
    LIMIT 1;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetModifiedList` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetModifiedList` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetModifiedList`(`p_SchemeId` INT, `p_DistrictId` INT, `p_From_date` DATETIME, `p_To_date` DATETIME, `p_Status` INT)
BEGIN
    SELECT 
    smd.Id AS RecordId, 
    (case when ifnull(smd.ApplicationNumber,'')='' then  smd.TemporaryNumber else smd.ApplicationNumber end) AS RecordNumber, 
    cscm.SchemeName AS Scheme, 
    cscm.SchemeName_Ta AS SchemeTa,
    csm.StatusName AS Status, 
    csm.StatusNameTa AS StatusTa, 
    smd.CreatedDate AS Date, 
    smd.UpdatedDate AS UpdatedDate, 
    sgd.FirstName AS FirstName, 
    sgd.LastName AS LastName,
    sgd.DistrictId AS DistrictId,
    (SELECT Value FROM master_configuration_values WHERE Id=sgd.DistrictId LIMIT 1) AS District,
    cscm.Id AS SchemeId,
    cscm.SchemeCode AS SchemeCode,
    smd.ParentId,
    (CASE WHEN smd.StatusCode='SAVED' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) AS 'IsExpired',
    smd.StatusCode,
    scd.Finance_PromotorsCost,
    scd.Finance_Loan,
    scd.Finance_Total,
    scd.SubsidyAmount,
    scd.Amount
    FROM scheme_masterdetails smd 
    INNER JOIN config_statusmaster csm ON csm.StatusCode = smd.StatusCode
	INNER JOIN config_schememaster cscm ON cscm.Id = smd.SchemeId
	INNER JOIN scheme_generaldetails sgd ON sgd.MasterId = smd.Id
    INNER JOIN scheme_edp_costdetails scd ON scd.MasterId = smd.Id
	WHERE 
	((sgd.DistrictId = p_DistrictId AND p_DistrictId > 0) OR (p_DistrictId = 0 AND 1=1 ))
	AND
	((smd.SchemeId = p_SchemeId AND p_SchemeId > 0) OR (p_SchemeId = 0 AND 1=1))
    AND
    ((csm.Id = p_Status AND p_Status > 0) OR (p_Status = 0 AND 1=1))
	AND 
    smd.UpdatedDate > p_From_date AND smd.UpdatedDate < p_To_date
    
    ORDER BY smd.Id ASC; 
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_GetSchemeMasterDetById` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_GetSchemeMasterDetById` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetSchemeMasterDetById`(`p_id` TEXT)
BEGIN
	select Id,SchemeId,SchemeCode,SchemeName,TemporaryNumber,ApplicationNumber,StatusCode, ParentId from scheme_masterdetails where id=p_id;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Get_EDP_SchemeDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Get_EDP_SchemeDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Get_EDP_SchemeDetails`(IN `P_Number` TEXT, IN `p_SchmeId` INT)
BEGIN
	DECLARE p_Id INT DEFAULT 0;
    IF(P_Number!='')
    THEN
		SET p_Id= IFNULL((SELECT id FROM scheme_masterdetails WHERE (TemporaryNumber=P_Number or ApplicationNumber =P_Number)),0);    
        SET p_SchmeId= IFNULL((SELECT SchemeId FROM scheme_masterdetails WHERE Id= p_Id),0);  
    END IF;
    
	SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'COMMUNITY' and IsGeneral = 1;
    
	SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'CASTE' and IsGeneral = 1;
    
	SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'EDUQUA' and IsGeneral = 0 and SchemeId=p_SchmeId;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_dependent_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'EDUCOURSES' and IsGeneral = 0 and SchemeId=p_SchmeId;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'DIFFABLED' and IsGeneral = 1;
    
	SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'DISTRICT' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_dependent_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'TALUK' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_dependent_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'BLOCK' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_dependent_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'VILLPANCHAYAT' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_dependent_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'ASSCONST' and IsGeneral = 1;
    
	SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'TRADE' and IsGeneral = 0 and SchemeId=p_SchmeId;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'DOMAIN' and IsGeneral = 0 and SchemeId=p_SchmeId;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_dependent_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'SUBDOMAIN' and IsGeneral = 0 and SchemeId=p_SchmeId;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_dependent_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'ACTIVITY' and IsGeneral = 0 and SchemeId=p_SchmeId;
    
	SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'BANK' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_dependent_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'BRANCH' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'ACCDOCS' and IsGeneral = 1;
    
    SELECT id, SchemeId,SchemeCode,SchemeName,TemporaryPrefix,TemporaryRunningNumber,Prefix,Suffix,ApplicationRunningNumber,StatusCode ,
    TemporaryNumber , ApplicationNumber, ApplicantImage, ApplicantImageFileType, ParentId, SubmittedDate FROM scheme_masterdetails 
    WHERE ID=p_Id;
    
    SELECT Id, MasterId,FirstName,LastName,FathersName,Caste,SubCaste,Mobile,AlternateMobile,EmalId,EducationalQualification,EducationIds,DepartmentName,
    DifferentialAbilityIds,IsMemberInSGH,DistrictId,TalukId,Village,Street1,Street2,Pincode,LocationId,BlockId,VillagePanchayatId,WardId,
    AssemblyConstitutionId,ParliamentaryConstitutionId,AadharNumber,FamilyCardNumber,VoterId,EBNo,Occupation,AnnualIncome,MunicipalityId, TownPanchayatId,CreatedBy,CreatedDate,Updatedby,UpdatedDate,
    Present_DistrictId,Present_TalukId,Present_Village,Present_Street1,Present_Street2,Present_Pincode,Present_Pincode,SameAsPermenentAddress,PANNumber,
	Age, DateofBirth, CorporationId, MakkaludanMudhalvar, LocalBody, Gender, Tncwwb
    FROM scheme_generaldetails 
    WHERE MasterId=p_Id;
    
    SELECT Id,MasterId,TradeId,DomainId,SubDomainId,SubDomainOthers,ActivityId,ActivityOthers,ProjectCost,CostOfLandBuildingRawMaterial,
    CostOfMachinery,MiscellaneousCost,WorkingCapital,Total,CreatedBy,CreatedDate,Updatedby,UpdatedDate,
    TradeLocation_DistrictId,TradeLocation_TalukId,TradeLocation_Village,TradeLocation_Street1,TradeLocation_Street2,TradeLocation_Pincode,SkillRequirement,
    IsTrainedUnderNSKFDC, BeneficiaryCategory, MSIdNo, RelationWithSafaiKaramachari, PreviousNSKFDCLoanDetails, PreviousNSKFDCLoanAvailedFor, PreviousNSKFDCLoanTradeAndYear, 
	PreviousNSKFDCLoanAmount, NameOfTheOrganizationApplicantWorking, WorkingOrganizationAddress, IsPriorExperienceInRelevantField,
    (SELECT Value FROM master_configuration_values WHERE Id=DomainId LIMIT 1) as DomainString,
    (SELECT Value FROM master_configuration_dependent_values WHERE Id=SubDomainId LIMIT 1) as SubDomainString,CostofFixedAssets
    FROM scheme_tradedetails 
    WHERE MasterId=p_Id;
    
    SELECT Id,MasterId,Finance_PromotorsCost,Finance_Loan,Finance_Total,BankId,BranchId,IFSC,ProjectOrQuotationAmount,
    Date,Authority,CreatedBy,CompanyName,CompanyGST,Amount,BranchAddress,SubsidyAmount,SubsidyPerScheme,
    CreatedDate,Updatedby,UpdatedDate,MarginMoneyLoan,NSDFC,
    TINNo,SalesRevenue,ExpenditureForNormalYearOfOpre,SkillRequirement,RawMaterialRequirment,PowerRequirment,NSTFDC,NSKFDC,
    QuotationFile_Saved_FileName, QuotationFile_Original_FileName, QuotationFile_FileExtention, AccountNumber
    FROM scheme_edp_costdetails WHERE MasterId=p_Id;
    
    IF((SELECT COUNT(*) FROM scheme_document_details WHERE MasterId=p_Id )>0)
    THEN    
		select sd.Id,MasterId,sd.DocumentCategoryId,DocumentGroup  ,DocumentId,IsRequired,DocOrCertNumber,IssueAuthority,IssueDate,OriginalFileName,SavedFileName,FileType,
		DocumentName,Value as DocumentCategoryName from scheme_document_details  sd
		INNER JOIN master_configuration_values c ON c.ID = sd.DocumentCategoryId    
		-- INNER JOIN master_configuration_category CC ON CC.ID = sd.DocumentCategoryId 
		WHERE MasterId=p_Id;
    ELSE
		SELECT null as Id, null as MasterId,c.Id  DocumentCategoryId,CV.DocumentGroup , null as DocumentId,CV.IsRequired, null as DocOrCertNumber, null as IssueAuthority, null as IssueDate, null as OriginalFileName, null as SavedFileName, null as FileType,
		null as DocumentName,Value as DocumentCategoryName FROM master_configuration_document  CV
		INNER JOIN master_configuration_values c ON c.ID = CV.DocumentCategory 
		WHERE ifnull(CV.Deletedby,0)= 0 AND CV.SchemeId=p_SchmeId;
    END IF;
    
    SELECT Id,MasterId,UserId,IsAgreed,AgreedDateTime,CreatedBy,CreatedDate,Updatedby,UpdatedDate 
    FROM scheme_termsandconditions WHERE MasterId=p_Id;

    SELECT DocumentCategory,AcceptedDocument,CreatedBy,CreatedDate
    FROM master_document_mapping ;
    
    SELECT Id,MasterId,DetailsOfLandOwner,ClassificationOfLand,District, Taluk,Village,SurveyNumber,Extend,DetailsOfDevelopmentActivities,OwnerName,
				Street1,Street2,VillageOrCity,OwnerVillage,OwnerSurveyNumber,OwnerDistrict,OwnerTaluk,Pincode,ProjectCost,GuidelineValue,MarketValue,FairValue,ForcedValue
	FROM scheme_lp_details WHERE MasterId=p_Id;
    
    SELECT Id,MasterId,SurveyNumber,LandPattaNo,WellOrBoreWell,EBRegistrationNumber,AreaEBOfficeApplicantRegistered,
            WaitingListNumber,ConcernEBOffice,EBLoadApplied,NameOfTheVillageEBConnection 
	FROM scheme_ftps_details WHERE MasterId=p_Id;
    
    SELECT Id,MasterId,NameOftheSGH,NoOfMembers,CertificationGrade,DatetofIssue,BankAccountNumber,DateOFOpeningOfBankAccount,IsGroupReccomended,AcitivityforWhichFinancial,
    SkillRequirement,Year1,Year1NetProfit,Year2,Year2NetProfit,Year3,Year3NetProfit
    FROM scheme_shg_details  WHERE MasterId=p_Id;
    
    SELECT Id, SGHId, MasterId, FirstName, LastName, FathersName, DOB FROM scheme_sgh_members WHERE MasterId=p_Id AND Ifnull(Deletedby, 0)=0;
    
    SELECT * FROM Scheme_NSES_ParticularsOfTheCourse snsedu
    LEFT JOIN scheme_nses_DocumentDetails snsedudd ON snsedudd.MasterId=snsedu.MasterId
    WHERE snsedu.MasterId = p_Id;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Get_EDP_SchemeViewDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Get_EDP_SchemeViewDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Get_EDP_SchemeViewDetails`(IN `p_Id` INT)
BEGIN
	
    SELECT id, SchemeId,SchemeCode,SchemeName,TemporaryPrefix,TemporaryRunningNumber,Prefix,Suffix,ApplicationRunningNumber,StatusCode ,
    TemporaryNumber , ApplicationNumber, ApplicantImage, ApplicantImageFileType, ParentId FROM scheme_masterdetails 
    WHERE ID=p_Id;
    
    SELECT sg.Id, MasterId,FirstName,LastName,FathersName, t_caste.Value  Caste ,t_subcaste.Value SubCaste,Mobile,AlternateMobile,EmalId,
    t_eduqua.Value EducationalQualification,t_edcour.Value EducationIds,DepartmentName,
    t_diaable.Value DifferentialAbilityIds,IsMemberInSGH,t_dist.Value DistrictId,t_taluk.Value TalukId,Village,Street1,Street2,Pincode,
    LocationId,blocks.Value BlockId,vill.Value  VillagePanchayatId, WardId,
    ass.Value AssemblyConstitutionId,par.Value ParliamentaryConstitutionId,AadharNumber,FamilyCardNumber,VoterId,EBNo,
    Occupation,AnnualIncome,muni.Value MunicipalityId,town.Value  TownPanchayatId,sg.CreatedBy,sg.CreatedDate,sg.Updatedby,sg.UpdatedDate,
    t_distP.Value Present_DistrictId,t_talukP.Value Present_TalukId,Present_Village,Present_Street1,Present_Street2,Present_Pincode,
    Present_Pincode,SameAsPermenentAddress,PANNumber,
	Age, DateofBirth, corp.Value CorporationId, MakkaludanMudhalvar, LocalBody, Gender, Tncwwb
    FROM scheme_generaldetails sg
    JOIN master_configuration_values t_caste on t_caste.Id = sg.Caste
    JOIN master_configuration_values t_eduqua on t_eduqua.Id = sg.EducationalQualification
    JOIN master_configuration_values t_diaable on t_diaable.Id = sg.DifferentialAbilityIds
    JOIN master_configuration_values t_dist on t_dist.Id = sg.DistrictId
    JOIN master_configuration_dependent_values t_subcaste on t_subcaste.Id = sg.SubCaste
    JOIN master_configuration_dependent_values t_edcour on t_edcour.Id = sg.EducationIds
    JOIN master_configuration_dependent_values t_taluk on t_taluk.Id = sg.TalukId
    LEFT JOIN master_configuration_dependent_values t_talukP on t_talukP.Id = sg.Present_TalukId
    LEFT JOIN master_configuration_values t_distP on t_distP.Id = sg.Present_DistrictId    
	left join master_configuration_dependent_values blocks on blocks.Id =sg.BlockId
	left join master_configuration_dependent_values vill on vill.Id =sg.VillagePanchayatId
	left join master_configuration_dependent_values ass on ass.Id =sg.AssemblyConstitutionId
	left join master_configuration_dependent_values par on par.Id =sg.ParliamentaryConstitutionId
	left join master_configuration_dependent_values muni on muni.Id =sg.MunicipalityId
	left join master_configuration_dependent_values corp on muni.Id =sg.CorporationId
	left join master_configuration_dependent_values town on town.Id =sg.TownPanchayatId
    WHERE MasterId=p_Id;
    
    SELECT st.Id,MasterId,trd.Value TradeId,SubDomainOthers,act.Value ActivityId,ActivityOthers,ProjectCost,
    CostOfLandBuildingRawMaterial,CostOfMachinery,MiscellaneousCost,WorkingCapital,Total,st.CreatedBy,st.CreatedDate,st.Updatedby,st.UpdatedDate,
    t_dist.Value TradeLocation_DistrictId,t_taluk.Value TradeLocation_TalukId,TradeLocation_Village,TradeLocation_Street1,TradeLocation_Street2,
    TradeLocation_Pincode,SkillRequirement,IsTrainedUnderNSKFDC, BeneficiaryCategory, MSIdNo, RelationWithSafaiKaramachari, 
    PreviousNSKFDCLoanDetails, PreviousNSKFDCLoanAvailedFor, PreviousNSKFDCLoanTradeAndYear, PreviousNSKFDCLoanAmount, NameOfTheOrganizationApplicantWorking, 
    WorkingOrganizationAddress, IsPriorExperienceInRelevantField,dmn.Value as DomainString,sbdmn.Value as SubDomainString,CostofFixedAssets
    FROM scheme_tradedetails  st
    LEFT JOIN master_configuration_values trd on trd.Id = st.TradeId
    LEFT JOIN master_configuration_values dmn on dmn.Id = st.DomainId
    LEFT JOIN master_configuration_dependent_values sbdmn on sbdmn.Id = st.SubDomainId
    LEFT JOIN master_configuration_dependent_values act on act.Id = st.ActivityId    
    LEFT JOIN master_configuration_dependent_values t_taluk on t_taluk.Id = st.TradeLocation_TalukId
    LEFT JOIN master_configuration_values t_dist on t_dist.Id = st.TradeLocation_DistrictId    
    WHERE MasterId=p_Id;
    
    SELECT sc.Id,MasterId,Finance_PromotorsCost,Finance_Loan,Finance_Total,bank.Value BankId,branch.Value BranchId,IFSC,
    ProjectOrQuotationAmount,Date,Authority,sc.CreatedBy,CompanyName,CompanyGST,Amount,BranchAddress,SubsidyAmount,SubsidyPerScheme,
    sc.CreatedDate,sc.Updatedby,sc.UpdatedDate,MarginMoneyLoan,NSDFC,
    TINNo,SalesRevenue,ExpenditureForNormalYearOfOpre,SkillRequirement,RawMaterialRequirment,PowerRequirment,NSTFDC,NSKFDC,
    QuotationFile_Saved_FileName, QuotationFile_Original_FileName, QuotationFile_FileExtention, AccountNumber
    FROM scheme_edp_costdetails sc
	left join master_configuration_values bank on bank.Id =sc.BankId
	left join master_configuration_dependent_values branch on branch.Id =sc.BranchId
    WHERE MasterId=p_Id;
     
	select sd.Id,MasterId,sd.DocumentCategoryId,DocumentGroup  ,d.Value DocumentId,IsRequired,DocOrCertNumber,IssueAuthority,IssueDate,OriginalFileName,SavedFileName,FileType,
	DocumentName,c.Value as DocumentCategoryName 
    from scheme_document_details  sd
	INNER JOIN master_configuration_values c ON c.ID = sd.DocumentCategoryId
	INNER JOIN master_configuration_values d ON d.ID = sd.DocumentId
	WHERE MasterId=p_Id;
    
    SELECT DocumentCategory,AcceptedDocument,CreatedBy,CreatedDate
    FROM master_document_mapping ;
    
    SELECT slp.Id,MasterId,DetailsOfLandOwner,landclass.Value ClassificationOfLand, t_dist.Value District, talu.Value Taluk,
    Village,SurveyNumber,Extend,DetailsOfDevelopmentActivities,OwnerName, Street1,Street2,VillageOrCity,OwnerVillage,
    OwnerSurveyNumber,owndist.Value OwnerDistrict,owntalu.Value OwnerTaluk,Pincode,ProjectCost,
    GuidelineValue,MarketValue,FairValue,ForcedValue
	FROM scheme_lp_details slp
	left join master_configuration_values landclass on landclass.Id =slp.ClassificationOfLand
	LEFT JOIN master_configuration_values t_dist ON t_dist.Id = slp.District
	left join master_configuration_dependent_values talu on talu.Id =slp.Taluk
	left join master_configuration_values owndist on owndist.Id =slp.OwnerDistrict
	left join master_configuration_dependent_values owntalu on owntalu.Id =slp.OwnerTaluk
    WHERE MasterId=p_Id;
    
    SELECT Id,MasterId,SurveyNumber,LandPattaNo,WellOrBoreWell,EBRegistrationNumber,AreaEBOfficeApplicantRegistered,
            WaitingListNumber,ConcernEBOffice,EBLoadApplied,NameOfTheVillageEBConnection 
	FROM scheme_ftps_details
    WHERE MasterId=p_Id;
    
    SELECT Id,MasterId,NameOftheSGH,NoOfMembers,CertificationGrade,DatetofIssue,BankAccountNumber,DateOFOpeningOfBankAccount,
    IsGroupReccomended,AcitivityforWhichFinancial,SkillRequirement,Year1,Year1NetProfit,Year2,Year2NetProfit,Year3,Year3NetProfit
    FROM scheme_shg_details    
    WHERE MasterId=p_Id;
    
    SELECT Id, SGHId, MasterId, FirstName, LastName, FathersName, DOB FROM scheme_sgh_members
    WHERE MasterId=p_Id AND Ifnull(Deletedby, 0)=0;
    
    SELECT crscat.Value CourseCategory, eduCoAppcaste.Value CoBorrowerssCast, eduCoAppreligion.Value CoBorrowerssCommunity, 
    eduCodist.Value CoBorrowerssDistrict,eduCotal.Value CoBorrowerssTaluk, snsedu.* 
    FROM Scheme_NSES_ParticularsOfTheCourse snsedu
    LEFT JOIN scheme_nses_DocumentDetails snsedudd ON snsedudd.MasterId=snsedu.MasterId    
	left join master_configuration_dependent_values eduCoAppcaste on eduCoAppcaste.Id =snsedu.CoBorrowerssCast
	left join master_configuration_dependent_values crscat on crscat.Id =snsedu.CourseCategory
	left join master_configuration_values crs on crs.Id =snsedu.Course
	left join master_configuration_values eduCoAppreligion on eduCoAppreligion.Id =snsedu.CoBorrowerssCommunity
	left join master_configuration_values eduCodist on eduCodist.Id = snsedu.CoBorrowerssDistrict
	left join master_configuration_dependent_values eduCotal on eduCotal.Id = snsedu.CoBorrowerssTaluk
    WHERE snsedu.MasterId = p_Id;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Get_EDU_Documents_Record` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Get_EDU_Documents_Record` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Get_EDU_Documents_Record`(`p_MasterId` INT)
BEGIN
	SELECT 
    Id,
	MasterId,
	Examination,
	BoardOrInstitutionOrUniversity,
	DocCertNo,
	YearOfPassing,
	PercentageOfMark,
	Document_Saved_FileName,
	Document_Original_FileName,
	Document_FileExtention
    FROM Scheme_EDU_Education_document WHERE MasterId=p_MasterId;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Get_EDU_Loan_Amount_Detail` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Get_EDU_Loan_Amount_Detail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Get_EDU_Loan_Amount_Detail`(`p_MasterId` INT)
BEGIN
	SELECT 
    Id,
	MasterId,
	Particulars,
	Actual_TuitionFees,
	Actual_ExaminationFees,
	Actual_BookOrStationaryOrEquipmentFees,
	Actual_HostelFees,
	Actual_MessFees,
	Actual_OtherFees,
	Required_TuitionFees,
	Required_ExaminationFees,
	Required_BookOrStationaryOrEquipmentFees,
	Required_HostelFees,
	Required_MessFees,
	Required_OtherFees
    FROM Scheme_EDU_Loan_Amount_Detail WHERE MasterId=p_MasterId;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Get_EDU_UC_Detail` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Get_EDU_UC_Detail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Get_EDU_UC_Detail`(`p_MasterId` INT)
BEGIN
	
	SELECT 
    sedu.Id,
    sm.Id AS 'MasterId',
    sedu.Document_Saved_FileName,
    sedu.Document_Original_FileName,
    sedu.Document_FileExtention,
    sedu.UploadComment,
    sm.TemporaryNumber,
    sm.ApplicationNumber,
    sm.SchemeCode,
    sm.SchemeId,
    sm.SchemeName,
    sm.StatusCode,
    sm.ParentId
    FROM scheme_masterdetails sm  
    left outer join scheme_edu_UC_details sedu on  sedu.MasterId = sm.Id
    WHERE sm.Id=p_MasterId;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Get_Member_Details` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Get_Member_Details` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Get_Member_Details`(`pMemberId` INT, `pMasterId` INT, `pSavedBy` INT)
BEGIN
	
    DECLARE SGHId_temp INT;
    
    IF((SELECT COUNT(*) FROM scheme_shg_details WHERE MasterId=pMasterId)>0)
    THEN
		SET SGHId_temp = (SELECT Id FROM scheme_shg_details WHERE MasterId=pMasterId LIMIT 1);
    ELSE
		INSERT INTO scheme_shg_details(MasterId, CreatedBy, CreatedDate) VALUES(pMasterId, pSavedBy, curdate());
        SET SGHId_temp = LAST_INSERT_ID();
	END IF;
    
    IF(pMemberId>0)
    THEN
		SELECT Id,SGHId_temp AS SGHId,MasterId,FirstName,LastName,FathersName,DOB FROM scheme_sgh_members WHERE Id=pMemberId;
    ELSE
		INSERT INTO scheme_sgh_members(SGHId, MasterId, CreatedBy, CreatedDate) VALUES(SGHId_temp, pMasterId, pSavedBy, curdate());
        SET pMemberId = LAST_INSERT_ID();
        SELECT Id,SGHId_temp AS SGHId,MasterId,FirstName,LastName,FathersName,DOB FROM scheme_sgh_members WHERE Id = pMemberId;
	END IF;
    
	IF((SELECT COUNT(*) FROM scheme_document_details WHERE MemberId=pMemberId )>0)
    THEN    
		SELECT sd.Id,pMasterId AS MasterId,sd.DocumentCategoryId,DocumentGroup,DocumentId,IsRequired,DocOrCertNumber,IssueAuthority,IssueDate,OriginalFileName,SavedFileName,FileType,
		DocumentName,concat( Value ,' / ', Value_Ta ) DocumentCategoryName, pMemberId AS MemberId from scheme_document_details  sd
		INNER JOIN master_configuration_values c ON c.ID = sd.DocumentCategoryId    
		-- INNER JOIN master_configuration_category CC ON CC.ID = sd.DocumentCategoryId 
		WHERE sd.MemberId=pMemberId
        
        UNION
        
        SELECT sd.Id,pMasterId AS MasterId,c.Id  DocumentCategoryId,CV.DocumentGroup ,DocumentId,CV.IsRequired,DocOrCertNumber,IssueAuthority,IssueDate,OriginalFileName,SavedFileName,FileType,
		DocumentName,concat( Value ,' / ', Value_Ta ) DocumentCategoryName, pMemberId AS MemberId FROM master_configuration_document  CV
		INNER JOIN master_configuration_values c ON c.ID = CV.DocumentCategory    
		-- INNER JOIN master_configuration_category CC ON CC.ID = CV.DocumentCategory    
		left join scheme_document_details sd on sd.DocumentCategoryId= CV.Id AND sd.MemberId=pMemberId
		WHERE ifnull(CV.Deletedby,0)= 0 AND CV.DocumentGroup='SHGMEMBER' AND 
        c.Id NOT IN (select DocumentCategoryId from scheme_document_details where MemberId=pMemberId) AND
		cv.SchemeId IN(select SchemeId from scheme_masterdetails where Id=pMasterId);
    ELSE
		SELECT sd.Id,pMasterId AS MasterId,c.Id  DocumentCategoryId,CV.DocumentGroup ,DocumentId,CV.IsRequired,DocOrCertNumber,IssueAuthority,IssueDate,OriginalFileName,SavedFileName,FileType,
		DocumentName,concat( Value ,' / ', Value_Ta ) DocumentCategoryName, pMemberId AS MemberId FROM master_configuration_document  CV
		INNER JOIN master_configuration_values c ON c.ID = CV.DocumentCategory    
		-- INNER JOIN master_configuration_category CC ON CC.ID = CV.DocumentCategory    
		left join scheme_document_details sd on sd.DocumentCategoryId= CV.Id AND sd.MemberId=pMemberId
		WHERE ifnull(CV.Deletedby,0)= 0 AND CV.DocumentGroup='SHGMEMBER' and cv.SchemeId IN(select SchemeId from scheme_masterdetails where Id=pMasterId);
    END IF;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_InterestSubsidy_SaveUpdate` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_InterestSubsidy_SaveUpdate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_InterestSubsidy_SaveUpdate`(IN `pId` INT, `pMasterId` INT, `pBank` VARCHAR(250), `pBankBranch` VARCHAR(250), `pBankIFSC` VARCHAR(250), `pBankAccountNumber` VARCHAR(250), `pLoanOutstandingPrincipalAmount` DECIMAL(10,2), `pLoanInterestPercentage` DECIMAL(10,2), `pTotalOutstandingInterestAmount` DECIMAL(10,2), `pInterestSubsidyPercentage` DECIMAL(10,2), `pFinalSubsidyAmount` DECIMAL(10,2), `pRecordStatus` VARCHAR(250), `pSavedBy` VARCHAR(50), `pSavedDate` DATETIME)
BEGIN
	IF (pId = 0) THEN
		BEGIN
            INSERT INTO scheme_interest_subsidy(`MasterId`,`Bank`,`BankBranch`,`BankIFSC`,`BankAccountNumber`,`LoanOutstandingPrincipalAmount`,
            `LoanInterestPercentage`,`TotalOutstandingInterestAmount`,`InterestSubsidyPercentage`,`FinalSubsidyAmount`,`RecordStatus`,
            `CreatedBy`, `CreatedDate`)VALUES(pMasterId,pBank,pBankBranch,pBankIFSC,pBankAccountNumber,pLoanOutstandingPrincipalAmount,
            pLoanInterestPercentage, pTotalOutstandingInterestAmount, pInterestSubsidyPercentage, pFinalSubsidyAmount, pRecordStatus,
            pSavedBy, pSavedDate);
			SELECT pId;
		END;
	ELSE
		BEGIN
			UPDATE scheme_interest_subsidy SET `MasterId` = pMasterId, `Bank` = pBank, `BankBranch` = pBankBranch , `BankIFSC` = pBankIFSC ,
            `BankAccountNumber` = pBankAccountNumber ,`LoanOutstandingPrincipalAmount` = pLoanOutstandingPrincipalAmount ,
            `LoanInterestPercentage` = pLoanInterestPercentage, `TotalOutstandingInterestAmount` = pTotalOutstandingInterestAmount,
            `InterestSubsidyPercentage` = pInterestSubsidyPercentage, `FinalSubsidyAmount` = pFinalSubsidyAmount,
            `RecordStatus` = pRecordStatus, `Updatedby` = pSavedBy, `UpdatedDate` = pSavedDate WHERE `Id` = pId;
			SELECT pId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_log_Payment` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_log_Payment` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_log_Payment`(`p_ResponseString` TEXT, `p_PaymentStatus` TEXT, `p_ApplicantId` INT, `p_CreatedDate` DATETIME)
BEGIN
	INSERT INTO logs_payment(ResponseString, PaymentStatus, ApplicantId, CreatedDate) VALUES(p_ResponseString, p_PaymentStatus, p_ApplicantId, p_CreatedDate);
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveApprovalDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveApprovalDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveApprovalDetails`(`pMasterId` INT, `pApprovalDetailsId` INT, `pSchemeId` INT, 
`pStatus` VARCHAR(500), `pStatusCodeFrom` VARCHAR(500), `pStatusCodeTo` VARCHAR(500), `pApprovalComment` VARCHAR(2000), 
`pSavedBy` INT, `pSavedDate` DATETIME, `pReason` TEXT, `pSavedFileName` TEXT, `pOriginalFileName` TEXT, 
`pFileType` TEXT, `pValidationCheck` TEXT, `pIsBulkApproval` BIT)
BEGIN
	UPDATE scheme_masterdetails SET StatusCode=pStatusCodeTo, Updatedby=pSavedBy, UpdatedDate=pSavedDate,
    IsBulkApproval=pIsBulkApproval, IsBulkApprovedBy=pSavedBy, IsBulkApprovedDate=pSavedDate
    WHERE Id = pMasterId;
    
	INSERT INTO master_approval_comments(MasterId ,SchemeId,Status ,ApprovalComment,StatusCodeFrom,StatusCodeTo,CreatedBy,CreatedDate, Reason,
    SavedFileName, OriginalFileName, FileType, ValidationGuid, IsBulkApproval)
    VALUES(pMasterId,pSchemeId,pStatus,pApprovalComment,pStatusCodeFrom,pStatusCodeTo,pSavedBy,pSavedDate, pReason,
    pSavedFileName, pOriginalFileName, pFileType, pValidationCheck, pIsBulkApproval);  
    
    SELECT 1;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveCostDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveCostDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveCostDetails`(pMasterId INT, pCostDetailsId INT,
 pFinance_PromotorsCost DECIMAL, pFinance_Loan DECIMAL, pFinance_Total DECIMAL, pBankId INT, pBranchId INT, 
 pIFSC TEXT, pProjectOrQuotationAmount DECIMAL, pDate TEXT, pAuthority TEXT, pCompanyName TEXT, pCompanyGST TEXT,
 pAmount TEXT, pBranchAddress TEXT, pSavedBy INT, pSavedDate DATETIME, pMarginMoneyLoan VARCHAR(50), 
 pNSDFC VARCHAR(50), pTINNo VARCHAR(100), pSalesRevenue VARCHAR(50), pExpenditureForNormalYearOfOpre VARCHAR(50),
 pSkillRequirement VARCHAR(200), pRawMaterialRequirment VARCHAR(200), pPowerRequirment VARCHAR(200), pNSTFDC VARCHAR(50),
 pSubsidyAmount INT, pNSKFDC VARCHAR(50), pQuotationFile_Saved_FileName VARCHAR(100), pQuotationFile_Original_FileName TEXT,pAccountNumber VARCHAR(50),
 pQuotationFile_FileExtention VARCHAR(20))
BEGIN
	IF(pCostDetailsId = 0)
    THEN
		BEGIN
			
			DECLARE p_subsidy decimal(18,2);
			DECLARE p_SchmeId int;  
			DECLARE p_communityd int;  
			SET p_SchmeId= IFNULL((SELECT SchemeId FROM scheme_masterdetails WHERE Id= pMasterId),0);  
			SET p_communityd= IFNULL((SELECT SchemeId FROM scheme_masterdetails WHERE Id= pMasterId),0);  
			SET p_subsidy= IFNULL((SELECT ifnull(SubsidyCost,0) FROM config_scheme_subsidy_configuration 
				WHERE SchemeId=p_SchmeId and CommunityId=p_communityd),0);  
			
			INSERT INTO scheme_edp_costdetails(MasterId,Finance_PromotorsCost,Finance_Loan,Finance_Total,BankId,BranchId,IFSC,ProjectOrQuotationAmount,Date,
            CompanyName,CompanyGST,Amount,Authority,BranchAddress,CreatedBy,CreatedDate,SubsidyPerScheme,SubsidyAmount,MarginMoneyLoan,NSDFC,
            TINNo,SalesRevenue,ExpenditureForNormalYearOfOpre,SkillRequirement,RawMaterialRequirment,PowerRequirment,NSTFDC,NSKFDC,
            QuotationFile_Saved_FileName, QuotationFile_Original_FileName, QuotationFile_FileExtention,AccountNumber) VALUES
            (pMasterId,pFinance_PromotorsCost,pFinance_Loan,pFinance_Total,pBankId,pBranchId,pIFSC,pProjectOrQuotationAmount,pDate,
           pCompanyName,pCompanyGST,pAmount,pAuthority,pBranchAddress,pSavedBy,pSavedDate,pSubsidyAmount,pSubsidyAmount,pMarginMoneyLoan,pNSDFC,
           pTINNo,pSalesRevenue,pExpenditureForNormalYearOfOpre,pSkillRequirement,pRawMaterialRequirment,pPowerRequirment,pNSTFDC,pNSKFDC,
           pQuotationFile_Saved_FileName, pQuotationFile_Original_FileName, pQuotationFile_FileExtention,pAccountNumber);
            
			SELECT LAST_INSERT_ID();
		END;        
	ELSE 
		BEGIN
			UPDATE scheme_edp_costdetails SET MasterId=pMasterId,Finance_PromotorsCost=pFinance_PromotorsCost,Finance_Loan=pFinance_Loan,
            Finance_Total=pFinance_Total,BankId=pBankId,BranchId=pBranchId,IFSC=pIFSC,ProjectOrQuotationAmount=pProjectOrQuotationAmount,Date=pDate,
            CompanyName=pCompanyName,CompanyGST=pCompanyGST,Amount=pAmount,Authority=pAuthority,BranchAddress=pBranchAddress,Updatedby=pSavedBy,UpdatedDate=pSavedDate,
            MarginMoneyLoan=pMarginMoneyLoan,NSDFC=pNSDFC,TINNo=pTINNo,SalesRevenue=pSalesRevenue,ExpenditureForNormalYearOfOpre=pExpenditureForNormalYearOfOpre,
            SkillRequirement=pSkillRequirement,RawMaterialRequirment=pRawMaterialRequirment,PowerRequirment=pPowerRequirment,NSTFDC=pNSTFDC,
            SubsidyPerScheme=pSubsidyAmount,SubsidyAmount=pSubsidyAmount,NSKFDC=pNSKFDC,
            QuotationFile_Saved_FileName=pQuotationFile_Saved_FileName, 
            QuotationFile_Original_FileName=pQuotationFile_Original_FileName, 
            QuotationFile_FileExtention=pQuotationFile_FileExtention,AccountNumber=pAccountNumber
            WHERE ID=pCostDetailsId;
            
            SELECT pCostDetailsId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveDocumentDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveDocumentDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveDocumentDetails`(`pMasterId` INT, `pDocumentDetailId` INT, `pDocumentCategoryId` INT, `pDocumentId` INT, `pIsRequired` BIT, `pDocumentType` TEXT, `pDocOrCertNumber` TEXT, `pIssueAuthority` TEXT, `pIssueDate` DATETIME, `pOriginalFileName` TEXT, `pSavedFileName` TEXT, `pDocumentGroup` TEXT, `pFileType` TEXT, `pMemberId` INT, `pSavedBy` INT, `pSavedDate` DATETIME)
BEGIN
	IF(pDocumentDetailId = 0)
    THEN
		BEGIN
			INSERT INTO scheme_document_details(MasterId,DocumentCategoryId,DocumentId,IsRequired,DocOrCertNumber,IssueAuthority,IssueDate,OriginalFileName,SavedFileName,
            FileType,DocumentGroup,DocumentName,CreatedBy,CreatedDate,MemberId) VALUES
            (pMasterId,pDocumentCategoryId,pDocumentId,pIsRequired,pDocOrCertNumber,pIssueAuthority,pIssueDate,pOriginalFileName,pSavedFileName,
            pFileType,pDocumentGroup,'',pSavedBy,pSavedDate,pMemberId);
            
			SELECT LAST_INSERT_ID();
		END;        
	ELSE 
		BEGIN
			UPDATE scheme_document_details SET MasterId=pMasterId,DocumentCategoryId=pDocumentCategoryId,DocumentId=pDocumentId,
            IsRequired=pIsRequired,DocOrCertNumber=pDocOrCertNumber,IssueAuthority=pIssueAuthority,IssueDate=pIssueDate,OriginalFileName=pOriginalFileName,
            SavedFileName=pSavedFileName,FileType=pFileType,DocumentName='',Updatedby=pSavedBy,UpdatedDate=pSavedDate
            , DocumentGroup=pDocumentGroup, MemberId=pMemberId
            WHERE ID=pDocumentDetailId;
            
            SELECT pDocumentDetailId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveEDPDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveEDPDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveEDPDetails`(`pMasterId` INT, `pTradeDetailsId` INT, `pTradeId` INT, `pDomainId` INT, `pSubDomainId` INT, `pSubDomainOthers` TEXT, `pActivityId` INT, `pActivityOthers` TEXT, `pProjectCost` DECIMAL, `pCostOfLandBuildingRawMaterial` DECIMAL, `pCostOfMachinery` DECIMAL, `pMiscellaneousCost` DECIMAL, `pWorkingCapital` DECIMAL, `pTotal` DECIMAL, `pSavedBy` INT, `pSavedDate` DATETIME, `pTradeLocation_DistrictId` INT, `pTradeLocation_TalukId` INT, `pTradeLocation_Village` VARCHAR(200), `pTradeLocation_Street1` VARCHAR(200), `pTradeLocation_Street2` VARCHAR(200), `pTradeLocation_Pincode` VARCHAR(20), `pSkillRequirement` VARCHAR(350), `pIsTrainedUnderNSKFDC` VARCHAR(300), `pBeneficiaryCategory` VARCHAR(300), `pMSIdNo` VARCHAR(300), `pRelationWithSafaiKaramachari` VARCHAR(300), `pPreviousNSKFDCLoanDetails` VARCHAR(300), `pPreviousNSKFDCLoanAvailedFor` VARCHAR(300), `pPreviousNSKFDCLoanTradeAndYear` VARCHAR(300), `pPreviousNSKFDCLoanAmount` VARCHAR(300), `pNameOfTheOrganizationApplicantWorking` VARCHAR(300), `pWorkingOrganizationAddress` VARCHAR(300), `pIsPriorExperienceInRelevantField` VARCHAR(300), `pCostofFixedAssets` DECIMAL)
BEGIN
	IF(pTradeDetailsId = 0)
    THEN
		BEGIN
			INSERT INTO scheme_tradedetails(MasterId,TradeId,DomainId,SubDomainId,SubDomainOthers,ActivityId,ActivityOthers,ProjectCost,CostOfLandBuildingRawMaterial,
            CostOfMachinery,MiscellaneousCost,WorkingCapital,Total,CreatedBy,CreatedDate,
            TradeLocation_DistrictId,TradeLocation_TalukId,TradeLocation_Village,TradeLocation_Street1,TradeLocation_Street2,TradeLocation_Pincode,SkillRequirement, 
            IsTrainedUnderNSKFDC, BeneficiaryCategory, MSIdNo, RelationWithSafaiKaramachari, PreviousNSKFDCLoanDetails, PreviousNSKFDCLoanAvailedFor, PreviousNSKFDCLoanTradeAndYear, 
            PreviousNSKFDCLoanAmount, NameOfTheOrganizationApplicantWorking, WorkingOrganizationAddress, IsPriorExperienceInRelevantField,CostofFixedAssets) VALUES
            (pMasterId,pTradeId,pDomainId,pSubDomainId,pSubDomainOthers,pActivityId,pActivityOthers,pProjectCost,pCostOfLandBuildingRawMaterial,
            pCostOfMachinery,pMiscellaneousCost,pWorkingCapital,pTotal,pSavedBy,pSavedDate,
            pTradeLocation_DistrictId,pTradeLocation_TalukId,pTradeLocation_Village,pTradeLocation_Street1,pTradeLocation_Street2,pTradeLocation_Pincode,pSkillRequirement,
            pIsTrainedUnderNSKFDC, pBeneficiaryCategory, pMSIdNo, pRelationWithSafaiKaramachari, pPreviousNSKFDCLoanDetails, pPreviousNSKFDCLoanAvailedFor, pPreviousNSKFDCLoanTradeAndYear, 
            pPreviousNSKFDCLoanAmount, pNameOfTheOrganizationApplicantWorking, pWorkingOrganizationAddress, pIsPriorExperienceInRelevantField,pCostofFixedAssets);
			SELECT LAST_INSERT_ID();
		END;        
	ELSE 
		BEGIN
			UPDATE scheme_tradedetails SET TradeId=pTradeId,DomainId=pDomainId,SubDomainId=pSubDomainId,SubDomainOthers=pSubDomainOthers,
            ActivityId=pActivityId,ActivityOthers=pActivityOthers,ProjectCost=pProjectCost,CostOfLandBuildingRawMaterial=pCostOfLandBuildingRawMaterial,
            CostOfMachinery=pCostOfMachinery,MiscellaneousCost=pMiscellaneousCost,WorkingCapital=pWorkingCapital,Total=pTotal,
            Updatedby=pSavedBy,UpdatedDate=pSavedDate,
            TradeLocation_DistrictId=pTradeLocation_DistrictId,TradeLocation_TalukId=pTradeLocation_TalukId,TradeLocation_Village=pTradeLocation_Village,
            TradeLocation_Street1=pTradeLocation_Street1,TradeLocation_Street2=pTradeLocation_Street2,TradeLocation_Pincode=pTradeLocation_Pincode,
            SkillRequirement=pSkillRequirement,
            IsTrainedUnderNSKFDC=pIsTrainedUnderNSKFDC, BeneficiaryCategory=pBeneficiaryCategory, MSIdNo=pMSIdNo, RelationWithSafaiKaramachari=pRelationWithSafaiKaramachari, 
            PreviousNSKFDCLoanDetails=pPreviousNSKFDCLoanDetails, PreviousNSKFDCLoanAvailedFor=pPreviousNSKFDCLoanAvailedFor, PreviousNSKFDCLoanTradeAndYear=pPreviousNSKFDCLoanTradeAndYear, 
            PreviousNSKFDCLoanAmount=pPreviousNSKFDCLoanAmount, NameOfTheOrganizationApplicantWorking=pNameOfTheOrganizationApplicantWorking, WorkingOrganizationAddress=pWorkingOrganizationAddress, 
            IsPriorExperienceInRelevantField=pIsPriorExperienceInRelevantField, CostofFixedAssets=pCostofFixedAssets
            WHERE ID=pTradeDetailsId;
            SELECT pTradeDetailsId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveEDUDetail` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveEDUDetail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveEDUDetail`(`p_Id` INT, `p_MasterId` INT, `p_Study` TEXT, `p_WhetherUnder` TEXT, `p_Course` INT, `p_CourseCategory` INT, `p_CourseDuration` INT, `p_AdmissionOfConfirmationYear` TEXT, `p_DateOfCommencementOfCourse` DATETIME, `p_DateOfCompletionOfCourse` DATETIME, `p_NameOfTheCollege` TEXT, `p_ApprovedBy` TEXT, `p_AddressOfTheInstitution` TEXT, `p_ApplicantAadharNumber` TEXT, `p_ApplicantFamilyCardNumber` TEXT, `p_ApplicantVoterIdNumber` TEXT, `p_ApplicantPANCardNumber` TEXT, `p_SOBHTCCOCGHOIYPOE` TEXT, `p_ExpectedIncomePerMonth` TEXT, `p_AnticipatedExpensesPerMonth` TEXT, `p_AmountAvailableForRepaymentOfLoanPerMonth` TEXT, `p_RelationhipToApplicant` TEXT, `p_CoBorrowerssFirstName` TEXT, `p_CoBorrowerssLastName` TEXT, `p_FatherName` TEXT, `p_CoBorrowerssCommunity` INT, `p_CoBorrowerssCast` INT, `p_CoBorrowerssMobile` TEXT, `p_CoBorrowerssEmailId` TEXT, `p_CoBorrowerssDOB` TEXT, `p_CoBorrowerssAge` TEXT, `p_CoBorrowerssGender` TEXT, `p_CoBorrowerssStreet1` TEXT, `p_CoBorrowerssStreet2` TEXT, `p_CoBorrowerssVillageOrCity` TEXT, `p_CoBorrowerssDistrict` INT, `p_CoBorrowerssTaluk` INT, `p_CoBorrowerssPincode` TEXT, `p_CoApplicantAadharNumber` TEXT, `p_CoApplicantFamilyCardNumber` TEXT, `p_CoApplicantVoterIdNumber` TEXT, `p_CoApplicantPANCardNumber` TEXT, `p_ApplicantOccupation` TEXT, `p_ApplicantOccupationOthers` TEXT, `p_SelfEmployedOrProfession` TEXT, `p_SelfEmployedOrProfessionOthers` TEXT, `p_Salaried` TEXT, `p_SalariedOthers` TEXT, `p_AnnualIncomeFromAllSources` TEXT, `p_FamilyMembersIncomeOrEarnings` TEXT, `p_NoOfDepends` INT, `p_StatusOfCurrentResidence` TEXT, `p_PresentBank` TEXT, `p_PresentBankBranch` TEXT, `p_PresentBankAccountNo` TEXT, `p_DetailOdEduLoneIfAnyAvailedAlready` TEXT, `p_Surety_Name` TEXT, `p_Surety_Age` TEXT, `p_Surety_DoB` TEXT, `p_Surety_Address` TEXT, `p_Surety_Mobile` TEXT, `p_Surety_Email` TEXT, `p_Surety_Employed` TEXT, `p_Surety_Designation` TEXT, `p_Surety_WorkingAs` TEXT, `p_Surety_WorkPlaceAddress` TEXT, `p_SuretyAadharNumber` TEXT, `p_SuretyPANCardNumber` TEXT, `p_FixedDepositOrCollateralSecurity` TEXT, `p_Installment` TEXT, `p_FDRNo` TEXT, `p_NameOfBank` TEXT, `p_ValueOfLand` TEXT, `p_PropertyTitleToTAHDCORegNo` TEXT, `p_FeesStructure_Saved_FileName` TEXT, `p_FeesStructure_Original_FileName` TEXT, `p_FeesStructure_FileExtention` TEXT, `p_LoanRequired_Saved_FileName` TEXT, `p_LoanRequired_Original_FileName` TEXT, `p_LoanRequired_FileExtention` TEXT)
BEGIN
	IF (p_Id > 0)
		THEN 
			BEGIN
				UPDATE Scheme_NSES_ParticularsOfTheCourse SET
                MasterId=p_MasterId,Study=p_Study,WhetherUnder=p_WhetherUnder,Course=p_Course,CourseCategory=p_CourseCategory,CourseDuration=p_CourseDuration,AdmissionOfConfirmationYear=p_AdmissionOfConfirmationYear,
                DateOfCommencementOfCourse=p_DateOfCommencementOfCourse,DateOfCompletionOfCourse=p_DateOfCompletionOfCourse,NameOfTheCollege=p_NameOfTheCollege,
				ApprovedBy=p_ApprovedBy,AddressOfTheInstitution=p_AddressOfTheInstitution,ApplicantAadharNumber=p_ApplicantAadharNumber,ApplicantFamilyCardNumber=p_ApplicantFamilyCardNumber,
                ApplicantVoterIdNumber=p_ApplicantVoterIdNumber,ApplicantPANCardNumber=p_ApplicantPANCardNumber,SOBHTCCOCGHOIYPOE=p_SOBHTCCOCGHOIYPOE,ExpectedIncomePerMonth=p_ExpectedIncomePerMonth,
				AnticipatedExpensesPerMonth=p_AnticipatedExpensesPerMonth,AmountAvailableForRepaymentOfLoanPerMonth=p_AmountAvailableForRepaymentOfLoanPerMonth,RelationhipToApplicant=p_RelationhipToApplicant,
                CoBorrowerssFirstName=p_CoBorrowerssFirstName,CoBorrowerssLastName=p_CoBorrowerssLastName,FatherName=p_FatherName,CoBorrowerssCommunity=p_CoBorrowerssCommunity,CoBorrowerssCast=p_CoBorrowerssCast,
				CoBorrowerssMobile=p_CoBorrowerssMobile,CoBorrowerssEmailId=p_CoBorrowerssEmailId,CoBorrowerssDOB=p_CoBorrowerssDOB,CoBorrowerssAge=p_CoBorrowerssAge,CoBorrowerssGender=p_CoBorrowerssGender,
                CoBorrowerssStreet1=p_CoBorrowerssStreet1,CoBorrowerssStreet2=p_CoBorrowerssStreet2,CoBorrowerssVillageOrCity=p_CoBorrowerssVillageOrCity,CoBorrowerssDistrict=p_CoBorrowerssDistrict,
				CoBorrowerssTaluk=p_CoBorrowerssTaluk,CoBorrowerssPincode=p_CoBorrowerssPincode,CoApplicantAadharNumber=p_CoApplicantAadharNumber,CoApplicantFamilyCardNumber=p_CoApplicantFamilyCardNumber,
                CoApplicantVoterIdNumber=p_CoApplicantVoterIdNumber,CoApplicantPANCardNumber=p_CoApplicantPANCardNumber,ApplicantOccupation=p_ApplicantOccupation,ApplicantOccupationOthers=p_ApplicantOccupationOthers,
				SelfEmployedOrProfession=p_SelfEmployedOrProfession,SelfEmployedOrProfessionOthers=p_SelfEmployedOrProfessionOthers,Salaried=p_Salaried,SalariedOthers=p_SalariedOthers,AnnualIncomeFromAllSources=p_AnnualIncomeFromAllSources,
                FamilyMembersIncomeOrEarnings=p_FamilyMembersIncomeOrEarnings,NoOfDepends=p_NoOfDepends,StatusOfCurrentResidence=p_StatusOfCurrentResidence,PresentBank=p_PresentBank,
				PresentBankBranch=p_PresentBankBranch,PresentBankAccountNo=p_PresentBankAccountNo,DetailOdEduLoneIfAnyAvailedAlready=p_DetailOdEduLoneIfAnyAvailedAlready,Surety_Name=p_Surety_Name,Surety_Age=p_Surety_Age,
                Surety_DoB=p_Surety_DoB,Surety_Address=p_Surety_Address,Surety_Mobile=p_Surety_Mobile,Surety_Email=p_Surety_Email,Surety_Employed=p_Surety_Employed,Surety_Designation=p_Surety_Designation,
				Surety_WorkingAs=p_Surety_WorkingAs,Surety_WorkPlaceAddress=p_Surety_WorkPlaceAddress,SuretyAadharNumber=p_SuretyAadharNumber,SuretyPANCardNumber=p_SuretyPANCardNumber, FixedDepositOrCollateralSecurity=p_FixedDepositOrCollateralSecurity,
                Installment=p_Installment,FDRNo=p_FDRNo,NameOfBank=p_NameOfBank,ValueOfLand=p_ValueOfLand,PropertyTitleToTAHDCORegNo=p_PropertyTitleToTAHDCORegNo
                -- ,FeesStructure_Saved_FileName=p_FeesStructure_Saved_FileName,FeesStructure_Original_FileName=p_FeesStructure_Original_FileName,FeesStructure_FileExtention=p_FeesStructure_FileExtention,
                -- LoanRequired_Saved_FileName=p_LoanRequired_Saved_FileName,LoanRequired_Original_FileName=p_LoanRequired_Original_FileName,LoanRequired_FileExtention=p_LoanRequired_FileExtention
                WHERE Id=p_Id;
                
                UPDATE scheme_nses_DocumentDetails SET FeesStructure_Saved_FileName=p_FeesStructure_Saved_FileName,FeesStructure_Original_FileName=p_FeesStructure_Original_FileName,FeesStructure_FileExtention=p_FeesStructure_FileExtention,
                LoanRequired_Saved_FileName=p_LoanRequired_Saved_FileName,LoanRequired_Original_FileName=p_LoanRequired_Original_FileName,LoanRequired_FileExtention=p_LoanRequired_FileExtention
                WHERE MasterId=p_MasterId;
                
                SELECT p_Id;
			END;
		ELSE
			BEGIN
                INSERT INTO scheme_nses_DocumentDetails(MasterId, FeesStructure_Saved_FileName,FeesStructure_Original_FileName,FeesStructure_FileExtention,LoanRequired_Saved_FileName,LoanRequired_Original_FileName,LoanRequired_FileExtention) 
                VALUES(p_MasterId, p_FeesStructure_Saved_FileName,p_FeesStructure_Original_FileName,p_FeesStructure_FileExtention,p_LoanRequired_Saved_FileName,p_LoanRequired_Original_FileName,p_LoanRequired_FileExtention);
			
				INSERT INTO Scheme_NSES_ParticularsOfTheCourse(
                MasterId,Study,WhetherUnder,Course,CourseCategory,CourseDuration,AdmissionOfConfirmationYear,DateOfCommencementOfCourse,DateOfCompletionOfCourse,NameOfTheCollege,
				ApprovedBy,AddressOfTheInstitution,ApplicantAadharNumber,ApplicantFamilyCardNumber,ApplicantVoterIdNumber,ApplicantPANCardNumber,SOBHTCCOCGHOIYPOE,ExpectedIncomePerMonth,
				AnticipatedExpensesPerMonth,AmountAvailableForRepaymentOfLoanPerMonth,RelationhipToApplicant,CoBorrowerssFirstName,CoBorrowerssLastName,FatherName,CoBorrowerssCommunity,CoBorrowerssCast,
				CoBorrowerssMobile,CoBorrowerssEmailId,CoBorrowerssDOB,CoBorrowerssAge,CoBorrowerssGender,CoBorrowerssStreet1,CoBorrowerssStreet2,CoBorrowerssVillageOrCity,CoBorrowerssDistrict,
				CoBorrowerssTaluk,CoBorrowerssPincode,CoApplicantAadharNumber,CoApplicantFamilyCardNumber,CoApplicantVoterIdNumber,CoApplicantPANCardNumber,ApplicantOccupation,ApplicantOccupationOthers,
				SelfEmployedOrProfession,SelfEmployedOrProfessionOthers,Salaried,SalariedOthers,AnnualIncomeFromAllSources,FamilyMembersIncomeOrEarnings,NoOfDepends,StatusOfCurrentResidence,PresentBank,
				PresentBankBranch,PresentBankAccountNo,DetailOdEduLoneIfAnyAvailedAlready,Surety_Name,Surety_Age,Surety_DoB,Surety_Address,Surety_Mobile,Surety_Email,Surety_Employed,Surety_Designation,
				Surety_WorkingAs,Surety_WorkPlaceAddress,SuretyAadharNumber,SuretyPANCardNumber,FixedDepositOrCollateralSecurity,Installment,FDRNo,NameOfBank,ValueOfLand,PropertyTitleToTAHDCORegNo
                -- ,FeesStructure_Saved_FileName,FeesStructure_Original_FileName,FeesStructure_FileExtention,LoanRequired_Saved_FileName,LoanRequired_Original_FileName,LoanRequired_FileExtention
                ) VALUES(
                p_MasterId,p_Study,p_WhetherUnder,p_Course,p_CourseCategory,p_CourseDuration,p_AdmissionOfConfirmationYear,p_DateOfCommencementOfCourse,p_DateOfCompletionOfCourse,p_NameOfTheCollege,
				p_ApprovedBy,p_AddressOfTheInstitution,p_ApplicantAadharNumber,p_ApplicantFamilyCardNumber,p_ApplicantVoterIdNumber,p_ApplicantPANCardNumber,p_SOBHTCCOCGHOIYPOE,p_ExpectedIncomePerMonth,
				p_AnticipatedExpensesPerMonth,p_AmountAvailableForRepaymentOfLoanPerMonth,p_RelationhipToApplicant,p_CoBorrowerssFirstName,p_CoBorrowerssLastName,p_FatherName,p_CoBorrowerssCommunity,p_CoBorrowerssCast,
				p_CoBorrowerssMobile,p_CoBorrowerssEmailId,p_CoBorrowerssDOB,p_CoBorrowerssAge,p_CoBorrowerssGender,p_CoBorrowerssStreet1,p_CoBorrowerssStreet2,p_CoBorrowerssVillageOrCity,p_CoBorrowerssDistrict,
				p_CoBorrowerssTaluk,p_CoBorrowerssPincode,p_CoApplicantAadharNumber,p_CoApplicantFamilyCardNumber,p_CoApplicantVoterIdNumber,p_CoApplicantPANCardNumber,p_ApplicantOccupation,p_ApplicantOccupationOthers,
				p_SelfEmployedOrProfession,p_SelfEmployedOrProfessionOthers,p_Salaried,p_SalariedOthers,p_AnnualIncomeFromAllSources,p_FamilyMembersIncomeOrEarnings,p_NoOfDepends,p_StatusOfCurrentResidence,p_PresentBank,
				p_PresentBankBranch,p_PresentBankAccountNo,p_DetailOdEduLoneIfAnyAvailedAlready,p_Surety_Name,p_Surety_Age,p_Surety_DoB,p_Surety_Address,p_Surety_Mobile,p_Surety_Email,p_Surety_Employed,p_Surety_Designation,
				p_Surety_WorkingAs,p_Surety_WorkPlaceAddress,p_SuretyAadharNumber,p_SuretyPANCardNumber,p_FixedDepositOrCollateralSecurity,p_Installment,p_FDRNo,p_NameOfBank,p_ValueOfLand,p_PropertyTitleToTAHDCORegNo
                -- ,p_FeesStructure_Saved_FileName,p_FeesStructure_Original_FileName,p_FeesStructure_FileExtention,p_LoanRequired_Saved_FileName,p_LoanRequired_Original_FileName,p_LoanRequired_FileExtention
                );
                
                SELECT LAST_INSERT_ID();
			END;
    END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveEDUSecurityDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveEDUSecurityDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveEDUSecurityDetails`(`p_MasterId` INT, `p_Surety_Name` TEXT, `p_Surety_Age` TEXT, `p_Surety_DoB` TEXT, `p_Surety_Address` TEXT, `p_Surety_Mobile` TEXT, `p_Surety_Email` TEXT, `p_Surety_Employed` TEXT, `p_Surety_Designation` TEXT, `p_Surety_WorkingAs` TEXT, `p_Surety_WorkPlaceAddress` TEXT, `p_SuretyAadharNumber` TEXT, `p_SuretyPANCardNumber` TEXT, `p_FixedDepositOrCollateralSecurity` TEXT, `p_Installment` TEXT, `p_FDRNo` TEXT, `p_NameOfBank` TEXT, `p_ValueOfLand` TEXT, `p_PropertyTitleToTAHDCORegNo` TEXT)
BEGIN
	UPDATE Scheme_NSES_ParticularsOfTheCourse SET
	Surety_Name=p_Surety_Name,Surety_Age=p_Surety_Age,
	Surety_DoB=p_Surety_DoB,Surety_Address=p_Surety_Address,Surety_Mobile=p_Surety_Mobile,Surety_Email=p_Surety_Email,Surety_Employed=p_Surety_Employed,Surety_Designation=p_Surety_Designation,
	Surety_WorkingAs=p_Surety_WorkingAs,Surety_WorkPlaceAddress=p_Surety_WorkPlaceAddress,SuretyAadharNumber=p_SuretyAadharNumber,SuretyPANCardNumber=p_SuretyPANCardNumber, FixedDepositOrCollateralSecurity=p_FixedDepositOrCollateralSecurity,
	Installment=p_Installment,FDRNo=p_FDRNo,NameOfBank=p_NameOfBank,ValueOfLand=p_ValueOfLand,PropertyTitleToTAHDCORegNo=p_PropertyTitleToTAHDCORegNo
	WHERE MasterId=p_MasterId;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveFTPSDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveFTPSDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveFTPSDetails`(`pMasterId` INT, `pftpsId` INT, `pSurveyNumber` TEXT, `pLandPattaNo` TEXT, `pWellOrBoreWell` TEXT, `pEBRegistrationNumber` TEXT, `pAreaEBOfficeApplicantRegistered` TEXT, `pWaitingListNumber` TEXT, `pConcernEBOffice` TEXT, `pEBLoadApplied` TEXT, `pNameOfTheVillageEBConnection` TEXT, `pSavedBy` INT, `pSavedDate` DATETIME)
BEGIN
	IF(pftpsId = 0)
    THEN
		BEGIN
			INSERT INTO scheme_ftps_details(MasterId,SurveyNumber,LandPattaNo,WellOrBoreWell,EBRegistrationNumber,AreaEBOfficeApplicantRegistered,
            WaitingListNumber,ConcernEBOffice,EBLoadApplied,NameOfTheVillageEBConnection,CreatedBy,CreatedDate) VALUES
            (pMasterId,pSurveyNumber,pLandPattaNo,pWellOrBoreWell,pEBRegistrationNumber,pAreaEBOfficeApplicantRegistered,
            pWaitingListNumber,pConcernEBOffice,pEBLoadApplied,pNameOfTheVillageEBConnection,pSavedBy,pSavedDate);
            
			SELECT LAST_INSERT_ID();
		END;
	ELSE 
		BEGIN
			UPDATE scheme_ftps_details SET MasterId=pMasterId,SurveyNumber=pSurveyNumber,LandPattaNo=pLandPattaNo,WellOrBoreWell=pWellOrBoreWell,
            EBRegistrationNumber=pEBRegistrationNumber,AreaEBOfficeApplicantRegistered=pAreaEBOfficeApplicantRegistered,
            WaitingListNumber=pWaitingListNumber,ConcernEBOffice=pConcernEBOffice,EBLoadApplied=pEBLoadApplied,
            NameOfTheVillageEBConnection=pNameOfTheVillageEBConnection,Updatedby=pSavedBy,UpdatedDate=pSavedDate
            WHERE ID=pftpsId;
            
            SELECT pftpsId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveGeneralDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveGeneralDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveGeneralDetails`(`pGeneralDetailId` INT, `pMasterId` INT, `pFirstName` TEXT, `pLastName` TEXT, `pFathersName` TEXT, `pCaste` INT, `pSubCaste` INT, `pMobile` TEXT, `pAlternateMobile` TEXT, `pEmalId` TEXT, `pEducationalQualification` INT, `pEducationIds` TEXT, `pDepartmentName` TEXT, `pDifferentialAbilityIds` TEXT, `pIsMemberInSGH` TEXT, `pDistrictId` INT, `pTalukId` INT, `pVillage` TEXT, `pStreet1` TEXT, `pStreet2` TEXT, `pPincode` INT, `pLocationId` TEXT, `pBlockId` INT, `pVillagePanchayatId` INT, `pMunicipalityId` INT, `pTownPanchayatId` INT, `pWardId` TEXT, `pAssemblyConstitutionId` INT, `pParliamentaryConstitutionId` INT, `pAadharNumber` TEXT, `pFamilyCardNumber` TEXT, `pVoterId` TEXT, `pEBNo` TEXT, `pOccupation` TEXT, `pAnnualIncome` TEXT, `pSavedBy` INT, `pSavedDate` DATETIME, `pGender` INT, `pReligion` INT, `pIsSanitaryworker` BIT, `pIsAvailedAnyAssistance` BIT, `pRefNo` TEXT, `pAge` INT, `pDateofBirth` DATETIME, `pNoOfMembersinSHG` INT, `pPresent_DistrictId` INT, `pPresent_TalukId` INT, `pPresent_Village` TEXT, `pPresent_Street1` TEXT, `pPresent_Street2` TEXT, `pPresent_Pincode` INT, `pSameAsPermenentAddress` BIT, 
`pPANNumber` VARCHAR(100), `pCorporationId` INT, `pMakkaludanMudhalvar` VARCHAR(100), `pLocalBody` VARCHAR(100), `pTncwwb` VARCHAR(100) )
BEGIN
	UPDATE scheme_masterdetails SET Updatedby=pSavedBy, UpdatedDate=pSavedDate WHERE Id = pMasterId;
	IF(pGeneralDetailId = 0)
    THEN
		BEGIN
            INSERT INTO scheme_generaldetails(MasterId,FirstName,LastName,FathersName,Caste,SubCaste ,Mobile,AlternateMobile,EmalId,EducationalQualification,
            EducationIds,DepartmentName,DifferentialAbilityIds,IsMemberInSGH,DistrictId,TalukId,Village,Street1,Street2,Pincode,LocationId,BlockId,
            VillagePanchayatId,WardId,AssemblyConstitutionId,AadharNumber,FamilyCardNumber,VoterId,EBNo,Occupation,AnnualIncome,MunicipalityId, TownPanchayatId,CreatedBy,CreatedDate,
            Gender, Religion, IsSanitaryworker, IsAvailedAnyAssistance, RefNo, Age, DateofBirth, NoOfMembersinSHG,
            Present_DistrictId, Present_TalukId, Present_Village, Present_Street1, Present_Street2, Present_Pincode, SameAsPermenentAddress, PANNumber, ParliamentaryConstitutionId,CorporationId,
            MakkaludanMudhalvar,LocalBody,Tncwwb) VALUES
            (pMasterId,pFirstName,pLastName,pFathersName,pCaste,pSubCaste ,pMobile,pAlternateMobile,pEmalId,pEducationalQualification,
            pEducationIds,pDepartmentName,pDifferentialAbilityIds,pIsMemberInSGH,pDistrictId,pTalukId,pVillage,pStreet1,pStreet2,pPincode,pLocationId,pBlockId,
            pVillagePanchayatId,pWardId,pAssemblyConstitutionId,pAadharNumber,pFamilyCardNumber,pVoterId,pEBNo,pOccupation,pAnnualIncome,pMunicipalityId, pTownPanchayatId,pSavedBy,pSavedDate,
            pGender, pReligion, pIsSanitaryworker, pIsAvailedAnyAssistance, pRefNo, pAge, pDateofBirth, pNoOfMembersinSHG,
            pPresent_DistrictId,pPresent_TalukId,pPresent_Village,pPresent_Street1,pPresent_Street2,pPresent_Pincode, pSameAsPermenentAddress, pPANNumber, pParliamentaryConstitutionId,pCorporationId,
            pMakkaludanMudhalvar,pLocalBody,pTncwwb);
            
			SELECT LAST_INSERT_ID();
		END;
	ELSE 
		BEGIN
			UPDATE scheme_generaldetails SET MasterId=pMasterId,FirstName=pFirstName,LastName=pLastName,FathersName=pFathersName,Caste=pCaste
            ,SubCaste =pSubCaste,Mobile=pMobile, AlternateMobile=pAlternateMobile,EmalId=pEmalId,EducationalQualification=pEducationalQualification,
            EducationIds=pEducationIds,DepartmentName=pDepartmentName,DifferentialAbilityIds=pDifferentialAbilityIds,
            IsMemberInSGH=pIsMemberInSGH,DistrictId=pDistrictId,TalukId=pTalukId,Village=pVillage,Street1=pStreet1,
            Street2=pStreet2,Pincode=pPincode,LocationId=pLocationId,BlockId=pBlockId,VillagePanchayatId=pVillagePanchayatId,WardId=pWardId
            ,AssemblyConstitutionId=pAssemblyConstitutionId,AadharNumber=pAadharNumber,FamilyCardNumber=pFamilyCardNumber,VoterId=pVoterId,
            EBNo=pEBNo,Occupation=pOccupation,AnnualIncome=pAnnualIncome,
            MunicipalityId=pMunicipalityId, TownPanchayatId=pTownPanchayatId ,Updatedby=pSavedBy,UpdatedDate=pSavedDate,
            Religion=pReligion,IsSanitaryworker=pIsSanitaryworker,IsAvailedAnyAssistance=pIsAvailedAnyAssistance,RefNo=pRefNo,
            Present_DistrictId=pPresent_DistrictId,Present_TalukId=pPresent_TalukId,Present_Village=pPresent_Village,Present_Street1=pPresent_Street1,Present_Street2=pPresent_Street2,
            Present_Pincode=pPresent_Pincode, SameAsPermenentAddress=pSameAsPermenentAddress, PANNumber=pPANNumber, DateofBirth=pDateofBirth,
            ParliamentaryConstitutionId = pParliamentaryConstitutionId, CorporationId=pCorporationId, MakkaludanMudhalvar=pMakkaludanMudhalvar,
            LocalBody=pLocalBody, Tncwwb = pTncwwb
            WHERE Id=pGeneralDetailId;
            
            SELECT pGeneralDetailId;
        END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveLPDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveLPDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveLPDetails`(IN `pMasterId` INT, IN `plpId` INT, IN `pDetailsOfLandOwner` TEXT, IN `pClassificationOfLand` INT, IN `pTaluk` INT, IN `pVillage` TEXT, IN `pSurveyNumber` TEXT, IN `pExtend` TEXT, IN `pDetailsOfDevelopmentActivities` TEXT, IN `pOwnerName` TEXT, IN `pStreet1` TEXT, IN `pStreet2` TEXT, IN `pVillageOrCity` TEXT, IN `pOwnerVillage` TEXT, IN `pOwnerSurveyNumber` TEXT, IN `pOwnerDistrict` INT, IN `pOwnerTaluk` INT, IN `pPincode` INT, IN `pProjectCost` DECIMAL, IN `pSavedBy` INT, IN `pSavedDate` DATETIME, IN `pDistrict` INT,IN `pGuidelineValue` DECIMAL(15,2),IN `pMarketValue` DECIMAL(15,2),IN `pFairValue` DECIMAL(15,2),IN `pForcedValue` DECIMAL(15,2))
BEGIN
	IF(plpId = 0)
    THEN
		BEGIN
			INSERT INTO scheme_lp_details(MasterId,ClassificationOfLand,DetailsOfLandOwner,District,Taluk,Village,SurveyNumber,Extend,DetailsOfDevelopmentActivities,OwnerName,
				Street1,Street2,VillageOrCity,OwnerVillage,OwnerSurveyNumber,OwnerDistrict,OwnerTaluk,Pincode,ProjectCost,GuidelineValue,MarketValue,
                FairValue,ForcedValue,CreatedBy,CreatedDate) VALUES
            (pMasterId,pClassificationOfLand,pDetailsOfLandOwner,pDistrict,pTaluk,pVillage,pSurveyNumber,pExtend,pDetailsOfDevelopmentActivities,pOwnerName,
				pStreet1,pStreet2,pVillageOrCity,pOwnerVillage,pOwnerSurveyNumber,pOwnerDistrict,pOwnerTaluk,pPincode,pProjectCost,pGuidelineValue,pMarketValue,pFairValue,pForcedValue,pSavedBy,pSavedDate);
            
			SELECT LAST_INSERT_ID();
		END;
	ELSE 
		BEGIN
			UPDATE scheme_lp_details SET MasterId=pMasterId,ClassificationOfLand=PClassificationOfLand,DetailsOfLandOwner=pDetailsOfLandOwner,District = pDistrict,Taluk=pTaluk,Village=pVillage,
				SurveyNumber=pSurveyNumber,Extend=pExtend,DetailsOfDevelopmentActivities=pDetailsOfDevelopmentActivities,OwnerName=pOwnerName,
				Street1=pStreet1,Street2=pStreet2,VillageOrCity=pVillageOrCity,OwnerVillage=pOwnerVillage,OwnerSurveyNumber=pOwnerSurveyNumber,
				OwnerDistrict=pOwnerDistrict,OwnerTaluk=pOwnerTaluk,Pincode=pPincode,ProjectCost=pProjectCost,GuidelineValue=pGuidelineValue,MarketValue=pMarketValue, FairValue=pFairValue,ForcedValue=pForcedValue,
				Updatedby=pSavedBy,UpdatedDate=pSavedDate
            WHERE ID=plpId;
            
            SELECT plpId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveMasterDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveMasterDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveMasterDetails`(`pMasterId` INT, `pTemporaryPrefix` TEXT, `pTemporaryRunningNumber` INT, 
`pTemporaryNumber` TEXT, `pSchemeId` INT, `pSchemeCode` TEXT, `pSchemeName` TEXT, `pPrefix` TEXT, `pSuffix` TEXT, 
`pApplicationRunningNumber` INT, `pApplicationNumber` TEXT, `pStatusCode` TEXT, `pSavedBy` INT, `pSavedDate` DATETIME, 
`pIsSubmitted` INT, `pDistrictId` INT, `pParentId` INT, `pValidationGuid` TEXT)
BEGIN
	DECLARE Idval int;
	DECLARE runnningnummber int;
	DECLARE nummber TEXT;
    DECLARE DistrictCode TEXT;
    IF(pIsSubmitted=0)
    THEN 
    BEGIN
		IF(pMasterId = 0 )
		THEN
			BEGIN
				SET runnningnummber =(select ifnull((SELECT MAX(TemporaryRunningNumber) FROM scheme_masterdetails  ORDER BY ID DESC LIMIT  1),0) ) + 1;
                SET DistrictCode = (SELECT Code FROM master_configuration_values WHERE Id=pDistrictId LIMIT 1);
				SET nummber = (SELECT CONCAT(pTemporaryPrefix,"-",YEAR(CURDATE()),"-", pSchemeCode,"-",DistrictCode,"-", (SELECT LPAD(runnningnummber, 10, 0))));
				INSERT INTO scheme_masterdetails (SchemeId,SchemeCode,SchemeName,TemporaryPrefix,TemporaryRunningNumber,TemporaryNumber
				,StatusCode,CreatedBy,CreatedDate,ParentId, Updatedby, UpdatedDate, ValidationGuid) VALUES
				(pSchemeId,pSchemeCode,pSchemeName,pTemporaryPrefix,runnningnummber,nummber
				,pStatusCode,pSavedBy,pSavedDate,pParentId, pSavedBy, pSavedDate, pValidationGuid);
				set Idval = (SELECT LAST_INSERT_ID());            
				
				SELECT LAST_INSERT_ID();
			END;
		END IF;
	END; 
	ELSE
        BEGIN
			SET runnningnummber = (select ifnull((SELECT MAX(ApplicationRunningNumber) FROM scheme_masterdetails  ORDER BY ID DESC LIMIT  1),0) ) + 1;
            SET DistrictCode = (SELECT Code FROM master_configuration_values WHERE Id=pDistrictId LIMIT 1);
			SET nummber = (SELECT CONCAT(pPrefix,"-",YEAR(CURDATE()),"-", pSchemeCode,"-",DistrictCode,"-", (SELECT LPAD(runnningnummber, 10, 0))));
            
            IF ((SELECT ApplicationRunningNumber FROM scheme_masterdetails WHERE Id = pMasterId LIMIT 1) > 0)
            THEN
            BEGIN
				UPDATE scheme_masterdetails SET StatusCode=pStatusCode, Updatedby=pSavedBy, UpdatedDate=pSavedDate WHERE Id = pMasterId;
            END;
            ELSE
            BEGIN
				UPDATE scheme_masterdetails SET Prefix=pPrefix , Suffix= pSuffix, ApplicationNumber=nummber,ApplicationRunningNumber= runnningnummber,StatusCode=pStatusCode, Updatedby=pSavedBy, UpdatedDate=pSavedDate WHERE Id = pMasterId;
            END;
            END IF;
            
            IF(pMasterId != 0 AND pStatusCode = 'SUBMITTED')
            THEN
				BEGIN
					UPDATE scheme_masterdetails SET SubmittedDate=NOW() WHERE Id = pMasterId;
				END;
            END IF;
	
			SELECT pMasterId;
        END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveSHGDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveSHGDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveSHGDetails`(`pMasterId` INT, `pshgId` INT, `pNameOftheSGH` TEXT, `pNoOfMembers` INT, `pCertificationGrade` TEXT, `pDatetofIssue` TEXT, `pBankAccountNumber` TEXT, `pDateOFOpeningOfBankAccount` TEXT, `pIsGroupReccomended` TEXT, `pAcitivityforWhichFinancial` TEXT, `pSavedBy` INT, `pSavedDate` DATETIME, `pSkillRequirement` VARCHAR(200), `pYear1` VARCHAR(50), `pYear1NetProfit` VARCHAR(50), `pYear2` VARCHAR(50), `pYear2NetProfit` VARCHAR(50), `pYear3` VARCHAR(50), `pYear3NetProfit` VARCHAR(50))
BEGIN
	IF(pshgId = 0)
    THEN
		BEGIN
			INSERT INTO scheme_shg_details(MasterId,NameOftheSGH,NoOfMembers,CertificationGrade,DatetofIssue,BankAccountNumber,DateOFOpeningOfBankAccount,
				IsGroupReccomended,AcitivityforWhichFinancial,CreatedBy,CreatedDate,
                SkillRequirement,Year1,Year1NetProfit,Year2,Year2NetProfit,Year3,Year3NetProfit) VALUES
            (pMasterId,pNameOftheSGH,pNoOfMembers,pCertificationGrade,pDatetofIssue,pBankAccountNumber,pDateOFOpeningOfBankAccount,
				pIsGroupReccomended,pAcitivityforWhichFinancial,pSavedBy,pSavedDate,
                pSkillRequirement,pYear1,pYear1NetProfit,pYear2,pYear2NetProfit,pYear3,pYear3NetProfit);
            
			SELECT LAST_INSERT_ID();
		END;
	ELSE 
		BEGIN
			UPDATE scheme_shg_details SET MasterId=pMasterId,NameOftheSGH=pNameOftheSGH,NoOfMembers=pNoOfMembers,CertificationGrade=pCertificationGrade,
            DatetofIssue=pDatetofIssue,BankAccountNumber=pBankAccountNumber,DateOFOpeningOfBankAccount=pDateOFOpeningOfBankAccount,
				IsGroupReccomended=pIsGroupReccomended,AcitivityforWhichFinancial=pAcitivityforWhichFinancial,Updatedby=pSavedBy,UpdatedDate=pSavedDate,
                SkillRequirement=pSkillRequirement,Year1=pYear1,Year1NetProfit=pYear1NetProfit,Year2=pYear2,Year2NetProfit=pYear2NetProfit,Year3=pYear3,Year3NetProfit=pYear3NetProfit
            WHERE ID=pshgId;
            
            SELECT pshgId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_SaveTermsAndConditions` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_SaveTermsAndConditions` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_SaveTermsAndConditions`(`pMasterId` INT, `pTermsandConditionId` INT, `pUserId` INT, `pIsAgreed` BIT, `pSavedBy` INT, `pSavedDate` DATETIME)
BEGIN
	IF(pTermsandConditionId = 0)
    THEN
		BEGIN
            INSERT INTO scheme_termsandconditions(MasterId,UserId,IsAgreed,AgreedDateTime,CreatedBy,CreatedDate)
            values(pMasterId,pUserId,pIsAgreed,pSavedDate,pSavedBy,pSavedDate);      
            
			SELECT LAST_INSERT_ID();
		END;        
	ELSE 
		BEGIN
			UPDATE scheme_termsandconditions SET MasterId=pMasterId,UserId=pUserId,IsAgreed=pIsAgreed,AgreedDateTime=pSavedDate,
            Updatedby=pSavedBy,UpdatedDate=pSavedDate
            WHERE ID=pTermsandConditionId;
            
            SELECT pTermsandConditionId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Save_EDU_Documents_Record` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Save_EDU_Documents_Record` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Save_EDU_Documents_Record`(`p_Id` INT, `p_MasterId` INT, `p_Examination` VARCHAR(200), `p_BoardOrInstitutionOrUniversity` VARCHAR(200), `p_DocCertNo` VARCHAR(200), `p_YearOfPassing` VARCHAR(200), `p_PercentageOfMark` VARCHAR(200))
BEGIN
	IF (p_Id = 0)
    THEN
		BEGIN
			INSERT INTO Scheme_EDU_Education_document(MasterId, Examination, BoardOrInstitutionOrUniversity, DocCertNo,
            YearOfPassing, PercentageOfMark) VALUES
            (p_MasterId, p_Examination, p_BoardOrInstitutionOrUniversity, p_DocCertNo,
            p_YearOfPassing, p_PercentageOfMark);
        END;
	ELSE
		BEGIN
			UPDATE Scheme_EDU_Education_document SET
            MasterId=p_MasterId,
			BoardOrInstitutionOrUniversity=p_BoardOrInstitutionOrUniversity,
			DocCertNo=p_DocCertNo,
			YearOfPassing=p_YearOfPassing,
			PercentageOfMark=p_PercentageOfMark
			WHERE Id=p_Id;
		END;
	END IF;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Save_EDU_Loan_Amount_Detail` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Save_EDU_Loan_Amount_Detail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Save_EDU_Loan_Amount_Detail`(`p_Id` INT, `p_MasterId` INT, `p_Actual_TuitionFees` DECIMAL(18,2), `p_Actual_ExaminationFees` DECIMAL(18,2), `p_Actual_BookOrStationaryOrEquipmentFees` DECIMAL(18,2), `p_Actual_HostelFees` DECIMAL(18,2), `p_Actual_MessFees` DECIMAL(18,2), `p_Actual_OtherFees` DECIMAL(18,2), `p_Required_TuitionFees` DECIMAL(18,2), `p_Required_ExaminationFees` DECIMAL(18,2), `p_Required_BookOrStationaryOrEquipmentFees` DECIMAL(18,2), `p_Required_HostelFees` DECIMAL(18,2), `p_Required_MessFees` DECIMAL(18,2), `p_Required_OtherFees` DECIMAL(18,2))
BEGIN
	IF (p_Id = 0)
    THEN
		BEGIN
			INSERT INTO Scheme_EDU_Loan_Amount_Detail(MasterId, Particulars) VALUES
            (p_MasterId, 'Year 1'),
            (p_MasterId, 'Year 2'),
            (p_MasterId, 'Year 3'),
            (p_MasterId, 'Year 4'),
            (p_MasterId, 'Year 5'),
            (p_MasterId, 'Year 6');
		END;
	ELSE
		BEGIN
			UPDATE Scheme_EDU_Loan_Amount_Detail SET 
            MasterId = p_MasterId,
            Actual_TuitionFees = p_Actual_TuitionFees,
			Actual_ExaminationFees = p_Actual_ExaminationFees,
			Actual_BookOrStationaryOrEquipmentFees = p_Actual_BookOrStationaryOrEquipmentFees,
			Actual_HostelFees = p_Actual_HostelFees,
			Actual_MessFees = p_Actual_MessFees,
			Actual_OtherFees = p_Actual_OtherFees,
			Required_TuitionFees = p_Required_TuitionFees,
			Required_ExaminationFees = p_Required_ExaminationFees,
			Required_BookOrStationaryOrEquipmentFees = p_Required_BookOrStationaryOrEquipmentFees,
			Required_HostelFees = p_Required_HostelFees,
			Required_MessFees = p_Required_MessFees,
			Required_OtherFees = p_Required_OtherFees
            WHERE Id=p_Id;
        END;
	END IF;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Save_EDU_UC_Detail` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Save_EDU_UC_Detail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Save_EDU_UC_Detail`(`p_Id` INT, `p_MasterId` INT, `p_Document_Saved_FileName` VARCHAR(100), `p_Document_Original_FileName` TEXT, `p_Document_FileExtention` VARCHAR(20), `p_UploadComment` TEXT, `p_NextStatus` TEXT, `p_IsSubmit` TEXT)
BEGIN
	
    IF EXISTS(SELECT * FROM scheme_edu_UC_details WHERE MasterId=p_MasterId)
    THEN
		BEGIN
			UPDATE scheme_edu_UC_details SET 
            Document_Saved_FileName = p_Document_Saved_FileName,
            Document_Original_FileName = p_Document_Original_FileName,
            Document_FileExtention = p_Document_FileExtention,
            UploadComment = p_UploadComment
            WHERE MasterId=p_MasterId;
        END;
	ELSE
		BEGIN
			INSERT INTO scheme_edu_UC_details(MasterId,Document_Saved_FileName,Document_Original_FileName,Document_FileExtention,UploadComment) 
            VALUES(p_MasterId,p_Document_Saved_FileName,p_Document_Original_FileName,p_Document_FileExtention,p_UploadComment);
        END;
	END IF;
    
    IF (p_IsSubmit = 'YES' AND p_NextStatus != '')
    THEN
		BEGIN
			UPDATE scheme_masterdetails SET StatusCode=p_NextStatus WHERE Id = p_MasterId;
        END;
	END IF;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Save_Sgh_Members` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Save_Sgh_Members` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Save_Sgh_Members`(`p_Id` INT, `p_SGHId` INT, `p_MasterId` INT, `p_FirstName` TEXT, `p_LastName` TEXT, `p_FathersName` TEXT, `p_DOB` TEXT, `p_SavedBy` INT)
BEGIN
	IF(p_Id = 0) THEN
		BEGIN
			INSERT INTO scheme_sgh_members(
				`SGHId`,
                `MasterId`,
                `FirstName`,
				`LastName`,
				`FathersName`,
                `DOB`,
				`CreatedBy`,
				`CreatedDate`)
				VALUES(
				p_SGHId,
                p_MasterId,
                p_FirstName,
				p_LastName,
				p_FathersName,
                p_DOB,
				p_SavedBy,
				now()
                );
                SELECT LAST_INSERT_ID();
		END;
	ELSE
		BEGIN
			 UPDATE scheme_sgh_members
				SET
				`SGHId` = p_SGHId,
                `MasterId` = p_MasterId,
                `FirstName` = p_FirstName,
				`LastName` = p_LastName,
				`FathersName` = p_FathersName,
                `DOB` = p_DOB,
				`Updatedby` = p_SavedBy ,
				`UpdatedDate` = now()
				WHERE `Id` = p_Id;
                
                SELECT p_Id;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Utilisation_Certificate_SaveUpdate` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Utilisation_Certificate_SaveUpdate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Utilisation_Certificate_SaveUpdate`(IN `pId` INT, `pSchemeId` INT, `pApplicationId` INT, `pNameAndAddress` TEXT, `pNameOfTrade` VARCHAR(250), `pNodalNumber` TEXT, `pSubsidy` DECIMAL(18,2), `pPromotorContribution` DECIMAL(18,2), `pBankLoan` DECIMAL(18,2), `pTotalAmountReleased` DECIMAL(18,2), `pDateOfLoanSanction` DATETIME, `pDateOfDisbursement` DATETIME, `pDateOfAssetCreated` DATETIME, `pDateOfAssetVerified` DATETIME, `pLoanAccountNumber` VARCHAR(150), `pSavedBy` INT)
BEGIN
	IF(pId = 0) THEN
		BEGIN
			
			INSERT INTO Scheme_Utilisation_Certificate(
            `SchemeId`,`ApplicationId`,`NameAndAddress`,`NameOfTrade`,`NodalNumber`,
            `Subsidy`,`PromotorContribution`,`BankLoan`,`TotalAmountReleased`,`DateOfLoanSanction`,
            `DateOfDisbursement`,`DateOfAssetCreated`,`DateOfAssetVerified`,`LoanAccountNumber`,
            `CreatedBy`,`CreatedDate`)
			VALUES(
            pSchemeId,pApplicationId,pNameAndAddress,pNameOfTrade,pNodalNumber,
            pSubsidy,pPromotorContribution,pBankLoan,pTotalAmountReleased,pDateOfLoanSanction,
            pDateOfDisbursement,pDateOfAssetCreated,pDateOfAssetVerified,pLoanAccountNumber,
            pSavedBy,curdate());
                
			SELECT LAST_INSERT_ID();
		END;
	ELSE
		BEGIN
			
			 UPDATE Scheme_Utilisation_Certificate SET 
             `SchemeId` = pSchemeId, `ApplicationId` = pApplicationId , `NameAndAddress` = pNameAndAddress ,`NameOfTrade` = pNameOfTrade , `NodalNumber` = pNodalNumber , 
             `Subsidy` = pSubsidy, `PromotorContribution` = pPromotorContribution , `BankLoan` = pBankLoan ,`TotalAmountReleased` = pTotalAmountReleased , `DateOfLoanSanction` = pDateOfLoanSanction , 
             `DateOfDisbursement` = pDateOfDisbursement, `DateOfAssetCreated` = pDateOfAssetCreated , `DateOfAssetVerified` = pDateOfAssetVerified ,`LoanAccountNumber` = pLoanAccountNumber, 
             `Updatedby` = pSavedBy , `UpdatedDate` = curdate()
			 WHERE `Id` = pId;
                
			 SELECT pId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Scheme_Utilisation_Certificate_SaveUpdate_Get` */

/*!50003 DROP PROCEDURE IF EXISTS  `Scheme_Utilisation_Certificate_SaveUpdate_Get` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_Utilisation_Certificate_SaveUpdate_Get`(IN `pId` INT, `pApplicationId` INT)
BEGIN
	SELECT 
    `Id`,`SchemeId`,`ApplicationId`,`NameAndAddress`,`NameOfTrade`,`NodalNumber`,
	`Subsidy`,`PromotorContribution`,`BankLoan`,`TotalAmountReleased`,`DateOfLoanSanction`,
	`DateOfDisbursement`,`DateOfAssetCreated`,`DateOfAssetVerified`,`LoanAccountNumber`,
	`CreatedBy`,`CreatedDate`, `Updatedby`, `UpdatedDate`
    FROM Scheme_Utilisation_Certificate WHERE 
    ((pId != 0 AND Id = pId) OR (pId = 0 AND 1 = 1)) AND
    ((pApplicationId != 0 AND ApplicationId = pApplicationId) OR (pApplicationId = 0 AND 1 = 1))
    AND IFNULL(Deletedby,'')='';
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_DeleteSchemeGroup` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_DeleteSchemeGroup` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_DeleteSchemeGroup`(IN `pGroupCode` VARCHAR(100), `pDeletedby` INT, `pDeletedDate` DATETIME)
BEGIN
	
	UPDATE config_scheme_group_master SET Deletedby = pDeletedby, DeletedDate = pDeletedDate WHERE GroupCode = pGroupCode;
    UPDATE config_scheme_detail_master SET Deletedby = pDeletedby, DeletedDate = pDeletedDate WHERE GroupCode = pGroupCode;
    
    set @e = (SELECT ID FROM  infographics WHERE GroupId = (SELECT GroupId FROM config_scheme_group_master WHERE GroupCode = pGroupCode ));
	DELETE FROM infographics WHERE ID IN (
    SELECT Id FROM (
	select in1.Id  from infographics in1
	left join infographics in2 on in2.ParentNodeId = in1.Id
	left join infographics in3 on in3.ParentNodeId = in2.Id
	where in1.Id=@e 
	UNION
	select in2.Id  from infographics in1
	left join infographics in2 on in2.ParentNodeId = in1.Id
	left join infographics in3 on in3.ParentNodeId = in2.Id
	where in1.Id=@e 
	UNION
	select in3.Id  from infographics in1
	left join infographics in2 on in2.ParentNodeId = in1.Id
	left join infographics in3 on in3.ParentNodeId = in2.Id
	where in1.Id=@e ) as T
    );
    
    DELETE FROM  infographics WHERE GroupId = (SELECT GroupId FROM config_scheme_group_master WHERE GroupCode = pGroupCode );
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_DocumentMappingById` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_DocumentMappingById` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_DocumentMappingById`(`pDocumentCategory` INT)
BEGIN
	select DocumentCategory, AcceptedDocument from master_document_mapping where DocumentCategory=pDocumentCategory;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetBankBranchDropdownListbyCode` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetBankBranchDropdownListbyCode` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetBankBranchDropdownListbyCode`(IN `StausCode` TEXT, `ConfigId` INT, `p_Isgeneral` INT, `p_Scheme` INT, `pDistrictId` INT)
BEGIN
	declare val int;
    set val= IFNULL((SELECT ifnull(ID,0) FROM master_configuration_category 
				WHERE ifnull(Deletedby,0)=0 and CategoryCode=StausCode limit 1),0);
                
	SELECT mcdv.Id, 
    CONCAT(Value ,' - ',mcb.IFSC) Value, 
    CONCAT(Value_Ta,'-',(SELECT Value FROM master_configuration_values WHERE Id=mcb.DistrictId),'/',(SELECT Value_Ta FROM master_configuration_values WHERE Id=mcb.DistrictId),'/',mcb.IFSC) as 'Value_Ta'
    FROM master_configuration_dependent_values mcdv 
	inner join master_configuration_bank mcb on mcb.BranchId = mcdv.Id
	WHERE  
	ifnull(Deletedby,0)=0 and  
	CategoryId=val and 
	ConfigurationId=ConfigId and 
	IsGeneral=p_Isgeneral and 
	SchemeId=p_Scheme and
	((pDistrictId != '' AND DistrictId = pDistrictId) OR (pDistrictId = '' AND 1 = 1))
    order by Value ASC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetDependentConfiguration` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetDependentConfiguration` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetDependentConfiguration`(IN `pId` INT, `pCategoryId` INT, `pSchemeId` INT, `pConfigurationId` INT)
BEGIN
	IF ((SELECT IsDependent FROM master_configuration_category WHERE Id = pCategoryId LIMIT 1) = 1) THEN
    BEGIN
		SELECT Id, CategoryId, ConfigurationId, IsGeneral, SchemeId, Value, Value_Ta, CreatedBy, CreatedDate, Updatedby, UpdatedDate, Deletedby, DeletedDate, Code 
		FROM master_configuration_dependent_values  mcdv
		WHERE 
        (CASE 
			WHEN ((select IsChild from master_configuration_category where Id = (select ParentId from master_configuration_category where Id = mcdv.CategoryId LIMIT 1) limit 1) = 1) THEN
				(select Count(*) from master_configuration_dependent_values where Id = mcdv.ConfigurationId AND Ifnull(Deletedby, 0)=0)
			WHEN ((select IsChild from master_configuration_category where Id = (select ParentId from master_configuration_category where Id = mcdv.CategoryId LIMIT 1) limit 1) = 0) THEN
				(select Count(*) from master_configuration_values where Id = mcdv.ConfigurationId AND Ifnull(Deletedby, 0)=0)
			ELSE 0 END
        ) > 0 AND 
        -- (select Count(*) from master_configuration_dependent_values where Id = mcdv.ConfigurationId AND Ifnull(Deletedby, 0)=0) > 0 AND
		((pId > 0 AND mcdv.Id = pId) OR (pId = 0 AND 1 = 1)) AND
		((pCategoryId > 0 AND mcdv.CategoryId = pCategoryId) OR (pCategoryId = 0 AND 1 = 1)) AND
		((pSchemeId != 0 AND mcdv.SchemeId = pSchemeId) OR (pSchemeId = 0 AND 1 = 1)) AND
		((pConfigurationId > 0 AND mcdv.ConfigurationId = pConfigurationId) OR (pConfigurationId = 0 AND 1 = 1)) AND
		Ifnull(mcdv.Deletedby, 0)=0;
    END;
    ELSE 
    BEGIN
		SELECT Id, CategoryId, ConfigurationId, IsGeneral, SchemeId, Value, Value_Ta, CreatedBy, CreatedDate, Updatedby, UpdatedDate, Deletedby, DeletedDate, Code 
		FROM master_configuration_dependent_values  mcdv
		WHERE 
         (CASE 
			WHEN ((select IsChild from master_configuration_category where Id = (select ParentId from master_configuration_category where Id = mcdv.CategoryId LIMIT 1) limit 1) = 1) THEN
				(select Count(*) from master_configuration_dependent_values where Id = mcdv.ConfigurationId AND Ifnull(Deletedby, 0)=0)
			WHEN ((select IsChild from master_configuration_category where Id = (select ParentId from master_configuration_category where Id = mcdv.CategoryId LIMIT 1) limit 1) = 0) THEN
				(select Count(*) from master_configuration_values where Id = mcdv.ConfigurationId AND Ifnull(Deletedby, 0)=0)
			ELSE 0 END
        ) > 0 AND 
        -- (select Count(*) from master_configuration_values where Id = mcdv.ConfigurationId AND Ifnull(Deletedby, 0)=0) > 0 AND
		((pId > 0 AND mcdv.Id = pId) OR (pId = 0 AND 1 = 1)) AND
		((pCategoryId > 0 AND mcdv.CategoryId = pCategoryId) OR (pCategoryId = 0 AND 1 = 1)) AND
		((pSchemeId != 0 AND mcdv.SchemeId = pSchemeId) OR (pSchemeId = 0 AND 1 = 1)) AND
		((pConfigurationId > 0 AND mcdv.ConfigurationId = pConfigurationId) OR (pConfigurationId = 0 AND 1 = 1)) AND
		Ifnull(mcdv.Deletedby, 0)=0;
    END;
    END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetDocumentById` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetDocumentById` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetDocumentById`(`p_Id` INT)
BEGIN
	SELECT Id,SchemeId,DocumentGroup,DocumentCategory,IsRequired FROM Master_Configuration_Document where ifnull(Deletedby,0)=0 and  id=p_Id;
    SELECT Id,SchemeName,SchemeName_Ta,SchemeCode FROM config_schememaster ;
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
    INNER JOIN master_configuration_category CC ON CC.ID=CV.CategoryId where ifnull(CV.Deletedby,0)=0 and CC.CategoryCode='DOCS' and IsGeneral=1;    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetDocumentListBySchemeId` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetDocumentListBySchemeId` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetDocumentListBySchemeId`(`p_SchemeID` INT)
BEGIN
	SELECT md.Id,md.SchemeId,DocumentGroup,DocumentCategory,Value,Value_Ta,IsRequired FROM Master_Configuration_Document md
    inner join master_configuration_values mv on mv.Id= md.DocumentCategory where ifnull(md.Deletedby,0)=0 and md.SchemeId=p_SchemeID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetDocumentMappingById` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetDocumentMappingById` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetDocumentMappingById`(`p_DocumentCategory` INT)
BEGIN
	select DocumentCategory,AcceptedDocument from master_document_mapping where DocumentCategory=p_DocumentCategory;    
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'DOCS' and IsGeneral = 1;
    
	SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'ACCDOCS' and IsGeneral = 1;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetDropdownListbyCode` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetDropdownListbyCode` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetDropdownListbyCode`(IN `StausCode` TEXT, IN `ConfigId` INT, IN `p_Isgeneral` INT, IN `p_Scheme` INT)
BEGIN
	declare val int; declare pIsDependent int;
    set val= IFNULL((SELECT ifnull(ID,0) FROM master_configuration_category 
				WHERE ifnull(Deletedby,0)=0 and CategoryCode=StausCode limit 1),0);
   set pIsDependent= (SELECT ifnull(IsChild,0) FROM master_configuration_category 
				WHERE ifnull(Deletedby,0)=0 and CategoryCode= StausCode limit 1);
	IF(StausCode='STATUS')
    THEN 
    begin
		SELECT  Id,StatusName Value,StatusNameTa Value_Ta  FROM config_statusmaster csm
        INNER JOIN config_SchemeStatusMapping cssm ON cssm.StatusId = csm.Id
        WHERE cssm.SchemeId=p_Scheme  order by Value ASC;
	end;
	else if(pIsDependent=0)
    then 		
    begin
		SELECT Id,Value,Value_Ta  FROM master_configuration_values 
        WHERE  ifnull(Deletedby,0)=0 and  CategoryId=val 
        and IsGeneral=p_Isgeneral 
        and SchemeId=p_Scheme  order by Value ASC;   
	end; 
	else if(pIsDependent=1)
    then 
    begin
		SELECT Id,Value,Value_Ta  FROM master_configuration_dependent_values 
        WHERE  ifnull(Deletedby,0)=0 and  CategoryId=val and ConfigurationId=ConfigId   
        and IsGeneral=p_Isgeneral 
        and SchemeId=p_Scheme order by Value ASC;    
	end;
    END if;   
    END if;
    END if;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetEligibilityCriteria` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetEligibilityCriteria` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetEligibilityCriteria`(IN `p_Id` INT)
BEGIN
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'COMMUNITY' and IsGeneral = 1;
    
	SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'RELIGION' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'GENDER' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'DISTRICT' and IsGeneral = 1;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetPaymentProcessDetail` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetPaymentProcessDetail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetPaymentProcessDetail`(`pSchemeId` INT, `pUserRoleId` INT)
BEGIN
	SELECT 
    MS.IsAutoKickOffLoan,
    MS.LoanStartsStatus AS 'StatusId',
    SM.StatusCode,
    (SELECT CanMakePayment FROM master_roleprivileages WHERE RoleId=pUserRoleId AND SchemeId=pSchemeId AND StatusId=MS.LoanStartsStatus LIMIT 1) AS 'CanMakePayment'
    FROM master_schemeconfiguration MS
    INNER JOIN config_statusmaster SM ON SM.Id = MS.LoanStartsStatus
    WHERE SchemeId=pSchemeId;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetPrivilegeByUser` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetPrivilegeByUser` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetPrivilegeByUser`(IN `p_UserId` INT)
BEGIN
	DECLARE RoleId_x INT;
	SET RoleId_x = (SELECT RoleId FROM account_userdetails WHERE Id = p_UserId LIMIT 1);
	
    SELECT 
    mrp.Id, mrp.RoleId, mrp.CanCreate, mrp.CanUpdate, mrp.CanView, mrp.CanDelete, 
    mrp.CanApprove, mrp.CanGetMail, mrp.CanGetSMS, mrp.CanMakePayment, mrp.CanReturn, mrp.StatusId, mrp.SchemeId,
    
    mrp.CanViewForm3, mrp.CanEditForm3, mrp.CanViewUtilisationCertificate, mrp.CanEditUtilisationCertificate,
    
    csm.StatusName, csm.StatusNameTa, csm.StatusCode,
    
    mr.RoleName, mr.RoleNameTa, mr.RoleCode,
    
    cscm.SchemeName, cscm.SchemeName_Ta, cscm.SchemeCode,
    
    csmm.SortOrder
    
    FROM master_roleprivileages mrp
    INNER JOIN config_statusmaster csm ON csm.Id = mrp.StatusId
    INNER JOIN master_role mr ON mr.Id = mrp.RoleId
    INNER JOIN config_schememaster cscm ON cscm.Id = mrp.SchemeId
    LEFT JOIN config_schemestatusmapping csmm ON csmm.StatusId=mrp.StatusId AND csmm.SchemeId=mrp.SchemeId
    WHERE mrp.RoleId=RoleId_x;
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetSchemeConfigurationById` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetSchemeConfigurationById` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetSchemeConfigurationById`(IN `p_Id` INT)
BEGIN
	SELECT ms.Id,ms.SchemeId,IsAlreadyAvailed,RefNo,IsSanitaryWorkerScheme,MinimumAge,MaximumAge,MinimumNoOfMembers,MaximumNoOfMembers,
    FinancialYearFrom,FinancialYearTo ,OverAllLimit,YearlyLimit,SubsidyLimit,Casteids,Relgionids,Genderids,Districtids,
    cs.SchemeCode,  cs.SchemeName, cs.SchemeName_Ta,SubsidyPerScheme,IsAutoKickOffLoan,LoanStartsStatus,
    (SELECT GroupCode FROM config_scheme_detail_master WHERE SchemeCode=(SELECT SchemeCode FROM config_schememaster WHERE Id=ms.SchemeId LIMIT 1) LIMIT 1) as GroupCode,
	(SELECT GroupName FROM config_scheme_group_master WHERE GroupCode = (SELECT GroupCode FROM config_scheme_detail_master WHERE SchemeCode=(SELECT SchemeCode FROM config_schememaster WHERE Id=ms.SchemeId LIMIT 1) LIMIT 1) LIMIT 1) as GroupName
	from master_schemeconfiguration ms
	inner join config_schememaster cs on cs.Id = ms.SchemeId where  ms.SchemeId=p_Id;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'COMMUNITY' and IsGeneral = 1;
    
	SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'RELIGION' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'GENDER' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'DISTRICT' and IsGeneral = 1;
    
    SELECT D.Id,D.SchemeId,`Limit`,DistrictID, Value,Value_Ta FROM master_schemedistrictwiselimit D
    LEFT JOIN master_configuration_values CV ON CV.ID = D.DistrictID 
    WHERE d.SchemeId=p_Id ORDER By Value ASC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetSchemeDetails` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetSchemeDetails` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetSchemeDetails`(IN `pSchemeDetailId` INT)
BEGIN
	IF(pSchemeDetailId = 0) THEN
		BEGIN
			SELECT SchemeDetailId, GroupCode, SchemeCode, KeyFeature, AmountAvail, Subsidy, Interest, PaybackPeriod,
            (select Id from config_schememaster where SchemeCode=tm.SchemeCode limit 1) as SchemeId,
            (select SchemeName from config_schememaster where SchemeCode=tm.SchemeCode limit 1) as SchemeName,
            (select SchemeName_Ta from config_schememaster where SchemeCode=tm.SchemeCode limit 1) as SchemeName_Ta
            FROM config_scheme_detail_master tm WHERE Ifnull(Deletedby, 0)=0;
		END;
	ELSE
		BEGIN
			SELECT SchemeDetailId, GroupCode, SchemeCode, KeyFeature, AmountAvail, Subsidy, Interest, PaybackPeriod,
            (select Id from config_schememaster where SchemeCode=tm.SchemeCode limit 1) as SchemeId,
             (select SchemeName from config_schememaster where SchemeCode=tm.SchemeCode limit 1) as SchemeName,
            (select SchemeName_Ta from config_schememaster where SchemeCode=tm.SchemeCode limit 1) as SchemeName_Ta
            FROM config_scheme_detail_master tm WHERE SchemeDetailId=pSchemeDetailId AND Ifnull(Deletedby, 0)=0;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetSchemeList` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetSchemeList` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetSchemeList`()
BEGIN
	SELECT SchemeName, SchemeName_Ta, SchemeCode, ID FROM config_schememaster;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_GetStatusListBySchemeId` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_GetStatusListBySchemeId` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_GetStatusListBySchemeId`(IN `p_Scheme` INT)
BEGIN
	SELECT  csm.Id, StatusName, StatusNameTa, StatusCode, cssm.SchemeId, cssm.SortOrder, CreatedBy, CreatedDate, Updatedby, UpdatedDate FROM config_statusmaster csm
        INNER JOIN config_SchemeStatusMapping cssm ON cssm.StatusId = csm.Id
        WHERE cssm.SchemeId=p_Scheme;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_HelpDocumentConfig_Delete` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_HelpDocumentConfig_Delete` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_HelpDocumentConfig_Delete`(IN `pId` INT)
BEGIN
	IF EXISTS(SELECT 1 FROM config_help_document WHERE Id = pId) THEN
		BEGIN
			DELETE FROM config_help_document WHERE Id = pId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_HelpDocumentConfig_Get` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_HelpDocumentConfig_Get` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_HelpDocumentConfig_Get`(IN `pId` INT, `pDocType` VARCHAR(100), `pDocTypeId` INT, `pDocName` VARCHAR(450), `pFileType` VARCHAR(100), `pOriginalFileName` VARCHAR(450), `pSavedFileName` VARCHAR(450), `pSavedLocation` VARCHAR(450), `pDocMainType` VARCHAR(450))
BEGIN
	SELECT Id, DocType, DocTypeId, DocMainType, FileType, DocName, OriginalFileName, SavedFileName, SavedLocation, CreatedBy, CreatedDate, Updatedby, UpdatedDate
	FROM config_help_document
	WHERE
	((pId > 0 AND Id = pId) OR (pId = 0 AND 1 = 1)) AND
	((pDocType != '' AND DocType = pDocType) OR (pDocType = '' AND 1 = 1)) AND
    ((pDocMainType != '' AND DocMainType = pDocMainType) OR (pDocMainType = '' AND 1 = 1)) AND
	((pDocTypeId > 0 AND DocTypeId = pDocTypeId) OR (pDocTypeId = 0 AND 1 = 1)) AND
	((pDocName != '' AND DocName = pDocName) OR (pDocName = '' AND 1 = 1)) AND
    ((pFileType != '' AND FileType = pFileType) OR (pFileType = '' AND 1 = 1)) AND
    ((pOriginalFileName != '' AND OriginalFileName = pOriginalFileName) OR (pOriginalFileName = '' AND 1 = 1)) AND
    ((pSavedFileName != '' AND SavedFileName = pSavedFileName) OR (pSavedFileName = '' AND 1 = 1)) AND
    ((pSavedLocation != '' AND SavedLocation = pSavedLocation) OR (pSavedLocation = '' AND 1 = 1));
    
    SELECT Id, SchemeName, SchemeCode FROM config_schememaster;
    
    SELECT Id, RoleName, RoleCode FROM master_role;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_HelpDocumentConfig_Save` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_HelpDocumentConfig_Save` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_HelpDocumentConfig_Save`(IN `pId` INT, `pDocType` VARCHAR(100), `pDocTypeId` INT, `pDocName` VARCHAR(450), `pFileType` VARCHAR(100), `pOriginalFileName` VARCHAR(450), `pSavedFileName` VARCHAR(450), `pSavedLocation` VARCHAR(450), `pDocMainType` VARCHAR(450), `pSavedBy` VARCHAR(50), `pSavedDate` DATETIME)
BEGIN
	IF NOT EXISTS(SELECT 1 FROM config_help_document WHERE Id = pId) THEN
		BEGIN
			INSERT INTO config_help_document(Id, DocType, DocTypeId, DocMainType, 
            FileType, DocName, OriginalFileName, SavedFileName, SavedLocation, CreatedBy, CreatedDate)
			VALUES(pId, pDocType, pDocTypeId, pDocMainType,
            pFileType, pDocName, pOriginalFileName, pSavedFileName, pSavedLocation,
            pSavedBy, pSavedDate);
			
			SELECT pId;
		END;
	ELSE
		BEGIN
			UPDATE config_help_document SET DocType = pDocType, DocTypeId = pDocTypeId, DocMainType = pDocMainType,
			FileType = pFileType, DocName = pDocName, OriginalFileName = pOriginalFileName, SavedFileName = pSavedFileName,
			SavedLocation = pSavedLocation, Updatedby = pSavedBy, UpdatedDate = pSavedDate WHERE Id = pId;
			
			SELECT pId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_PrivilegeSave` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_PrivilegeSave` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_PrivilegeSave`(`pId` INT, `pSchemeId` INT, `pStatusId` INT, `pRoleId` INT, `pCanCreate` BIT, `pCanUpdate` BIT, `pCanView` BIT, `pCanDelete` BIT, `pCanApprove` BIT, `pSavedBy` INT, `pSavedDate` DATETIME, `pCanGetMail` BIT, `pCanGetSMS` BIT, `pCanMakePayment` BIT, `pCanReturn` BIT, `pCanViewForm3` BIT, `pCanEditForm3` BIT, `pCanViewUtilisationCertificate` BIT, `pCanEditUtilisationCertificate` BIT)
BEGIN
	IF(pId > 0)
    THEN
		BEGIN
			UPDATE `master_roleprivileages`
			SET
			`SchemeId` = pSchemeId,
            `StatusId` = pStatusId,
            `RoleId` = pRoleId,
			`CanCreate` = pCanCreate,
			`CanUpdate` = pCanUpdate,
			`CanView` = pCanView,
			`CanDelete` = pCanDelete,
            `CanApprove` = pCanApprove,
			`Updatedby` = pSavedBy,
			`UpdatedDate` = pSavedDate,
            `CanGetMail` = pCanGetMail,
            `CanGetSMS` = pCanGetSMS,
            `CanMakePayment` = pCanMakePayment,
            `CanReturn` = pCanReturn,
            `CanViewForm3` = pCanViewForm3,
            `CanEditForm3` = pCanEditForm3,
            `CanViewUtilisationCertificate` = pCanViewUtilisationCertificate,
            `CanEditUtilisationCertificate` = pCanEditUtilisationCertificate
			WHERE `Id` = pId;
            
			SELECT pId;
		END;
	ELSE
		BEGIN
			INSERT INTO `master_roleprivileages`
			(`SchemeId`,
            `StatusId`,
            `RoleId`,
			`CanCreate`,
			`CanUpdate`,
			`CanView`,
			`CanDelete`,
			`CanApprove`,
			`CreatedBy`,
			`CreatedDate`,
            `CanGetMail`,
            `CanGetSMS`,
            `CanMakePayment`,
            `CanReturn`, `CanViewForm3`, `CanEditForm3`, `CanViewUtilisationCertificate`, `CanEditUtilisationCertificate`)
			VALUES
			(pSchemeId,
            pStatusId,
            pRoleId,
			pCanCreate,
			pCanUpdate,
			pCanView,
			pCanDelete,
            pCanApprove,
			pSavedBy,
			pSavedDate,
            pCanGetMail,
            pCanGetSMS,
            pCanMakePayment,
            pCanReturn, pCanViewForm3, pCanEditForm3, pCanViewUtilisationCertificate, pCanEditUtilisationCertificate );
			SELECT LAST_INSERT_ID();
		END;
	end if;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_SaveBankConfiguration` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_SaveBankConfiguration` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_SaveBankConfiguration`(IN `pId` INT, `pBankId` INT, `pBranchId` VARCHAR(200), `pIFSC` VARCHAR(200), `pDistrictId` INT, `pAddress` TEXT, `pAddressTa` TEXT, `pemail` TEXT, `pSavedBy` INT)
BEGIN
	DELETE FROM master_configuration_bank WHERE BankId NOT IN(
		SELECT cv.Id FROM master_configuration_values  CV
		INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'BANK' and IsGeneral = 1
    ) AND BranchId NOT IN(
		SELECT cv.Id FROM master_configuration_dependent_values  CV
		INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'BRANCH' and IsGeneral = 1
    );
	IF(pId = 0) THEN
		BEGIN
			INSERT INTO master_configuration_bank(
				`BankId`,
				`BranchId`,
                `IFSC`,
                `DistrictId`,
				`Address`,
				`AddressTa`,
                `email`,
				`CreatedBy`,
				`CreatedDate`)
				VALUES(
				pBankId,
				pBranchId,
                pIFSC,
                pDistrictId,
				pAddress,
				pAddressTa,
                pemail,
				pSavedBy,
				curdate()
                );
                SELECT LAST_INSERT_ID();
		END;
	ELSE
		BEGIN
			 UPDATE master_configuration_bank
				SET
				`BankId` = pBankId,
				`BranchId` = pBranchId ,
                `IFSC` = pIFSC ,
                `DistrictId` = pDistrictId,
				`Address` = pAddress ,
				`AddressTa` = pAddressTa ,
                `email` = pemail,
				`Updatedby` = pSavedBy ,
				`UpdatedDate` = curdate()
				WHERE `Id` = pId;
                
                SELECT pId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_SaveDistrictLimit` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_SaveDistrictLimit` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_SaveDistrictLimit`(`pId` INT, `pSchemeId` INT, `pLimit` DECIMAL, `pDistrictID` INT, `pCreatedBy` INT, `pCreatedDate` DATETIME)
BEGIN
declare val int;
    set val= IFNULL((SELECT ifnull(ID,0) FROM master_schemedistrictwiselimit 
				WHERE ifnull(Deletedby,0)=0 and SchemeId=pSchemeId  and DistrictID=pDistrictID ),0);
	IF(val>0)
    THEN
		UPDATE `master_schemedistrictwiselimit`
						SET
						`Limit` = pLimit,
						`Updatedby` = pCreatedBy,
						`UpdatedDate` = pCreatedDate
						WHERE `Id` =val;
			SELECT val;
    BEGIN
    END;
	ELSE
			INSERT INTO `master_schemedistrictwiselimit`
					(
					`SchemeId`,
					`Limit`,
					`DistrictID`,
					`CreatedBy`,
					`CreatedDate`)
					VALUES
					(
					pSchemeId,
					pLimit,
					pDistrictID,
					pCreatedBy,
					pCreatedDate);
			SELECT LAST_INSERT_ID();
	end if;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_SaveDocumentConfiguration` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_SaveDocumentConfiguration` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_SaveDocumentConfiguration`(IN `pId` INT, `pDocumentGroup` VARCHAR(200), `pDocumentCategory` INT, `pIsRequired` INT, `pSchemeId` INT, `pSavedBy` INT, `pSavedDate` DATETIME)
BEGIN
	declare val int;
    set val= IFNULL((SELECT ifnull(ID,0) FROM master_configuration_document 
				WHERE ifnull(Deletedby,0)=0 and SchemeId=pSchemeId and DocumentGroup=pDocumentGroup AND DocumentCategory=pDocumentCategory AND ID!=pId limit 1),0);
	IF(val>0)
    THEN
    BEGIN
		SELECT -2;
    END;
    ELSE IF(pId = 0) THEN
		BEGIN
			INSERT INTO `master_configuration_document`
				(
				`SchemeId`,
				`DocumentGroup`,
				`DocumentCategory`,
				`IsRequired`,
				`CreatedBy`,
				`CreatedDate`)
				VALUES
				(pSchemeId,pDocumentGroup,pDocumentCategory,pIsRequired,pSavedBy,pSavedDate);
			SELECT LAST_INSERT_ID();
			
		END;	
	ELSE
		BEGIN
			
			 UPDATE master_configuration_document
				SET
				`SchemeId` = pSchemeId,
				`DocumentGroup` = pDocumentGroup ,
                `DocumentCategory` = pDocumentCategory ,
				`IsRequired` = pIsRequired ,
				`Updatedby` = pSavedBy ,
				`UpdatedDate` = pSavedDate
				WHERE `Id` = pId;
                
			SELECT pId;
			
		END;
	END IF;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_SaveSchemeConfiguration` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_SaveSchemeConfiguration` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_SaveSchemeConfiguration`(`pId` INT, `pSchemeId` INT, `pIsAlreadyAvailed` TEXT, `pRefNo` TEXT, `pIsSanitaryWorkerScheme` TEXT, `pMinimumAge` INT, `pMaximumAge` INT, `pMinimumNoOfMembers` INT, `pMaximumNoOfMembers` INT, `pFinancialYearFrom` DATETIME, `pFinancialYearTo` DATETIME, `pOverAllLimit` DECIMAL(18,2), `pYearlyLimit` DECIMAL(18,2), `pSubsidyLimit` DECIMAL(18,2), `pSubsidyPerScheme` DECIMAL(18,2), `pCasteids` TEXT, `pRelgionids` TEXT, `pGenderids` TEXT, `pDistrictids` TEXT, `pSavedBy` INT, `pSavedDate` DATETIME, `pIsAutoKickOffLoan` BIT, `pLoanStartsStatus` INT)
BEGIN
	declare val int;
    set val= IFNULL((SELECT ifnull(ID,0) FROM master_schemeconfiguration 
				WHERE ifnull(Deletedby,0)=0 and SchemeId=pSchemeId ),0);
	IF(val>0)
    THEN
		UPDATE  `master_schemeconfiguration`
				SET
				`SchemeId` = pSchemeId,
				`IsAlreadyAvailed` = pIsAlreadyAvailed,
				`RefNo` = pRefNo,
				`IsSanitaryWorkerScheme` = pIsSanitaryWorkerScheme,
				`MinimumAge` = pMinimumAge,
				`MaximumAge` = pMaximumAge,
				`MinimumNoOfMembers` = pMinimumNoOfMembers,
				`MaximumNoOfMembers` = pMaximumNoOfMembers,
				`FinancialYearFrom` = pFinancialYearFrom,
				`FinancialYearTo` = pFinancialYearTo,
				`OverAllLimit` = pOverAllLimit,
				`YearlyLimit` = pYearlyLimit,
				`SubsidyLimit` = pSubsidyLimit,
                Casteids = pCasteids,
                Relgionids=pRelgionids,
                Genderids=pGenderids,
                Districtids=pDistrictids,
                SubsidyPerScheme=pSubsidyPerScheme,
				`Updatedby` = pSavedBy,
				`UpdatedDate` = pSavedDate,
                IsAutoKickOffLoan =pIsAutoKickOffLoan,
                LoanStartsStatus=pLoanStartsStatus
				WHERE `Id` = val;
			SELECT val;
    BEGIN
    END;
	ELSE
			INSERT INTO  `master_schemeconfiguration`
			(`SchemeId`,
			`IsAlreadyAvailed`,
			`RefNo`,
			`IsSanitaryWorkerScheme`,
			`MinimumAge`,
			`MaximumAge`,
			`MinimumNoOfMembers`,
			`MaximumNoOfMembers`,
			`FinancialYearFrom`,
			`FinancialYearTo`,
			`OverAllLimit`,
			`YearlyLimit`,
			`SubsidyLimit`,
                Casteids,
                Relgionids,
                Genderids,
                Districtids,
                SubsidyPerScheme,
			`CreatedBy`,
			`CreatedDate`,IsAutoKickOffLoan,LoanStartsStatus)
			VALUES
			(
			pSchemeId,
			pIsAlreadyAvailed,
			pRefNo,
			pIsSanitaryWorkerScheme,
			pMinimumAge,
			pMaximumAge,
			pMinimumNoOfMembers,
			pMaximumNoOfMembers,
			pFinancialYearFrom,
			pFinancialYearTo,
			pOverAllLimit,
			pOverAllLimit,
			pSubsidyLimit,
               pCasteids,
                pRelgionids,
                pGenderids,
                pDistrictids,
                pSubsidyPerScheme,
			pSavedBy,
			pSavedDate,
            pIsAutoKickOffLoan,pLoanStartsStatus
            );
			SELECT LAST_INSERT_ID();
	end if;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_SaveValueChange` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_SaveValueChange` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_SaveValueChange`(`p_Id` INT, `p_IsDependent` INT, `p_Value` VARCHAR(256), `p_ValueTa` VARCHAR(256), `p_Type` TEXT)
BEGIN
if(p_Type='SCHEME') THEN
BEGIN
	update config_schememaster set `SchemeName`= p_Value , `SchemeName_Ta`= p_ValueTa where  Id= p_Id;
SELECT 2;
END;
 ELSE if(p_IsDependent=0)
    then
		update config_statusmaster set `StatusName`= p_Value , `StatusNameTa`= p_ValueTa where  Id= p_Id;
SELECT 2;
    else
		update master_configuration_dependent_values set `Value`=p_Value , `Value_Ta`= p_ValueTa where  Id= p_Id;
SELECT 3;
    end if;
    end if;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_SchemeDetailsSaveUpdate` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_SchemeDetailsSaveUpdate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_SchemeDetailsSaveUpdate`(IN `pSchemeDetailId` INT, `pGroupCode` VARCHAR(100), `pSchemeCode` VARCHAR(350), `pKeyFeature` VARCHAR(350), `pAmountAvail` VARCHAR(350), `pSubsidy` VARCHAR(350), `pInterest` VARCHAR(350), `pPaybackPeriod` VARCHAR(350), `pCreatedBy` INT, `pCreatedDate` DATETIME)
BEGIN
	IF(pSchemeDetailId = 0) THEN
		BEGIN
			
			INSERT INTO config_scheme_detail_master(
				`GroupCode`,
				`SchemeCode`,
                `KeyFeature`,
				`AmountAvail`,
				`Subsidy`,
				`Interest`,
                `PaybackPeriod`,
                `CreatedBy`,
                `CreatedDate`)
				VALUES(
				pGroupCode,
				pSchemeCode,
                pKeyFeature,
                pAmountAvail,
                pSubsidy,
                pInterest,
                pPaybackPeriod,
                pCreatedBy,
                pCreatedDate
                );
                
                SELECT LAST_INSERT_ID();
		END;
	ELSE
		BEGIN
			
			 UPDATE config_scheme_detail_master
				SET
				`GroupCode` = pGroupCode,
				`SchemeCode` = pSchemeCode,
                `KeyFeature` = pKeyFeature,
                `AmountAvail` = pAmountAvail,
                `Subsidy` = pSubsidy,
                `Interest` = pInterest,
                `PaybackPeriod` = pPaybackPeriod,
                `Updatedby` = pCreatedBy,
                `UpdatedDate` = pCreatedDate
				WHERE `SchemeDetailId` = pSchemeDetailId;
                
                SELECT pSchemeDetailId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_SchemeGroupGet` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_SchemeGroupGet` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_SchemeGroupGet`(IN `pGroupId` INT)
BEGIN
	IF(pGroupId = 0) THEN
BEGIN
			SELECT GroupId, GroupCode, GroupName, GroupNameTamil, IconName, Detail, DetailTamil, Benefit, BenefitTamil, Eligibility, EligibilityTamil, Documents, DocumentsTamil FROM config_scheme_group_master WHERE Ifnull(Deletedby, 0)=0;
		END;
	ELSE
		BEGIN
			SELECT GroupId, GroupCode, GroupName, GroupNameTamil, IconName, Detail, DetailTamil,
            Benefit, BenefitTamil, Eligibility, EligibilityTamil, Documents, DocumentsTamil
			FROM config_scheme_group_master WHERE GroupId=pGroupId AND Ifnull(Deletedby, 0)=0;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Settings_SchemeGroupSaveUpdate` */

/*!50003 DROP PROCEDURE IF EXISTS  `Settings_SchemeGroupSaveUpdate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Settings_SchemeGroupSaveUpdate`(IN `pGroupId` INT, `pGroupCode` VARCHAR(100), `pGroupName` VARCHAR(350), `pGroupNameTamil` VARCHAR(350), `pIconName` VARCHAR(350), `pCreatedBy` INT, `pCreatedDate` DATETIME, `pDetail` TEXT, `pDetailTamil` TEXT, IN `pBenefit` TEXT, IN `pBenefitTamil` TEXT, IN `pEligibility` TEXT, IN `pEligibilityTamil` TEXT, IN `pDocuments` TEXT, IN `pDocumentsTamil` TEXT)
BEGIN
	IF(pGroupId = 0) THEN
		BEGIN
			
			INSERT INTO config_scheme_group_master(
				`GroupCode`,
				`GroupName`,
                `GroupNameTamil`,
                `IconName`,
                `CreatedBy`,
                `CreatedDate`,
                `Detail`,
            	`DetailTamil`,
                `Benefit`,
                `BenefitTamil`,
                `Eligibility`,
                `EligibilityTamil`,
                `Documents`,
                `DocumentsTamil`)
				VALUES(
				pGroupCode,
				pGroupName,
                pGroupNameTamil,
                pIconName,
                pCreatedBy,
                pCreatedDate,
                pDetail,
                pDetailTamil,
                pBenefit,
                pBenefitTamil,
                pEligibility,
                pEligibilityTamil,
                pDocuments,
                pDocumentsTamil
                );
                SET pGroupId =  LAST_INSERT_ID();
                
				INSERT INTO Infographics(NodeName,IsFromGroup,GroupId,CreatedBy,CreatedDate) 
				VALUES(pGroupName,true,pGroupId,pCreatedBy,pCreatedDate);
                
                SELECT pGroupId;
		END;
	ELSE
		BEGIN
			
			 UPDATE config_scheme_group_master
				SET
				`GroupCode` = pGroupCode,
				`GroupName` = pGroupName,
                `GroupNameTamil` = pGroupNameTamil,
                `IconName` = pIconName,
                `Updatedby` = pCreatedBy,
                `UpdatedDate` = pCreatedDate,
                `Detail` = pDetail,
                `DetailTamil` = pDetailTamil,
                `Benefit` = pBenefit,                   
				`BenefitTamil` = pBenefitTamil,
				`Eligibility` = pEligibility,
				`EligibilityTamil` = pEligibilityTamil,
				`Documents` = pDocuments,
				`DocumentsTamil` = pDocumentsTamil
				WHERE `GroupId` = pGroupId;
                
				 UPDATE Infographics SET NodeName=pGroupName,
				UpdatedBy =pCreatedBy ,UpdatedDate= pCreatedDate
 				WHERE GroupId = pGroupId;
                
                SELECT pGroupId;
		END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Status_GetLast` */

/*!50003 DROP PROCEDURE IF EXISTS  `Status_GetLast` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Status_GetLast`(`pSchemeId` INT, `IsChild` INT)
BEGIN
	IF (IsChild = 1)
    THEN
		BEGIN
			SELECT csm.Id, csm.StatusName, csm.StatusNameTa, csm.StatusCode, cssm.SortOrder, 1 AS IsLast, 0 AS IsFirst  
            FROM config_schemestatusmapping cssm 
			INNER JOIN config_statusmaster csm ON csm.Id = cssm.StatusId
			WHERE 
			cssm.SchemeId = pSchemeId AND
            cssm.IsChildStatus = 1 ORDER BY SortOrder;
        END;
	ELSE
		BEGIN
			SELECT csm.Id, csm.StatusName, csm.StatusNameTa, csm.StatusCode, cssm.SortOrder, 1 AS IsLast, 0 AS IsFirst  
            FROM config_schemestatusmapping cssm 
			INNER JOIN config_statusmaster csm ON csm.Id = cssm.StatusId
			WHERE 
			cssm.SchemeId = pSchemeId ORDER BY SortOrder;
        END;
	END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Status_GetNext` */

/*!50003 DROP PROCEDURE IF EXISTS  `Status_GetNext` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Status_GetNext`(IN `pStatusCode` TEXT, `pSchemeId` INT, `pIsChildStatus` BIT)
BEGIN
	
    DECLARE StatusId_x INT;
    DECLARE OrderId_x INT;
    DECLARE LastOrderId_x INT;
    DECLARE NextOrderId_x INT;
    
    IF (pIsChildStatus=1)
    THEN
		BEGIN
			SET StatusId_x = (SELECT Id FROM config_statusmaster WHERE StatusCode = pStatusCode LIMIT 1);
			SET LastOrderId_x = IFNULL((SELECT MAX(SortOrder) FROM config_schemestatusmapping WHERE SchemeId = pSchemeId AND IsChildStatus=pIsChildStatus), 0);
			SET OrderId_x = IFNULL((SELECT SortOrder FROM config_schemestatusmapping WHERE StatusId = StatusId_x AND SchemeId = pSchemeId LIMIT 1), 0);
			-- SET NextOrderId_x = OrderId_x + 1;
			SET NextOrderId_x = IFNULL((SELECT MIN(SortOrder) FROM config_schemestatusmapping WHERE SchemeId = pSchemeId AND SortOrder > OrderId_x AND IsChildStatus=pIsChildStatus), 0);
        END;
	ELSE
		BEGIN
			SET StatusId_x = (SELECT Id FROM config_statusmaster WHERE StatusCode = pStatusCode LIMIT 1);
			SET LastOrderId_x = IFNULL((SELECT MAX(SortOrder) FROM config_schemestatusmapping WHERE SchemeId = pSchemeId), 0);
			SET OrderId_x = IFNULL((SELECT SortOrder FROM config_schemestatusmapping WHERE StatusId = StatusId_x AND SchemeId = pSchemeId LIMIT 1), 0);
			-- SET NextOrderId_x = OrderId_x + 1;
			SET NextOrderId_x = IFNULL((SELECT MIN(SortOrder) FROM config_schemestatusmapping WHERE SchemeId = pSchemeId AND SortOrder > OrderId_x), 0);
        END;
	END IF;
	
    IF (pStatusCode = "") THEN
    BEGIN
		SELECT csm.Id, csm.StatusName, csm.StatusNameTa, csm.StatusCode, cssm.SortOrder, 0 AS IsLast, 1 AS IsFirst  FROM config_schemestatusmapping cssm 
		INNER JOIN config_statusmaster csm ON csm.Id = cssm.StatusId
		WHERE 
		cssm.SchemeId = pSchemeId
        AND cssm.SortOrder = 1;
    END;
    ELSE IF (LastOrderId_x = NextOrderId_x) THEN
    BEGIN
		SELECT csm.Id, csm.StatusName, csm.StatusNameTa, csm.StatusCode, cssm.SortOrder, 1 AS IsLast, 0 AS IsFirst  FROM config_schemestatusmapping cssm 
		INNER JOIN config_statusmaster csm ON csm.Id = cssm.StatusId
		WHERE 
		cssm.SchemeId = pSchemeId
        AND cssm.SortOrder = NextOrderId_x;
    END;
    ELSE
    BEGIN
		SELECT csm.Id, csm.StatusName, csm.StatusNameTa, csm.StatusCode, cssm.SortOrder, 0 AS IsLast, 0 AS IsFirst FROM config_schemestatusmapping cssm 
		INNER JOIN config_statusmaster csm ON csm.Id = cssm.StatusId
		WHERE 
		cssm.SchemeId = pSchemeId
        AND cssm.SortOrder = NextOrderId_x;
    END;
    END IF;
    END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `Status_GetPrevious` */

/*!50003 DROP PROCEDURE IF EXISTS  `Status_GetPrevious` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Status_GetPrevious`(IN `pStatusCode` TEXT, `pSchemeId` INT, `pIsChildStatus` BIT)
BEGIN
	
    DECLARE StatusId_x INT;
    DECLARE OrderId_x INT;
    DECLARE LastOrderId_x INT;
    DECLARE NextOrderId_x INT;
    
    IF (pIsChildStatus=1)
    THEN
		BEGIN
			SET StatusId_x = (SELECT Id FROM config_statusmaster WHERE StatusCode = pStatusCode LIMIT 1);
			SET LastOrderId_x = IFNULL((SELECT MAX(SortOrder) FROM config_schemestatusmapping WHERE SchemeId = pSchemeId AND IsChildStatus=pIsChildStatus), 0);
			SET OrderId_x = IFNULL((SELECT SortOrder FROM config_schemestatusmapping WHERE StatusId = StatusId_x AND SchemeId = pSchemeId LIMIT 1), 0);
			-- SET NextOrderId_x = OrderId_x - 1;
			SET NextOrderId_x = IFNULL((SELECT MAX(SortOrder) FROM config_schemestatusmapping WHERE SchemeId = pSchemeId AND SortOrder < OrderId_x AND IsChildStatus=pIsChildStatus), 0);
        END;
	ELSE
		BEGIN
			SET StatusId_x = (SELECT Id FROM config_statusmaster WHERE StatusCode = pStatusCode LIMIT 1);
			SET LastOrderId_x = IFNULL((SELECT MAX(SortOrder) FROM config_schemestatusmapping WHERE SchemeId = pSchemeId), 0);
			SET OrderId_x = IFNULL((SELECT SortOrder FROM config_schemestatusmapping WHERE StatusId = StatusId_x AND SchemeId = pSchemeId LIMIT 1), 0);
			-- SET NextOrderId_x = OrderId_x - 1;
			SET NextOrderId_x = IFNULL((SELECT MAX(SortOrder) FROM config_schemestatusmapping WHERE SchemeId = pSchemeId AND SortOrder < OrderId_x), 0);
        END;
	END IF;
    
    IF (pStatusCode = "") THEN
    BEGIN
		SELECT csm.Id, csm.StatusName, csm.StatusNameTa, csm.StatusCode, cssm.SortOrder, 1 AS IsLast, 0 AS IsFirst  FROM config_schemestatusmapping cssm 
		INNER JOIN config_statusmaster csm ON csm.Id = cssm.StatusId
		WHERE 
		cssm.SchemeId = pSchemeId
        AND cssm.SortOrder = LastOrderId_x;
    END;
    ELSE
    BEGIN
		SELECT csm.Id, csm.StatusName, csm.StatusNameTa, csm.StatusCode, cssm.SortOrder, 0 AS IsLast, 0 AS IsFirst FROM config_schemestatusmapping cssm 
		INNER JOIN config_statusmaster csm ON csm.Id = cssm.StatusId
		WHERE 
		cssm.SchemeId = pSchemeId
        AND cssm.SortOrder = NextOrderId_x;
    END;
    END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `TnegaRequestLog_Save` */

/*!50003 DROP PROCEDURE IF EXISTS  `TnegaRequestLog_Save` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `TnegaRequestLog_Save`(IN p_UserId VARCHAR(50), IN p_Password VARCHAR(255), IN p_OprCode VARCHAR(50), IN p_UniqueId VARCHAR(100), IN p_REQID VARCHAR(100), IN p_ServiceID VARCHAR(50), IN p_DepartmentID VARCHAR(50), IN p_CentreCode VARCHAR(50), IN p_CentreType VARCHAR(50), IN p_Checksum VARCHAR(255), IN p_Service VARCHAR(255), IN p_ServiceCode VARCHAR(50), IN p_PaidAmount VARCHAR(100), IN p_UserCharge VARCHAR(100), IN p_ApplicationReferenceNo VARCHAR(100), IN p_CustomerName VARCHAR(255), IN p_CustomerContactNo VARCHAR(20), IN p_CenterType VARCHAR(50), IN p_TYPE VARCHAR(50), IN p_TRANNO VARCHAR(50), IN p_PayMode VARCHAR(50), IN p_CreatedBy VARCHAR(50), IN p_CreatedByUserName VARCHAR(100), IN p_PaymentStatus VARCHAR(50))
BEGIN
    DECLARE exit HANDLER FOR SQLEXCEPTION 
    BEGIN
        -- On error, return 0
        SELECT 0 AS Result;
    END;

    INSERT INTO tnega_request_log (
        Id, UserId, Password, OprCode, UniqueId, REQID, ServiceID, DepartmentID, CentreCode, CentreType,
        Checksum, Service, ServiceCode, PaidAmount, UserCharge, ApplicationReferenceNo, CustomerName,
        CustomerContactNo, CenterType, TYPE, TRANNO, PayMode, CreatedBy, CreatedByUserName,
        PaymentStatus
    )
    VALUES (
        UUID(),
        p_UserId, p_Password, p_OprCode, p_UniqueId, p_REQID, p_ServiceID, p_DepartmentID, p_CentreCode, p_CentreType,
        p_Checksum, p_Service, p_ServiceCode, p_PaidAmount, p_UserCharge, p_ApplicationReferenceNo, p_CustomerName,
        p_CustomerContactNo, p_CenterType, p_TYPE, p_TRANNO, p_PayMode, p_CreatedBy, p_CreatedByUserName,
        p_PaymentStatus
    );

    -- If successful, return 1
    SELECT 1 AS Result;
END */$$
DELIMITER ;

/* Procedure structure for procedure `User_Get` */

/*!50003 DROP PROCEDURE IF EXISTS  `User_Get` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `User_Get`(`p_Id` INT)
BEGIN
	declare TV_BankIds text;
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'DISTRICT' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'BANK' and IsGeneral = 1;
    
    IF(p_Id > 0)
    THEN
		set TV_BankIds = IFNULL((SELECT ifnull(BankIds,'') FROM account_userdetails WHERE Id=p_Id AND ifnull(Deletedby,0)=0 limit 1), '');  
    
		SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_dependent_values  CV
		INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and 
        CC.CategoryCode = 'BRANCH' and IsGeneral = 1 and CV.ConfigurationId IN(TV_BankIds);
    ELSE
		SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_dependent_values  CV
		INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'BRANCH' and IsGeneral = 1;
    END IF;
    
    SELECT Id, SchemeName, SchemeName_Ta, SchemeCode, SchemesLimitPerYear, CreatedBy, CreatedDate, Updatedby, UpdatedDate FROM config_schememaster;
    
    SELECT Id, RoleName, RoleNameTa, RoleCode FROM master_role;
    
    SELECT 
	Id, FirstName, LastName, Email, PhoneNumber, 
	DistrictsIds, SchemesIds, BankIds, BranchIds, RoleId,
    (SELECT Password FROM account_logindetails WHERE UserId=p_Id LIMIT 1) Password,
	CreatedBy, CreatedDate, Updatedby, UpdatedDate, IsSuperAdmin, JobTitle
	FROM account_userdetails WHERE Id=p_Id AND ifnull(Deletedby,0)=0;
    
    SELECT DISTINCT csm.Id, csm.StatusCode, csm.StatusName, csm.StatusNameTa, cssm.SortOrder  FROM config_schemestatusmapping cssm
    INNER JOIN config_statusmaster csm ON csm.Id = cssm.StatusId
    WHERE SchemeId IN(
		SELECT Value FROM account_user_subtable_value WHERE UserId=p_Id AND Code='S'
    );
    
END */$$
DELIMITER ;

/* Procedure structure for procedure `User_GetToSendMail` */

/*!50003 DROP PROCEDURE IF EXISTS  `User_GetToSendMail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `User_GetToSendMail`(`p_DistrictId` INT, `p_SchemeId` INT, `p_StatusCode` TEXT, `p_Via` VARCHAR(50), `p_MasterId` INT)
BEGIN
	(SELECT 
    null as Id,
    (SELECT FirstName FROM scheme_generaldetails WHERE MasterId=p_MasterId LIMIT 1) as FirstName,
    (SELECT LastName FROM scheme_generaldetails WHERE MasterId=p_MasterId LIMIT 1) as LastName,
    (SELECT EmalId FROM scheme_generaldetails WHERE MasterId=p_MasterId LIMIT 1) as Email, 
    (SELECT Mobile FROM scheme_generaldetails WHERE MasterId=p_MasterId LIMIT 1) as PhoneNumber, 
    null as DistrictsIds, null as SchemesIds,
    null as BankIds, null as BranchIds, null as RoleId, null as CreatedBy, CURDATE() as CreatedDate, null as Updatedby, CURDATE() as UpdatedDate,
    null as IsSuperAdmin, null as JobTitle, 'APPLICANT' as RoleCode
    FROM master_roleprivileages WHERE SchemeId=p_SchemeId AND StatusId=(SELECT Id FROM config_statusmaster WHERE StatusCode=p_StatusCode LIMIT 1)
    AND ((p_Via = 'MAIL' AND CanGetMail=1) OR (p_Via = 'SMS' AND CanGetSMS=1))
    AND RoleId=(SELECT Id FROM master_role WHERE RoleCode='APPLICANT' LIMIT 1)
    LIMIT 1)
    
    
    UNION
	SELECT 
    aud.Id, aud.FirstName, aud.LastName, aud.Email, aud.PhoneNumber, aud.DistrictsIds, aud.SchemesIds, 
	aud.BankIds, aud.BranchIds, aud.RoleId, aud.CreatedBy, aud.CreatedDate, aud.Updatedby,aud.UpdatedDate, 
	aud.IsSuperAdmin, aud.JobTitle, mr.RoleCode 
    FROM account_userdetails  aud
	INNER JOIN account_user_subtable_value AUSV ON AUSV.UserId = aud.Id AND AUSV.Code = 'D'
	INNER JOIN master_role mr ON mr.Id = aud.RoleId
	WHERE RoleId IN(
		SELECT mrp.RoleId FROM master_roleprivileages mrp 
		WHERE mrp.SchemeId=p_SchemeId
		AND mrp.StatusId=(SELECT Id FROM config_statusmaster WHERE StatusCode=p_StatusCode LIMIT 1)
		AND ((p_Via = 'MAIL' AND CanGetMail=1) OR (p_Via = 'SMS' AND CanGetSMS=1))
	) 
    AND AUSV.Value=p_DistrictId
    AND Ifnull(aud.Deletedby, 0)=0;
  
END */$$
DELIMITER ;

/* Procedure structure for procedure `User_Get_FieldValueList` */

/*!50003 DROP PROCEDURE IF EXISTS  `User_Get_FieldValueList` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `User_Get_FieldValueList`()
BEGIN
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'DISTRICT' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'BANK' and IsGeneral = 1;
    
    SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta, ConfigurationId as ParentId, cv.Code FROM master_configuration_dependent_values  CV
	INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'BRANCH' and IsGeneral = 1;
    
    SELECT Id, SchemeName, SchemeCode FROM config_schememaster;
    
    SELECT Id, RoleName, RoleCode FROM master_role;
    
    SELECT Id, Email, PhoneNumber FROM account_userdetails WHERE ifnull(Deletedby,0)=0;
  
END */$$
DELIMITER ;

/* Procedure structure for procedure `User_Save` */

/*!50003 DROP PROCEDURE IF EXISTS  `User_Save` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `User_Save`(`pId` INT, `pFirstName` TEXT, `pLastName` TEXT, `pJobTitle` TEXT, `pEmail` TEXT, `pPhoneNumber` TEXT, `pDistrictsIds` TEXT, `pSchemesIds` TEXT, `pBankIds` TEXT, `pBranchIds` TEXT, `pRoleId` INT, `pPassword` TEXT, `pSavedBy` INT, `pSavedDate` DATETIME)
BEGIN
	IF(pId > 0)
    THEN
		BEGIN
			UPDATE `account_userdetails`
			SET
			`FirstName` = pFirstName,
			`LastName` = pLastName,
            `JobTitle` = pJobTitle,
			`Email` = pEmail,
			`PhoneNumber` = pPhoneNumber,
			`DistrictsIds` = pDistrictsIds,
			`SchemesIds` = pSchemesIds,
			`BankIds` = pBankIds,
			`BranchIds` = pBranchIds,
			`RoleId` = pRoleId,
			`Updatedby` = pSavedBy,
			`UpdatedDate` = pSavedDate
			WHERE `Id` = pId;
            
            UPDATE `account_logindetails` SET 
            `UserName` = pEmail,
            `Password` = pPassword,
            `CreatedBy` = pSavedBy,
            `CreatedDate` = pSavedDate
            WHERE UserId = pId;
            
			SELECT pId;
		END;
	ELSE
		BEGIN
			INSERT INTO `account_userdetails`
			(`FirstName`,
			`LastName`,
            `JobTitle`,
			`Email`,
			`PhoneNumber`,
			`DistrictsIds`,
			`SchemesIds`,
			`BankIds`,
			`BranchIds`,
			`RoleId`,
			`CreatedBy`,
			`CreatedDate`)
			VALUES
			(pFirstName,
			pLastName,
            pJobTitle,
			pEmail,
			pPhoneNumber,
			pDistrictsIds,
			pSchemesIds,
			pBankIds,
			pBranchIds,
			pRoleId,
			pSavedBy,
			pSavedDate);
            
            SET pId = LAST_INSERT_ID();
            
            INSERT INTO `account_logindetails`
            (`UserId`,
            `UserName`,
            `Password`,
            `CreatedBy`,
            `CreatedDate`
            ) VALUES(
            pId,
            pEmail,
            pPassword,
            pSavedBy,
			pSavedDate
            );
			SELECT pId;
		END;
	end if;
END */$$
DELIMITER ;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;


-- --------------------------------------------------------
-- Pixous Technology General Configuration & Seed Data
-- --------------------------------------------------------
ALTER TABLE `config_general` MODIFY `ConfigValue` TEXT NULL;

DROP PROCEDURE IF EXISTS `config_general_SaveUpdate`;

DELIMITER $$

CREATE PROCEDURE `config_general_SaveUpdate`(
    IN `pId` INT, 
    IN `pConfigValue` TEXT, 
    IN `pSavedBy` VARCHAR(50)
)
BEGIN
    UPDATE `config_general` 
    SET `ConfigValue` = pConfigValue, 
        `Updatedby` = pSavedBy, 
        `UpdatedDate` = NOW() 
    WHERE `Id` = pId;
    
    SELECT pId;
END$$

DELIMITER ;

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'FOOTER_CONTENT', '© Copyright 2026 Pixous Technology. All Rights Reserved, Pixous.<br> #31, Cenotaph Road, Teynampet, Chennai - 600018', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'FOOTER_CONTENT');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'FOOTER_EMAIL', 'info@pixous.tech', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'FOOTER_EMAIL');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'FOOTER_PHONE', '+91 44 24310221', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'FOOTER_PHONE');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'DEVELOPED_BY', 'Pixous Technology', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'DEVELOPED_BY');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'DEVELOPED_BY_URL', 'https://pixoustech.com/', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'DEVELOPED_BY_URL');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'FAVICON', '/images/favicon_pixous.png', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'FAVICON');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'APPLICATION_TITLE_1', 'Pixous', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'APPLICATION_TITLE_1');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'APPLICATION_TITLE_2', 'Pixous Technology', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'APPLICATION_TITLE_2');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'APPLICATION_LOADER_LOGO', '/images/loader.gif', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'APPLICATION_LOADER_LOGO');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'APPLICATION_TITLE_3', 'Pixous Schemes – Apply Online', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'APPLICATION_TITLE_3');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'APPLICATION_LOGO', '/images/logo_pixous.png', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'APPLICATION_LOGO');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'HEADER_LEFT_LOGO', '/images/logo_tn_govt.png', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'HEADER_LEFT_LOGO');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'HEADER_RIGHT_LOGO', '/images/logo_pixous.png', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'HEADER_RIGHT_LOGO');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'INTERESTSUBSIDYPERCENTAGE', '6', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'INTERESTSUBSIDYPERCENTAGE');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'RURALDISTRICT', '', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'RURALDISTRICT');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'URBANDISTRICT', '', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'URBANDISTRICT');
