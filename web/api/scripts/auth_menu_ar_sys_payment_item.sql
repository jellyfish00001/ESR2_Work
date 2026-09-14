-- =============================================================================
-- auth_menu／auth_role_menu：ar-sys-payment-item（繳款事項維護）（PostgreSQL）
-- 用途：繳款作業 → 基本資料 下的葉節點；menukey 對齊前端 authID
-- 與 auth_menu_ar_mobile_barcode_master.sql 的差異：
--   barcode 為公共菜單（ispublic=true、無 role_menu）
--   本頁僅 Admin、AR_FinanceAdmin（ispublic=false + auth_role_menu）
-- 公司別來源：同層姊妹頁 ar-sys-account（不要用 proxy）
-- 執行前請確認連線目標庫（Dev／QAS／PRD）與本機 Host Default 一致
-- 請將 YYYYMMDD 替換為實際執行日期（下方備份表名亦同）
--
-- 環境執行狀態（請隨實況維護）：
--   Dev ：請隨實況
--   QAS ：role_menu 已補 Admin／AR_FinanceAdmin（2026-08-19）；若 ispublic 仍為 true 請重跑段三 UPDATE
--   PRD ：未更新
--
-- 建議執行順序：段一備份 → 段二執行前查詢確認 → 段三插入／更新 → 段四執行後自查
-- 注意：主鍵欄位為 "Id"（大小寫敏感），不可寫成 id
-- =============================================================================


-- -----------------------------------------------------------------------------
-- 段一：建立備份表
-- -----------------------------------------------------------------------------

CREATE TABLE auth_menu_bak_20260819 AS
SELECT * FROM auth_menu;

CREATE TABLE auth_role_menu_bak_20260819 AS
SELECT * FROM auth_role_menu;


-- -----------------------------------------------------------------------------
-- 段二：執行前查詢確認
-- -----------------------------------------------------------------------------

-- 2-1 欄位／現況：姊妹頁 ar-sys-account／目標 menukey
SELECT "Id", company, menukey, menuname, ispublic, isdeleted, cdate, cuser
FROM auth_menu
WHERE menukey IN ('ar-sys-account', 'ar-sys-payment-item')
ORDER BY menukey, company;

-- 2-2 筆數彙總
SELECT menukey, menuname, ispublic, isdeleted, COUNT(*) AS cnt
FROM auth_menu
WHERE menukey IN ('ar-sys-account', 'ar-sys-payment-item')
GROUP BY menukey, menuname, ispublic, isdeleted
ORDER BY menukey, ispublic, isdeleted;

-- 2-3 既有角色菜單（執行前目標應為 0）
SELECT rolekey, menukey, isdeleted, COUNT(*) AS cnt
FROM auth_role_menu
WHERE menukey = 'ar-sys-payment-item'
GROUP BY rolekey, menukey, isdeleted
ORDER BY rolekey, isdeleted;

-- 2-4 即將插入 auth_menu 的預覽（依 ar-sys-account 公司別；已存在者不列入）
SELECT
  'ar-sys-payment-item' AS menukey,
  '繳款事項維護' AS menuname,
  false AS ispublic,
  company,
  false AS isdeleted
FROM auth_menu
WHERE menukey = 'ar-sys-account'
  AND isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_menu x
    WHERE x.menukey = 'ar-sys-payment-item'
      AND x.company = auth_menu.company
      AND x.isdeleted = false
  )
ORDER BY company;

-- 2-5 即將插入 auth_role_menu 的預覽（Admin、AR_FinanceAdmin × 目標公司）
SELECT
  r.rolekey,
  'ar-sys-payment-item' AS menukey,
  m.company,
  false AS isdeleted
FROM auth_menu m
CROSS JOIN (
  SELECT 'Admin' AS rolekey
  UNION ALL
  SELECT 'AR_FinanceAdmin'
) r
WHERE m.menukey = 'ar-sys-payment-item'
  AND m.isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_role_menu x
    WHERE x.menukey = 'ar-sys-payment-item'
      AND x.rolekey = r.rolekey
      AND x.company = m.company
      AND x.isdeleted = false
  )
