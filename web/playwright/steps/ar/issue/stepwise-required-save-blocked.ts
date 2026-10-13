/** 原中文檔名：逐步必填暫存阻擋 — 逐步必填暫存阻擋 */
import { Page, test, expect } from '@playwright/test';
import { ArPaymentSlipHeaderInput } from '../../../utils/env';
import { selectNzOptionByI18nKey, formItemByI18nKey } from '../../../utils/nz-form';
import { 點暫存應失敗 } from './click-save-should-fail';
import { 斷言未填表頭暫存應失敗 } from './assert-issue-spec-fields';

/**
 * 表頭逐欄補齊過程中每次暫存皆應失敗，直到五必填齊備
 * 結束時表頭五必填已填（含 TW 自動鎖定之對象），不執行成功暫存
 */
export async function 逐步必填暫存阻擋(
  page: Page,
  data: ArPaymentSlipHeaderInput = {},
): Promise<void> {
  await test.step('stepwise required save blocked', async () => {
    await 斷言未填表頭暫存應失敗(page);

    await selectNzOptionByI18nKey(page, 'company', data.company);
    await expectSelected(page, 'company');
    await page.waitForTimeout(500);
    await 點暫存應失敗(page, '僅公司');

    await selectNzOptionByI18nKey(page, 'payment-method', data.paymentMethod).catch(async () => {
      await selectNzOptionByI18nKey(page, 'payment-method');
    });
    await expectSelected(page, 'payment-method');
    await page.waitForTimeout(300);
    await 點暫存應失敗(page, '公司+方式');

    await selectNzOptionByI18nKey(page, 'payment-type', data.paymentType);
    await expectSelected(page, 'payment-type');
    await page.waitForTimeout(500);
    await 點暫存應失敗(page, '公司+方式+類別');

    await selectNzOptionByI18nKey(page, 'payment-item', data.paymentSubject).catch(async () => {
      await selectNzOptionByI18nKey(page, 'payment-subject', data.paymentSubject).catch(async () => {
        await selectNzOptionByI18nKey(
          page,
          'ar-payment-submitted.payment-subject',
          data.paymentSubject,
        );
      });
    });
    await expectSelected(page, 'payment-item').catch(async () => {
      await expectSelected(page, 'payment-subject');
    });
    await page.waitForTimeout(300);

    const payeeSelect = formItemByI18nKey(page, 'payee-type').locator('nz-select').first();
    const payeeDisabled = await payeeSelect.evaluate((el) => {
      return (
        el.classList.contains('ant-select-disabled') ||
        !!el.querySelector('.ant-select-disabled, [disabled]')
      );
    });
    const payeeSelected = formItemByI18nKey(page, 'payee-type')
      .locator('.ant-select-selection-item')
      .first();
    const payeeHasValue = await payeeSelected.isVisible().catch(() => false);

    if (!payeeDisabled && !payeeHasValue) {
      await 點暫存應失敗(page, '缺繳款對象');
      await selectNzOptionByI18nKey(page, 'payee-type', 'Employee').catch(async () => {
        await selectNzOptionByI18nKey(page, 'payee-type');
      });
      await expectSelected(page, 'payee-type');
    } else if (!payeeHasValue) {
      await 點暫存應失敗(page, '對象未帶出');
    }
    // 五必填齊後暫存可成功；此處不點成功暫存，留給後續明細流程
  });
}

/**
 * 確認 nz-select 已顯示選取值
 */
async function expectSelected(page: Page, i18nKey: string): Promise<void> {
  const selected = formItemByI18nKey(page, i18nKey).locator('.ant-select-selection-item').first();
  await expect(selected, `表頭 ${i18nKey} 應已選取`).toBeVisible({ timeout: 10_000 });
  await expect(selected).not.toHaveText(/^\s*$/);
}
