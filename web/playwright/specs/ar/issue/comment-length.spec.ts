import { test } from '@playwright/test';
import { 開立送出並切至簽核人 } from '../../../steps/ar/approval';
import { 斷言簽核意見長度上限, 開啟既有開立頁 } from '../../../steps/ar/issue';

/**
 * 開立校驗：簽核意見 maxlength=500（需 pending 單＋待簽人）
 */
test('[ISS-31] @ar @issue validation: comment max length', async ({ page }) => {
  test.setTimeout(120_000);
  const ctx = await 開立送出並切至簽核人(page, { source: '簽核意見長度校驗' });
  const data = JSON.stringify({ rno: ctx.rno, preUrl: 'ar-payment-report-pending-approval' });
  await 開啟既有開立頁(page, data);
  await 斷言簽核意見長度上限(page);
});
