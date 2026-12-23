-- Seed Schemes and Master Data for Pixous Schemes Portal
USE `testscheme`;

-- 1. Populate config_schememaster
INSERT INTO `config_schememaster` (`Id`, `SchemeName`, `SchemeName_Ta`, `SchemeCode`, `SchemesLimitPerYear`, `CreatedBy`, `CreatedDate`) VALUES
(1, 'Chief Minister Adi Dravidar and Tribal Socio Economic Development Scheme (CM-ARISE)', 'முதலமைச்சரின் ஆதிதிராவிடர் மற்றும் பழங்குடியினர் சமூக பொருளாதார மேம்பாட்டுத் திட்டம்', 'CM-ARISE', 500, 1, NOW()),
(2, 'Pradhan Mantri Anusuchit Jaati Abhyuday Yojana (PM-AJAY)', 'பிரதம மந்திரி அனுசூசித் ஜாதி அபியுதய யோஜனா', 'PM-AJAY', 500, 1, NOW()),
(3, 'Entrepreneurship Development Programme (EDP)', 'தொழில் முனைவோர் மேம்பாட்டுத் திட்டம்', 'EDP', 1000, 1, NOW()),
(4, 'Self Employment Programme for Youth (SEPY)', 'இளைஞர்களுக்கான சுயவேலைவாய்ப்புத் திட்டம்', 'SEPY', 800, 1, NOW()),
(5, 'Self Employment Programme for Youth - Commercial (SEPY-C)', 'இளைஞர்களுக்கான சுயவேலைவாய்ப்புத் திட்டம் - வணிகம்', 'SEPY-C', 500, 1, NOW()),
(6, 'Land Purchase Scheme (LPS)', 'நிலம் வாங்கும் திட்டம்', 'LPS', 300, 1, NOW()),
(7, 'Nannilam Magalir Nilaudamai Thittam (NNMT)', 'நன்நிலம் மகளிர் நிலவுடைமைத் திட்டம்', 'NNMT', 500, 1, NOW()),
(8, 'Nannilam Magalir Nilaudamai Thittam - Own Contribution (NMNT-O)', 'நன்நிலம் மகளிர் நிலவுடைமைத் திட்டம் - சொந்த பங்களிப்பு', 'NMNT-O', 300, 1, NOW()),
(9, 'Fast Track Power Supply Scheme (FTPS)', 'துரித மின் இணைப்புத் திட்டம்', 'FTPS', 5000, 1, NOW()),
(10, 'National Scheme for Higher Education (NSES)', 'தேசிய உயர் கல்வித் திட்டம்', 'NSES', 1000, 1, NOW()),
(11, 'National Scheduled Castes Finance & Development (NSFDC)', 'தேசிய தாழ்த்தப்பட்டோர் நிதி மற்றும் மேம்பாட்டுக் கழகத் திட்டம்', 'NSFDC', 500, 1, NOW()),
(12, 'National Safai Karamcharis Finance & Development (NSKFDC)', 'தேசிய தூய்மைப் பணியாளர் நிதி மற்றும் மேம்பாட்டுக் கழகத் திட்டம்', 'NSKFDC', 500, 1, NOW()),
(13, 'National Scheduled Tribes Finance & Development (NSTFDC)', 'தேசிய பழங்குடியினர் நிதி மற்றும் மேம்பாட்டுக் கழகத் திட்டம்', 'NSTFDC', 500, 1, NOW())
ON DUPLICATE KEY UPDATE 
    SchemeName = VALUES(SchemeName),
    SchemeName_Ta = VALUES(SchemeName_Ta),
    SchemeCode = VALUES(SchemeCode),
    SchemesLimitPerYear = VALUES(SchemesLimitPerYear);

-- 2. Populate config_scheme_group_master (Shown on the Portal Homepage)
INSERT INTO `config_scheme_group_master` (`GroupId`, `GroupCode`, `GroupName`, `GroupNameTamil`, `IconName`, `Detail`, `DetailTamil`, `Benefit`, `BenefitTamil`, `Eligibility`, `EligibilityTamil`, `CreatedBy`, `CreatedDate`) VALUES
(1, 'CM-ARISE', 'CM - ARISE', 'முதலமைச்சரின் ஆதிதிராவிடர் & பழங்குடியினர் திட்டம்', 'CM arise.jpg', 
'Comprehensive socioeconomic assistance and enterprise development for targeted beneficiaries.', 
'பயனாளிகளுக்கான விரிவான சமூகப் பொருளாதார உதவி மற்றும் தொழில் மேம்பாடு.', 
'Subsidy up to 35% with bank loan linkage.', 
'வங்கி கடன் இணைப்புடன் 35% வரை மானியம்.', 
'SC/ST candidates aged 18 to 55.', 
'18 முதல் 55 வயது வரை உள்ள ஆதிதிராவிடர் மற்றும் பழங்குடியினர்.', 1, NOW()),

