-- =============================================================================
-- ar_sys_sd_customer 新增 5 欄（Word 2026-10-06 客戶主碼抓取對照）
-- BUKRS→company_code、ERDAT→created_date、LOEVM→is_block、COUNTRY→country_key、STCEG→vat_no
--
-- 下游：繳款事項／開立客戶下拉排除 is_block = 'X'；Customer Code主檔公司別篩選＋兩欄
-- 暫存表 sub_sd_customer 與 procedure 回填屬「客戶主碼kafka資料抓取」另案
-- 可重複執行（IF NOT EXISTS）
-- =============================================================================

ALTER TABLE public.ar_sys_sd_customer ADD COLUMN IF NOT EXISTS company_code varchar(20);
ALTER TABLE public.ar_sys_sd_customer ADD COLUMN IF NOT EXISTS created_date date;
ALTER TABLE public.ar_sys_sd_customer ADD COLUMN IF NOT EXISTS is_block varchar(1);
ALTER TABLE public.ar_sys_sd_customer ADD COLUMN IF NOT EXISTS country_key varchar(3);
ALTER TABLE public.ar_sys_sd_customer ADD COLUMN IF NOT EXISTS vat_no varchar(20);

COMMENT ON COLUMN public.ar_sys_sd_customer.company_code IS '公司代碼（BUKRS）';
COMMENT ON COLUMN public.ar_sys_sd_customer.created_date IS '客戶建立日（ERDAT）';
COMMENT ON COLUMN public.ar_sys_sd_customer.is_block IS '凍結註記（LOEVM），X 為凍結';
COMMENT ON COLUMN public.ar_sys_sd_customer.country_key IS '國別（COUNTRY）';
COMMENT ON COLUMN public.ar_sys_sd_customer.vat_no IS '增值稅登記號碼（STCEG）';

CREATE INDEX IF NOT EXISTS ar_sys_sd_customer_idx_company_code
    ON public.ar_sys_sd_customer (company_code);
