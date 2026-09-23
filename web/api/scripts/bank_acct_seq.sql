-- =============================================================================
-- bank_acct_seq：富邦虛擬帳號繳款人識別碼後 6 碼流水（PostgreSQL）
-- 用途：簽核同意／Stage1 無關卡時 IFubonDomainService.NextBankAcctSeq
-- 可重跑：IF NOT EXISTS
-- =============================================================================

CREATE SEQUENCE IF NOT EXISTS bank_acct_seq
    INCREMENT BY 1
    MINVALUE 1
    MAXVALUE 999999
    START WITH 1
    CACHE 1
    CYCLE;

COMMENT ON SEQUENCE bank_acct_seq IS '富邦虛擬帳號 bank_acct_seq（6 碼流水）';
