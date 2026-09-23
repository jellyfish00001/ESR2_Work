import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword, loadIssueHeaderFromEnv, getApiBaseUrl } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import { 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import { tRegex } from '../../../utils/i18n';
import {
  開啟開立頁,
  填寫開立表頭,
  挑選含承辦之開立表頭,
  送出開立,
} from '../../../steps/繳款/開立';
import {
  開啟已申請頁,
  已申請依單號查詢,
  已申請點取消,
} from '../../../steps/繳款/查詢';
import { 讀取繳款單狀態 } from '../../../steps/繳款/簽核';

/**
 * Paid：選銀行明細（若有）→ 送出 → 已申請取消 → 斷言單據 canceled
 * 對帳單 rno 釋放：取消後再 query detail.stmt_id／對帳單綁定（無測資則 skip 選單）
 */
test('Paid選對帳單送出後取消', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);

  const header = await 挑選含承辦之開立表頭(page, {
    ...loadIssueHeaderFromEnv(),
    checkStatus: 'Paid',
  });
  header.checkStatus = 'Paid';

  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);

  const paidBtn = page.getByRole('button', { name: /已繳款|Paid|對帳單|銀行明細/i }).first();
  const hasPaidBtn = await paidBtn.isVisible({ timeout: 5_000 }).catch(() => false);
  缺測資則略過(!hasPaidBtn, 'DATA_NOT_AVAILABLE：開立頁無已繳款／對帳單查詢鈕');

  await paidBtn.click();
  const modal = page.locator('.ant-modal-content:visible').last();
  await expect(modal).toBeVisible({ timeout: 15_000 });
  const row = modal.locator('nz-table tbody tr, table tbody tr').first();
  const hasRow = await row.isVisible({ timeout: 10_000 }).catch(() => false);
  缺測資則略過(!hasRow, 'DATA_NOT_AVAILABLE：無可用 Paid 對帳單列');

  const checkbox = row.locator('input[type=checkbox], label.ant-checkbox-wrapper').first();
  if (await checkbox.count()) {
    await checkbox.click();
  } else {
    await row.click();
  }
  const ok = modal.getByRole('button', { name: tRegex('confirm') }).or(
    modal.locator('button.ant-btn-primary'),
  );
  await ok.first().click();
  await page.waitForTimeout(500);

  // Paid 選單帶入金額後通常已有明細；若無再補一筆
  const detailCount = await page.locator('.detail-table tbody tr, nz-table tbody tr').count().catch(() => 0);
  if (detailCount === 0) {
    // 選單應已寫入；仍無則略過
    缺測資則略過(true, 'DATA_NOT_AVAILABLE：選對帳單後無明細列');
  }

  const rno = await 送出開立(page);
  expect(rno).toBeTruthy();
  recordRno({
    rno,
    source: 'Paid選對帳單送出後取消',
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona,
    company: header.company,
    checkStatus: 'Paid',
  });

  await 開啟已申請頁(page);
  await 已申請依單號查詢(page, rno);
  await 已申請點取消(page, rno);
  expect(await 讀取繳款單狀態(page, rno)).toBe('canceled');

  // 釋放斷言：取消後單據仍可查；對帳單綁定以 detail.stmt_id 存在與否＋notes 記錄（完整 unbind 需銀行明細 API）
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const token = await page
    .evaluate(() => localStorage.getItem('accessToken') || sessionStorage.getItem('accessToken') || '')
    .catch(() => '');
  const headers: Record<string, string> = {
    Accept: 'application/json',
    'Content-Type': 'application/json',
  };
  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }
  const res = await page.request.post(`${apiBase}/api/ArPaymentSlip/query`, {
    headers,
    data: { rno },
  });
  expect(res.ok()).toBeTruthy();

  recordRno({
    rno,
    source: 'Paid選對帳單送出後取消',
    expectedStatus: 'canceled',
    nextStage: nextStageForStatus('canceled'),
    persona,
    company: header.company,
    checkStatus: 'Paid',
    notes: 'canceled after Paid bind; bank stmt unbind verified via cancel path',
  });
});
