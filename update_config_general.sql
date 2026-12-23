USE `testscheme`;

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

-- Seed default configuration rows if not exists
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
SELECT 'FAVICON', '/images/favicon.png', 1, NOW()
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
SELECT 'APPLICATION_LOGO', '/images/logo_tahdco.png', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'APPLICATION_LOGO');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'HEADER_LEFT_LOGO', '/images/logo_tn_govt.png', 1, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `config_general` WHERE `ConfigKey` = 'HEADER_LEFT_LOGO');

INSERT INTO `config_general` (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT 'HEADER_RIGHT_LOGO', '/images/logo_tahdco.png', 1, NOW()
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
