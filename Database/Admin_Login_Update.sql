-- ============================================================================
-- Admin login change (Super Admin, UserId = 1)
--   New : admin@pixous.tech / Admin@123
--   Old : tahdcoedp@gmail.comm / 12345678  (stops working)
--
-- The password is stored AES-encrypted by Utils.EncryptDecrypt with the
-- AESJWT Key/IV from appsettings.json. 'Ax+zS3dYe4CyOHPqHLqmYA==' is Admin@123
-- encrypted with the AESJWT Key/IV in this repository's appsettings.json.
-- If the server's appsettings.json has a different AESJWT Key/IV, the new
-- password will not work.
--
-- Safe to run more than once. Other users are not touched.
-- Run on the database the app uses (select it first in phpMyAdmin / Workbench).
-- ============================================================================

SET NAMES utf8mb4;

-- 1. Backup of the rows that change (kept in case you need to undo).
--    IF NOT EXISTS: running the script a second time keeps the first (original) backup.
CREATE TABLE IF NOT EXISTS account_logindetails_bkp_admin AS SELECT * FROM account_logindetails WHERE UserId = 1;
CREATE TABLE IF NOT EXISTS account_userdetails_bkp_admin AS SELECT * FROM account_userdetails WHERE Id = 1;

START TRANSACTION;

-- 2. If there is no admin@pixous.tech login yet, rename the tahdcoedp@gmail.comm login to it
SET @has_new := (SELECT COUNT(*) FROM account_logindetails WHERE UserId = 1 AND UserName = 'admin@pixous.tech');
UPDATE account_logindetails
   SET UserName = 'admin@pixous.tech'
 WHERE @has_new = 0 AND UserId = 1 AND UserName = 'tahdcoedp@gmail.comm'
 LIMIT 1;

-- 3. Password Admin@123
UPDATE account_logindetails
   SET Password = 'Ax+zS3dYe4CyOHPqHLqmYA=='
 WHERE UserId = 1 AND UserName = 'admin@pixous.tech';

-- 4. Remove the old tahdcoedp@gmail.comm login of the same user
DELETE FROM account_logindetails
 WHERE UserId = 1 AND UserName = 'tahdcoedp@gmail.comm';

-- 5. Profile email (used by "Forgot password")
UPDATE account_userdetails
   SET Email = 'admin@pixous.tech'
 WHERE Id = 1;

COMMIT;

-- 6. Check: admin@pixous.tech with password_ok = 1, Email = admin@pixous.tech
SELECT Id, UserId, UserName, (Password = 'Ax+zS3dYe4CyOHPqHLqmYA==') AS password_ok
  FROM account_logindetails WHERE UserId = 1;
SELECT Id, FirstName, Email FROM account_userdetails WHERE Id = 1;

-- Undo (only if needed):
--   DELETE FROM account_logindetails WHERE UserId = 1;
--   INSERT INTO account_logindetails SELECT * FROM account_logindetails_bkp_admin;
--   UPDATE account_userdetails u JOIN account_userdetails_bkp_admin b ON b.Id = u.Id SET u.Email = b.Email;
-- When everything works, the backup tables can be dropped:
--   DROP TABLE account_logindetails_bkp_admin; DROP TABLE account_userdetails_bkp_admin;
