import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { seedPendingApproval } from '../../../steps/ar/seed';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import {
  讀取單據待簽核人,
  讀取繳款單狀態,
  以Stub設定收款狀態,
  呼叫產生第二階段,
  以API駁回,
} from '../../../steps/ar/approval';
import { 簽核至會計一關, 啟動第二階段簽核 } from '../../../steps/ar/carry';
import { 開啟已申請頁, 已申請依單號查詢 } from '../../../steps/ar/query';
import { tRegex } from '../../../utils/i18n';

type PaymentItem = {
  company?: string;
  payment_type_code?: string;
  payment_subject?: string;
  person_in_charge?: string;
  finance1_pic?: string;
};

/**
 * 拆分主檔指派人；排除 system（會自動同意、無法停在 Finance1 pending）
 */
function humanAssignees(raw?: string): string[] {
  return String(raw || '')
    .split(/[;,]/)
    .map((value) => value.trim())
    .filter((value) => !!value && value.toLowerCase() !== 'system');
}

/**
 * 挑選 WHQ 事項：有承辦且 Finance1 為真人（非僅 system）
 */
async function pickHumanFinance1Subject(page: Page): Promise<string> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const headers = await apiSessionHeaders(page);
  const preferred = ['CPBG NB/DT', 'AGENT-TEST APV11 Finance2'];
  const items: PaymentItem[] = [];
  for (let pageIndex = 1; pageIndex <= 20; pageIndex += 1) {
    const response = await page.request.post(`${apiBase}/api/ArSysPaymentItem/query`, {
      headers: { ...headers, 'Content-Type': 'application/json' },
      data: { pageIndex, pageSize: 200, data: {} },
    });
    expect(response.ok(), `payment item query HTTP ${response.status()}`).toBeTruthy();
    const body = await response.json();
    expect(body.status, `payment item: ${body.message}`).toBe(1);
    items.push(...(body.data || []));
    if ((body.data || []).length < 200) {
      break;
    }
  }
  const candidates = items.filter(
    (row) =>
      row.company === 'WHQ' &&
      !!row.payment_subject &&
      humanAssignees(row.person_in_charge).length > 0 &&
      humanAssignees(row.finance1_pic).length > 0,
  );
  const preferredHit = preferred
    .map((subject) => candidates.find((row) => row.payment_subject === subject))
    .find(Boolean);
  const picked = preferredHit || candidates[0];
  缺測資則略過(!picked, 'DATA_NOT_AVAILABLE：WHQ 無 Finance1 真人事項（排除 system 自動同意）');
  return picked!.payment_subject!;
}

/**
 * QRY-42：已進入 Finance 1 待簽不可取消（UI 隱藏＋後端拒絕）
 */
test('[QRY-42] @ar @scenario Finance1 pending cannot cancel', async ({ page }) => {
  test.setTimeout(300_000);
  const runId = `${Date.now()}`;
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  const paymentSubject = await pickHumanFinance1Subject(page);
  const seeded = await seedPendingApproval(page, {
    company: 'WHQ',
    requireFinance1: true,
    paymentSubject,
  });
  const rno = seeded.rno;
  let reachedFinance1 = false;

  try {
    await 以Stub設定收款狀態(page, rno, 'Paid');
    await 呼叫產生第二階段(page, rno);

    let atFinance1 = await 簽核至會計一關(page, rno, 10);
    if (!atFinance1) {
      await 啟動第二階段簽核(page, rno);
      atFinance1 = await 簽核至會計一關(page, rno, 10);
    }
    expect(atFinance1, `${rno} should reach Finance 1 pending (subject=${paymentSubject})`).toBe(true);
    reachedFinance1 = true;

    const pending = await 讀取單據待簽核人(page, rno);
    expect(pending?.stepname, 'pending step is Finance 1').toMatch(/finance\s*1/i);
    expect(humanAssignees(pending?.emplid).length, 'Finance 1 assignee must be human').toBeGreaterThan(0);

    await page.goto('/ers/home');
    await 切換用戶(page, persona);
    await 開啟已申請頁(page);
    await 已申請依單號查詢(page, rno);
    const row = page.locator('nz-table tbody tr').filter({ hasText: rno }).first();
    await expect(row).toBeVisible({ timeout: 15_000 });
    await expect(
      row.locator('a.action-link').filter({ hasText: tRegex('ar-payment-submitted.cancel-action') }),
    ).toHaveCount(0);

    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const headers = await apiSessionHeaders(page);
    const cancelRes = await page.request.post(
      `${apiBase}/api/ArPaymentSubmitted/cancel?rno=${encodeURIComponent(rno)}&reason=${encodeURIComponent(`[PW QRY-42 ${runId}] should fail`)}`,
      { headers },
    );
    expect(cancelRes.ok(), `cancel HTTP ${cancelRes.status()}`).toBeTruthy();
    const cancelBody = await cancelRes.json();
    expect(cancelBody.status, `cancel should be rejected: ${cancelBody.message}`).not.toBe(1);
    expect(await 讀取繳款單狀態(page, rno)).toBe('pending_approval');

    recordRno({
      rno,
      source: 'QRY-42 Finance1 pending cannot cancel',
      expectedStatus: 'pending_approval',
      nextStage: nextStageForStatus('pending_approval'),
      persona,
      company: seeded.company,
      checkStatus: 'Paid',
      notes: `[PW QRY-42 ${runId}] Finance1 gate blocks cancel; subject=${paymentSubject}`,
    });
  } finally {
    if (reachedFinance1 && (await 讀取繳款單狀態(page, rno)) === 'pending_approval') {
      const pending = await 讀取單據待簽核人(page, rno);
      if (pending?.emplid) {
        await 切換用戶(page, pending.emplid, { emplid: pending.emplid });
        await 以API駁回(page, rno, pending.emplid, `[PW QRY-42 ${runId}] cleanup reject at Finance1`);
      }
    }
  }
});
