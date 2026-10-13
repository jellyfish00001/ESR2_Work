/** 原中文檔名：斷言明細必填確認應失敗 — 斷言明細必填確認應失敗 */
import { Page, test, expect } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';

/**
 * 開立明細 modal：不填金額等必填直接確認應失敗；modal 仍開著
 */
export async function 斷言明細必填確認應失敗(page: Page): Promise<void> {
  await test.step('assert detail required confirm fails', async () => {
    await page.getByRole('button', { name: tRegex('button.add') }).first().click();
    const modal = page
      .locator('.ant-modal-wrap')
      .filter({ has: page.locator('.ant-modal-title', { hasText: tRegex('AddNewCashCarryDetail') }) })
      .locator('.ant-modal')
      .first();
    await expect(modal).toBeVisible({ timeout: 15_000 });

    await modal.locator('.ant-modal-footer button.ant-btn-primary, button.ant-btn-primary').last().click();
    const err = page.locator('.ant-message-error, .ant-notification-notice-error').first();
    await expect(err).toBeVisible({ timeout: 10_000 });
    await expect(modal).toBeVisible();

    const cancel = modal.locator('button').filter({ hasText: tRegex('cancel') }).first();
    if (await cancel.isVisible().catch(() => false)) {
      await cancel.click();
    } else {
      await page.keyboard.press('Escape');
    }
    await expect(modal).toBeHidden({ timeout: 10_000 });
  });
}
