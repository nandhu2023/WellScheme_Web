-- =====================================================================
-- General Configuration : company / application branding
--
-- Run once on the application database (MySQL 8 / MariaDB 10.4+), e.g.
--   mysql --default-character-set=utf8mb4 -u <user> -p <database> < General_Configuration_Branding.sql
--
-- * config_general_SaveUpdate : value parameter VARCHAR(250) -> TEXT
--   (footer HTML is longer than 250 characters). The body is unchanged.
-- * config_general_Insert     : new, creates a configuration key if missing.
-- * Branding rows are added only when the key does not exist yet, with the
--   values the application displays today, so nothing changes visually.
--   The existing rows (INTERESTSUBSIDYPERCENTAGE, RURALDISTRICT,
--   URBANDISTRICT) are not touched. The script can be run more than once.
-- =====================================================================

SET NAMES utf8mb4;

DROP PROCEDURE IF EXISTS `config_general_SaveUpdate`;
DELIMITER $$
CREATE PROCEDURE `config_general_SaveUpdate`(IN `pId` INT, `pConfigValue` TEXT, `pSavedBy` VARCHAR(50))
BEGIN
	UPDATE config_general SET `ConfigValue` = pConfigValue,
    `Updatedby` = pSavedBy, `UpdatedDate` = curdate() WHERE `Id` = pId;
	SELECT pId;
END$$
DELIMITER ;

DROP PROCEDURE IF EXISTS `config_general_Insert`;
DELIMITER $$
CREATE PROCEDURE `config_general_Insert`(IN `pConfigKey` VARCHAR(100), `pConfigValue` TEXT, `pSavedBy` VARCHAR(50))
BEGIN
	DECLARE vId INT DEFAULT NULL;
	SELECT `Id` INTO vId FROM config_general WHERE `ConfigKey` = pConfigKey ORDER BY `Id` LIMIT 1;
	IF vId IS NULL THEN
		INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
		VALUES (pConfigKey, pConfigValue, pSavedBy, curdate());
		SET vId = LAST_INSERT_ID();
	ELSE
		UPDATE config_general SET `ConfigValue` = pConfigValue,
		`Updatedby` = pSavedBy, `UpdatedDate` = curdate() WHERE `Id` = vId;
	END IF;
	SELECT vId;
END$$
DELIMITER ;

-- ---------------------------------------------------------------------
-- Seed rows (current TAHDCO values). Inserted only when the key is missing.
-- ---------------------------------------------------------------------
DROP TEMPORARY TABLE IF EXISTS tmp_branding_seed;
CREATE TEMPORARY TABLE tmp_branding_seed (
	SeedOrder INT NOT NULL,
	ConfigKey VARCHAR(100) NOT NULL,
	ConfigValue TEXT NULL
) DEFAULT CHARSET = utf8mb4;

