import { test, expect } from '@playwright/test';
import { 開立送出並切至簽核人, 開啟待簽核頁 } from '../../../steps/ar/approval';
import { 點查詢 } from '../../../steps/ar/query/query-filters';

/**
 * 查詢條件：待簽核依條件／錯單號查無
 */
test('[QRY-01] @ar @query filters: pending by filters and reset', async ({ page }) => {
  test.setTimeout(180_000);
  const ctx = await 開立送出並切至簽核人(page, { source: '待簽核依條件查詢' });

  await 開啟待簽核頁(page);
  await page.locator('input[formcontrolname="rno"]').fill(ctx.rno);
  await 點查詢(page);
  await expect(
    page.locator('nz-table tbody tr').filter({ hasText: ctx.rno }).first(),
  ).toBeVisible({ timeout: 20_000 });

  await page.locator('input[formcontrolname="rno"]').fill('PW-NOT-EXIST-000');
  await 點查詢(page);
  const hasFake = await page.locator('nz-table tbody tr').filter({ hasText: 'PW-NOT-EXIST' }).count();
  expect(hasFake).toBe(0);
});
