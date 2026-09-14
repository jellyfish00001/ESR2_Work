-- =============================================================================
-- DEV 假資料：待簽核入賬清單（Post Review）
-- 檔案：.cursor/temp/seed-ar-finance-pending-account-list.sql
-- 用途：本機／DEV 驗證 ar-finance-pending-account-list；MCP 唯讀無法執行，請人工在 DEV 跑
-- 環境：僅 erswwdev（DEV）；勿在 QAS／PRD 執行
-- 假資料識別：
--   rno      = ARSEEDPOST001
--   carryno  = ARSEEDC001
--   company  = WZS
--   acctant  = SEEDACCT01
--   assignee = 請改成你的登入工號（下方 :assignee）
-- =============================================================================

-- ---------- 參數（執行前請替換） ----------
-- assignee 工號（登入者）
-- 若用 psql 變數：\set assignee 'YOUR_EMPLID'

BEGIN;

-- ---------- 清理（可重跑） ----------
DELETE FROM ar_cash_carrydetail
WHERE carryno = 'ARSEEDC001' OR rno = 'ARSEEDPOST001';

DELETE FROM ar_cash_carryhead
WHERE carryno = 'ARSEEDC001' OR rno = 'ARSEEDPOST001';

DELETE FROM ar_approval_flow
WHERE rno = 'ARSEEDPOST001';

DELETE FROM ar_payment_head
WHERE rno = 'ARSEEDPOST001';

-- ---------- 繳款主檔 ----------
INSERT INTO ar_payment_head (
  "Id", company, rno, formcode, payment_method, payment_type, payment_subject,
  category, applicant_dept, applicant_name, total_amount, status, check_status,
  cdate, cuser, mdate, muser, isdeleted
) VALUES (
  'a1000001-0001-4000-8000-000000000001',
  'WZS',
  'ARSEEDPOST001',
  'AR01',
  'BANK',
  'AR01',
  'SEED01',
  'EMP',
  'D001',
  'Seed Applicant',
  1500.00,
  'posted',
  'Paid',
  NOW(),
  'SEEDUSER01',
  NOW(),
  'SEEDUSER01',
  false
);

-- ---------- 入賬主檔 ----------
INSERT INTO ar_cash_carryhead (
  "Id", company, carryno, postdate, acctant, company_code, bank, stat,
  basecurr, company_sap, docdate, doctyp, rate, reference, rno, doc_no,
  post_status, seq, cdate, cuser, mdate, muser, isdeleted
) VALUES (
  'a1000001-0001-4000-8000-000000000002',
  'WZS',
  'ARSEEDC001',
  CURRENT_DATE,
  'SEEDACCT01',
  'WZS1',
  'ICBC',
  'A',
  'TWD',
  'WZS1',
  CURRENT_DATE,
  'DR',
  1,
  'SEED-REF',
  'ARSEEDPOST001',
  'DOCSEED001',
  'Posted',
  1,
  NOW(),
  'SEEDACCT01',
  NOW(),
  'SEEDACCT01',
  false
);

-- ---------- 入賬明細（兩行，主表金額 SUM = 1500） ----------
INSERT INTO ar_cash_carrydetail (
  "Id", company, carryno, cashcarryheadid, carritem, seq, item, rno,
  docdate, postdate, company_sap, basecurr, rate, ref, ref1, ref2, ref3,
  dochead, doctyp, postkey, acctcode, specgl, actamt1, actamt2,
  linetext, costcenter, "order", proficenter1, proficenter2, plant, busityp,
  custercode, ecuster, asinmnt, formcode, pstitem, stat, acctant, bank,
  docno, cdate, cuser, mdate, muser, isdeleted
) VALUES
(
  'a1000001-0001-4000-8000-000000000003',
  'WZS', 'ARSEEDC001', 'a1000001-0001-4000-8000-000000000002',
  1, 1, 1, 'ARSEEDPOST001',
  CURRENT_DATE, CURRENT_DATE, 'WZS1', 'TWD', 1, 'REF', 'R1', NULL, NULL,
  'HDR', 'DR', '40', '110000', NULL, 1000.00, 1000.00,
  'Seed line 1', 'CC01', NULL, 'PC01', NULL, NULL, NULL,
  NULL, NULL, NULL, 'AR01', 1, 'A', 'SEEDACCT01', 'ICBC',
  'DOCSEED001', NOW(), 'SEEDACCT01', NOW(), 'SEEDACCT01', false
),
(
  'a1000001-0001-4000-8000-000000000004',
  'WZS', 'ARSEEDC001', 'a1000001-0001-4000-8000-000000000002',
  2, 2, 2, 'ARSEEDPOST001',
  CURRENT_DATE, CURRENT_DATE, 'WZS1', 'TWD', 1, 'REF', 'R1', NULL, NULL,
  'HDR', 'DR', '50', '210000', NULL, 500.00, 500.00,
  'Seed line 2', 'CC01', NULL, 'PC01', NULL, NULL, NULL,
  NULL, NULL, NULL, 'AR01', 2, 'A', 'SEEDACCT01', 'ICBC',
  'DOCSEED001', NOW(), 'SEEDACCT01', NOW(), 'SEEDACCT01', false
);

-- ---------- Post Review 待簽關卡 ----------
-- !! 將 aassigned_emplid / assigned_name 改成你的登入工號與姓名 !!
INSERT INTO ar_approval_flow (
  "Id", company, rno, step, step_name,
  approver_emplid, approver_name, approver_deptid,
  aassigned_emplid, assigned_name, assigned_deptid,
  status, next_flowid, comment, approve_date, count, "order",
  cdate, cuser, mdate, muser, isdeleted
) VALUES (
  'a1000001-0001-4000-8000-000000000005',
  'WZS',
  'ARSEEDPOST001',
  1,
  'Post Review',
  NULL,
  NULL,
  NULL,
  'YOUR_EMPLID',           -- << 改成登入工號
  'Your Name',             -- << 改成姓名
  'D001',
  'pending_approval',
  '00000000-0000-0000-0000-000000000000',
  NULL,
  NULL,
  1,
  1,
  NOW(),
  'SYSTEM',
  NOW(),
  'SYSTEM',
  false
);

COMMIT;

-- ---------- 驗證 SELECT（可選） ----------
-- SELECT rno, step_name, status, aassigned_emplid
-- FROM ar_approval_flow WHERE rno = 'ARSEEDPOST001';
-- SELECT carryno, company, acctant, post_status, postdate
-- FROM ar_cash_carryhead WHERE rno = 'ARSEEDPOST001';

-- ---------- 測完清理（可選） ----------
-- BEGIN;
-- DELETE FROM ar_cash_carrydetail WHERE carryno = 'ARSEEDC001' OR rno = 'ARSEEDPOST001';
-- DELETE FROM ar_cash_carryhead WHERE carryno = 'ARSEEDC001' OR rno = 'ARSEEDPOST001';
-- DELETE FROM ar_approval_flow WHERE rno = 'ARSEEDPOST001';
-- DELETE FROM ar_payment_head WHERE rno = 'ARSEEDPOST001';
-- COMMIT;
