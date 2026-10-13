/** 原中文檔名：點暫存應失敗 — 點暫存應失敗 */
import { Page, test, expect } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';
import { 關閉WebpackOverlay若存在 } from '../../common/close-webpack-overlay';

/**
 * 點暫存後應出現錯誤 toast（表頭未齊等）；不期待 save API 成功
 */
export async function 點暫存應失敗(page: Page, label?: string): Promise<void> {
  const stepName = label ? `點暫存應失敗（${label}）` : '點暫存應失敗';
  await test.step(stepName, async () => {
    await 關閉WebpackOverlay若存在(page);
    await page.getByRole('button', { name: tRegex('save') }).click({ force: true });
    const err = page.locator('.ant-message-error, .ant-notification-notice-error').first();
    await expect(err).toBeVisible({ timeout: 10_000 });
    await page.waitForTimeout(400);
  });
}
