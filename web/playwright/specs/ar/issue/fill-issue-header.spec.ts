import { test, expect } from '@playwright/test';
import { loadIssueHeaderFromEnv } from '../../../utils/env';
import { 開啟開立頁, 填寫開立表頭 } from '../../../steps/ar/issue';

/**
 * 單元：僅驗證表頭可填寫（不送出）
 */
test('[ISS-07] @ar @issue issue page can fill header', async ({ page }) => {
  await 開啟開立頁(page);
  await 填寫開立表頭(page, loadIssueHeaderFromEnv());
  await test.step('assert header dropdowns have values', async () => {
    const companySelect = page.locator('nz-form-item').filter({ hasText: '公司別' }).locator('.ant-select-selection-item');
    await expect(companySelect).toBeVisible();
    await expect(companySelect).not.toHaveText('');
  });
});
