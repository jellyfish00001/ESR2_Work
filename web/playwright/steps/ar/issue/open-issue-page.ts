/** 原中文檔名：開啟開立頁 — 開啟開立頁／開啟既有開立頁 */
import { Page, test } from '@playwright/test';
import { 關閉切換用戶Modal若開啟 } from '../../common/switch-user';
import { formItemByI18nKey } from '../../../utils/nz-form';

/**
 * 開啟繳款單開立頁（新單，無 query）
 */
export async function 開啟開立頁(page: Page): Promise<void> {
  await test.step('open issue page', async () => {
    await 關閉切換用戶Modal若開啟(page);
    await page.goto('/ers/ar-payment-slip');
    await page.waitForLoadState('domcontentloaded');
    await 關閉切換用戶Modal若開啟(page);
    await formItemByI18nKey(page, 'company').waitFor({ state: 'visible', timeout: 30_000 });
  });
}

/**
 * 以加密 data query 開啟既有單（供後續查詢／簽核腳本重用）
 */
export async function 開啟既有開立頁(page: Page, encryptedDataJson: string): Promise<void> {
  await test.step('open existing issue page', async () => {
    const encoded = encodeURIComponent(encryptedDataJson);
    const url = `/ers/ar-payment-slip?data=${encoded}`;
    const company = formItemByI18nKey(page, 'company');
    await page.goto(url);
    await page.waitForLoadState('domcontentloaded');
    const opened = await company
      .waitFor({ state: 'visible', timeout: 15_000 })
      .then(() => true)
      .catch(() => false);
    if (opened) {
      return;
    }
    await page.goto(url);
    await page.waitForLoadState('domcontentloaded');
    await company.waitFor({ state: 'visible', timeout: 30_000 });
  });
}
