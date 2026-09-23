-- =============================================================================
-- auth_menu 補公共菜單：ar-mobile-barcode-master（手機條碼主檔）（PostgreSQL）
-- 用途：個人中心全員可見；menukey 對齊前端 authID
-- 執行前請確認連線目標庫（Dev／QAS／PRD）與本機 Host Default 一致
-- 請將 YYYYMMDD 替換為實際執行日期（下方備份表名亦同）
--
-- 環境執行狀態（請隨實況維護）：
--   Dev ：已更新
--   QAS ：已更新
--   PRD ：未更新（正式上線時執行）
--
-- 建議執行順序：段一備份 → 段二執行前查詢確認 → 段三插入 → 段四執行後自查
-- 注意：auth_menu 主鍵欄位為 "Id"（大小寫敏感），不可寫成 id
-- =============================================================================


-- -----------------------------------------------------------------------------
-- 段一：建立備份表
-- -----------------------------------------------------------------------------

CREATE TABLE auth_menu_bak_20260817 AS
SELECT * FROM auth_menu;


-- -----------------------------------------------------------------------------
-- 段二：執行前查詢確認
-- -----------------------------------------------------------------------------

-- 2-1 欄位／現況：proxy／my-invoices／目標 menukey
SELECT "Id", company, menukey, menuname, ispublic, isdeleted, cdate, cuser
FROM auth_menu
WHERE menukey IN ('proxy', 'my-invoices', 'ar-mobile-barcode-master')
ORDER BY menukey, company;

-- 2-2 筆數彙總（目標 menukey 執行前應為 0）
SELECT menukey, ispublic, isdeleted, COUNT(*) AS cnt
FROM auth_menu
WHERE menukey IN ('proxy', 'my-invoices', 'ar-mobile-barcode-master')
GROUP BY menukey, ispublic, isdeleted
ORDER BY menukey, ispublic, isdeleted;

-- 2-3 即將插入的預覽（依 proxy 公共菜單公司別；已存在者不列入）
SELECT
  'ar-mobile-barcode-master' AS menukey,
  '手機條碼主檔' AS menuname,
  true AS ispublic,
  company,
  false AS isdeleted
FROM auth_menu
WHERE menukey = 'proxy'
  AND ispublic = true
  AND isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_menu x
    WHERE x.menukey = 'ar-mobile-barcode-master'
      AND x.company = auth_menu.company
      AND x.isdeleted = false
  )
ORDER BY company;


-- -----------------------------------------------------------------------------
-- 段三：插入公共菜單（依 proxy 公司別複製；已存在則跳過）
-- -----------------------------------------------------------------------------

INSERT INTO auth_menu ("Id", menukey, menuname, ispublic, company, cdate, cuser, mdate, muser, isdeleted)
SELECT
  gen_random_uuid(),
  'ar-mobile-barcode-master',
  '手機條碼主檔',
  true,
  company,
  now(),
  'SYSTEM',
  now(),
  'SYSTEM',
  false
FROM auth_menu
WHERE menukey = 'proxy'
  AND ispublic = true
  AND isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_menu x
    WHERE x.menukey = 'ar-mobile-barcode-master'
      AND x.company = auth_menu.company
      AND x.isdeleted = false
  );


-- -----------------------------------------------------------------------------
-- 段四：執行後自查
-- -----------------------------------------------------------------------------

-- 4-1 目標 menukey 應與 proxy 公共筆數接近（同公司別）
SELECT menukey, ispublic, isdeleted, COUNT(*) AS cnt
FROM auth_menu
WHERE menukey IN ('proxy', 'ar-mobile-barcode-master')
  AND ispublic = true
  AND isdeleted = false
GROUP BY menukey, ispublic, isdeleted
ORDER BY menukey;

-- 4-2 明細抽查
SELECT "Id", company, menukey, menuname, ispublic, isdeleted, cdate, cuser
FROM auth_menu
WHERE menukey = 'ar-mobile-barcode-master'
  AND isdeleted = false
ORDER BY company;

-- 4-3 缺漏公司（proxy 有、目標沒有）— 應為 0 列
SELECT p.company
FROM auth_menu p
WHERE p.menukey = 'proxy'
  AND p.ispublic = true
  AND p.isdeleted = false
  AND NOT EXISTS (
    SELECT 1
    FROM auth_menu x
    WHERE x.menukey = 'ar-mobile-barcode-master'
      AND x.company = p.company
      AND x.isdeleted = false
  )
ORDER BY p.company;

-- （可選）還原：自備份表回復後刪除誤插資料時使用，勿與段三同時執行
-- DELETE FROM auth_menu WHERE menukey = 'ar-mobile-barcode-master' AND cuser = 'SYSTEM' AND cdate::date = CURRENT_DATE;
-- INSERT INTO auth_menu SELECT * FROM auth_menu_bak_20260817 a
-- WHERE NOT EXISTS (SELECT 1 FROM auth_menu b WHERE b."Id" = a."Id");
