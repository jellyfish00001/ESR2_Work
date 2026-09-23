import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { loadRnoLedger, peekAvailableRnos } from '../../../utils/rno-ledger';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/共用/切換用戶';
import { 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import { 開啟待簽核頁 } from '../../../steps/繳款/簽核';
import { 點查詢 } from '../../../steps/繳款/查詢/查詢條件';

/**
 * 查詢條件：待簽核依條件／錯單號查無
 */
test('查詢條件：待簽核依條件與重設', async ({ page }) => {
  test.setTimeout(180_000);
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);

  const entry =
    peekAvailableRnos({ expectedStatus: 'pending_approval', nextStage: 'approval' })[0] ||
    loadRnoLedger().entries.find((e) => e.expectedStatus === 'pending_approval') ||
    null;
  缺測資則略過(!entry, 'ledger 無 pending_approval');

  const switched = await 切換至簽核人若可(page, { rno: entry!.rno });
  缺測資則略過(!switched, '無法切至待簽核人');

  await 開啟待簽核頁(page);
  await page.locator('input[formcontrolname="rno"]').fill(entry!.rno);
  await 點查詢(page);
  await expect(
    page.locator('nz-table tbody tr').filter({ hasText: entry!.rno }).first(),
  ).toBeVisible({ timeout: 20_000 });

  await page.locator('input[formcontrolname="rno"]').fill('PW-NOT-EXIST-000');
  await 點查詢(page);
  const hasFake = await page.locator('nz-table tbody tr').filter({ hasText: 'PW-NOT-EXIST' }).count();
  expect(hasFake).toBe(0);
});