(2, 'PM-AJAY', 'PM - AJAY', 'பிரதம மந்திரி அனுசூசித் ஜாதி அபியுதய யோஜனா', 'pm ajay.jpg', 
'Poverty reduction and capacity building initiatives under central assistance.', 
'மத்திய உதவி திட்டத்தின் கீழ் வறுமை ஒழிப்பு மற்றும் திறன் மேம்பாடு.', 
'Capital subsidy and equipment support.', 
'மூலதன மானியம் மற்றும் உபகரண உதவி.', 
'Annual household income below statutory threshold.', 
'வரையறுக்கப்பட்ட வருமான வரம்பிற்கு உட்பட்ட குடும்பங்கள்.', 1, NOW()),

(3, 'EDP', 'Entrepreneurship Development Programme', 'தொழில் முனைவோர் மேம்பாட்டுத் திட்டம்', 'finance (1).png', 
'Individual self-employment and micro-business establishment grants.', 
'தனிநபர் சுயவேலைவாய்ப்பு மற்றும் குறுந்தொழில் நிறுவன மானியம்.', 
'Project funding up to Rs. 2,00,000.', 
'ரூ. 2,00,000 வரை திட்ட நிதி உதவி.', 
'Resident belonging to eligible target community.', 
'தகுதியுள்ள சமூகத்தைச் சேர்ந்த தமிழ்நாடு வாழ் மக்கள்.', 1, NOW()),

(4, 'NNMT', 'Nannilam Magalir Nilaudamai Thittam', 'நன்நிலம் மகளிர் நிலவுடைமைத் திட்டம்', 'Nannilam.jpg', 
'Empowering women agriculturists and landless laborers through land ownership.', 
'நிலமற்ற விவசாய பெண்களுக்கு நில உரிமை வழங்கி வாழ்வாதாரம் உயர்த்துதல்.', 
'50% subsidy for agricultural land purchase.', 
'விவசாய நிலம் வாங்குவதற்கு 50% மானியம்.', 
'Women heads of household aged 18-55.', 
'18-55 வயதுடைய பெண் குடும்பத் தலைவிகள்.', 1, NOW()),

(5, 'FTPS', 'Fast Track Power Supply Scheme', 'துரித மின் இணைப்புத் திட்டம்', 'Electric.png', 
'Immediate power connections and energization for agricultural pump sets.', 
'விவசாய மின்மோட்டார்களுக்கு துரித இலவச மின் இணைப்பு வசதி.', 
'Subsidized electricity energization for farmlands.', 
'விவசாய நிலங்களுக்கு மானியத்துடன் கூடிய மின் இணைப்பு.', 
'SC/ST farmers owning cultivable agricultural lands.', 
'விவசாய நிலம் வைத்துள்ள ஆதிதிராவிடர்/பழங்குடியினர் விவசாயிகள்.', 1, NOW()),

(6, 'NSES', 'National Higher Education Scheme', 'தேசிய உயர் கல்வித் திட்டம்', 'education loan.png', 
'Financial assistance for professional college education and overseas studies.', 
'தொழிற்கல்வி மற்றும் வெளிநாட்டு உயர்கல்விக்கான நிதி உதவி.', 
'Full/partial tuition fee coverage and stipend support.', 
'கல்விக் கட்டண உதவி மற்றும் உதவித்தொகை.', 
'Admitted students in recognized universities/institutions.', 
'அங்கீகரிக்கப்பட்ட கல்லூரிகளில் பயிலும் தகுதியான மாணவர்கள்.', 1, NOW())
ON DUPLICATE KEY UPDATE 
    GroupName = VALUES(GroupName),
    GroupNameTamil = VALUES(GroupNameTamil),
    IconName = VALUES(IconName),
    Detail = VALUES(Detail),
    DetailTamil = VALUES(DetailTamil),
    Benefit = VALUES(Benefit),
    BenefitTamil = VALUES(BenefitTamil),
    Eligibility = VALUES(Eligibility),
    EligibilityTamil = VALUES(EligibilityTamil);

