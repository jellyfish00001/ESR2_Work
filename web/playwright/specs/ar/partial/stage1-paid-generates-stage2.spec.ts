import { test, expect, Page } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 查詢單據簽核流程, 讀取繳款單狀態 } from '../../../steps/ar/approval';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { seedPendingApproval } from '../../../steps/ar/seed';

const COMPANY = process.env.ERS_AR_LEGACY_PIC_COMPANY || 'WHQ';
const PAYMENT_TYPE = process.env.ERS_AR_LEGACY_PIC_TYPE || 'AR03';
const PAYMENT_SUBJECT = process.env.ERS_AR_LEGACY_PIC_SUBJECT || '高雄-識別證/門禁卡';
const PAYMENT_METHOD = process.env.ERS_AR_LEGACY_PIC_METHOD || 'REMIT';
const STAGE2_STEPS = ['Fund', 'Treasury', 'Person In Charge 2nd', 'Finance 1', 'Finance 2'];
const STATEMENT_DATE = process.env.ERS_AR_APV10_STATEMENT_DATE || '2026-10-13';
const STATEMENT_SLIP_CODE =
  process.env.ERS_AR_APV10_SLIP_CODE || 'AGENT-TEST-QR-20261013-APV10-001-ICBC';

type FlowRow = { status?: string; stepname?: string; order?: number; aassignedemplid?: string };
type QrStatement = { id?: string; icbcOrderNo?: string };

function statusOf(row?: FlowRow): string {
  return String(row?.status || '').toLowerCase();
}

/** 查 APV-10 專用 QR 對帳單（僅 unposted 會回傳） */
async function queryApv10Statements(page: Page): Promise<QrStatement[]> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const response = await page.request.post(`${apiBase}/api/ArBankStmt/query-paid-documents`, {
    headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
    data: {
      paymentMethod: 'QR',
      paymentDate: STATEMENT_DATE,
      payerName: '',
      company: COMPANY,
      slipCode: STATEMENT_SLIP_CODE,
    },
  });
  const body = await response.json().catch(() => null);
  expect(response.ok() && body?.status === 1, `query QR statements failed: ${body?.message || response.status()}`)
    .toBeTruthy();
  return (body?.data?.arBankStmtQr || []) as QrStatement[];
}

/**
 * 真實暫存單以 Paid 狀態（綁專用 QR 對帳單）正式送出：同次產生第一／二階段
 * 測後由申請人取消：關閉 pending／future 並解綁對帳單回 unposted，fixture 可重用
 */
test('[APV-10] @ar @partial stage1 paid generates stage2 future', async ({ page }) => {
  const statement = await test.step('find unposted APV-10 statement', async () => {
    await page.goto('/ers/home');
    const rows = await queryApv10Statements(page);
    const matched = rows.find((row) => row.icbcOrderNo === STATEMENT_SLIP_CODE && !!row.id);
    缺測資則略過(
      !matched,
      `DATA_NOT_AVAILABLE：APV-10 專用對帳單 ${STATEMENT_SLIP_CODE} 非 unposted；以 ERS_QR_STATEMENT_SET=20261013 跑 SUP-01 補`,
    );
    return matched!;
  });

  const seeded = await seedPendingApproval(page, {
    company: COMPANY,
    paymentMethod: PAYMENT_METHOD,
    paymentType: PAYMENT_TYPE,
    paymentSubject: PAYMENT_SUBJECT,
    checkStatus: 'Paid',
    stmtId: statement.id,
  });
  const rno = seeded.rno;

  const flows = (await 查詢單據簽核流程(page, rno)) as FlowRow[];
  const pic = flows.find((f) => f.stepname === 'Person In Charge');

  await test.step('assert stage1 pending and stage2 future in same submit', async () => {
    expect(statusOf(pic)).toBe('pending_approval');
    const stage2 = flows
      .filter((f) => STAGE2_STEPS.includes(String(f.stepname)))
      .sort((a, b) => Number(a.order || 0) - Number(b.order || 0));
    expect(stage2.length).toBeGreaterThan(0);
    expect(stage2.every((f) => statusOf(f) === 'future_approval')).toBeTruthy();
    expect(Number(stage2[0].order)).toBeGreaterThan(Number(pic!.order));
    expect(await 讀取繳款單狀態(page, rno)).toBe('pending_approval');
    expect(
      (await queryApv10Statements(page)).some((row) => row.icbcOrderNo === STATEMENT_SLIP_CODE),
      'Submitted Paid slip binds the statement',
    ).toBeFalsy();
  });

  await test.step('cleanup: applicant cancel closes open flows and releases statement', async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const response = await page.request.post(
      `${apiBase}/api/ArPaymentSubmitted/cancel?rno=${encodeURIComponent(rno)}`,
      { headers: await apiSessionHeaders(page) },
    );
    const body = await response.json().catch(() => null);
    expect(response.ok() && body?.status === 1, `cancel failed: ${body?.message || response.status()}`).toBeTruthy();
    expect(await 讀取繳款單狀態(page, rno)).toBe('canceled');
    recordRno({
      rno,
      source: 'APV-10 Paid stage2 future cleanup',
      expectedStatus: 'canceled',
      nextStage: nextStageForStatus('canceled'),
      persona: seeded.persona,
      company: seeded.company,
      checkStatus: 'Paid',
      notes: `canceled by applicant; QR statement ${STATEMENT_SLIP_CODE} released`,
    });
    const after = (await 查詢單據簽核流程(page, rno)) as FlowRow[];
    expect(after.some((f) => ['pending_approval', 'future_approval'].includes(statusOf(f)))).toBeFalsy();
    expect(
      (await queryApv10Statements(page)).some((row) => row.icbcOrderNo === STATEMENT_SLIP_CODE),
      'Cancel releases the statement back to unposted',
    ).toBeTruthy();
  });
});
