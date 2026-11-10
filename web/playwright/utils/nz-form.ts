import { Page, Locator, expect } from '@playwright/test';
import { tRegex } from './i18n';

/**
 * 依表單標籤找到 nz-form-item 內的控制項（可傳字串或 i18n RegExp）
 */
export function formItemByLabel(page: Page, labelText: string | RegExp): Locator {
  return page.locator('nz-form-item').filter({ hasText: labelText }).first();
}

/**
 * 依 i18n key 找表單列（自動匹配各語系文案）
 */
export function formItemByI18nKey(page: Page, i18nKey: string): Locator {
  return formItemByLabel(page, tRegex(i18nKey));
}

/**
 * 開啟 nz-select 並選取選項（依顯示文字；未指定則選第一筆）
 */
export async function selectNzOption(
  page: Page,
  labelText: string | RegExp,
  optionText?: string | RegExp,
): Promise<string> {
  const item = formItemByLabel(page, labelText);
  const select = item.locator('nz-select').first();
  await expect(select).toBeVisible();
  await select.click();

  const dropdown = page.locator('.cdk-overlay-pane:visible').last();
  await expect(dropdown).toBeVisible();

  const emptyHint = dropdown.getByText(/無此資料|无此资料|No data/i);
  const options = dropdown.locator(
    'nz-option-item:not(.ant-select-item-option-disabled), .ant-select-item-option:not(.ant-select-item-option-disabled)',
  );

  try {
    await expect(options.first()).toBeVisible({ timeout: 15_000 });
  } catch {
    const empty = await emptyHint.isVisible().catch(() => false);
    throw new Error(
      empty
        ? `DATA_NOT_AVAILABLE：下拉「${String(labelText)}」無選項（可能未先選公司別／無權限）`
        : `下拉「${String(labelText)}」逾時無可用選項`,
    );
  }

  let chosen: Locator;
  if (optionText) {
    chosen = options.filter({ hasText: optionText }).first();
    await scrollVirtualListUntilVisible(dropdown, chosen);
    const visible = await chosen.isVisible().catch(() => false);
    if (!visible) {
      const labels = (await options.allInnerTexts()).map((label) => label.trim()).filter((label) => label.length > 0);
      throw new Error(`下拉「${String(labelText)}」找不到「${String(optionText)}」。目前選項：${labels.join(' | ')}`);
    }
  } else {
    chosen = options.first();
  }

  const text = (await chosen.innerText()).trim();
  const alreadySelected = await chosen
    .evaluate((el) => el.classList.contains('ant-select-item-option-selected'))
    .catch(() => false);
  if (alreadySelected) {
    await page.keyboard.press('Escape');
    return text;
  }

  await chosen.click({ timeout: 8_000 });
  return text;
}

/**
 * nz-select 選項多時用虛擬捲動，只渲染可視範圍；逐頁捲動直到目標選項出現或到底
 */
async function scrollVirtualListUntilVisible(dropdown: Locator, target: Locator): Promise<void> {
  const viewport = dropdown.locator('cdk-virtual-scroll-viewport').first();
  if (!(await viewport.count())) {
    return;
  }
  for (let i = 0; i < 30; i += 1) {
    if (await target.isVisible().catch(() => false)) {
      return;
    }
    const atEnd = await viewport.evaluate((el) => {
      const before = el.scrollTop;
      el.scrollTop = before + el.clientHeight;
      return el.scrollTop === before;
    });
    await dropdown.page().waitForTimeout(150);
    if (atEnd) {
      return;
    }
  }
}

/**
 * 依 i18n key 選 nz-select
 */
export async function selectNzOptionByI18nKey(
  page: Page,
  i18nKey: string,
  optionText?: string,
): Promise<string> {
  return selectNzOption(page, tRegex(i18nKey), optionText);
}

/**
 * 在指定表單標籤旁填入 input／textarea
 */
export async function fillByLabel(page: Page, labelText: string | RegExp, value: string): Promise<void> {
  const item = formItemByLabel(page, labelText);
  const control = item.locator('input:not([type=checkbox]), textarea').first();
  await expect(control).toBeVisible();
  await control.fill(value);
}

/**
 * 在 modal 內依標籤填值
 */
export async function fillInModalByLabel(
  modal: Locator,
  labelText: string | RegExp,
  value: string,
): Promise<void> {
  const item = modal.locator('nz-form-item').filter({ hasText: labelText }).first();
  const control = item.locator('input:not([type=checkbox]), textarea').first();
  await expect(control).toBeVisible();
  await control.fill(value);
}

/**
 * modal 內選 nz-select
 */
export async function selectInModalNzOption(
  page: Page,
  modal: Locator,
  labelText: string | RegExp,
  optionText?: string,
): Promise<string> {
  const item = modal.locator('nz-form-item').filter({ hasText: labelText }).first();
  const select = item.locator('nz-select').first();
  await expect(select).toBeVisible();
  await select.click();

  const dropdown = page.locator('.cdk-overlay-pane:visible').last();
  const options = dropdown.locator('nz-option-item:not(.ant-select-item-option-disabled)');
  await expect(options.first()).toBeVisible({ timeout: 15_000 });

  let chosen: Locator;
  if (optionText) {
    chosen = options.filter({ hasText: optionText }).first();
    await scrollVirtualListUntilVisible(dropdown, chosen);
    await expect(chosen).toBeVisible({ timeout: 10_000 });
  } else {
    chosen = options.first();
  }

  const text = (await chosen.innerText()).trim();
  await chosen.click();
  return text;
}
