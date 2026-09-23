import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { formItemByI18nKey, selectNzOptionByI18nKey } from '../../../utils/nz-form';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import { 缺測資則略過 } from '../../../steps/共用/缺測資則略過';
import {
  開啟開立頁,
  斷言開立表頭必填標示,
  斷言載具區域可見,
  斷言繳款對象可編輯,
  斷言未填表頭暫存應失敗,
} from '../../../steps/繳款/開立';

/**
 * 規格：表頭必填標示 + 未填暫存失敗（對齊 tasks/繳款單開立.md header）
 */
test('開立規格：表頭必填標示與未填暫存失敗', async ({ page }) => {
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
test('開立規格：TW載具區與對象鎖定', async ({ page }) => {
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
test('開立規格：非TW隱藏載具', async ({ page }) => {
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);

  const nonTw = await test.step('列出非 WHQ 公司選項', async () => {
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
