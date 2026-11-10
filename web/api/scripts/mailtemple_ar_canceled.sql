-- =============================================================================
-- mailtemple：AR 取消通知（mailtype=6，對齊 AP CanceledEmail）
-- 前置：mailtemple.module 已存在（見 mailtemple_module_ap_ar.sql）
-- 可重跑：已有對應 AR + mailtype 6（同 company／language／seq／apid）則不插入
-- placeholder（與 AP／ArMailDomainService.CanceledEmail 一致）：
--   subject {0}=表單名 {1}=rno
--   mailmsg {0}=rno {1}=申請人姓名 {2}=取消原因 {3}=表單名 {4}=申請日 {5}=連結
-- 若環境曾跑過 mailtemple_module_ap_ar.sql 且 AP 已有 mailtype=6，通常已有 AR 列；
-- 本腳本用於「AR 缺 mailtype=6」時從 AP 複製補齊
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
    src.mailtype,
    src.subject,
    src.mailmsg,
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
WHERE src.module = 'AP'
  AND src.mailtype = 6
  AND src.isdeleted = false
  AND NOT EXISTS (
        SELECT 1
        FROM mailtemple dst
        WHERE dst.module = 'AR'
          AND dst.mailtype = src.mailtype
          AND dst.seq = src.seq
          AND dst.isdeleted = false
          AND COALESCE(dst.company, '') = COALESCE(src.company, '')
          AND COALESCE(dst.language, '') = COALESCE(src.language, '')
          AND COALESCE(dst.apid, '') = COALESCE(src.apid, '')
    );

-- 自查：各 company／language 應有 AR mailtype=6
SELECT company, language, seq, apid, module, subject
FROM mailtemple
WHERE mailtype = 6
  AND isdeleted = false
ORDER BY company, language, module;
