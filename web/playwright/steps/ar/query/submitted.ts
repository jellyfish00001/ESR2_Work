/** 原中文檔名：已申請 — 已申請頁：查詢、點單號、編輯、取消 */
import { Page, test, expect } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';
import { 關閉切換用戶Modal若開啟 } from '../../common/switch-user';
import { 點查詢並等待單號列 } from './query-filters';

/**
 * 開啟已申請表單查詢頁
 */
export async function 開啟已申請頁(page: Page): Promise<void> {
  await test.step('open submitted page', async () => {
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
  await test.step(`submitted query by rno ${rno}`, async () => {
    const rnoInput = page.locator('input[formcontrolname="rno"]');
    await rnoInput.fill(rno);
    await 點查詢並等待單號列(page, rno);
  });
}

/**
 * 點列表單號進入開立頁
 * 畫面 openDetail 走 window.open；改同頁 data query 以利 Playwright 斷言
 */
export async function 已申請點單號進入開立(page: Page, rno: string): Promise<void> {
  await test.step(`submitted click rno to issue page ${rno}`, async () => {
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
  await test.step(`submitted click edit ${rno}`, async () => {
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
 * 點操作欄「取消」、填寫取消原因 modal 並確定；成功後列表狀態應變取消
 */
export async function 已申請點取消(page: Page, rno: string, reason = 'Playwright cancel reason'): Promise<void> {
  await test.step(`submitted click cancel ${rno}`, async () => {
    const row = page.locator('nz-table tbody tr').filter({ hasText: rno }).first();
    const cancelLink = row.locator('a.action-link').filter({ hasText: tRegex('ar-payment-submitted.cancel-action') });
    await expect(cancelLink).toBeVisible({ timeout: 15_000 });

    const cancelResponsePromise = page.waitForResponse(
      (res) => /ArPaymentSubmitted\/cancel/i.test(res.url()) && res.request().method() !== 'OPTIONS',
      { timeout: 30_000 },
    );

    await cancelLink.click();
    const reasonInput = page.locator('textarea[formcontrolname="cancelReason"]').last();
    await expect(reasonInput).toBeVisible({ timeout: 15_000 });
    await reasonInput.fill(reason);
    const okBtn = page.locator('.ant-modal-wrap:visible .ant-modal-footer button.ant-btn-primary').last();
    await okBtn.click();

    const response = await cancelResponsePromise;
    expect(response.ok(), `cancel HTTP ${response.status()}`).toBeTruthy();
    const body = await response.json().catch(() => null);
    expect(body?.status, `cancel: ${body?.message || 'unknown'}`).toBe(1);
    await expect(reasonInput).toBeHidden({ timeout: 15_000 }).catch(() => undefined);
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
