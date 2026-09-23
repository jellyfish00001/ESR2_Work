-- =============================================================================
-- mailtemple：新增 module（AP/AR 模組）並複製現行範本為 AR（PostgreSQL）
-- 用途：
--   1. 新增欄位 module varchar(10)，備註 AP/AR 模組
--   2. 將目前既有資料標為 AP（現況即費用報銷範本）
--   3. 複製一份相同內容，module 改為 AR（線上繳款範本）
-- 執行前請確認連線目標庫（Dev／QAS／PRD）與本機 Host Default 一致
-- 請將 YYYYMMDD 替換為實際執行日期（下方備份表名亦同）
--
-- 環境執行狀態（請隨實況維護）：
--   Dev ：未更新
--   QAS ：未更新
--   PRD ：未更新
--
-- 建議執行順序：段一備份 → 段二執行前查詢確認 → 段三加欄／標 AP／複製 AR → 段四執行後自查
-- 注意：主鍵欄位為 "Id"（大小寫敏感），不可寫成 id
-- 可重跑：僅補空的 module 為 AP；已有對應 AR 列則不再插入
-- =============================================================================


-- -----------------------------------------------------------------------------
-- 段一：建立備份表
-- -----------------------------------------------------------------------------

CREATE TABLE mailtemple_bak_20260917 AS
SELECT * FROM mailtemple;


-- -----------------------------------------------------------------------------
-- 段二：執行前查詢確認
-- -----------------------------------------------------------------------------

-- 2-1 現況筆數／是否已有 module 欄
SELECT COUNT(*) AS total_cnt
FROM mailtemple;

SELECT column_name, data_type, character_maximum_length, col_description(c.oid, a.attnum) AS column_comment
FROM information_schema.columns col
JOIN pg_class c ON c.relname = col.table_name AND c.relkind = 'r'
JOIN pg_attribute a ON a.attrelid = c.oid AND a.attname = col.column_name AND a.attnum > 0 AND NOT a.attisdropped
WHERE col.table_schema = 'public'
  AND col.table_name = 'mailtemple'
ORDER BY col.ordinal_position;

-- 2-2 若欄位已存在：目前 module 分佈
-- SELECT COALESCE(module, '(null)') AS module, COUNT(*) AS cnt
-- FROM mailtemple
-- GROUP BY module
-- ORDER BY module;


-- -----------------------------------------------------------------------------
-- 段三：加欄、現況標 AP、複製 AR
-- -----------------------------------------------------------------------------

ALTER TABLE mailtemple
    ADD COLUMN IF NOT EXISTS module varchar(10);

COMMENT ON COLUMN mailtemple.module IS 'AP/AR 模組';

-- 3-1 現行資料標為 AP（已是 AP／AR 的列不覆寫）
UPDATE mailtemple
SET
    module = 'AP',
    mdate = NOW()
WHERE module IS NULL
   OR btrim(module) = '';

-- 3-2 複製 AP 列為 AR（新 Id；其餘欄位原樣；已有對應 AR 則略過）
INSERT INTO mailtemple (
    "Id",
    mailtype,
    subject,
    mailmsg,
    seq,
    apid,
    helpdesk,
    language,
    company,
    cdate,
    cuser,
    mdate,
    muser,
    isdeleted,
    module
)
SELECT
    gen_random_uuid(),
    src.mailtype,
    src.subject,
    src.mailmsg,
    src.seq,
    src.apid,
    src.helpdesk,
    src.language,
    src.company,
    src.cdate,
    src.cuser,
    NOW(),
    src.muser,
    src.isdeleted,
    'AR'
FROM mailtemple src
WHERE src.module = 'AP'
  AND NOT EXISTS (
        SELECT 1
        FROM mailtemple dst
        WHERE dst.module = 'AR'
          AND dst.mailtype = src.mailtype
          AND dst.seq = src.seq
          AND dst.isdeleted = src.isdeleted
          AND COALESCE(dst.company, '') = COALESCE(src.company, '')
          AND COALESCE(dst.language, '') = COALESCE(src.language, '')
          AND COALESCE(dst.apid, '') = COALESCE(src.apid, '')
    );


-- -----------------------------------------------------------------------------
-- 段四：執行後自查
-- -----------------------------------------------------------------------------

-- 4-1 module 分佈（AP／AR 筆數應接近；AR 為本次複製）
SELECT COALESCE(module, '(null)') AS module, COUNT(*) AS cnt
FROM mailtemple
GROUP BY module
ORDER BY module;

-- 4-2 有效列：同一 mailtype + company + language + seq + apid 應同時有 AP、AR
SELECT
    mailtype,
    company,
    language,
    seq,
    apid,
    COUNT(*) FILTER (WHERE module = 'AP' AND isdeleted = false) AS ap_cnt,
    COUNT(*) FILTER (WHERE module = 'AR' AND isdeleted = false) AS ar_cnt
FROM mailtemple
GROUP BY mailtype, company, language, seq, apid
HAVING COUNT(*) FILTER (WHERE module = 'AP' AND isdeleted = false)
     <> COUNT(*) FILTER (WHERE module = 'AR' AND isdeleted = false)
ORDER BY mailtype, company, language, seq;

-- 4-3 抽樣對照
SELECT "Id", company, mailtype, seq, language, apid, module, isdeleted, subject
FROM mailtemple
WHERE isdeleted = false
ORDER BY mailtype, company, language, seq, module
LIMIT 50;
