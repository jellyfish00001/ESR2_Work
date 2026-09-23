import { Page, expect, test } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';

/**
 * 在開立詳情頁填寫簽核意見
 */
export async function 填寫簽核意見(page: Page, comment: string): Promise<void> {
  await test.step('填寫簽核意見', async () => {
    const input = page.locator('app-ar-payment-sign-off input[formcontrolname="comment"]');
    await expect(input).toBeVisible({ timeout: 30_000 });
    await input.fill(comment);
  });
}

/**
 * 點同意並等待成功
 */
export async function 同意簽核(page: Page): Promise<void> {
  await test.step('同意簽核', async () => {
    const btn = page.locator('app-ar-payment-sign-off').getByRole('button', { name: tRegex('approve') });
    await expect(btn).toBeVisible({ timeout: 30_000 });
    await btn.click();
    await expect(page.getByText(tRegex('operate-successfully'))).toBeVisible({ timeout: 30_000 });
  });
}

/**
 * 點駁回並確認 popconfirm
 */
export async function 駁回簽核(page: Page): Promise<void> {
  await test.step('駁回簽核', async () => {
    const host = page.locator('app-ar-payment-sign-off');
    const btn = host.getByRole('button', { name: tRegex('audit.reject') });
    await expect(btn).toBeVisible({ timeout: 30_000 });
    await btn.click();
    await confirmPopconfirm(page);
    await expect(page.getByText(tRegex('operate-successfully'))).toBeVisible({ timeout: 30_000 });
  });
}

/**
 * 點返回並確認 popconfirm
 */
export async function 返回簽核(page: Page): Promise<void> {
  await test.step('返回簽核', async () => {
    const host = page.locator('app-ar-payment-sign-off');
    const btn = host.getByRole('button', { name: tRegex('return') });
    await expect(btn).toBeVisible({ timeout: 30_000 });
    await btn.click();
    await confirmPopconfirm(page);
    await expect(page.getByText(tRegex('operate-successfully'))).toBeVisible({ timeout: 30_000 });
  });
}

/**
 * 確認 ng-zorro popconfirm（可能掛在 overlay，不一定帶 :visible class）
 */
async function confirmPopconfirm(page: Page): Promise<void> {
  const pop = page.locator('.cdk-overlay-container .ant-popconfirm, .cdk-overlay-container .ant-popover').last();
  await expect(pop).toBeVisible({ timeout: 10_000 });
  const ok = pop.getByRole('button', { name: tRegex('confirm') });
  if (await ok.count()) {
    await ok.click();
    return;
  }
  await pop.locator('button.ant-btn-primary, button.ant-btn-dangerous').last().click();
}

/**
 * 斷言開立頁可見簽核同意鈕（目前帳號為待簽人）
 */
export async function 斷言可見簽核動作鈕(page: Page): Promise<void> {
  await test.step('斷言可見簽核動作鈕', async () => {
    const host = page.locator('app-ar-payment-sign-off');
    await expect(host).toBeVisible({ timeout: 30_000 });
    await expect(host.getByRole('button', { name: tRegex('approve') })).toBeVisible({ timeout: 30_000 });
  });
}
