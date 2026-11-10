/** 原中文檔名：填寫開立表頭 — 填寫開立表頭 */
import { Page, test, expect } from '@playwright/test';
import { ArPaymentSlipHeaderInput } from '../../../utils/env';
import { selectNzOptionByI18nKey, formItemByI18nKey } from '../../../utils/nz-form';
import { tRegex } from '../../../utils/i18n';

/**
 * 填寫繳款單開立表頭（公司／方式／類別／事項／繳款狀態）
 * 標籤走 i18n key，未指定的下拉選第一筆可用選項
 */
export async function 填寫開立表頭(page: Page, data: ArPaymentSlipHeaderInput = {}): Promise<void> {
  await test.step('fill issue header', async () => {
    // 公司別必選（未指定則第一筆）；後續方式／類別／事項才有選項
    const methodsLoaded = page
      .waitForResponse(
        (res) => /ArPaymentSlip\/methods/i.test(res.url()) && res.request().method() === 'GET',
        { timeout: 15_000 },
      )
      .catch(() => null);
    await selectNzOptionByI18nKey(page, 'company', data.company);
    await expectSelection(page, 'company');
    await methodsLoaded;

    // 指定方式找不到時先關下拉再試一次；仍沒有就丟出目前選項，不要改點第一筆卡死
    await selectNzOptionByI18nKey(page, 'payment-method', data.paymentMethod).catch(async () => {
      await page.keyboard.press('Escape');
      if (!data.paymentMethod) {
        await selectNzOptionByI18nKey(page, 'payment-method');
        return;
      }
      await page.waitForTimeout(1000);
      await selectNzOptionByI18nKey(page, 'payment-method', data.paymentMethod);
    });
    await expectSelection(page, 'payment-method');
    await page.waitForTimeout(300);

    await selectNzOptionByI18nKey(page, 'payment-type', data.paymentType);
    await expectSelection(page, 'payment-type');
    await page.waitForTimeout(500);

    // 開立頁標籤 i18n 為 payment-item
    await selectNzOptionByI18nKey(page, 'payment-item', data.paymentSubject).catch(async () => {
      await selectNzOptionByI18nKey(page, 'payment-subject', data.paymentSubject).catch(async () => {
        await selectNzOptionByI18nKey(
          page,
          'ar-payment-submitted.payment-subject',
          data.paymentSubject,
        );
      });
    });
    await expectSelection(page, 'payment-item').catch(async () => {
      await expectSelection(page, 'payment-subject');
    });
    await page.waitForTimeout(300);

    const checkStatus = data.checkStatus || 'Unpaid';
    const statusItem = formItemByI18nKey(page, 'ar-payment-submitted.check-status');
    const statusSelect = statusItem.locator('nz-select').first();
    if (await statusSelect.count()) {
      const statusDisabled = await statusSelect.evaluate((el) => {
        return el.classList.contains('ant-select-disabled') || !!el.querySelector('[disabled]');
      });
      if (!statusDisabled) {
        await statusSelect.click();
        const dropdown = page.locator('.cdk-overlay-pane:visible').last();
        // 開立頁下拉改用 paid／unpaid key；保留舊 check-* key 以相容
        const keys =
          checkStatus.toLowerCase() === 'paid'
            ? ['paid', 'ar-payment-submitted.check-paid']
            : ['unpaid', 'ar-payment-submitted.check-unpaid'];
        const pattern = new RegExp(`^\\s*(?:${keys.map((k) => tRegex(k).source).join('|')})\\s*$`, 'i');
        const option = dropdown.locator('nz-option-item').filter({ hasText: pattern }).first();
        await expect(option).toBeVisible();
        await option.click();
      }
    }
  });
}

/**
 * 確認 nz-select 已顯示選取值
 */
async function expectSelection(page: Page, i18nKey: string): Promise<void> {
  const selected = formItemByI18nKey(page, i18nKey).locator('.ant-select-selection-item').first();
  await expect(selected, `表頭 ${i18nKey} 應已選取`).toBeVisible({ timeout: 10_000 });
  await expect(selected).not.toHaveText(/^\s*$/);
}
