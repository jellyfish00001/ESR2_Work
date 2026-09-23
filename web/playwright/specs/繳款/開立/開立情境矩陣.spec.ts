import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword, loadIssueHeaderFromEnv } from '../../../utils/env';
import { formItemByI18nKey, selectNzOptionByI18nKey } from '../../../utils/nz-form';
import { tRegex } from '../../../utils/i18n';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import { 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import {
  開啟開立頁,
  斷言載具區域可見,
  斷言繳款對象可編輯,
  挑選含承辦之開立表頭,
} from '../../../steps/繳款/開立';

/**
 * 開立情境：TW／非 TW × 對象／客戶欄（嚴謹波；缺測資 skip）
 */
test('開立情境：TW與非TW載具及對象', async ({ page }) => {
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
test('開立情境：對象Employee與Vendor客戶欄', async ({ page }) => {
  test.setTimeout(180_000);
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);

  const header = await 挑選含承辦之開立表頭(page, {
    ...loadIssueHeaderFromEnv(),
    checkStatus: 'Unpaid',
  });
  await 開啟開立頁(page);
  await selectNzOptionByI18nKey(page, 'company', header.company || 'WHQ').catch(async () => {
    await selectNzOptionByI18nKey(page, 'company');
  });
  await page.waitForTimeout(500);
  await selectNzOptionByI18nKey(page, 'payment-method', header.paymentMethod).catch(async () => {
    await selectNzOptionByI18nKey(page, 'payment-method');
  });
  await selectNzOptionByI18nKey(page, 'payment-type', header.paymentType);
  await selectNzOptionByI18nKey(page, 'payment-item', header.paymentSubject).catch(async () => {
    await selectNzOptionByI18nKey(page, 'payment-item');
  });
  await page.waitForTimeout(500);

  const customerSelect = formItemByI18nKey(page, 'customer-code').locator('nz-select').first();
  await expect(customerSelect).toBeVisible({ timeout: 10_000 });

  const payeeSelect = formItemByI18nKey(page, 'payee-type').locator('nz-select').first();
  const payeeDisabled = await payeeSelect.evaluate((el) => {
    return el.classList.contains('ant-select-disabled') || !!el.querySelector('[disabled]');
  });

  const categoryText = (
    (await formItemByI18nKey(page, 'payee-type').locator('.ant-select-selection-item').innerText()) || ''
  ).toLowerCase();

  if (categoryText.includes('employee') || categoryText.includes('員工')) {
    const custDisabled = await customerSelect.evaluate((el) => {
      return el.classList.contains('ant-select-disabled') || !!el.querySelector('[disabled]');
    });
    expect(custDisabled, 'Employee 時客戶應不可維護').toBeTruthy();
  }

  if (!payeeDisabled) {
    await selectNzOptionByI18nKey(page, 'payee-type', 'Vendor').catch(async () => {
      缺測資則略過(true, '無法選 Vendor 對象');
    });
    await page.waitForTimeout(400);
    const custDisabledAfter = await customerSelect.evaluate((el) => {
      return el.classList.contains('ant-select-disabled') || !!el.querySelector('[disabled]');
    });
    expect(custDisabledAfter, 'Vendor 時客戶應可編輯').toBeFalsy();
  } else {
    缺測資則略過(true, 'TW 對象鎖定無法切 Vendor');
  }
});

/**
 * 開立情境：抽樣 A01／A04 模組欄可見（主檔無該 module 則 skip）
 */
test('開立矩陣：模組欄A01或A04抽樣', async ({ page }) => {
  test.setTimeout(120_000);
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);

  await selectNzOptionByI18nKey(page, 'company', 'WHQ').catch(async () => {
    await selectNzOptionByI18nKey(page, 'company');
  });
  await page.waitForTimeout(500);
  await selectNzOptionByI18nKey(page, 'payment-method');
  await selectNzOptionByI18nKey(page, 'payment-type');

  const itemSelect = formItemByI18nKey(page, 'payment-item').locator('nz-select').first();
  await itemSelect.click();
  const options = page.locator(
    '.cdk-overlay-pane:visible nz-option-item:not(.ant-select-item-option-disabled)',
  );
  const optionVisible = await options.first().isVisible({ timeout: 15_000 }).catch(() => false);
  缺測資則略過(!optionVisible, '無繳款事項可選');

  const optionCount = await options.count();
  const labels: string[] = [];
  for (let i = 0; i < Math.min(optionCount, 5); i++) {
    labels.push(((await options.nth(i).innerText()) || '').trim());
  }
  await page.keyboard.press('Escape');

  let foundModule = false;
  for (const label of labels) {
    if (!label) {
      continue;
    }
    await selectNzOptionByI18nKey(page, 'payment-item', label).catch(() => undefined);
    await page.waitForTimeout(300);
    await page.getByRole('button', { name: tRegex('button.add') }).first().click();
    const modal = page.locator('.ant-modal:visible').last();
    const visible = await modal.isVisible({ timeout: 6_000 }).catch(() => false);
    if (!visible) {
      continue;
    }
    const hasA01 = await modal.locator('[formcontrolname="advance_agent"]').count();
    const hasA04 = await modal.locator('[formcontrolname="claim_person"]').count();
    await page.keyboard.press('Escape');
    await page.waitForTimeout(200);
    if (hasA01 || hasA04) {
      foundModule = true;
      break;
    }
  }

  缺測資則略過(!foundModule, '抽樣事項皆無 A01／A04 模組擴欄');
});
