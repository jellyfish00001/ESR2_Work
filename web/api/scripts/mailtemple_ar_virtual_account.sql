-- =============================================================================
-- mailtemple：AR 虛擬帳號／QR 通知（mailtype=24）
-- 前置：mailtemple.module 已存在（見 mailtemple_module_ap_ar.sql）
-- 可重跑：已有對應 AR + mailtype 24 列則不插入
-- placeholder：subject {0}=rno；mailmsg {0}=申請人姓名 {1}=rno {2}=帳號清單 HTML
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
    24,
    '[ERS] Virtual account for payment {0}',
    '{0} 您好，<br/>繳款單 {1} 已產生虛擬帳號，請依下列帳號與金額繳款（QR 見附件）：<br/>{2}<br/>@Helpdesk',
    1,
    NULL,
    '',
    'tw',
    'ALL',
    NOW(),
    'SYSTEM',
    NOW(),
    'SYSTEM',
    false,
    'AR'
WHERE NOT EXISTS (
    SELECT 1
    FROM mailtemple
    WHERE module = 'AR'
      AND mailtype = 24
      AND isdeleted = false
      AND COALESCE(company, '') = 'ALL'
);
