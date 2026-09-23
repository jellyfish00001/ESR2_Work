import { test, expect } from '@playwright/test';
import { loadIssueHeaderFromEnv } from '../../../utils/env';
import { 開啟開立頁, 填寫開立表頭 } from '../../../steps/繳款/開立';

/**
 * 單元：僅驗證表頭可填寫（不送出）
 */
test('開立頁可填寫表頭', async ({ page }) => {
  await 開啟開立頁(page);
  await 填寫開立表頭(page, loadIssueHeaderFromEnv());
  await test.step('断言表頭下拉已有值', async () => {
    const companySelect = page.locator('nz-form-item').filter({ hasText: '公司別' }).locator('.ant-select-selection-item');
    await expect(companySelect).toBeVisible();
    await expect(companySelect).not.toHaveText('');
  });
});
