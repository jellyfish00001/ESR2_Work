-- =============================================================================
-- auth_role：新增 AR_Barcode（手機條碼角色）（PostgreSQL）
-- 用途：角色權限管理（/ers/auth-user-role）可指派；module=AR 與 AR_FinanceAdmin 同範疇
-- 執行前請確認連線目標庫（Dev／QAS／PRD）與本機 Host Default 一致
-- 請將 YYYYMMDD 替換為實際執行日期（下方備份表名亦同）
--
-- 環境執行狀態（請隨實況維護）：
--   Dev ：已更新（手動）
--   QAS ：已更新（手動）
--   PRD ：未更新（正式上線時執行）
--
-- 建議執行順序：段一備份 → 段二執行前查詢確認 → 段三插入 → 段四執行後自查
-- 注意：主鍵欄位為 "Id"（大小寫敏感），不可寫成 id
-- =============================================================================


-- -----------------------------------------------------------------------------
-- 段一：建立備份表
-- -----------------------------------------------------------------------------

CREATE TABLE auth_role_bak_20260831 AS
SELECT * FROM auth_role;


-- -----------------------------------------------------------------------------
-- 段二：執行前查詢確認
-- -----------------------------------------------------------------------------

-- 2-1 目標 rolekey 應不存在（0 列）
SELECT rolekey, rolename, module, company, isdeleted, cdate, cuser
FROM auth_role
WHERE rolekey = 'AR_Barcode';

-- 2-2 對照：同模組 AR 既有角色
SELECT rolekey, rolename, module, company, isdeleted
FROM auth_role
WHERE module = 'AR'
  AND isdeleted = false
ORDER BY rolekey;


-- -----------------------------------------------------------------------------
-- 段三：插入角色定義（已存在則跳過）
-- -----------------------------------------------------------------------------

INSERT INTO auth_role (
  "Id", rolekey, rolename, module, company,
  cdate, cuser, mdate, muser, isdeleted
)
SELECT
  gen_random_uuid(),
  'AR_Barcode',
  '手機條碼',
  'AR',
  'All',
  now(),
  'SYSTEM',
  now(),
  'SYSTEM',
  false
WHERE NOT EXISTS (
  SELECT 1
  FROM auth_role
  WHERE rolekey = 'AR_Barcode'
    AND isdeleted = false
);


-- -----------------------------------------------------------------------------
-- 段四：執行後自查
-- -----------------------------------------------------------------------------

-- 4-1 應有 1 列
SELECT rolekey, rolename, module, company, isdeleted, cdate, cuser
FROM auth_role
WHERE rolekey = 'AR_Barcode';

-- 4-2 AR 模組角色一覽（含 AR_Barcode）
SELECT rolekey, rolename, module, company
FROM auth_role
WHERE module = 'AR'
  AND isdeleted = false
ORDER BY rolekey;

-- （可選）還原：自備份表回復後刪除誤插資料時使用，勿與段三同時執行
-- DELETE FROM auth_role WHERE rolekey = 'AR_Barcode' AND cuser = 'SYSTEM' AND cdate::date = CURRENT_DATE;
-- INSERT INTO auth_role SELECT * FROM auth_role_bak_20260831 a
-- WHERE NOT EXISTS (SELECT 1 FROM auth_role b WHERE b."Id" = a."Id");
