-- =============================================================================
-- auth_menu／auth_role_menu：ar-sys-account（繳款會科維護）（PostgreSQL）
-- 用途：繳款作業 → 基本資料 下的葉節點；menukey 對齊前端 authID
-- 權限：僅 Admin、AR_FinanceAdmin（ispublic=false + auth_role_menu）
-- 公司別來源：既有 ar-sys-account 列；若無列則依 proxy 公共菜單公司別補齊
-- 執行前請確認連線目標庫（Dev／QAS／PRD）與本機 Host Default 一致
-- 請將 YYYYMMDD 替換為實際執行日期（下方備份表名亦同）
--
-- 環境執行狀態（請隨實況維護）：
--   Dev ：請隨實況
--   QAS ：請隨實況
--   PRD ：未更新
--
-- 建議執行順序：段一備份 → 段二執行前查詢確認 → 段三插入／更新 → 段四執行後自查
-- 注意：主鍵欄位為 "Id"（大小寫敏感），不可寫成 id
-- =============================================================================


-- -----------------------------------------------------------------------------
-- 段一：建立備份表
-- -----------------------------------------------------------------------------

CREATE TABLE auth_menu_bak_20260915 AS
SELECT * FROM auth_menu;

CREATE TABLE auth_role_menu_bak_20260915 AS
SELECT * FROM auth_role_menu;


-- -----------------------------------------------------------------------------
-- 段二：執行前查詢確認
-- -----------------------------------------------------------------------------

-- 2-1 欄位／現況
SELECT "Id", company, menukey, menuname, ispublic, isdeleted, cdate, cuser
FROM auth_menu
WHERE menukey = 'ar-sys-account'
ORDER BY company;

-- 2-2 筆數彙總
SELECT menukey, menuname, ispublic, isdeleted, COUNT(*) AS cnt
FROM auth_menu
WHERE menukey = 'ar-sys-account'
GROUP BY menukey, menuname, ispublic, isdeleted
ORDER BY ispublic, isdeleted;

-- 2-3 既有角色菜單
SELECT rolekey, menukey, isdeleted, COUNT(*) AS cnt
FROM auth_role_menu
WHERE menukey = 'ar-sys-account'
GROUP BY rolekey, menukey, isdeleted
ORDER BY rolekey, isdeleted;

-- 2-4 即將插入 auth_menu 的預覽（依 proxy 公司別；已存在者不列入）
SELECT
  'ar-sys-account' AS menukey,
  '繳款會科維護' AS menuname,
  false AS ispublic,
  company,
  false AS isdeleted
FROM auth_menu
WHERE menukey = 'proxy'
  AND isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_menu x
    WHERE x.menukey = 'ar-sys-account'
      AND x.company = auth_menu.company
      AND x.isdeleted = false
  )
ORDER BY company;

-- 2-5 即將插入 auth_role_menu 的預覽（Admin、AR_FinanceAdmin × 目標公司）
SELECT
  r.rolekey,
  'ar-sys-account' AS menukey,
  m.company,
  false AS isdeleted
FROM auth_menu m
CROSS JOIN (
  SELECT 'Admin' AS rolekey
  UNION ALL
  SELECT 'AR_FinanceAdmin'
) r
WHERE m.menukey = 'ar-sys-account'
  AND m.isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_role_menu x
    WHERE x.menukey = 'ar-sys-account'
      AND x.rolekey = r.rolekey
      AND x.company = m.company
      AND x.isdeleted = false
  )
ORDER BY r.rolekey, m.company;


-- -----------------------------------------------------------------------------
-- 段三：插入／更新
-- -----------------------------------------------------------------------------

INSERT INTO auth_menu ("Id", menukey, menuname, ispublic, company, cdate, cuser, mdate, muser, isdeleted)
SELECT
  gen_random_uuid(),
  'ar-sys-account',
  '繳款會科維護',
  false,
  company,
  now(),
  'SYSTEM',
  now(),
  'SYSTEM',
  false
FROM auth_menu
WHERE menukey = 'proxy'
  AND isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_menu x
    WHERE x.menukey = 'ar-sys-account'
      AND x.company = auth_menu.company
      AND x.isdeleted = false
  );

UPDATE auth_menu
SET ispublic = false,
    menuname = '繳款會科維護',
    mdate = now(),
    muser = 'SYSTEM'
WHERE menukey = 'ar-sys-account'
  AND isdeleted = false
  AND (ispublic = true OR menuname IS DISTINCT FROM '繳款會科維護');

INSERT INTO auth_role_menu ("Id", rolekey, menukey, company, cdate, cuser, mdate, muser, isdeleted)
SELECT
  gen_random_uuid(),
  r.rolekey,
  'ar-sys-account',
  m.company,
  now(),
  'SYSTEM',
  now(),
  'SYSTEM',
  false
FROM auth_menu m
CROSS JOIN (
  SELECT 'Admin' AS rolekey
  UNION ALL
  SELECT 'AR_FinanceAdmin'
) r
WHERE m.menukey = 'ar-sys-account'
  AND m.isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_role_menu x
    WHERE x.menukey = 'ar-sys-account'
      AND x.rolekey = r.rolekey
      AND x.company = m.company
      AND x.isdeleted = false
  );


-- -----------------------------------------------------------------------------
-- 段四：執行後自查
-- -----------------------------------------------------------------------------

-- 4-1 menukey 應 ispublic=false、menuname=繳款會科維護
SELECT menukey, menuname, ispublic, isdeleted, COUNT(*) AS cnt
FROM auth_menu
WHERE menukey = 'ar-sys-account'
  AND isdeleted = false
GROUP BY menukey, menuname, ispublic, isdeleted;

-- 4-2 角色菜單：Admin、AR_FinanceAdmin 各約與公司數相同
SELECT rolekey, menukey, isdeleted, COUNT(*) AS cnt
FROM auth_role_menu
WHERE menukey = 'ar-sys-account'
  AND isdeleted = false
GROUP BY rolekey, menukey, isdeleted
ORDER BY rolekey;

-- 4-3 明細抽查
SELECT "Id", company, menukey, menuname, ispublic, isdeleted, cdate, cuser
FROM auth_menu
WHERE menukey = 'ar-sys-account'
  AND isdeleted = false
ORDER BY company;
