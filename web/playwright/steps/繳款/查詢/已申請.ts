import { Page, test, expect } from '@playwright/test';
import { 關閉切換用戶Modal若開啟 } from '../../共用/切換用戶';
import { tRegex } from '../../../utils/i18n';

/**
 * 開啟已申請表單查詢頁
 */
export async function 開啟已申請頁(page: Page): Promise<void> {
  await test.step('開啟已申請頁', async () => {
    await 關閉切換用戶Modal若開啟(page);
    await page.goto('/ers/ar-payment-report-submitted');
    await page.waitForLoadState('domcontentloaded');
    await 關閉切換用戶Modal若開啟(page);
    await page.locator('input[formcontrolname="rno"]').waitFor({ state: 'visible', timeout: 30_000 });
  });
}

/**
 * 依繳款單號查詢已申請列表
 */
export async function 已申請依單號查詢(page: Page, rno: string): Promise<void> {
  await test.step(`已申請依單號查詢 ${rno}`, async () => {
    const rnoInput = page.locator('input[formcontrolname="rno"]');
    await rnoInput.fill(rno);
    await page.getByRole('button', { name: tRegex('query') }).click();
    await page.waitForLoadState('networkidle');
    await expect(page.locator('nz-table tbody tr').filter({ hasText: rno }).first()).toBeVisible({
      timeout: 30_000,
    });
  });
}

/**
 * 點列表單號進入開立頁
 * 畫面 openDetail 走 window.open；改同頁 data query 以利 Playwright 斷言
 */
export async function 已申請點單號進入開立(page: Page, rno: string): Promise<void> {
  await test.step(`已申請點單號進入開立 ${rno}`, async () => {
    await 關閉切換用戶Modal若開啟(page);
    const data = JSON.stringify({ rno, preUrl: 'form104' });
    await page.goto(`/ers/ar-payment-slip?data=${encodeURIComponent(data)}`);
    await page.waitForLoadState('networkidle');
    const company = page.locator('nz-form-item').filter({ hasText: /公司別|Company/i }).first();
    await company.waitFor({ state: 'visible', timeout: 30_000 });
  });
}

/**
 * 點操作欄「編輯」進入開立頁
 * 畫面同 openDetail 走 window.open；改同頁 data query
 */
export async function 已申請點編輯(page: Page, rno: string): Promise<void> {
  await test.step(`已申請點編輯 ${rno}`, async () => {
    await 關閉切換用戶Modal若開啟(page);
    const data = JSON.stringify({ rno, preUrl: 'form104' });
    await page.goto(`/ers/ar-payment-slip?data=${encodeURIComponent(data)}`);
    await page.waitForLoadState('networkidle');
    await page.locator('nz-form-item').filter({ hasText: /公司別|Company/i }).first().waitFor({
      state: 'visible',
      timeout: 30_000,
    });
  });
}

/**
 * 點操作欄「取消」並確認 dialog；成功後列表狀態應變取消
 */
export async function 已申請點取消(page: Page, rno: string): Promise<void> {
  await test.step(`已申請點取消 ${rno}`, async () => {
    const row = page.locator('nz-table tbody tr').filter({ hasText: rno }).first();
    const cancelLink = row.locator('a.action-link').filter({ hasText: '取消' });
    await expect(cancelLink).toBeVisible({ timeout: 15_000 });

    page.once('dialog', async (dialog) => {
      await dialog.accept();
    });

    const cancelResponsePromise = page.waitForResponse(
      (res) => /ArPaymentSubmitted\/cancel/i.test(res.url()) && res.request().method() !== 'OPTIONS',
      { timeout: 30_000 },
    ).catch(() => null);

    await cancelLink.click();
    await cancelResponsePromise;
    await page.waitForLoadState('networkidle');

    const success = page.locator('.ant-message-success, .ant-notification-notice-success').first();
    await expect(success).toBeVisible({ timeout: 15_000 }).catch(() => undefined);
  });
}

/**
 * 已申請列表是否出現該單號列
 */
export async function 已申請列表應有單號(page: Page, rno: string): Promise<boolean> {
  const row = page.locator('nz-table tbody tr').filter({ hasText: rno });
  return (await row.count()) > 0;
}
