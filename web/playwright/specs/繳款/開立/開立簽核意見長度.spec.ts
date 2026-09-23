import { test } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { loadRnoLedger, peekAvailableRnos } from '../../../utils/rno-ledger';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/共用/切換用戶';
import { 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import { 斷言簽核意見長度上限, 開啟既有開立頁 } from '../../../steps/繳款/開立';

/**
 * 開立校驗：簽核意見 maxlength=500（需 pending 單＋待簽人）
 */
test('開立校驗：簽核意見長度上限', async ({ page }) => {
  test.setTimeout(120_000);
  await page.goto('/ers/home');
  await 切換用戶(page, getSwitchUserKeyword());

  const entry =
    peekAvailableRnos({ expectedStatus: 'pending_approval' })[0] ||
    loadRnoLedger().entries.find((e) => e.expectedStatus === 'pending_approval') ||
    null;
  缺測資則略過(!entry, 'ledger 無 pending_approval 可驗簽核意見');

  const switched = await 切換至簽核人若可(page, { rno: entry!.rno });
  缺測資則略過(!switched, '無法切至待簽核人');

  const data = JSON.stringify({ rno: entry!.rno, preUrl: 'form104' });
  await 開啟既有開立頁(page, data);
  await 斷言簽核意見長度上限(page);
});
