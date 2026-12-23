-- =====================================================================
-- General Configuration : copy the LOCAL branding values to the server
-- Generated 2026-11-19 from the local database (db_a8c9f1_tahdco1).
--
-- Run AFTER General_Configuration_Branding.sql, on the server database:
--   mysql --default-character-set=utf8mb4 -u <user> -p <database> < General_Configuration_Local_Values.sql
--
-- * Updates only the branding keys listed below (titles, logos, footer, landing page, theme).
-- * Does NOT touch INTERESTSUBSIDYPERCENTAGE, RURALDISTRICT, URBANDISTRICT or any other row.
-- * Image values are site paths: copy the files under wwwroot/uploads/branding to the
--   same folder on the server, otherwise those images will not load.
-- * The application caches these values for 10 minutes: recycle the app pool / restart
--   the site after running this script to see the change immediately.
-- =====================================================================
SET NAMES utf8mb4;

UPDATE config_general SET ConfigValue = 'Pix-WellScheme', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'APPLICATION_TITLE_1';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'APPLICATION_TITLE_1', 'Pix-WellScheme', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'APPLICATION_TITLE_1');
UPDATE config_general SET ConfigValue = 'Pix-WellScheme', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'APPLICATION_TITLE_1_TAMIL';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'APPLICATION_TITLE_1_TAMIL', 'Pix-WellScheme', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'APPLICATION_TITLE_1_TAMIL');
UPDATE config_general SET ConfigValue = 'Apply for welfare schemes online', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'APPLICATION_TITLE_2';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'APPLICATION_TITLE_2', 'Apply for welfare schemes online', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'APPLICATION_TITLE_2');
UPDATE config_general SET ConfigValue = 'Apply for welfare schemes online', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'APPLICATION_TITLE_2_TAMIL';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'APPLICATION_TITLE_2_TAMIL', 'Apply for welfare schemes online', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'APPLICATION_TITLE_2_TAMIL');
UPDATE config_general SET ConfigValue = 'Pix-WellScheme', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'APPLICATION_TITLE_3';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'APPLICATION_TITLE_3', 'Pix-WellScheme', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'APPLICATION_TITLE_3');
UPDATE config_general SET ConfigValue = 'PIXOUS', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'APPLICATION_PREFIX';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'APPLICATION_PREFIX', 'PIXOUS', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'APPLICATION_PREFIX');
UPDATE config_general SET ConfigValue = 'Apply for welfare schemes online', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'META_DESCRIPTION';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'META_DESCRIPTION', 'Apply for welfare schemes online', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'META_DESCRIPTION');
UPDATE config_general SET ConfigValue = '/uploads/branding/application-logo_20261117173557345.png', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'APPLICATION_LOGO';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'APPLICATION_LOGO', '/uploads/branding/application-logo_20261117173557345.png', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'APPLICATION_LOGO');
UPDATE config_general SET ConfigValue = '', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'HEADER_LEFT_LOGO';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'HEADER_LEFT_LOGO', '', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'HEADER_LEFT_LOGO');
UPDATE config_general SET ConfigValue = '', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'HEADER_RIGHT_LOGO';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'HEADER_RIGHT_LOGO', '', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'HEADER_RIGHT_LOGO');
UPDATE config_general SET ConfigValue = '', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'SIDEBAR_LOGO';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'SIDEBAR_LOGO', '', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'SIDEBAR_LOGO');
UPDATE config_general SET ConfigValue = '', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'LOGIN_LOGO';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'LOGIN_LOGO', '', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'LOGIN_LOGO');
UPDATE config_general SET ConfigValue = '', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'FOOTER_LOGO';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'FOOTER_LOGO', '', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'FOOTER_LOGO');
UPDATE config_general SET ConfigValue = '/images/favicon.png', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'FAVICON';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'FAVICON', '/images/favicon.png', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'FAVICON');
UPDATE config_general SET ConfigValue = '/uploads/branding/application-loader-logo_20261118104249311.svg', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'APPLICATION_LOADER_LOGO';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'APPLICATION_LOADER_LOGO', '/uploads/branding/application-loader-logo_20261118104249311.svg', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'APPLICATION_LOADER_LOGO');
UPDATE config_general SET ConfigValue = '© Copyright 2026 Pixous Technology. All Rights Reserved, Pixous.<br> 382, Lakshmanar Nagar, 2nd Street (Extn.), Gandhipuram, Coimbatore - 641012, Tamil Nadu, India', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'FOOTER_CONTENT';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'FOOTER_CONTENT', '© Copyright 2026 Pixous Technology. All Rights Reserved, Pixous.<br> 382, Lakshmanar Nagar, 2nd Street (Extn.), Gandhipuram, Coimbatore - 641012, Tamil Nadu, India', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'FOOTER_CONTENT');
UPDATE config_general SET ConfigValue = '&copy; பதிப்புரிமை {YEAR} தமிழ்நாடு ஆதிதிராவிடர் வீட்டுவசதி மற்றும் மேம்பாட்டுக் கழகம்.<br> அனைத்து உரிமைகளும் பாதுகாக்கப்பட்டவை, {SHORT_NAME}. <br> #31, செனோடாஃப் சாலை, தேனாம்பேட்டை, சென்னை - 600018 <br> விசாரணைகளுக்கு, {PHONE} | {EMAIL} ஐ தொடர்பு கொள்ளவும்', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'FOOTER_CONTENT_TAMIL';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'FOOTER_CONTENT_TAMIL', '&copy; பதிப்புரிமை {YEAR} தமிழ்நாடு ஆதிதிராவிடர் வீட்டுவசதி மற்றும் மேம்பாட்டுக் கழகம்.<br> அனைத்து உரிமைகளும் பாதுகாக்கப்பட்டவை, {SHORT_NAME}. <br> #31, செனோடாஃப் சாலை, தேனாம்பேட்டை, சென்னை - 600018 <br> விசாரணைகளுக்கு, {PHONE} | {EMAIL} ஐ தொடர்பு கொள்ளவும்', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'FOOTER_CONTENT_TAMIL');
UPDATE config_general SET ConfigValue = 'info@pixous.tech', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'FOOTER_EMAIL';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'FOOTER_EMAIL', 'info@pixous.tech', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'FOOTER_EMAIL');
UPDATE config_general SET ConfigValue = '91 70940 47000', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'FOOTER_PHONE';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'FOOTER_PHONE', '91 70940 47000', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'FOOTER_PHONE');
UPDATE config_general SET ConfigValue = 'Pixous Technologies', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'DEVELOPED_BY';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'DEVELOPED_BY', 'Pixous Technologies', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'DEVELOPED_BY');
UPDATE config_general SET ConfigValue = 'https://pixoustech.com/', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'DEVELOPED_BY_URL';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'DEVELOPED_BY_URL', 'https://pixoustech.com/', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'DEVELOPED_BY_URL');
UPDATE config_general SET ConfigValue = 'Welfare Schemes Implemented', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'HERO_TITLE';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'HERO_TITLE', 'Welfare Schemes Implemented', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'HERO_TITLE');
UPDATE config_general SET ConfigValue = 'நலத்திட்டங்கள்', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'HERO_TITLE_TAMIL';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'HERO_TITLE_TAMIL', 'நலத்திட்டங்கள்', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'HERO_TITLE_TAMIL');
UPDATE config_general SET ConfigValue = 'Choose a scheme to start your application', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'HERO_SUBTITLE';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'HERO_SUBTITLE', 'Choose a scheme to start your application', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'HERO_SUBTITLE');
UPDATE config_general SET ConfigValue = 'விண்ணப்பிக்க ஒரு திட்டத்தைத் தேர்ந்தெடுக்கவும்', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'HERO_SUBTITLE_TAMIL';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'HERO_SUBTITLE_TAMIL', 'விண்ணப்பிக்க ஒரு திட்டத்தைத் தேர்ந்தெடுக்கவும்', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'HERO_SUBTITLE_TAMIL');
UPDATE config_general SET ConfigValue = '/Images/educ.png', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'SLIDER_IMAGE_1';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'SLIDER_IMAGE_1', '/Images/educ.png', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'SLIDER_IMAGE_1');
UPDATE config_general SET ConfigValue = '/Images/nanilam bg.png', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'SLIDER_IMAGE_2';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'SLIDER_IMAGE_2', '/Images/nanilam bg.png', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'SLIDER_IMAGE_2');
UPDATE config_general SET ConfigValue = '/Images/fast track power.png', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'SLIDER_IMAGE_3';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'SLIDER_IMAGE_3', '/Images/fast track power.png', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'SLIDER_IMAGE_3');
UPDATE config_general SET ConfigValue = '#063553', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'THEME_PRIMARY';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'THEME_PRIMARY', '#063553', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'THEME_PRIMARY');
UPDATE config_general SET ConfigValue = '#86c043', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'THEME_ACCENT';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'THEME_ACCENT', '#86c043', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'THEME_ACCENT');
UPDATE config_general SET ConfigValue = '#0b4368', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'THEME_SECONDARY';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'THEME_SECONDARY', '#0b4368', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'THEME_SECONDARY');
UPDATE config_general SET ConfigValue = 'For any enquiry, call us at {CONTACT}', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'FOOTER_ENQUIRY';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'FOOTER_ENQUIRY', 'For any enquiry, call us at {CONTACT}', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'FOOTER_ENQUIRY');
UPDATE config_general SET ConfigValue = 'விசாரணைகளுக்கு, {CONTACT} ஐ தொடர்பு கொள்ளவும்', UpdatedDate = NOW() WHERE BINARY ConfigKey = BINARY 'FOOTER_ENQUIRY_TAMIL';
INSERT INTO config_general (`ConfigKey`, `ConfigValue`, `Updatedby`, `UpdatedDate`) SELECT 'FOOTER_ENQUIRY_TAMIL', 'விசாரணைகளுக்கு, {CONTACT} ஐ தொடர்பு கொள்ளவும்', 1, NOW() FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM config_general WHERE BINARY ConfigKey = BINARY 'FOOTER_ENQUIRY_TAMIL');

SELECT Id, ConfigKey, LEFT(ConfigValue, 60) AS ConfigValue FROM config_general ORDER BY Id;
