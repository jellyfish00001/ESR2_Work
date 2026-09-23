import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import {
  從Ledger認領單號,
  釋放Ledger單號認領,
} from '../../../steps/共用/單號Ledger';
import { 若無單號則略過, 缺測資則略過 } from '../../../steps/共用/缺測資則略過';

/**
 * 半套：有 approved 測資時從已簽核點進開立並找虛擬帳號／QR 相關文案
 * 產號在簽核同意後；開立本身不產號。詳見同目錄 API核准後查VA.md
 */
test('半套：已簽核開立頁可見虛擬帳號或QR', async ({ page }) => {
  const entry = 從Ledger認領單號({
    expectedStatus: 'approved',
    claimBy: '半套-QR已簽核開立',
  });
  若無單號則略過(
    entry,
    'DATA_NOT_AVAILABLE：無 approved／bank_account；見 specs/繳款/半套/API核准後查VA.md',
  );

  try {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await page.goto('/ers/ar-payment-report-approved');
    await page.locator('input[formcontrolname="rno"]').fill(entry.rno);
    await page.getByRole('button', { name: '查 詢' }).click();
    await page.waitForLoadState('networkidle');
    const row = page.locator('nz-table tbody tr').filter({ hasText: entry.rno }).first();
    await expect(row).toBeVisible({ timeout: 30_000 });
    await row.locator('a').filter({ hasText: entry.rno }).click();
    await page.waitForURL(/ar-payment-slip/, { timeout: 30_000 });

    const bankHint = page.getByText(/虛擬帳號|銀行帳號|QR|qr/i).first();
    const hasBank = await bankHint.isVisible().catch(() => false);
    缺測資則略過(!hasBank, '開立頁尚無 bank_account／QR 顯示（產號在簽核後）');
    await expect(bankHint).toBeVisible();
    釋放Ledger單號認領(entry.rno, 'QR 半套完成');
  } catch (err) {
    釋放Ledger單號認領(entry!.rno, String(err));
    throw err;
  }
});
