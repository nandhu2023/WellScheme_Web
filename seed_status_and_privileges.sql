USE `testscheme`;

-- Populate config_statusmaster
INSERT INTO `config_statusmaster` (`Id`, `StatusName`, `StatusCode`, `StatusNameTa`, `CreatedBy`, `CreatedDate`) VALUES
(1, 'Saved', 'SAVED', 'சேமிக்கப்பட்டது', 1, NOW()),
(2, 'Submitted', 'SUBMITTED', 'சமர்ப்பிக்கப்பட்டது', 1, NOW()),
(3, 'Call Letter Sent', 'CALLLETTERSENT', 'அழைப்புக் கடிதம் அனுப்பப்பட்டது', 1, NOW()),
(4, 'Verified by DM', 'VERIFIED', 'மாவட்ட மேலாளரால் சரிபார்க்கப்பட்டது', 1, NOW()),
(5, 'Recommended to Bank', 'RECOMMENDED', 'வங்கிக்கு பரிந்துரைக்கப்பட்டது', 1, NOW()),
(6, 'Sanctioned', 'SANCTIONED', 'ஒப்புதல் அளிக்கப்பட்டது', 1, NOW()),
(7, 'Loan Disbursed', 'LOANDISBURSED', 'கடன் வழங்கப்பட்டது', 1, NOW()),
(8, 'Subsidy Released', 'SUBSIDYRELEASED', 'மானியம் விடுவிக்கப்பட்டது', 1, NOW()),
(9, 'Approved', 'APPROVED', 'இறுதி ஒப்புதல் அளிக்கப்பட்டது', 1, NOW()),
(10, 'Rejected', 'REJECTED', 'நிராகரிக்கப்பட்டது', 1, NOW())
ON DUPLICATE KEY UPDATE StatusName=VALUES(StatusName), StatusCode=VALUES(StatusCode), StatusNameTa=VALUES(StatusNameTa);

-- Map statuses to each scheme in config_schemestatusmapping
INSERT IGNORE INTO `config_schemestatusmapping` (`SchemeId`, `StatusId`, `SortOrder`, `IsApprovalStatus`, `CanReject`, `IsChildStatus`)
SELECT sc.Id, sm.Id, sm.Id, 1, 0, 0
FROM config_statusmaster sm
CROSS JOIN config_schememaster sc;

-- Grant Full Privileges to Roles 1 (Super Admin), 2 (Admin), 3 (DM), 4 (LDM), 5 (Bank), 6 (EDP)
INSERT IGNORE INTO `master_roleprivileages` (`RoleId`, `CanCreate`, `CanUpdate`, `CanView`, `CanDelete`, `CanApprove`, `CanGetMail`, `CanGetSMS`, `CanMakePayment`, `CanReturn`, `StatusId`, `SchemeId`, `CreatedBy`, `CreatedDate`)
SELECT r.Id, 1, 1, 1, 1, 1, 1, 1, 1, 1, sm.Id, sc.Id, 1, NOW()
FROM master_role r
CROSS JOIN config_statusmaster sm
CROSS JOIN config_schememaster sc
WHERE r.Id IN (1, 2, 3, 4, 5, 6);
