/** 原中文檔名：查詢條件 — 查詢條件：查詢、重設、單號優先 */
import { Page, test, expect } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';
import { 關閉切換用戶Modal若開啟 } from '../../common/switch-user';

/**
 * 點查詢條件重設（reset-query-params）
 */
export async function 點查詢重設(page: Page): Promise<void> {
  await test.step('click query reset', async () => {
    const btn = page.locator('button').filter({ hasText: tRegex('reset-query-params') }).first();
    await expect(btn).toBeVisible({ timeout: 15_000 });
    await btn.click({ force: true });
    await page.waitForLoadState('networkidle');
    await page.waitForTimeout(500);
  });
}

/**
 * 點查詢
 */
export async function 點查詢(page: Page): Promise<void> {
  await test.step('click query', async () => {
    await page.getByRole('button', { name: tRegex('query') }).click();
    await page.waitForLoadState('networkidle');
  });
}

/**
 * 點查詢並等到列表出現該單號列
 * 進頁初始查詢未回時按鈕為 nzLoading 會吞點擊，晚回的初始回應也可能蓋掉單號查詢結果，故整段重試
 */
export async function 點查詢並等待單號列(page: Page, rno: string, timeout = 45_000): Promise<void> {
  await test.step(`click query and wait row ${rno}`, async () => {
    const queryButton = page.getByRole('button', { name: tRegex('query') }).first();
    const row = page.locator('nz-table tbody tr').filter({ hasText: rno }).first();
    await expect(async () => {
      await expect(queryButton).not.toHaveClass(/ant-btn-loading/, { timeout: 10_000 });
      const response = page.waitForResponse(
        (res) => res.request().method() === 'POST' && (res.request().postData() ?? '').includes(rno),
        { timeout: 10_000 },
      );
      await queryButton.click();
      await response;
      await expect(row).toBeVisible({ timeout: 5_000 });
    }).toPass({ timeout });
  });
}

/**
 * 開啟已簽核表單查詢頁
 */
export async function 開啟已簽核頁(page: Page): Promise<void> {
  await test.step('open approved page', async () => {
    await 關閉切換用戶Modal若開啟(page);
    await page.goto('/ers/ar-payment-report-approved');
    await page.waitForLoadState('domcontentloaded');
    await 關閉切換用戶Modal若開啟(page);
    await expect(page.locator('input[formcontrolname="rno"]').first()).toBeVisible({
      timeout: 30_000,
    });
  });
}

/**
 * 已申請：填單號觸發優先規則；非管理保留申請人、管理可清空
 */
export async function 已申請斷言單號優先(page: Page, rno: string): Promise<void> {
  await test.step('submitted assert rno priority', async () => {
    const applicant = page.locator('input[formcontrolname="applicantEmplid"]').first();
    const beforeApplicant = await applicant.inputValue();
    expect(beforeApplicant.length, '申請人預設應有值').toBeGreaterThan(0);
    const locked = await applicant.isDisabled();

    const rnoInput = page.locator('input[formcontrolname="rno"]').first();
    await rnoInput.fill(rno);
    await expect(rnoInput).toHaveValue(rno);

    if (locked) {
      expect(await applicant.inputValue(), '非管理角色申請人應保留').toBe(beforeApplicant);
    } else {
      // 管理角色單號優先可清申請人
      await expect(rnoInput).toHaveValue(rno);
    }
  });
}

/**
 * 已簽核：填單號後非管理不清空簽核人；管理角色僅斷言單號已填
 */
export async function 已簽核斷言單號優先保留簽核人(page: Page, rno: string): Promise<void> {
  await test.step('approved assert rno priority keeps approver', async () => {
    const approver = page.locator('input[formcontrolname="approverEmplid"]').first();
    await expect(approver).toBeVisible();
    const before = await approver.inputValue();
    expect(before.length, '簽核人預設應有值').toBeGreaterThan(0);
    const locked = await approver.isDisabled();

    await page.locator('input[formcontrolname="rno"]').first().fill(rno);
    await page.waitForTimeout(400);

    if (locked) {
      expect(await approver.inputValue(), '非管理單號優先不清空簽核人').toBe(before);
    } else {
      await expect(page.locator('input[formcontrolname="rno"]').first()).toHaveValue(rno);
    }
  });
}
