/** 原中文檔名：斷言送出無明細應阻擋 — 斷言送出無明細應阻擋 */
import { Page, test, expect } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';

/**
 * 表頭已齊但尚無明細時，送出鈕應 disabled（footer [disabled]="!hasDetails"）
 */
export async function 斷言送出無明細應阻擋(page: Page): Promise<void> {
  await test.step('assert submit without detail blocked', async () => {
    const submit = page.getByRole('button', { name: tRegex('submit') }).first();
    await expect(submit).toBeVisible({ timeout: 10_000 });
    await expect(submit, '無明細時送出應 disabled').toBeDisabled();
  });
}
