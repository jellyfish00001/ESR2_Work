-- =============================================================================
-- mailtemple：AR 短缺補繳通知（mailtype=25，MailTemplateType.ArMakeupShortfall）
-- 前置：mailtemple.module 已存在；AR mailtype=24（虛擬帳號）各公司列已就緒
-- 作法：依 AR mailtype=24 展開至各 company／language／seq／apid
--       複製 subject／mailmsg／helpdesk；subject 換 Makeup 文案；mailmsg 只改短缺中段
--       （保留 Please link／Expense Reimbursement System／Helpdesk: @Helpdesk／WiSign 尾）
-- 可重跑：INSERT 缺列；UPDATE 已有列對齊 24 結構
-- placeholder：
--   subject {0}=rno
--   mailmsg {0}=申請人姓名 {1}=rno {2}=虛擬帳號／補繳金額清單 HTML {3}=站台連結前綴
-- =============================================================================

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
    25,
    replace(src.subject, 'Virtual account for payment', 'Makeup payment required for'),
    replace(
        src.mailmsg,
        '繳款單 {1} 已產生虛擬帳號，請依下列帳號與金額繳款（QR 見附件）：',
        '繳款單 {1} 金額短缺，請依下列虛擬帳號與補繳金額繳款（QR 見附件，掃碼金額為本次補繳金額）：'
    ),
    src.seq,
    src.apid,
    src.helpdesk,
    src.language,
    src.company,
    NOW(),
    'SYSTEM',
    NOW(),
    'SYSTEM',
    false,
    'AR'
FROM mailtemple src
WHERE src.module = 'AR'
  AND src.mailtype = 24
  AND src.isdeleted = false
  AND NOT EXISTS (
        SELECT 1
        FROM mailtemple dst
        WHERE dst.module = 'AR'
          AND dst.mailtype = 25
          AND dst.seq = src.seq
          AND dst.isdeleted = false
          AND COALESCE(dst.company, '') = COALESCE(src.company, '')
          AND COALESCE(dst.language, '') = COALESCE(src.language, '')
          AND COALESCE(dst.apid, '') = COALESCE(src.apid, '')
    );

-- 已有 25 列：對齊對應 24 的 subject／mailmsg／helpdesk（可重跑）
UPDATE mailtemple AS dst
SET
    subject = replace(src.subject, 'Virtual account for payment', 'Makeup payment required for'),
    mailmsg = replace(
        src.mailmsg,
        '繳款單 {1} 已產生虛擬帳號，請依下列帳號與金額繳款（QR 見附件）：',
        '繳款單 {1} 金額短缺，請依下列虛擬帳號與補繳金額繳款（QR 見附件，掃碼金額為本次補繳金額）：'
    ),
    helpdesk = src.helpdesk,
    mdate = NOW(),
    muser = 'SYSTEM'
FROM mailtemple AS src
WHERE src.module = 'AR'
  AND src.mailtype = 24
  AND src.isdeleted = false
  AND dst.module = 'AR'
  AND dst.mailtype = 25
  AND dst.isdeleted = false
  AND dst.seq = src.seq
  AND COALESCE(dst.company, '') = COALESCE(src.company, '')
  AND COALESCE(dst.language, '') = COALESCE(src.language, '')
  AND COALESCE(dst.apid, '') = COALESCE(src.apid, '');

-- 舊腳本曾寫入 company=ALL、helpdesk 空白；公司專屬列齊備後軟刪，避免 fallback 空白 helpdesk
UPDATE mailtemple
SET
    isdeleted = true,
    mdate = NOW(),
    muser = 'SYSTEM'
WHERE module = 'AR'
  AND mailtype = 25
  AND isdeleted = false
  AND COALESCE(company, '') = 'ALL'
  AND COALESCE(helpdesk, '') = ''
  AND EXISTS (
        SELECT 1
        FROM mailtemple x
        WHERE x.module = 'AR'
          AND x.mailtype = 25
          AND x.isdeleted = false
          AND COALESCE(x.company, '') <> 'ALL'
    );

-- 自查：各 company／language 應有 AR mailtype=25，subject／mailmsg 應對齊 Notice＋footer
SELECT company, language, seq, apid, module,
       LEFT(COALESCE(helpdesk, ''), 80) AS helpdesk,
       subject,
       length(mailmsg) AS mailmsg_len
FROM mailtemple
WHERE mailtype = 25
  AND isdeleted = false
ORDER BY company, language, module;
