-- ============================================================================
-- Configuration -> General -> "Scheme Icons"
--   * adds the configuration category SCHEMEICON (Category "Scheme Icons")
--   * adds the 55 images already in wwwroot/SchemeGroupIcons as Scheme Icons,
--     so the Scheme Group -> Icon dropdown keeps showing them
-- Icons uploaded later from the Configuration page are saved into the same folder.
--
-- Safe to run more than once (nothing is added twice). Other data is not changed.
-- Run on the database the app uses (select it first in phpMyAdmin / Workbench).
-- On the server, make sure wwwroot/SchemeGroupIcons contains these files and that
-- the IIS app pool user can write to it (for uploads).
-- ============================================================================

SET NAMES utf8mb4;

-- 1. Category (General, visible, not a child, no code)
INSERT INTO master_configuration_category
    (Category, Category_Ta, IsVisible, IsChild, ParentId, IsDependent, CategoryCode, IsGeneralCategory, HasCode, CreatedBy, CreatedDate)
SELECT 'Scheme Icons', 'திட்ட சின்னங்கள்', b'1', b'0', 0, b'0', 'SCHEMEICON', b'1', b'0', 1, NOW()
 WHERE NOT EXISTS (SELECT 1 FROM master_configuration_category WHERE CategoryCode = 'SCHEMEICON');

SET @iconCategoryId := (SELECT Id FROM master_configuration_category WHERE CategoryCode = 'SCHEMEICON' LIMIT 1);

-- 2. Existing icon files (General: IsGeneral = 1, SchemeId = -2, like the other general values)
INSERT INTO master_configuration_values (CategoryId, Value, Value_Ta, IsGeneral, SchemeId, CreatedBy, CreatedDate, Code)
SELECT @iconCategoryId, f.Value, '', 1, -2, 1, CURDATE(), NULL
  FROM (
    SELECT 'agriculture (1).png' AS Value
    UNION ALL
    SELECT 'agriculture (2).png' AS Value
    UNION ALL
    SELECT 'agriculture (3).png' AS Value
    UNION ALL
    SELECT 'agriculture (4).png' AS Value
    UNION ALL
    SELECT 'agriculture (5).png' AS Value
    UNION ALL
    SELECT 'Agriculture.png' AS Value
    UNION ALL
    SELECT 'CM arise.jpg' AS Value
    UNION ALL
    SELECT 'education (1).png' AS Value
    UNION ALL
    SELECT 'education loan.png' AS Value
    UNION ALL
    SELECT 'education real.png' AS Value
    UNION ALL
    SELECT 'education.png' AS Value
    UNION ALL
    SELECT 'Education_2.png' AS Value
    UNION ALL
    SELECT 'Electric.png' AS Value
    UNION ALL
    SELECT 'farmhouse.png' AS Value
    UNION ALL
    SELECT 'finance (1).png' AS Value
    UNION ALL
    SELECT 'finance (2).png' AS Value
    UNION ALL
    SELECT 'Finance (3).png' AS Value
    UNION ALL
    SELECT 'finance (4).png' AS Value
    UNION ALL
    SELECT 'finance (5).png' AS Value
    UNION ALL
    SELECT 'FinancialAssistance.jpg' AS Value
    UNION ALL
    SELECT 'graduation-cap.png' AS Value
    UNION ALL
    SELECT 'hands.png' AS Value
    UNION ALL
    SELECT 'india (1).png' AS Value
    UNION ALL
    SELECT 'india (2).png' AS Value
    UNION ALL
    SELECT 'india(3).png' AS Value
    UNION ALL
    SELECT 'INDIAN logo.png' AS Value
    UNION ALL
    SELECT 'light-bulb (1).png' AS Value
    UNION ALL
    SELECT 'light-bulb (2).png' AS Value
    UNION ALL
    SELECT 'light-bulb (3).png' AS Value
    UNION ALL
    SELECT 'light-bulb (4).png' AS Value
    UNION ALL
    SELECT 'light-bulb (5).png' AS Value
    UNION ALL
    SELECT 'light-bulb (6).png' AS Value
    UNION ALL
    SELECT 'loan logo.png' AS Value
    UNION ALL
    SELECT 'nannilam own contibution.jpg' AS Value
    UNION ALL
    SELECT 'Nannilam.jpg' AS Value
    UNION ALL
    SELECT 'NSFDC.png' AS Value
    UNION ALL
    SELECT 'Picture1.png' AS Value
    UNION ALL
    SELECT 'Picture2.png' AS Value
    UNION ALL
    SELECT 'Picture3.png' AS Value
    UNION ALL
    SELECT 'pm ajay.jpg' AS Value
    UNION ALL
    SELECT 'reading.png' AS Value
    UNION ALL
    SELECT 'scholarship.png' AS Value
    UNION ALL
    SELECT 'science.png' AS Value
    UNION ALL
    SELECT 'special.png' AS Value
    UNION ALL
    SELECT 'special-offer (1).png' AS Value
    UNION ALL
    SELECT 'special-offer (2).png' AS Value
    UNION ALL
    SELECT 'special-offer (3).png' AS Value
    UNION ALL
    SELECT 'special-offer (4).png' AS Value
    UNION ALL
    SELECT 'special-offer (5).png' AS Value
    UNION ALL
    SELECT 'special-offer (6).png' AS Value
    UNION ALL
    SELECT 'special-offer.png' AS Value
    UNION ALL
    SELECT 'tea.png' AS Value
    UNION ALL
    SELECT 'TN logo.png' AS Value
    UNION ALL
    SELECT 'Welfare.png' AS Value
    UNION ALL
    SELECT 'WelfareFund.png' AS Value
  ) f
 WHERE NOT EXISTS (SELECT 1 FROM master_configuration_values v
                    WHERE v.CategoryId = @iconCategoryId AND v.Value = f.Value AND IFNULL(v.Deletedby, 0) = 0);

-- 3. Icons used by scheme groups that are not in the list yet (e.g. files that exist only on the server)
INSERT INTO master_configuration_values (CategoryId, Value, Value_Ta, IsGeneral, SchemeId, CreatedBy, CreatedDate, Code)
SELECT DISTINCT @iconCategoryId, g.IconName, '', 1, -2, 1, CURDATE(), NULL
  FROM config_scheme_group_master g
 WHERE IFNULL(g.IconName, '') <> '' AND g.DeletedDate IS NULL
   AND NOT EXISTS (SELECT 1 FROM master_configuration_values v
                    WHERE v.CategoryId = @iconCategoryId AND v.Value = g.IconName AND IFNULL(v.Deletedby, 0) = 0);

-- 4. Check
SELECT Id, Category, CategoryCode FROM master_configuration_category WHERE CategoryCode = 'SCHEMEICON';
SELECT COUNT(*) AS scheme_icons FROM master_configuration_values WHERE CategoryId = @iconCategoryId AND IFNULL(Deletedby, 0) = 0;