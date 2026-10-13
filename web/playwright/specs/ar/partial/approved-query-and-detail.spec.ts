import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/common/switch-user';
import {
  從Ledger認領單號,
  釋放Ledger單號認領,
} from '../../../steps/common/ledger';
import { 若無單號則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟繳款列表頁, 點查詢並等待單號列 } from '../../../steps/ar/query';

/**
 * 半套：已簽核查詢／下載／點詳情（需 approved 測資）
 */
test('[QRY-27] @ar @partial approved query and detail', async ({ page }) => {
  const entry = 從Ledger認領單號({
    expectedStatus: 'approved',
    claimBy: '半套-已簽核',
  });
  若無單號則略過(entry, 'DATA_NOT_AVAILABLE：無 approved；需 API Approve 或 seed');

  try {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 開啟繳款列表頁(page, 'approved');
    await page.locator('input[formcontrolname="rno"]').fill(entry.rno);
    await 點查詢並等待單號列(page, entry.rno);
    const row = page.locator('nz-table tbody tr').filter({ hasText: entry.rno }).first();

    const downloadBtn = page.getByRole('button', { name: '下載' });
    if (await downloadBtn.isVisible().catch(() => false)) {
      const dl = page.waitForEvent('download', { timeout: 20_000 }).catch(() => null);
      await downloadBtn.click();
      await dl;
    }

    await row.locator('a').filter({ hasText: entry.rno }).click();
    await page.waitForURL(/ar-payment-slip/, { timeout: 30_000 });
    釋放Ledger單號認領(entry.rno, '半套已簽核完成');
  } catch (err) {
    釋放Ledger單號認領(entry.rno, String(err));
    throw err;
  }
});
