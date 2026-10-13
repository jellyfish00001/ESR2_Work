/** 中文說明：客戶代碼主檔 — 公司別篩選與公司代碼／增值稅登記號碼欄位 */
import { Page, test, expect } from '@playwright/test';
import { formItemByI18nKey } from '../../../utils/nz-form';
import { tRegex } from '../../../utils/i18n';

/**
 * 客戶代碼主檔：查詢列有公司別下拉，查詢後列表含公司代碼與增值稅登記號碼兩欄
 */
export async function 客戶代碼主檔欄位檢查(page: Page): Promise<void> {
  await test.step('customer code: company filter and new columns', async () => {
    const companyItem = formItemByI18nKey(page, 'ar-customer-code.company');
    await expect(companyItem.locator('nz-select').first()).toBeVisible();

    const queryResp = page.waitForResponse((r) => r.url().includes('/api/ArSysVcfCustomer/query'));
    await page.getByRole('button', { name: tRegex('query') }).click();
    expect((await queryResp).ok()).toBeTruthy();

    const header = page.locator('nz-table thead');
    await expect(header).toContainText(tRegex('ar-customer-code.company-code'));
    await expect(header).toContainText(tRegex('ar-customer-code.vat-no'));
  });
}
