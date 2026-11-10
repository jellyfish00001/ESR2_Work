import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { seedPendingApproval, SeededSlip } from '../../../steps/ar/seed';
import {
  以API駁回,
  以Stub設定收款狀態,
  讀取單據待簽核人,
  讀取繳款單狀態,
} from '../../../steps/ar/approval';

type SlipQuery = {
  head?: { check_status?: string; status?: string };
  details?: Array<{ check_status?: string }>;
};

/** POST /api/ArPaymentSlip/query 讀表頭與明細 check_status */
async function readSlipCheckStatuses(page: Page, rno: string): Promise<{
  head: string;
  details: string[];
}> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const headers = await apiSessionHeaders(page);
  headers['Content-Type'] = 'application/json';
  const res = await page.request.post(`${apiBase}/api/ArPaymentSlip/query`, {
    headers,
    data: { rno },
  });
  expect(res.ok(), `query HTTP ${res.status()}`).toBeTruthy();
  const body = await res.json();
  expect(body?.status, `query: ${body?.message || 'unknown'}`).toBe(1);
  const data = body.data as SlipQuery;
  return {
    head: String(data?.head?.check_status || ''),
    details: (data?.details || []).map((d) => String(d.check_status || '')),
  };
}

async function cleanupSeed(
  page: Page,
  seeded: SeededSlip,
  caseId: string,
  runId: string,
  checkStatus: string,
): Promise<void> {
  const pending = await 讀取單據待簽核人(page, seeded.rno);
  expect(pending?.emplid, 'cleanup requires pending assignee').toBeTruthy();
  await 切換用戶(page, pending!.emplid, { emplid: pending!.emplid });
  await 以API駁回(page, seeded.rno, pending!.emplid, `[PW ${caseId} ${runId}] detail status cleanup`);
  expect(await 讀取繳款單狀態(page, seeded.rno)).toBe('rejected');
  recordRno({
    rno: seeded.rno,
    source: `${caseId} detail check_status cleanup`,
    expectedStatus: 'rejected',
    nextStage: nextStageForStatus('rejected'),
    persona: pending!.emplid,
    company: seeded.company,
    checkStatus,
    notes: `[PW ${caseId} ${runId}] stub detail four-state; own seed rejected`,
  });
}

const cases: Array<{ stub: string; expectHead: string; expectDetail: string }> = [
  { stub: 'Even', expectHead: 'Paid', expectDetail: 'Even' },
  { stub: 'Overpaid', expectHead: 'IncorrectAmount', expectDetail: 'Overpaid' },
  { stub: 'Shortfall', expectHead: 'IncorrectAmount', expectDetail: 'Shortfall' },
];

for (const c of cases) {
  test(`[APV-61] @ar @partial stub ${c.stub} maps detail and head check_status`, async ({ page }) => {
    const runId = new Date().toISOString().replace(/\D/g, '');
    let checkStatus = 'Unpaid';
    const seeded = await seedPendingApproval(page, {
      company: 'WHQ',
      paymentType: 'AR03',
      requireFinance1: true,
      checkStatus: 'Unpaid',
    });
    try {
      recordRno({
        rno: seeded.rno,
        source: `APV-61 seed for ${c.stub}`,
        expectedStatus: 'pending_approval',
        nextStage: nextStageForStatus('pending_approval'),
        persona: seeded.persona,
        company: seeded.company,
        checkStatus,
        notes: `[PW APV-61 ${runId}] stub ${c.stub}`,
      });
      await 以Stub設定收款狀態(page, seeded.rno, c.stub);
      checkStatus = c.expectHead;
      await test.step(`assert detail=${c.expectDetail} head=${c.expectHead}`, async () => {
        const statuses = await readSlipCheckStatuses(page, seeded.rno);
        expect(statuses.details.length, 'seed must have details').toBeGreaterThan(0);
        for (const d of statuses.details) {
          expect(d).toBe(c.expectDetail);
        }
        expect(statuses.head).toBe(c.expectHead);
      });
    } finally {
      await cleanupSeed(page, seeded, 'APV-61', runId, checkStatus);
    }
  });
}