-- 3. Populate config_scheme_detail_master
INSERT INTO `config_scheme_detail_master` (`SchemeDetailId`, `GroupCode`, `SchemeCode`, `KeyFeature`, `AmountAvail`, `Subsidy`, `Interest`, `PaybackPeriod`, `CreatedBy`, `CreatedDate`) VALUES
(1, 'CM-ARISE', 'CM-ARISE', '35% capital subsidy', 'Up to Rs. 10 Lakhs', '35%', 'Bank Prime Rate', '5 Years', 1, NOW()),
(2, 'PM-AJAY', 'PM-AJAY', 'Direct benefit transfer', 'Up to Rs. 5 Lakhs', '50%', 'Nil / Concessional', '3-5 Years', 1, NOW()),
(3, 'EDP', 'EDP', 'Self-employment assistance', 'Up to Rs. 2 Lakhs', '30%', 'Subsidized', '3 Years', 1, NOW()),
(4, 'NNMT', 'NNMT', 'Agricultural land assistance', 'Up to Rs. 5 Lakhs', '50%', 'Zero Interest', '7 Years', 1, NOW()),
(5, 'FTPS', 'FTPS', 'Agricultural energization', '100% Covered', '100%', 'Nil', 'N/A', 1, NOW()),
(6, 'NSES', 'NSES', 'Tuition and living stipend', 'Actual Fees', '100%', 'Nil', 'Course Duration', 1, NOW())
ON DUPLICATE KEY UPDATE 
    GroupCode = VALUES(GroupCode),
    SchemeCode = VALUES(SchemeCode),
    KeyFeature = VALUES(KeyFeature),
    AmountAvail = VALUES(AmountAvail),
    Subsidy = VALUES(Subsidy);

-- 4. Populate master_schemeconfiguration
INSERT INTO `master_schemeconfiguration` (`Id`, `SchemeId`, `IsAlreadyAvailed`, `RefNo`, `IsSanitaryWorkerScheme`, `MinimumAge`, `MaximumAge`, `MinimumNoOfMembers`, `MaximumNoOfMembers`, `FinancialYearFrom`, `FinancialYearTo`, `OverAllLimit`, `YearlyLimit`, `SubsidyLimit`, `CreatedBy`, `CreatedDate`) VALUES
(1, 1, 'NO', 'REF-CM-ARISE', 'NO', 18, 55, 1, 1, '2025-04-01', '2027-03-31', 1000, 250, 350000, 1, NOW()),
(2, 2, 'NO', 'REF-PM-AJAY', 'NO', 18, 60, 1, 1, '2025-04-01', '2027-03-31', 1000, 250, 250000, 1, NOW()),
(3, 3, 'NO', 'REF-EDP', 'NO', 18, 55, 1, 1, '2025-04-01', '2027-03-31', 2000, 500, 100000, 1, NOW()),
(4, 4, 'NO', 'REF-SEPY', 'NO', 18, 45, 1, 1, '2025-04-01', '2027-03-31', 1500, 300, 75000, 1, NOW()),
(5, 5, 'NO', 'REF-SEPY-C', 'NO', 18, 45, 1, 1, '2025-04-01', '2027-03-31', 1000, 200, 100000, 1, NOW()),
(6, 6, 'NO', 'REF-LPS', 'NO', 18, 60, 1, 1, '2025-04-01', '2027-03-31', 500, 100, 250000, 1, NOW()),
(7, 7, 'NO', 'REF-NNMT', 'NO', 18, 55, 1, 1, '2025-04-01', '2027-03-31', 1000, 200, 250000, 1, NOW()),
(8, 8, 'NO', 'REF-NMNT-O', 'NO', 18, 55, 1, 1, '2025-04-01', '2027-03-31', 500, 100, 150000, 1, NOW()),
(9, 9, 'NO', 'REF-FTPS', 'NO', 18, 65, 1, 1, '2025-04-01', '2027-03-31', 10000, 2500, 50000, 1, NOW()),
(10, 10, 'NO', 'REF-NSES', 'NO', 17, 35, 1, 1, '2025-04-01', '2027-03-31', 2000, 500, 500000, 1, NOW()),
(11, 11, 'NO', 'REF-NSFDC', 'NO', 18, 55, 1, 1, '2025-04-01', '2027-03-31', 1000, 200, 200000, 1, NOW()),
(12, 12, 'NO', 'REF-NSKFDC', 'YES', 18, 55, 1, 1, '2025-04-01', '2027-03-31', 1000, 200, 200000, 1, NOW()),
(13, 13, 'NO', 'REF-NSTFDC', 'NO', 18, 55, 1, 1, '2025-04-01', '2027-03-31', 1000, 200, 200000, 1, NOW())
ON DUPLICATE KEY UPDATE 
    SchemeId = VALUES(SchemeId),
    MinimumAge = VALUES(MinimumAge),
    MaximumAge = VALUES(MaximumAge),
    OverAllLimit = VALUES(OverAllLimit),
    YearlyLimit = VALUES(YearlyLimit);

