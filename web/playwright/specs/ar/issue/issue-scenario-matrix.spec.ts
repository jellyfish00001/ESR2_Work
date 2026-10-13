import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { formItemByI18nKey, selectNzOption, selectNzOptionByI18nKey } from '../../../utils/nz-form';
import { tRegex } from '../../../utils/i18n';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import {
  開啟開立頁,
  斷言載具區域可見,
  斷言繳款對象可編輯,
} from '../../../steps/ar/issue';

/**
 * 開立情境：TW／非 TW × 對象／客戶欄（嚴謹波；缺測資 skip）
 */
test('[ISS-02] @ar @issue scenario: TW vs non-TW carrier and target', async ({ page }) => {
  test.setTimeout(180_000);
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);

  await selectNzOptionByI18nKey(page, 'company', 'WHQ').catch(async () => {
    await selectNzOptionByI18nKey(page, 'company');
  });
  await page.waitForTimeout(800);
  const areaVisible = await page.locator('.barcodeArea').isVisible().catch(() => false);
  if (areaVisible) {
    await 斷言載具區域可見(page, true);
    await 斷言繳款對象可編輯(page, false);
  }

  const select = formItemByI18nKey(page, 'company').locator('nz-select').first();
  await select.click();
  const options = page.locator(
    '.cdk-overlay-pane:visible nz-option-item:not(.ant-select-item-option-disabled)',
  );
  await expect(options.first()).toBeVisible({ timeout: 10_000 });
  const nonTw: string[] = [];
  const count = await options.count();
  for (let i = 0; i < count; i++) {
    const text = ((await options.nth(i).innerText()) || '').trim();
    if (text && !/^WHQ\b/i.test(text)) {
      nonTw.push(text);
    }
  }
  await page.keyboard.press('Escape');

  缺測資則略過(nonTw.length === 0, '下拉僅有 TW／WHQ，無法驗證非 TW');

  let found = false;
  for (const company of nonTw.slice(0, 8)) {
    await selectNzOptionByI18nKey(page, 'company', company);
    await page.waitForTimeout(800);
    if (!(await page.locator('.barcodeArea').isVisible().catch(() => false))) {
      found = true;
      await 斷言載具區域可見(page, false);
      await 斷言繳款對象可編輯(page, true);
      break;
    }
  }
  缺測資則略過(!found, '可選公司皆顯示載具區');
});

/**
 * 開立情境：Employee 客戶不可維護；Vendor 可選（無 Vendor 事項則 skip）
 */
test('[ISS-08] @ar @issue scenario: Employee and Vendor customer field', async ({ page }) => {
  test.setTimeout(180_000);
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);

  const companySelect = formItemByI18nKey(page, 'company').locator('nz-select').first();
  await companySelect.click();
  const companyOptions = page.locator(
    '.cdk-overlay-pane:visible nz-option-item:not(.ant-select-item-option-disabled)',
  );
  await expect(companyOptions.first()).toBeVisible({ timeout: 10_000 });
  const nonTwCompanies: string[] = [];
  for (let index = 0; index < (await companyOptions.count()); index += 1) {
    const company = ((await companyOptions.nth(index).innerText()) || '').trim();
    if (company && !/^WHQ\b/i.test(company)) {
      nonTwCompanies.push(company);
    }
  }
  await page.keyboard.press('Escape');
  缺測資則略過(nonTwCompanies.length === 0, 'DATA_NOT_AVAILABLE：沒有可選非 TW 公司');
  await selectNzOptionByI18nKey(page, 'company', nonTwCompanies[0]);
  await expect(page.locator('.barcodeArea')).toBeHidden();

  const customerSelect = formItemByI18nKey(page, 'customer-code').locator('nz-select').first();
  await expect(customerSelect).toBeVisible({ timeout: 10_000 });

  const payeeSelect = formItemByI18nKey(page, 'payee-type').locator('nz-select').first();
  const payeeDisabled = await payeeSelect.evaluate((el) => {
    return el.classList.contains('ant-select-disabled') || !!el.querySelector('[disabled]');
  });
  expect(payeeDisabled, '非 TW 繳款對象應可維護').toBeFalsy();

  const categoryText = (
    (await formItemByI18nKey(page, 'payee-type').locator('.ant-select-selection-item').innerText()) || ''
  ).toLowerCase();

  if (categoryText.includes('employee') || categoryText.includes('員工')) {
    const custDisabled = await customerSelect.evaluate((el) => {
      return el.classList.contains('ant-select-disabled') || !!el.querySelector('[disabled]');
    });
    expect(custDisabled, 'Employee 時客戶應不可維護').toBeTruthy();
  }

  await selectNzOption(page, tRegex('payee-type'), tRegex('vendor'));
  await expect(payeeSelect.locator('.ant-select-selection-item')).toContainText(tRegex('vendor'));
});

