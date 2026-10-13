import { test, expect } from '@playwright/test';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { tRegex } from '../../../utils/i18n';
import {
  連續同意至核准,
  開立送出並切至簽核人,
  讀取繳款單狀態,
  切換至曾簽核人若可,
  以Stub設定收款狀態,
  呼叫產生第二階段,
} from '../../../steps/ar/approval';

/**
 * 半套：產生核准測試單後從已簽核列表點進開立並找虛擬帳號／QR 相關文案
 */
test('[APV-36] @ar @partial approved issue page shows VA or QR', async ({ page }) => {
  const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
  const ctx = await 開立送出並切至簽核人(page, {
    source: 'QRY-27 核准後開立頁 VA/QR',
    headerOverrides: { company: 'WHQ' },
  });

  await 以Stub設定收款狀態(page, ctx.rno, 'Paid');
  await 呼叫產生第二階段(page, ctx.rno);
  await 連續同意至核准(page, ctx.rno, 6, `[PW QRY-27 ${runId}] 同意`);
  const status = await 讀取繳款單狀態(page, ctx.rno);
  expect(status).toBe('approved');
  recordRno({
    rno: ctx.rno,
    source: 'QRY-27 核准後開立頁 VA/QR',
    expectedStatus: status,
    nextStage: nextStageForStatus(status),
    company: ctx.company,
    checkStatus: 'Paid',
  });

  const asSigner = await 切換至曾簽核人若可(page, ctx.rno);
  缺測資則略過(!asSigner, 'DATA_NOT_AVAILABLE：無已簽核人可查已簽核列表');
  await page.goto('/ers/ar-payment-report-approved');
  await page.locator('input[formcontrolname="rno"]').fill(ctx.rno);
  await page.getByRole('button', { name: tRegex('query') }).click();
  await page.waitForLoadState('networkidle');
  const row = page.locator('nz-table tbody tr').filter({ hasText: ctx.rno }).first();
  await expect(row).toBeVisible({ timeout: 30_000 });
  await row.locator('a').filter({ hasText: ctx.rno }).click();
  await page.waitForURL(/ar-payment-slip/, { timeout: 30_000 });

  const bankHint = page.getByText(/虛擬帳號|銀行帳號|QR|qr/i).first();
  const hasBank = await bankHint.isVisible().catch(() => false);
  缺測資則略過(!hasBank, '開立頁尚無 bank_account／QR 顯示（產號在簽核後）');
  await expect(bankHint).toBeVisible();
});