-- 5. Populate master_role
INSERT INTO `master_role` (`Id`, `RoleName`, `RoleCode`, `CreatedBy`, `CreatedDate`) VALUES
(1, 'Super Admin', 'SUPERADMIN', 1, NOW()),
(2, 'Administrator', 'ADMIN', 1, NOW()),
(3, 'District Manager', 'DM', 1, NOW()),
(4, 'Lead District Manager', 'LDM', 1, NOW()),
(5, 'Bank Manager', 'BANK', 1, NOW()),
(6, 'EDP Officer', 'EDP', 1, NOW()),
(7, 'Applicant', 'APPLICANT', 1, NOW())
ON DUPLICATE KEY UPDATE 
    RoleName = VALUES(RoleName),
    RoleCode = VALUES(RoleCode);

-- 6. Populate account_userdetails and account_logindetails with complete role suite
-- Password encrypted with AES-256 for 'Admin@123': 'Ax+zS3dYe4CyOHPqHLqmYA=='

-- User 1: Super Admin
INSERT INTO `account_userdetails` (`Id`, `FirstName`, `LastName`, `Email`, `PhoneNumber`, `DistrictsIds`, `SchemesIds`, `BankIds`, `BranchIds`, `RoleId`, `CreatedBy`, `CreatedDate`, `IsSuperAdmin`, `JobTitle`) VALUES
(1, 'Pixous', 'SuperAdmin', 'admin@pixous.tech', '9876543210', '1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38', '1,2,3,4,5,6,7,8,9,10,11,12,13', '', '', 1, 1, NOW(), 1, 'Super Administrator')
ON DUPLICATE KEY UPDATE FirstName=VALUES(FirstName), LastName=VALUES(LastName), Email=VALUES(Email), RoleId=VALUES(RoleId), IsSuperAdmin=1;

INSERT INTO `account_logindetails` (`Id`, `UserId`, `UserName`, `Password`, `CreatedBy`, `CreatedDate`) VALUES
(1, 1, 'admin@pixous.tech', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW()),
(2, 1, 'admin', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW())
ON DUPLICATE KEY UPDATE Password=VALUES(Password);

-- User 2: Head Office Admin
INSERT INTO `account_userdetails` (`Id`, `FirstName`, `LastName`, `Email`, `PhoneNumber`, `DistrictsIds`, `SchemesIds`, `BankIds`, `BranchIds`, `RoleId`, `CreatedBy`, `CreatedDate`, `IsSuperAdmin`, `JobTitle`) VALUES
(2, 'Office', 'Admin', 'office.admin@pixous.tech', '9876543211', '1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38', '1,2,3,4,5,6,7,8,9,10,11,12,13', '', '', 2, 1, NOW(), 0, 'Head Office Administrator')
ON DUPLICATE KEY UPDATE FirstName=VALUES(FirstName), LastName=VALUES(LastName), Email=VALUES(Email), RoleId=VALUES(RoleId);

INSERT INTO `account_logindetails` (`Id`, `UserId`, `UserName`, `Password`, `CreatedBy`, `CreatedDate`) VALUES
(3, 2, 'office.admin@pixous.tech', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW()),
(4, 2, 'office.admin', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW())
ON DUPLICATE KEY UPDATE Password=VALUES(Password);

