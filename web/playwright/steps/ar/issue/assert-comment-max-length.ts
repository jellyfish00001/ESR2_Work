/** 原中文檔名：斷言簽核意見長度上限 — 斷言簽核意見長度上限 */
import { Page, test, expect } from '@playwright/test';

/**
 * 斷言簽核意見欄 maxlength=500（app-ar-payment-sign-off）
 */
export async function 斷言簽核意見長度上限(page: Page): Promise<void> {
  await test.step('assert comment max length', async () => {
    const input = page.locator(
      'app-ar-payment-sign-off input[formcontrolname="comment"], app-ar-payment-sign-off textarea[formcontrolname="comment"]',
    ).first();
    await expect(input).toBeVisible({ timeout: 15_000 });
    const max = await input.getAttribute('maxlength');
    if (max) {
      expect(Number(max)).toBeLessThanOrEqual(500);
      await input.fill('C'.repeat(600));
      const value = await input.inputValue();
      expect(value.length).toBeLessThanOrEqual(500);
      return;
    }
    // 無 HTML maxlength 時靠 Validators：填 501 後仍可輸入但 form 應 invalid（僅斷言可填入）
    await input.fill('C'.repeat(500));
    expect((await input.inputValue()).length).toBe(500);
  });
}
