-- =============================================================================
-- DEV 假資料：已申請表單查詢（ar-payment-report-submitted）
-- 目標庫：erswwdev（勿在 QAS／PRD 執行）
-- 用途：篩選／色標／審核中步驟文案／操作欄 stub 驗證
-- rno 前綴：SUBM260914*（<=15）
-- 可重跑：先 DELETE 再 INSERT
-- =============================================================================

BEGIN;

-- ---------- 還原（先清本腳本資料）----------
DELETE FROM ar_approval_flow WHERE rno LIKE 'SUBM260914%';
DELETE FROM ar_payment_detail WHERE rno LIKE 'SUBM260914%';
DELETE FROM ar_payment_head WHERE rno LIKE 'SUBM260914%';

-- ---------- Head ----------
-- temporary（可編輯＋取消）
INSERT INTO ar_payment_head (
  "Id", rno, formcode, payment_method, payment_type, payment_subject, category,
  applicant_dept, applicant_name, print_invoice, total_amount, status, check_status,
  cdate, cuser, mdate, muser, isdeleted, company
) VALUES (
  'a1000001-0001-4000-8000-000000000001', 'SUBM260914T001', 'AR_PAY', 'CASH', 'AR01', 'TEST01', '員工',
  'FIN01', 'Submitted Seed', 'N', 1000.00, 'temporary', 'Unpaid',
  TIMESTAMP '2026-09-01 10:00:00', 'K24020138', TIMESTAMP '2026-09-01 10:00:00', 'K24020138', false, 'WZS'
);

-- pending_approval（可取消；需 flow 步驟文案）
INSERT INTO ar_payment_head (
  "Id", rno, formcode, payment_method, payment_type, payment_subject, category,
  applicant_dept, applicant_name, print_invoice, total_amount, status, check_status,
  cdate, cuser, mdate, muser, isdeleted, company
) VALUES (
  'a1000001-0001-4000-8000-000000000002', 'SUBM260914P001', 'AR_PAY', 'CASH', 'AR01', 'TEST01', '員工',
  'FIN01', 'Submitted Seed', 'N', 2500.50, 'pending_approval', 'Unpaid',
  TIMESTAMP '2026-09-02 11:00:00', 'K24020138', TIMESTAMP '2026-09-02 11:00:00', 'K24020138', false, 'WZS'
);

-- returned（退回）
INSERT INTO ar_payment_head (
  "Id", rno, formcode, payment_method, payment_type, payment_subject, category,
  applicant_dept, applicant_name, print_invoice, total_amount, status, check_status,
  cdate, cuser, mdate, muser, isdeleted, company
) VALUES (
  'a1000001-0001-4000-8000-000000000003', 'SUBM260914R001', 'AR_PAY', 'BANK', 'AR02', 'TEST02', '廠商',
  'FIN01', 'Submitted Seed', 'N', 880.00, 'returned', 'IncorrectAmount',
  TIMESTAMP '2026-09-03 12:00:00', 'K24020138', TIMESTAMP '2026-09-03 12:00:00', 'K24020138', false, 'AIS'
);

-- rejected（可編輯）
INSERT INTO ar_payment_head (
  "Id", rno, formcode, payment_method, payment_type, payment_subject, category,
  applicant_dept, applicant_name, print_invoice, total_amount, status, check_status,
  cdate, cuser, mdate, muser, isdeleted, company
) VALUES (
  'a1000001-0001-4000-8000-000000000004', 'SUBM260914J001', 'AR_PAY', 'CASH', 'AR01', 'TEST01', '員工',
  'FIN01', 'Submitted Seed', 'N', 320.00, 'rejected', 'Unpaid',
  TIMESTAMP '2026-09-04 13:00:00', 'K24020138', TIMESTAMP '2026-09-04 13:00:00', 'K24020138', false, 'WZS'
);

-- canceled（可編輯）
INSERT INTO ar_payment_head (
  "Id", rno, formcode, payment_method, payment_type, payment_subject, category,
  applicant_dept, applicant_name, print_invoice, total_amount, status, check_status,
  cdate, cuser, mdate, muser, isdeleted, company
) VALUES (
  'a1000001-0001-4000-8000-000000000005', 'SUBM260914C001', 'AR_PAY', 'CASH', 'AR01', 'TEST01', '員工',
  'FIN01', 'Submitted Seed', 'N', 150.00, 'canceled', 'Paid',
  TIMESTAMP '2026-09-05 14:00:00', 'K24020138', TIMESTAMP '2026-09-05 14:00:00', 'K24020138', false, 'WZS'
);