-- User 3: District Manager (DM)
INSERT INTO `account_userdetails` (`Id`, `FirstName`, `LastName`, `Email`, `PhoneNumber`, `DistrictsIds`, `SchemesIds`, `BankIds`, `BranchIds`, `RoleId`, `CreatedBy`, `CreatedDate`, `IsSuperAdmin`, `JobTitle`) VALUES
(3, 'Chennai', 'DistrictManager', 'dm.chennai@pixous.tech', '9876543212', '1,2,3', '1,2,3,4,5,6,7,8,9,10,11,12,13', '', '', 3, 1, NOW(), 0, 'District Manager')
ON DUPLICATE KEY UPDATE FirstName=VALUES(FirstName), LastName=VALUES(LastName), Email=VALUES(Email), RoleId=VALUES(RoleId);

INSERT INTO `account_logindetails` (`Id`, `UserId`, `UserName`, `Password`, `CreatedBy`, `CreatedDate`) VALUES
(5, 3, 'dm.chennai@pixous.tech', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW()),
(6, 3, 'dm.chennai', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW())
ON DUPLICATE KEY UPDATE Password=VALUES(Password);

-- User 4: Lead District Manager (LDM)
INSERT INTO `account_userdetails` (`Id`, `FirstName`, `LastName`, `Email`, `PhoneNumber`, `DistrictsIds`, `SchemesIds`, `BankIds`, `BranchIds`, `RoleId`, `CreatedBy`, `CreatedDate`, `IsSuperAdmin`, `JobTitle`) VALUES
(4, 'Lead', 'DistrictManager', 'ldm.chennai@pixous.tech', '9876543213', '1,2,3', '1,2,3,4,5,6,7,8,9,10,11,12,13', '', '', 4, 1, NOW(), 0, 'Lead District Manager')
ON DUPLICATE KEY UPDATE FirstName=VALUES(FirstName), LastName=VALUES(LastName), Email=VALUES(Email), RoleId=VALUES(RoleId);

INSERT INTO `account_logindetails` (`Id`, `UserId`, `UserName`, `Password`, `CreatedBy`, `CreatedDate`) VALUES
(7, 4, 'ldm.chennai@pixous.tech', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW()),
(8, 4, 'ldm.chennai', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW())
ON DUPLICATE KEY UPDATE Password=VALUES(Password);

-- User 5: Bank Manager
INSERT INTO `account_userdetails` (`Id`, `FirstName`, `LastName`, `Email`, `PhoneNumber`, `DistrictsIds`, `SchemesIds`, `BankIds`, `BranchIds`, `RoleId`, `CreatedBy`, `CreatedDate`, `IsSuperAdmin`, `JobTitle`) VALUES
(5, 'StateBank', 'BranchManager', 'bank.manager@pixous.tech', '9876543214', '1', '1,2,3,4,5,6,7,8,9,10,11,12,13', '1', '1', 5, 1, NOW(), 0, 'Branch Bank Manager')
ON DUPLICATE KEY UPDATE FirstName=VALUES(FirstName), LastName=VALUES(LastName), Email=VALUES(Email), RoleId=VALUES(RoleId);

INSERT INTO `account_logindetails` (`Id`, `UserId`, `UserName`, `Password`, `CreatedBy`, `CreatedDate`) VALUES
(9, 5, 'bank.manager@pixous.tech', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW()),
(10, 5, 'bank.manager', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW())
ON DUPLICATE KEY UPDATE Password=VALUES(Password);

-- User 6: EDP Officer
INSERT INTO `account_userdetails` (`Id`, `FirstName`, `LastName`, `Email`, `PhoneNumber`, `DistrictsIds`, `SchemesIds`, `BankIds`, `BranchIds`, `RoleId`, `CreatedBy`, `CreatedDate`, `IsSuperAdmin`, `JobTitle`) VALUES
(6, 'EDP', 'VerificationOfficer', 'edp.officer@pixous.tech', '9876543215', '1,2,3', '1,2,3,4,5,6,7,8,9,10,11,12,13', '', '', 6, 1, NOW(), 0, 'EDP Verification Officer')
ON DUPLICATE KEY UPDATE FirstName=VALUES(FirstName), LastName=VALUES(LastName), Email=VALUES(Email), RoleId=VALUES(RoleId);

INSERT INTO `account_logindetails` (`Id`, `UserId`, `UserName`, `Password`, `CreatedBy`, `CreatedDate`) VALUES
(11, 6, 'edp.officer@pixous.tech', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW()),
(12, 6, 'edp.officer', 'Ax+zS3dYe4CyOHPqHLqmYA==', 1, NOW())
ON DUPLICATE KEY UPDATE Password=VALUES(Password);
