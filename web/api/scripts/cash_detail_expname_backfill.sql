-- =============================================================================
-- cash_detail expname 歷史資料一次性洗檔腳本（PostgreSQL）
-- 用途：將 cash_detail.expname 更正為依公司別 area 的費用類別名稱（bd_expense）
-- 執行前請先於測試環境驗證；執行後本腳本不再需要保留使用
-- 請將 YYYYMMDD 替換為實際執行日期
--
-- 建議執行順序：段一備份 → 段二 NULL 正規化 → 段三-1 補情景欄位 → 段三-2 全量洗 expname → 段四自查
-- =============================================================================

-- -----------------------------------------------------------------------------
-- 段一：建立備份表
-- -----------------------------------------------------------------------------

CREATE TABLE cash_detail_bak_20260618 AS
SELECT * FROM cash_detail;

-- 執行前可自查：情景/費用類別皆空的明細（例：Uber 需先補 expcode）
-- SELECT * FROM cash_detail
-- WHERE (expname = '' OR expname IS NULL)
--   AND (senarioname = '' OR senarioname IS NULL);

-- -----------------------------------------------------------------------------
-- 段二：準備階段 — 將 expname / senarioname 的 NULL 改為空字串
-- -----------------------------------------------------------------------------
-- 後續前後端必填驗證以「空值」判斷為主；先統一為 ''，避免殘留 NULL 與洗資料邏輯不一致。
-- 執行前自查（可選）：
-- SELECT COUNT(*) FROM cash_detail WHERE expname IS NULL OR senarioname IS NULL;

UPDATE cash_detail
SET
  expname     = COALESCE(expname, ''),
  senarioname = COALESCE(senarioname, '')
WHERE expname IS NULL
   OR senarioname IS NULL;

-- 執行後確認應為 0：
-- SELECT COUNT(*) FROM cash_detail WHERE expname IS NULL OR senarioname IS NULL;

-- -----------------------------------------------------------------------------
-- 段三-1：補齊 senarioname / expcode（僅 senarioid 仍可對應 bd_expense_senario 者）
-- -----------------------------------------------------------------------------
-- 情景主檔已刪除的明細不會被本段更新；expname 改由段三-2 依 expcode 處理。

UPDATE cash_detail cd
SET
  senarioname = COALESCE(NULLIF(TRIM(cd.senarioname), ''), bes.senarioname),
  expcode     = COALESCE(NULLIF(TRIM(cd.expcode), ''), bes.expensecode)
FROM bd_expense_senario bes
WHERE cd.senarioid = bes."Id"
  AND cd.senarioid IS NOT NULL;

-- -----------------------------------------------------------------------------
-- 段三-2：全量更新 expname — detail.expcode → bd_expense.expense_code（依公司 area）
-- -----------------------------------------------------------------------------
-- 與後端 GetExpenseNameByCodeAndArea 一致；不依 senarioid，避免情景已刪除對應不到。
-- PostgreSQL 注意：UPDATE 目標表別名 cd 不可出現在 FROM 的 JOIN ON 中，關聯條件請寫在 WHERE。
--
-- 執行前預覽（可選）：
-- SELECT cd."Id", cd.rno, cd.seq, cd.expcode, cd.expname AS expname_before,
--        bcc.area,
--        CASE UPPER(TRIM(bcc.area))
--          WHEN 'CN' THEN COALESCE(NULLIF(TRIM(be.expense_name_zhcn), ''), be.expense_name)
--          WHEN 'TW' THEN COALESCE(NULLIF(TRIM(be.expense_name_zhtw), ''), be.expense_name)
--          WHEN 'VN' THEN COALESCE(NULLIF(TRIM(be.expense_name_vn), ''), be.expense_name)
--          ELSE be.expense_name
--        END AS expname_after
-- FROM cash_detail cd
-- JOIN cash_head ch ON ch.rno = cd.rno
-- JOIN bd_company_category bcc ON bcc.company_category = ch.company
-- JOIN bd_expense be ON be.expense_code = NULLIF(TRIM(cd.expcode), '')
-- WHERE NULLIF(TRIM(cd.expcode), '') IS NOT NULL;

UPDATE cash_detail cd
SET
  expname = CASE UPPER(TRIM(bcc.area))
              WHEN 'CN' THEN COALESCE(NULLIF(TRIM(be.expense_name_zhcn), ''), be.expense_name)
              WHEN 'TW' THEN COALESCE(NULLIF(TRIM(be.expense_name_zhtw), ''), be.expense_name)
              WHEN 'VN' THEN COALESCE(NULLIF(TRIM(be.expense_name_vn), ''), be.expense_name)
              ELSE be.expense_name
            END
FROM cash_head ch,
     bd_company_category bcc,
     bd_expense be
WHERE ch.rno = cd.rno
  AND bcc.company_category = ch.company
  AND be.expense_code = NULLIF(TRIM(cd.expcode), '')
  AND NULLIF(TRIM(cd.expcode), '') IS NOT NULL;

-- -----------------------------------------------------------------------------
-- 段四：執行後建議自查
-- -----------------------------------------------------------------------------
-- 仍與 senarioname 相同者（應大幅下降，同名巧合除外）：
-- SELECT COUNT(*) FROM cash_detail cd
-- WHERE NULLIF(TRIM(cd.expcode), '') IS NOT NULL
--   AND cd.expname = cd.senarioname;
--
-- expcode 有值但無法對應 bd_expense（需人工處理）：
-- SELECT cd."Id", cd.rno, cd.seq, cd.expcode, cd.expname, cd.senarioname
-- FROM cash_detail cd
-- LEFT JOIN bd_expense be ON be.expense_code = NULLIF(TRIM(cd.expcode), '')
-- WHERE NULLIF(TRIM(cd.expcode), '') IS NOT NULL
--   AND be.expense_code IS NULL;
--
-- expcode 為空、expname / senarioname 仍缺者（需人工補 expcode 或情景）：
-- SELECT cd."Id", cd.rno, cd.seq, cd.expcode, cd.expname, cd.senarioname, cd.senarioid
-- FROM cash_detail cd
-- WHERE NULLIF(TRIM(cd.expcode), '') IS NULL
--   AND (cd.expname = '' OR cd.senarioname = '');