-- approved（無操作連結）
INSERT INTO ar_payment_head (
  "Id", rno, formcode, payment_method, payment_type, payment_subject, category,
  applicant_dept, applicant_name, print_invoice, total_amount, status, check_status,
  cdate, cuser, mdate, muser, isdeleted, company
) VALUES (
  'a1000001-0001-4000-8000-000000000006', 'SUBM260914A001', 'AR_PAY', 'REMIT', 'AR03', 'TEST03', '員工',
  'FIN01', 'Submitted Seed', 'N', 9999.99, 'approved', 'Paid',
  TIMESTAMP '2026-09-06 15:00:00', 'K24020138', TIMESTAMP '2026-09-06 15:00:00', 'K24020138', false, 'AIS'
);

-- ---------- Detail（幣別）----------
INSERT INTO ar_payment_detail (
  "Id", rno, line_no, item_desc, amount, tax_amount, currency, check_status,
  cdate, cuser, mdate, muser, isdeleted
) VALUES
  ('b1000001-0001-4000-8000-000000000001', 'SUBM260914T001', '1', 'seed temp', 1000.00, 0, 'TWD', 'Unpaid',
   TIMESTAMP '2026-09-01 10:00:00', 'K24020138', TIMESTAMP '2026-09-01 10:00:00', 'K24020138', false),
  ('b1000001-0001-4000-8000-000000000002', 'SUBM260914P001', '1', 'seed pending', 2500.50, 0, 'TWD', 'Unpaid',
   TIMESTAMP '2026-09-02 11:00:00', 'K24020138', TIMESTAMP '2026-09-02 11:00:00', 'K24020138', false),
  ('b1000001-0001-4000-8000-000000000003', 'SUBM260914R001', '1', 'seed returned', 880.00, 0, 'USD', 'IncorrectAmount',
   TIMESTAMP '2026-09-03 12:00:00', 'K24020138', TIMESTAMP '2026-09-03 12:00:00', 'K24020138', false),
  ('b1000001-0001-4000-8000-000000000004', 'SUBM260914J001', '1', 'seed rejected', 320.00, 0, 'TWD', 'Unpaid',
   TIMESTAMP '2026-09-04 13:00:00', 'K24020138', TIMESTAMP '2026-09-04 13:00:00', 'K24020138', false),
  ('b1000001-0001-4000-8000-000000000005', 'SUBM260914C001', '1', 'seed canceled', 150.00, 0, 'TWD', 'Paid',
   TIMESTAMP '2026-09-05 14:00:00', 'K24020138', TIMESTAMP '2026-09-05 14:00:00', 'K24020138', false),
  ('b1000001-0001-4000-8000-000000000006', 'SUBM260914A001', '1', 'seed approved', 9999.99, 0, 'TWD', 'Paid',
   TIMESTAMP '2026-09-06 15:00:00', 'K24020138', TIMESTAMP '2026-09-06 15:00:00', 'K24020138', false);

-- ---------- Flow（審核中步驟：部級主管簽核）----------
INSERT INTO ar_approval_flow (
  "Id", rno, step, step_name, approver_emplid, approver_name, approver_deptid,
  aassigned_emplid, assigned_name, assigned_deptid, status, next_flowid,
  "count", "order", cdate, cuser, mdate, muser, isdeleted, company
) VALUES (
  'c1000001-0001-4000-8000-000000000001', 'SUBM260914P001', 1, '部級主管簽核',
  NULL, NULL, NULL,
  'K24020138', 'Submitted Seed', 'FIN01', 'pending_approval',
  '00000000-0000-0000-0000-000000000000',
  1, 1, TIMESTAMP '2026-09-02 11:00:00', 'K24020138', TIMESTAMP '2026-09-02 11:00:00', 'K24020138', false, 'WZS'
);

COMMIT;

-- =============================================================================
-- 驗證 SELECT（手動）
-- SELECT rno, company, status, check_status, cuser FROM ar_payment_head WHERE rno LIKE 'SUBM260914%' ORDER BY rno;
-- SELECT rno, step_name, status FROM ar_approval_flow WHERE rno LIKE 'SUBM260914%';
-- =============================================================================
-- 還原（僅刪本腳本）
-- BEGIN;
-- DELETE FROM ar_approval_flow WHERE rno LIKE 'SUBM260914%';
-- DELETE FROM ar_payment_detail WHERE rno LIKE 'SUBM260914%';
-- DELETE FROM ar_payment_head WHERE rno LIKE 'SUBM260914%';
-- COMMIT;
-- =============================================================================
