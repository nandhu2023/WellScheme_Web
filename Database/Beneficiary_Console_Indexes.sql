-- One-time DBA index script for Beneficiary Console read-only queries (MySQL / MariaDB).
-- Safe to re-run: checks information_schema.statistics before creating each index.

DELIMITER $$

DROP PROCEDURE IF EXISTS `sp_bc_add_index_if_missing` $$
CREATE PROCEDURE `sp_bc_add_index_if_missing`(
    IN p_table VARCHAR(64),
    IN p_index VARCHAR(64),
    IN p_cols  VARCHAR(255)
)
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM information_schema.statistics
        WHERE table_schema = DATABASE()
          AND table_name   = p_table
          AND index_name   = p_index
    ) THEN
        SET @sql = CONCAT('ALTER TABLE `', p_table, '` ADD INDEX `', p_index, '` (', p_cols, ')');
        PREPARE stmt FROM @sql;
        EXECUTE stmt;
        DEALLOCATE PREPARE stmt;
    END IF;
END $$

DELIMITER ;

-- scheme_generaldetails indexes for Directory search, Duplicate checks, and Filters
CALL sp_bc_add_index_if_missing('scheme_generaldetails', 'idx_bc_gd_mobile', '`Mobile`(20)');
CALL sp_bc_add_index_if_missing('scheme_generaldetails', 'idx_bc_gd_aadhar', '`AadharNumber`(20)');
CALL sp_bc_add_index_if_missing('scheme_generaldetails', 'idx_bc_gd_district', '`DistrictId`');
CALL sp_bc_add_index_if_missing('scheme_generaldetails', 'idx_bc_gd_caste_gender', '`Caste`, `Gender`');
CALL sp_bc_add_index_if_missing('scheme_generaldetails', 'idx_bc_gd_tncwwb', '`Tncwwb`(50)');
CALL sp_bc_add_index_if_missing('scheme_generaldetails', 'idx_bc_gd_pincode', '`Pincode`(12)');

-- scheme_masterdetails indexes for Scheme Catalogue counts, Scheme Drill-down, and Period filters
CALL sp_bc_add_index_if_missing('scheme_masterdetails', 'idx_bc_sm_scheme_status', '`SchemeId`, `StatusCode`(50), `DeletedDate`');
CALL sp_bc_add_index_if_missing('scheme_masterdetails', 'idx_bc_sm_created', '`CreatedDate`, `DeletedDate`');
CALL sp_bc_add_index_if_missing('scheme_masterdetails', 'idx_bc_sm_submitted', '`SubmittedDate`, `DeletedDate`');
CALL sp_bc_add_index_if_missing('scheme_masterdetails', 'idx_bc_sm_createdby', '`CreatedBy`, `DeletedDate`');
CALL sp_bc_add_index_if_missing('scheme_masterdetails', 'idx_bc_sm_appno', '`ApplicationNumber`(50)');

-- master_approval_comments index for newest approval move lookups
CALL sp_bc_add_index_if_missing('master_approval_comments', 'idx_bc_mac_master_created', '`MasterId`, `CreatedDate`');

DROP PROCEDURE IF EXISTS `sp_bc_add_index_if_missing`;