ORDER BY r.rolekey, m.company;


-- -----------------------------------------------------------------------------
-- 段三：插入／更新（已存在則跳過插入；既有公共列改為非公共）
-- -----------------------------------------------------------------------------

INSERT INTO auth_menu ("Id", menukey, menuname, ispublic, company, cdate, cuser, mdate, muser, isdeleted)
SELECT
  gen_random_uuid(),
  'ar-sys-payment-item',
  '繳款事項維護',
  false,
  company,
  now(),
  'SYSTEM',
  now(),
  'SYSTEM',
  false
FROM auth_menu
WHERE menukey = 'ar-sys-account'
  AND isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_menu x
    WHERE x.menukey = 'ar-sys-payment-item'
      AND x.company = auth_menu.company
      AND x.isdeleted = false
  );

-- QAS／Dev 若已先插入公共菜單，改為角色限制（barcode 腳本無此段）
UPDATE auth_menu
SET ispublic = false,
    menuname = '繳款事項維護',
    mdate = now(),
    muser = 'SYSTEM'
WHERE menukey = 'ar-sys-payment-item'
  AND isdeleted = false
  AND ispublic = true;

INSERT INTO auth_role_menu ("Id", rolekey, menukey, company, cdate, cuser, mdate, muser, isdeleted)
SELECT
  gen_random_uuid(),
  r.rolekey,
  'ar-sys-payment-item',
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
WHERE m.menukey = 'ar-sys-payment-item'
  AND m.isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_role_menu x
    WHERE x.menukey = 'ar-sys-payment-item'
      AND x.rolekey = r.rolekey
      AND x.company = m.company
      AND x.isdeleted = false
  );


-- -----------------------------------------------------------------------------
-- 段四：執行後自查
-- -----------------------------------------------------------------------------

-- 4-1 目標 menukey 應與 ar-sys-account 公司數接近，且 ispublic=false
SELECT menukey, ispublic, isdeleted, COUNT(*) AS cnt
FROM auth_menu
WHERE menukey IN ('ar-sys-account', 'ar-sys-payment-item')
  AND isdeleted = false
GROUP BY menukey, ispublic, isdeleted
ORDER BY menukey;

-- 4-2 角色菜單：Admin、AR_FinanceAdmin 各約與公司數相同
SELECT rolekey, menukey, isdeleted, COUNT(*) AS cnt
FROM auth_role_menu
WHERE menukey = 'ar-sys-payment-item'
  AND isdeleted = false
GROUP BY rolekey, menukey, isdeleted
ORDER BY rolekey;

-- 4-3 明細抽查
SELECT "Id", company, menukey, menuname, ispublic, isdeleted, cdate, cuser
FROM auth_menu
WHERE menukey = 'ar-sys-payment-item'
  AND isdeleted = false
ORDER BY company;

-- 4-4 缺漏公司（ar-sys-account 有、目標沒有）— 應為 0 列
SELECT p.company
FROM auth_menu p
WHERE p.menukey = 'ar-sys-account'
  AND p.isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_menu x
    WHERE x.menukey = 'ar-sys-payment-item'
      AND x.company = p.company
      AND x.isdeleted = false
  )
ORDER BY p.company;

-- （可選）還原：自備份表回復後刪除誤插資料時使用，勿與段三同時執行
-- DELETE FROM auth_role_menu WHERE menukey = 'ar-sys-payment-item' AND cuser = 'SYSTEM' AND cdate::date = CURRENT_DATE;
-- DELETE FROM auth_menu WHERE menukey = 'ar-sys-payment-item' AND cuser = 'SYSTEM' AND cdate::date = CURRENT_DATE;
-- INSERT INTO auth_menu SELECT * FROM auth_menu_bak_20260819 a
-- WHERE NOT EXISTS (SELECT 1 FROM auth_menu b WHERE b."Id" = a."Id");
-- INSERT INTO auth_role_menu SELECT * FROM auth_role_menu_bak_20260819 a
-- WHERE NOT EXISTS (SELECT 1 FROM auth_role_menu b WHERE b."Id" = a."Id");
