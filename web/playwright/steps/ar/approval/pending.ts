/** 原中文檔名：待簽核 — 待簽核頁：查詢、點單號、分攤下載／上傳 */
import { Page, test, expect } from '@playwright/test';
import { 關閉切換用戶Modal若開啟 } from '../../common/switch-user';
import { tRegex } from '../../../utils/i18n';

/**
 * 開啟待簽核表單頁
 */
export async function 開啟待簽核頁(page: Page): Promise<void> {
  await test.step('open pending page', async () => {
    await 關閉切換用戶Modal若開啟(page);
    const initialQuery = page.waitForResponse(
      (res) =>
        /ArPaymentPending\/query/i.test(res.url()) && res.request().method() !== 'OPTIONS',
      { timeout: 30_000 },
    );
    await page.goto('/ers/ar-payment-report-pending-approval');
    await page.waitForLoadState('domcontentloaded');
    await 關閉切換用戶Modal若開啟(page);
    await page.locator('input[formcontrolname="rno"]').waitFor({ state: 'visible', timeout: 30_000 });
    // 等 ngOnInit 自動查詢結束，避免之後的依單號查詢結果被覆蓋
    await initialQuery.catch(() => null);
    const spin = page.locator('.ant-spin-spinning');
    await expect(spin.first())
      .toBeHidden({ timeout: 15_000 })
      .catch(() => undefined);
  });
}

/**
 * 依申請單號查詢待簽核列表
 */
export async function 待簽核依單號查詢(page: Page, rno: string): Promise<void> {
  await test.step(`pending query by rno ${rno}`, async () => {
    const rnoInput = page.locator('input[formcontrolname="rno"]');
    await rnoInput.fill(rno);
    const queryResponse = page.waitForResponse(
      (res) =>
        /ArPaymentPending\/query/i.test(res.url()) && res.request().method() !== 'OPTIONS',
      { timeout: 30_000 },
    );
    await page.getByRole('button', { name: tRegex('query') }).click();
    await queryResponse;
    await page.waitForLoadState('networkidle');

    const row = page.locator('nz-table tbody tr').filter({ hasText: rno }).first();
    const found = await row.isVisible({ timeout: 12_000 }).catch(() => false);
    if (!found) {
      throw new Error(
        `DATA_NOT_AVAILABLE：待簽核列表查無 ${rno}（目前帳號可能非該單指派人；腳本應先讀 flows 的 aassignedemplid 再切換）`,
      );
    }
  });
}

/**
 * 點單號進入開立詳情（待簽核導頁）
 */
export async function 待簽核點單號進入開立(page: Page, rno: string): Promise<void> {
  await test.step(`pending click rno to issue page ${rno}`, async () => {
    const row = page.locator('nz-table tbody tr').filter({ hasText: rno }).first();
    await row.locator('a').filter({ hasText: rno }).click();
    await page.waitForURL(/ar-payment-slip/, { timeout: 30_000 });
    await page.locator('nz-form-item').filter({ hasText: '公司別' }).first().waitFor({
      state: 'visible',
      timeout: 30_000,
    });
  });
}

/**
 * 若有分攤按鈕則下載分攤；成功回傳下載檔名，無則回 null
 */
export async function 待簽核下載分攤若可見(page: Page): Promise<string | null> {
  return await test.step('pending download allocation if visible', async () => {
    const btn = page.getByRole('button', { name: tRegex('ar-payment-pending.download-allocate') });
    if (!(await btn.isVisible().catch(() => false))) {
      return null;
    }
    const downloadPromise = page.waitForEvent('download', { timeout: 30_000 }).catch(() => null);
    await btn.click();
    const download = await downloadPromise;
    if (!download) {
      return null;
    }
    return download.suggestedFilename();
  });
}

/**
 * 開啟上傳分攤 modal（不送檔）；無按鈕回 false
 */
export async function 待簽核開啟上傳分攤若可見(page: Page): Promise<boolean> {
  return await test.step('pending open allocation upload if visible', async () => {
    const btn = page.getByRole('button', { name: tRegex('ar-payment-pending.upload-allocate') });
    if (!(await btn.isVisible().catch(() => false))) {
      return false;
    }
    await btn.click();
    const modal = page.locator('.ant-modal-wrap:visible .ant-modal').filter({
      hasText: tRegex('ar-payment-pending.upload-allocate'),
    });
    await expect(modal).toBeVisible({ timeout: 10_000 });
    await page.keyboard.press('Escape');
    return true;
  });
}
