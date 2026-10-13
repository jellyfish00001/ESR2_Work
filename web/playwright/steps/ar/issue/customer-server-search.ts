/** 中文說明：開立頁客戶代碼 — 輸入關鍵字走後端搜尋（後端已排除凍結客戶） */
import { Locator, Page, test, expect } from '@playwright/test';
import { formItemByI18nKey, selectNzOptionByI18nKey } from '../../../utils/nz-form';
import { t } from '../../../utils/i18n';

/**
 * 開立頁客戶代碼下拉輸入關鍵字，應帶 keyword 呼叫客戶 API 並只顯示符合的選項
 */
export async function 開立客戶代碼關鍵字搜尋(page: Page, keyword: string): Promise<void> {
  await test.step(`issue customer search: ${keyword}`, async () => {
    const select = formItemByI18nKey(page, 'customer-code').locator('nz-select').first();
    await expect(select).toBeVisible();
    if (await isDisabled(select)) {
      // Employee 且事項有客戶代碼時鎖定；改 Vendor 才走下拉來源
      await selectNzOptionByI18nKey(page, 'payee-type', t('vendor')).catch(() => undefined);
    }
    test.skip(await isDisabled(select), '客戶代碼由繳款事項帶入且繳款對象不可改，無法測下拉');

    const searchResp = page.waitForResponse(
      (r) => r.url().includes('/api/ArSysPaymentItem/customers') && r.url().includes(`keyword=${keyword}`),
    );
    await select.click();
    await select.locator('input').first().fill(keyword);
    expect((await searchResp).ok()).toBeTruthy();

    const options = page.locator('.cdk-overlay-pane:visible').last().locator('nz-option-item');
    await expect(options.first()).toContainText(keyword);
    const texts = await options.allInnerTexts();
    expect(texts.every((x) => x.includes(keyword))).toBeTruthy();
    await page.keyboard.press('Escape');
  });
}

/**
 * nz-select 是否為停用狀態
 */
async function isDisabled(select: Locator): Promise<boolean> {
  return await select.evaluate((el) => el.classList.contains('ant-select-disabled'));
}
