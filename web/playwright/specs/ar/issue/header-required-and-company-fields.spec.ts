import { test, expect } from '@playwright/test';
import {
  getSwitchUserKeyword,
  loadIssueDetailFromEnv,
  loadIssueHeaderFromEnv,
} from '../../../utils/env';
import { formItemByI18nKey, selectNzOptionByI18nKey } from '../../../utils/nz-form';
import { recordRno, nextStageForStatus } from '../../../utils/rno-ledger';
import { tRegex } from '../../../utils/i18n';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import {
  開啟開立頁,
  填寫開立表頭,
  新增一筆明細,
  斷言開立表頭必填標示,
  斷言載具區域可見,
  斷言繳款對象可編輯,
  斷言未填表頭暫存應失敗,
} from '../../../steps/ar/issue';

/**
 * 規格：表頭必填標示 + 未填暫存失敗（對齊 tasks/繳款單開立.md header）
 */
test('[ISS-06] @ar @issue spec: header required marks and empty save fails', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);
  await 斷言開立表頭必填標示(page);
  await 斷言未填表頭暫存應失敗(page);
});

/**
 * 規格：TW（WHQ）顯示載具區且繳款對象不可編輯
 */
test('[ISS-01] @ar @issue spec: TW carrier and target locked', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);
  await selectNzOptionByI18nKey(page, 'company', 'WHQ');
  await page.waitForTimeout(800);
  await 斷言載具區域可見(page, true);
  await 斷言繳款對象可編輯(page, false);
});

/**
 * 規格：非 TW 公司隱藏載具且繳款對象可編輯（無非 TW 選項則 skip）
 */
test('[ISS-02] @ar @issue spec: non-TW hides carrier', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);

  const nonTw = await test.step('list non-WHQ company options', async () => {
    const select = formItemByI18nKey(page, 'company').locator('nz-select').first();
    await select.click();
    const options = page.locator(
      '.cdk-overlay-pane:visible nz-option-item:not(.ant-select-item-option-disabled)',
    );
    await expect(options.first()).toBeVisible({ timeout: 10_000 });
    const count = await options.count();
    const candidates: string[] = [];
    for (let i = 0; i < count; i++) {
      const text = ((await options.nth(i).innerText()) || '').trim();
      if (text && !/^WHQ\b/i.test(text)) {
        candidates.push(text);
      }
    }
    await page.keyboard.press('Escape');
    return candidates;
  });

  缺測資則略過(
    nonTw.length === 0,
    'DATA_NOT_AVAILABLE：下拉僅有 TW／WHQ，無法驗證非 TW 隱藏載具',
  );

  let foundNonTwHide = false;
  for (const company of nonTw.slice(0, 8)) {
    await selectNzOptionByI18nKey(page, 'company', company);
    await page.waitForTimeout(800);
    const areaVisible = await page.locator('.barcodeArea').isVisible().catch(() => false);
    if (!areaVisible) {
      foundNonTwHide = true;
      await 斷言載具區域可見(page, false);
      await 斷言繳款對象可編輯(page, true);
      break;
    }
  }

  缺測資則略過(
    !foundNonTwHide,
    'DATA_NOT_AVAILABLE：可選公司皆顯示載具區（可能皆為 TW area）',
  );
});

test(
  '[ISS-05] TW mobile barcode blocks draft save',
  { tag: ['@ar', '@issue'] },
  async ({ page }) => {
    test.fail(true, 'KG-04: TW 手機條碼為必填，清空後暫存應被阻擋');
    const persona = getSwitchUserKeyword();
    const header = { ...loadIssueHeaderFromEnv(), company: 'WHQ', checkStatus: 'Unpaid' };

    await page.goto('/ers/home');
    await 切換用戶(page, persona);
    await 開啟開立頁(page);
    await 填寫開立表頭(page, header);

    const barcode = formItemByI18nKey(page, 'ar-mobile-barcode.mobile-barcode').locator('nz-select').first();
    await barcode.hover();
    const clearButton = barcode.locator('.ant-select-clear');
    if (await clearButton.isVisible().catch(() => false)) {
      await clearButton.click();
    } else if (await barcode.locator('.ant-select-selection-item').count()) {
      await barcode.click();
      await page.keyboard.press('Backspace');
    }
    await expect(barcode.locator('.ant-select-selection-item')).toHaveCount(0);
    await 新增一筆明細(page, loadIssueDetailFromEnv());

    const responsePromise = page
      .waitForResponse(
        (response) => /ArPaymentSlip\/save/i.test(response.url()) && response.request().method() !== 'OPTIONS',
        { timeout: 10_000 },
      )
      .catch(() => null);
    await page.getByRole('button', { name: tRegex('save') }).click();
    const response = await responsePromise;
    let saveBlocked = false;
    if (response) {
      const body = await response.json().catch(() => null);
      saveBlocked = body?.status !== 1;
      if (!saveBlocked && body?.message) {
        recordRno({
          rno: String(body.message),
          source: 'ISS-05 手機條碼缺漏測試',
          expectedStatus: 'temporary',
          nextStage: nextStageForStatus('temporary'),
          persona,
          company: 'WHQ',
          checkStatus: 'Unpaid',
          notes: 'KG-04 unexpected save with empty mobile barcode',
        });
      }
    } else {
      saveBlocked = await page
        .locator('.ant-message-error, .ant-notification-notice-error')
        .first()
        .isVisible()
        .catch(() => false);
    }
    expect(saveBlocked, '手機條碼空白應阻擋暫存').toBeTruthy();
  },
);
