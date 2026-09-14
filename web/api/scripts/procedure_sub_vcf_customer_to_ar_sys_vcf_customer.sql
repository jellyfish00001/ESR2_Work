-- =============================================================================
-- 客戶主檔同步 procedure
-- 來源暫存：sub_vcf_customer → 主表：ar_sys_vcf_customer
--
-- 【在整體 Job 中的位置】
-- VcfCustomerSyncDomainService 完成 API → sub upsert 後，由 C# CALL 本 procedure
-- 畫面「Customer Code主檔」查詢／下載讀取 ar_sys_vcf_customer（isdeleted = false）
--
-- 【主表更新方式（非 UPDATE 覆寫）】
-- 1. 自 sub 依 customer_code 取 last_update 最新一筆
-- 2. 與主表有效列比對，找出「新增／名稱變更／來源時間變更」的代碼
-- 3. 異動代碼：現行有效列 isdeleted=true（軟刪，留歷史）→ INSERT 新有效列
-- 4. 新列 customer_name ← sub.customer_name1；mdate ← sub.last_update（來源時間）
--
-- 【異動判斷條件（滿足任一即寫入 delta）】
-- - 主表無該 customer_code 的有效列（isdeleted=false）
-- - customer_name1 與主表 customer_name 不同
-- - sub.last_update 與主表 mdate 不同（或主表 mdate 為空）
--
-- 【時間比對注意】
-- 只比 sub.last_update 與主表 mdate（視為來源異動時間）
-- 不要用 cdate 當水位：cdate 是 ERS 寫入時間，常比 last_update 新而誤判「無需更新」
-- =============================================================================

CREATE OR REPLACE PROCEDURE public.procedure_sub_vcf_customer_to_ar_sys_vcf_customer()
LANGUAGE plpgsql
AS $procedure$
DECLARE
    sub_count INTEGER;
    delta_count INTEGER;
BEGIN
    -- 1) 暫存無資料則不更新主表
    SELECT COUNT(*) INTO sub_count FROM public.sub_vcf_customer;
    IF sub_count = 0 THEN
        RAISE NOTICE 'No data found in sub_vcf_customer, procedure terminated';
        RETURN;
    END IF;

    -- 2) 暫存同代碼多列時只取 last_update 最新一筆
    CREATE TEMP TABLE tmp_sub_vcf_customer_latest ON COMMIT DROP AS
    SELECT DISTINCT ON (btrim(s.customer_code))
        s."Id",
        btrim(s.customer_code) AS customer_code,
        s.customer_name1,
        s.last_update
    FROM public.sub_vcf_customer s
    WHERE s.customer_code IS NOT NULL
      AND btrim(s.customer_code) <> ''
    ORDER BY btrim(s.customer_code), s.last_update DESC NULLS LAST, s."Id" DESC;

    -- 3) 找出需寫入主表的異動代碼
    CREATE TEMP TABLE tmp_vcf_customer_delta ON COMMIT DROP AS
    SELECT
        s.customer_code,
        s.customer_name1,
        s.last_update
    FROM tmp_sub_vcf_customer_latest s
    LEFT JOIN public.ar_sys_vcf_customer m
        ON btrim(m.customer_code) = s.customer_code
       AND m.isdeleted = false
    WHERE m."Id" IS NULL
       OR COALESCE(s.customer_name1, '') IS DISTINCT FROM COALESCE(m.customer_name, '')
       OR (
            s.last_update IS NOT NULL
            AND (
                m.mdate IS NULL
                OR s.last_update IS DISTINCT FROM m.mdate
            )
          );

    SELECT COUNT(*) INTO delta_count FROM tmp_vcf_customer_delta;
    IF delta_count = 0 THEN
        RAISE NOTICE 'No delta rows for ar_sys_vcf_customer, procedure terminated';
        RETURN;
    END IF;

    RAISE NOTICE 'Vcf customer delta_count: %', delta_count;

    -- 4) 異動代碼之現行有效列改為軟刪除（留下歷史）
    UPDATE public.ar_sys_vcf_customer m
    SET
        isdeleted = true,
        muser = 'system'
        -- 軟刪不改 mdate，避免把來源時間蓋成 now 造成下次比對混亂
    FROM tmp_vcf_customer_delta d
    WHERE btrim(m.customer_code) = d.customer_code
      AND m.isdeleted = false;

    -- 5) 寫入新的有效列（mdate = 來源 last_update）
    INSERT INTO public.ar_sys_vcf_customer (
        "Id",
        customer_code,
        customer_name,
        cdate,
        cuser,
        mdate,
        muser,
        isdeleted
    )
    SELECT
        gen_random_uuid(),
        d.customer_code,
        d.customer_name1,
        now(),
        'system',
        COALESCE(d.last_update, now()),
        'system',
        false
    FROM tmp_vcf_customer_delta d;

    RAISE NOTICE 'Vcf customer sync completed, delta_count: %', delta_count;
END;
$procedure$;
