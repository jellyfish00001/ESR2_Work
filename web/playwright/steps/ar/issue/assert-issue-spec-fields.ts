/** 原中文檔名：斷言開立規格欄位 — 斷言開立規格欄位（必填標示、載具、對象） */
import { Page, test, expect } from '@playwright/test';
import { formItemByI18nKey } from '../../../utils/nz-form';
import { tRegex } from '../../../utils/i18n';
import { 關閉WebpackOverlay若存在 } from '../../common/close-webpack-overlay';

/** 規格：表頭必填欄位（nzRequired） */
const HEADER_REQUIRED_I18N_KEYS = [
  'company',
  'payment-method',
  'payment-type',
  'payment-item',
  'payee-type',
] as const;

/**
 * 斷言開立表頭必填標示（公司／方式／類別／事項／對象）
 */
export async function 斷言開立表頭必填標示(page: Page): Promise<void> {
  await test.step('assert issue header required marks', async () => {
    for (const key of HEADER_REQUIRED_I18N_KEYS) {
      const item = formItemByI18nKey(page, key);
      await expect(item).toBeVisible({ timeout: 15_000 });
      const requiredLabel = item.locator(
        'nz-form-label.ant-form-item-required, .ant-form-item-required, nz-form-label[nzrequired]',
      );
      await expect(requiredLabel.first(), `必填標示：${key}`).toBeVisible();
    }
  });
}

/**
 * 斷言 TW 載具區域（行動條碼／捐贈／列印）是否顯示
 */
export async function 斷言載具區域可見(page: Page, visible: boolean): Promise<void> {
  await test.step(`assert carrier area visible=${visible}`, async () => {
    const area = page.locator('.barcodeArea');
    if (visible) {
      await expect(area).toBeVisible({ timeout: 15_000 });
      await expect(formItemByI18nKey(page, 'ar-mobile-barcode.mobile-barcode')).toBeVisible();
      await expect(formItemByI18nKey(page, 'donate-invoice')).toBeVisible();
      await expect(formItemByI18nKey(page, 'print-invoice')).toBeVisible();
    } else {
      await expect(area).toBeHidden({ timeout: 10_000 });
    }
  });
}

/**
 * 斷言繳款對象下拉是否可編輯（TW area 規格應不可編輯）
 */
export async function 斷言繳款對象可編輯(page: Page, editable: boolean): Promise<void> {
  await test.step(`assert payment target editable=${editable}`, async () => {
    const select = formItemByI18nKey(page, 'payee-type').locator('nz-select').first();
    await expect(select).toBeVisible();
    const disabled = await select.evaluate((el) => {
      return (
        el.classList.contains('ant-select-disabled') ||
        !!el.querySelector('.ant-select-disabled, [disabled]')
      );
    });
    expect(disabled, '繳款對象 disabled 狀態').toBe(!editable);
  });
}

/**
 * 未填表頭直接暫存，應出現操作失敗訊息（headForm invalid 或無明細）
 */
export async function 斷言未填表頭暫存應失敗(page: Page): Promise<void> {
  await test.step('assert empty header save fails', async () => {
    await 關閉WebpackOverlay若存在(page);
    await page.getByRole('button', { name: tRegex('save') }).click({ force: true });
    const err = page.locator('.ant-message-error, .ant-notification-notice-error').first();
    await expect(err).toBeVisible({ timeout: 10_000 });
  });
}
