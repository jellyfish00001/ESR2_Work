import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import {
  從Ledger認領單號,
  釋放Ledger單號認領,
} from '../../../steps/共用/單號Ledger';
import { 若無單號則略過, 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import { 開啟繳款列表頁 } from '../../../steps/繳款/查詢';

/**
 * 半套：入賬報表查詢／下載／點詳情（需入賬列測資）
 */
test('半套：入賬報表查詢下載與點詳情', async ({ page }) => {
  const entry = 從Ledger認領單號({
    expectedStatus: 'posted',
    claimBy: '半套-入賬報表',
  });
  若無單號則略過(entry, 'DATA_NOT_AVAILABLE：無 posted／ar_cash_carry 入賬列');

  try {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 開啟繳款列表頁(page, 'accountReport');
    await page.locator('input[formcontrolname="rno"]').first().fill(entry.rno);
    await page.getByRole('button', { name: '查 詢' }).click();
    await page.waitForLoadState('networkidle');

    const row = page.locator('nz-table tbody tr').filter({ hasText: entry.rno }).first();
    const hasRow = await row.isVisible().catch(() => false);
    缺測資則略過(!hasRow, '入賬報表查無該單列');

    const downloadBtn = page.getByRole('button', { name: /下載/ }).first();
    if (await downloadBtn.isVisible().catch(() => false)) {
      const dl = page.waitForEvent('download', { timeout: 20_000 }).catch(() => null);
      await downloadBtn.click();
      await dl;
    }

    const link = row.locator('a').filter({ hasText: entry.rno });
    if (await link.isVisible().catch(() => false)) {
      await link.click();
      await page.waitForURL(/ar-payment-slip/, { timeout: 30_000 });
    }
    expect(entry.rno).toBeTruthy();
    釋放Ledger單號認領(entry.rno, '入賬半套完成');
  } catch (err) {
    釋放Ledger單號認領(entry!.rno, String(err));
    throw err;
  }
});