INSERT INTO tmp_branding_seed (SeedOrder, ConfigKey, ConfigValue) VALUES
-- Titles & branding text
( 1, 'APPLICATION_TITLE_1',       'TAHDCO'),
( 2, 'APPLICATION_TITLE_1_TAMIL', 'தாட்கோ'),
( 3, 'APPLICATION_TITLE_2',       'Tamil Nadu Adi Dravidar Housing & Development Corporation Ltd'),
( 4, 'APPLICATION_TITLE_2_TAMIL', 'தமிழ்நாடு ஆதிதிராவிடர் வீட்டுவசதி மற்றும் மேம்பாட்டுக் கழகம்'),
( 5, 'APPLICATION_TITLE_3',       'TAHDCO SC/ST Schemes – Apply Online'),
( 6, 'APPLICATION_PREFIX',        'TAHDCO'),
( 7, 'META_DESCRIPTION',          'Apply for TAHDCO SC/ST schemes - CM ARISE, PM AJAY, Nannilam Magalir Nilaudamai Thittam, Fast Track Power Supply, Education Loan & more in TamilNadu.'),
-- Logos & assets
(10, 'APPLICATION_LOGO',          '/images/logo_tahdco.png'),
(11, 'HEADER_LEFT_LOGO',          '/images/logo_tn_govt.png'),
(12, 'HEADER_RIGHT_LOGO',         '/images/logo_tahdco.png'),
(13, 'SIDEBAR_LOGO',              ''),
(14, 'LOGIN_LOGO',                ''),
(15, 'FOOTER_LOGO',               ''),
(16, 'FAVICON',                   '/images/favicon.png'),
(17, 'APPLICATION_LOADER_LOGO',   ''),
-- Footer & contact
(18, 'FOOTER_CONTENT',            '&copy; Copyright {YEAR} Tamilnadu Adi Dravidar Housing &amp; Development Corporation.<br> All Rights Reserved, {SHORT_NAME}. <br> #31, Cenotaph Road, Teynampet, Chennai - 600018 <br> For any enquiry,  call us at {PHONE} | {EMAIL}'),
(19, 'FOOTER_CONTENT_TAMIL',      '&copy; பதிப்புரிமை {YEAR} தமிழ்நாடு ஆதிதிராவிடர் வீட்டுவசதி மற்றும் மேம்பாட்டுக் கழகம்.<br> அனைத்து உரிமைகளும் பாதுகாக்கப்பட்டவை, {SHORT_NAME}. <br> #31, செனோடாஃப் சாலை, தேனாம்பேட்டை, சென்னை - 600018 <br> விசாரணைகளுக்கு, {PHONE} | {EMAIL} ஐ தொடர்பு கொள்ளவும்'),
(20, 'FOOTER_EMAIL',              'tahdcoheadoffice@gmail.com'),
(21, 'FOOTER_PHONE',              '91 44 24310221'),
(22, 'DEVELOPED_BY',              'Pixous Technologies'),
(23, 'DEVELOPED_BY_URL',          'https://pixoustech.com/'),
(34, 'FOOTER_ENQUIRY',            'For any enquiry, call us at {CONTACT}'),
(35, 'FOOTER_ENQUIRY_TAMIL',      'விசாரணைகளுக்கு, {CONTACT} ஐ தொடர்பு கொள்ளவும்'),
-- Landing page
(24, 'HERO_TITLE',                'Welfare Schemes Implemented by the Department of Adi Dravidar and Tribal Welfare'),
(25, 'HERO_TITLE_TAMIL',          'ஆதிதிராவிடர் மற்றும் பழங்குடியினர் நலத்துறையால் செயல்படுத்தப்படும் நலத்திட்டங்கள்'),
(26, 'HERO_SUBTITLE',             'Choose a scheme to start your application'),
(27, 'HERO_SUBTITLE_TAMIL',       'விண்ணப்பிக்க ஒரு திட்டத்தைத் தேர்ந்தெடுக்கவும்'),
(28, 'SLIDER_IMAGE_1',            '/Images/educ.png'),
(29, 'SLIDER_IMAGE_2',            '/Images/nanilam bg.png'),
(30, 'SLIDER_IMAGE_3',            '/Images/fast track power.png'),
-- Theme colours: 3 colours drive every layout (primary, secondary = hover/active, accent = highlight)
(31, 'THEME_PRIMARY',             '#063553'),
(32, 'THEME_SECONDARY',           '#0b4368'),
(33, 'THEME_ACCENT',              '#86c043');

INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`)
SELECT s.ConfigKey, s.ConfigValue, 1, NOW()
FROM tmp_branding_seed s
WHERE NOT EXISTS (SELECT 1 FROM config_general c WHERE BINARY c.ConfigKey = BINARY s.ConfigKey)
ORDER BY s.SeedOrder;

DROP TEMPORARY TABLE IF EXISTS tmp_branding_seed;

-- Keys of an earlier draft of this script that are no longer used.
DELETE FROM config_general WHERE ConfigKey IN ('META_KEYWORDS','WEBSITE_URL','THEME_MENU_HOVER','THEME_MENU_BORDER','THEME_MENU_TEXT','THEME_TOGGLE_HOVER',
  'THEME_SUBMENU_HOVER_TEXT','THEME_BRAND_TEXT','THEME_BUTTON','THEME_BUTTON_HOVER','THEME_LANDING_PRIMARY','THEME_LANDING_SECONDARY','THEME_LANDING_LINK');

SELECT Id, ConfigKey, LEFT(ConfigValue, 60) AS ConfigValue FROM config_general ORDER BY Id;
