/** 原中文檔名：簽核動作 — 簽核動作：填意見、同意、駁回、返回 */
import { Page, expect, test } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';

/**
 * 在開立詳情頁填寫簽核意見
 */
export async function 填寫簽核意見(page: Page, comment: string): Promise<void> {
  await test.step('fill approval comment', async () => {
    const input = page.locator('app-ar-payment-sign-off input[formcontrolname="comment"]');
    await expect(input).toBeVisible({ timeout: 30_000 });
    await input.fill(comment);
  });
}

/**
 * 點同意並等待成功
 */
export async function 同意簽核(page: Page): Promise<void> {
  await test.step('approve', async () => {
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
  await test.step('reject', async () => {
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
  await test.step('return', async () => {
    const host = page.locator('app-ar-payment-sign-off');
    await expect(host.getByRole('button', { name: tRegex('approve') })).toBeVisible({ timeout: 30_000 });
    const btn = host.getByRole('button', { name: tRegex('return') });
    // 返回鈕本期 UI 隱藏（ar-payment-sign-off showReturnButton=false），視為功能未開放而略過
    test.skip((await btn.count()) === 0, 'FEATURE_HIDDEN：返回鈕本期 UI 隱藏（showReturnButton=false）');
    await expect(btn).toBeVisible({ timeout: 30_000 });
    await btn.click();
    await confirmPopconfirm(page);
    await expect(page.getByText(tRegex('operate-successfully'))).toBeVisible({ timeout: 30_000 });
  });
}

/**
 * 斷言本期 UI 隱藏返回鈕
 */
export async function 斷言返回鈕隱藏(page: Page): Promise<void> {
  await test.step('assert return button is hidden', async () => {
    const host = page.locator('app-ar-payment-sign-off');
    await expect(host).toBeVisible({ timeout: 30_000 });
    await expect(host.getByRole('button', { name: tRegex('return') })).toHaveCount(0);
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
  await test.step('assert approval action buttons visible', async () => {
    const host = page.locator('app-ar-payment-sign-off');
    await expect(host).toBeVisible({ timeout: 30_000 });
    await expect(host.getByRole('button', { name: tRegex('approve') })).toBeVisible({ timeout: 30_000 });
  });
}
