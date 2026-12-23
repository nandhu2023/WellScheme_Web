USE `testscheme`;

-- 1. Ensure account_userdetails has no NULL BankIds or BranchIds
UPDATE `account_userdetails` 
SET `BankIds` = IFNULL(`BankIds`, ''), 
    `BranchIds` = IFNULL(`BranchIds`, '') 
WHERE `BankIds` IS NULL OR `BranchIds` IS NULL;

-- 2. Drop and Recreate Scheme_GetList_Paging with robust NULL handling
DROP PROCEDURE IF EXISTS `Scheme_GetList_Paging`;

DELIMITER $$

CREATE DEFINER=`root`@`localhost` PROCEDURE `Scheme_GetList_Paging`(
    IN `pType` VARCHAR(50), 
    IN `pOffset` INT, 
    IN `pNext` INT, 
    IN `pOrderByColumn` VARCHAR(50), 
    IN `pOrderDirection` VARCHAR(150), 
    IN `pSearchString` VARCHAR(50), 
    IN `p_SchemeId` TEXT, 
    IN `p_DistrictId` TEXT, 
    IN `p_StatusCode` TEXT, 
    IN `p_From_Year` DATETIME, 
    IN `p_To_Year` DATETIME, 
    IN `pUserId` INT, 
    IN `pRoleId` INT, 
    IN `pIsExpired` VARCHAR(10)
)
BEGIN
    DECLARE uBankIds TEXT DEFAULT '';
    DECLARE uBranchIds TEXT DEFAULT '';
    DECLARE schemeIdWithBanks TEXT DEFAULT '';
    DECLARE schemeIdWithoutBanks TEXT DEFAULT '';

    -- Sanitize input variables to avoid NULL during CONCAT
    SET pOffset = IFNULL(pOffset, 0);
    SET pNext = IF(IFNULL(pNext, 0) <= 0, 10, pNext);
    SET pRoleId = IFNULL(pRoleId, 0);
    SET pIsExpired = IFNULL(pIsExpired, '0');
    
    IF pOrderDirection IS NULL OR TRIM(pOrderDirection) = '' THEN
        SET pOrderDirection = ' ORDER BY smd.Id DESC ';
    ELSE
        IF LEFT(TRIM(pOrderDirection), 5) != 'ORDER' AND LEFT(TRIM(pOrderDirection), 5) != 'order' THEN
            SET pOrderDirection = CONCAT(' ORDER BY ', TRIM(pOrderDirection));
        ELSE
            SET pOrderDirection = CONCAT(' ', TRIM(pOrderDirection));
        END IF;
    END IF;

    -- Get BankIds and BranchIds based on UserId safely
    SELECT IFNULL(BankIds, '') INTO uBankIds FROM account_userdetails WHERE Id = pUserId LIMIT 1;
    SELECT IFNULL(BranchIds, '') INTO uBranchIds FROM account_userdetails WHERE Id = pUserId LIMIT 1;
    
    SET uBankIds = IFNULL(uBankIds, '');
    SET uBranchIds = IFNULL(uBranchIds, '');

    SELECT IFNULL(GROUP_CONCAT(DISTINCT id SEPARATOR ','), '') INTO schemeIdWithBanks 
    FROM config_schememaster 
    WHERE SchemeCode IN ('CM-ARISE','EDP','SEPY', 'SEPY-C', 'PM-AJAY', 'LPS','NNMT', 'PMA','FPI', 'PM-AJAY-GROUP');

    SELECT IFNULL(GROUP_CONCAT(DISTINCT id SEPARATOR ','), '') INTO schemeIdWithoutBanks 
    FROM config_schememaster 
    WHERE SchemeCode IN ('NMNT-O', 'FTPS');

    SET schemeIdWithBanks = IFNULL(schemeIdWithBanks, '');
    SET schemeIdWithoutBanks = IFNULL(schemeIdWithoutBanks, '');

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
            SELECT * FROM (SELECT cc.CreatedDate, cc.CreatedBy, cc.MasterId,
            ROW_NUMBER() OVER (PARTITION BY cc.MasterId) AS rowNum,
            CONCAT(ccu.FirstName, '' '', ccu.LastName) AS LastApprovedByName
            FROM master_approval_comments cc
            INNER JOIN account_userdetails ccu ON ccu.Id = cc.CreatedBy
            ORDER BY cc.CreatedDate DESC) AS V 
            WHERE V.rowNum = 1
        ) AS AC ON AC.MasterId = smd.Id
        WHERE (CASE WHEN smd.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) = ', pIsExpired, ' AND 1 = 1'
    );

    -- Apply dynamic conditions based on input parameters
    IF p_SchemeId IS NOT NULL AND TRIM(p_SchemeId) != '' THEN
        SET @sql = CONCAT(@sql, ' AND FIND_IN_SET(smd.SchemeId, "', p_SchemeId, '")');
    END IF;

    IF p_DistrictId IS NOT NULL AND TRIM(p_DistrictId) != '' THEN
        SET @sql = CONCAT(@sql, ' AND FIND_IN_SET(sgd.DistrictId, "', p_DistrictId, '")');
    END IF;

    IF p_StatusCode IS NOT NULL AND TRIM(p_StatusCode) != '' THEN
        SET @sql = CONCAT(@sql, ' AND FIND_IN_SET(smd.StatusCode, "', p_StatusCode, '")');
    END IF;

    IF p_From_Year IS NOT NULL AND p_To_Year IS NOT NULL THEN
        SET @sql = CONCAT(@sql, ' AND smd.CreatedDate BETWEEN "', p_From_Year, '" AND "', p_To_Year, '"');
    END IF;

    IF pSearchString IS NOT NULL AND TRIM(pSearchString) != '' THEN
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

    -- Add user-specific conditions (BankId and BranchId filtering only if user has BankIds or BranchIds assigned)
    IF (uBankIds != '' OR uBranchIds != '') THEN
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
    END IF;

    -- Apply sorting and limit based on inputs
    SET @sql = CONCAT(@sql, ' ', pOrderDirection, ' LIMIT ', pOffset, ', ', pNext);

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
        WHERE (CASE WHEN smd.StatusCode=''SAVED'' AND DATEDIFF(CURDATE(), smd.UpdatedDate) > 7 THEN 1 ELSE 0 END) = ', pIsExpired, ' AND 1 = 1'
    );

    -- Apply conditions for the count query
    IF p_SchemeId IS NOT NULL AND TRIM(p_SchemeId) != '' THEN
        SET @count_sql = CONCAT(@count_sql, ' AND FIND_IN_SET(smd.SchemeId, "', p_SchemeId, '")');
    END IF;

    IF p_DistrictId IS NOT NULL AND TRIM(p_DistrictId) != '' THEN
        SET @count_sql = CONCAT(@count_sql, ' AND FIND_IN_SET(sgd.DistrictId, "', p_DistrictId, '")');
    END IF;

    IF p_StatusCode IS NOT NULL AND TRIM(p_StatusCode) != '' THEN
        SET @count_sql = CONCAT(@count_sql, ' AND FIND_IN_SET(smd.StatusCode, "', p_StatusCode, '")');
    END IF;

    IF p_From_Year IS NOT NULL AND p_To_Year IS NOT NULL THEN
        SET @count_sql = CONCAT(@count_sql, ' AND smd.CreatedDate BETWEEN "', p_From_Year, '" AND "', p_To_Year, '"');
    END IF;

    IF pSearchString IS NOT NULL AND TRIM(pSearchString) != '' THEN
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

    -- Add user-specific conditions (BankId and BranchId filtering only if user has BankIds or BranchIds assigned)
    IF (uBankIds != '' OR uBranchIds != '') THEN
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
    END IF;

    -- Execute the count query
    PREPARE count_stmt FROM @count_sql;
    EXECUTE count_stmt;
    DEALLOCATE PREPARE count_stmt;

END$$

DELIMITER ;
