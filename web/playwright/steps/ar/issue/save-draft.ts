/** 原中文檔名：暫存開立 — 暫存開立 */
import { Page, test, expect } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';

/**
 * 點暫存並等待 save API 成功；優先回傳 API message（單號）
 * 按鈕文案走 i18n key `save`
 */
export async function 暫存開立(page: Page): Promise<string | null> {
  return await test.step('save issue draft', async () => {
    const saveResponsePromise = page.waitForResponse(
      (res) => /ArPaymentSlip\/save/i.test(res.url()) && res.request().method() !== 'OPTIONS',
      { timeout: 30_000 },
    );

    await page.getByRole('button', { name: tRegex('save') }).click();

    const saveResponse = await saveResponsePromise;
    expect(saveResponse.ok()).toBeTruthy();

    let rno: string | null = null;
    let apiOk = false;
    let apiMessage = '';
    try {
      const body = await saveResponse.json();
      apiMessage = body?.message != null ? String(body.message) : JSON.stringify(body);
      if (body?.status === 1) {
        apiOk = true;
        if (body?.message) {
          rno = String(body.message).trim();
        }
      }
    } catch {
      // 非 JSON 時改從畫面擷取
    }

    const success = page.locator('.ant-message-success, .ant-notification-notice-success').first();
    const toastVisible = await success.isVisible({ timeout: 5_000 }).catch(() => false);
    if (!apiOk) {
      const errToast = page.locator('.ant-message-error, .ant-notification-notice-error').first();
      const errText = (await errToast.textContent().catch(() => '')) || apiMessage || 'save failed';
      throw new Error(`暫存失敗：${errText}`);
    }
    if (!toastVisible && !rno) {
      await page.waitForTimeout(500);
    }

    if (!rno) {
      await page.waitForTimeout(800);
      const rnoInput = page.locator('input[formcontrolname="rno"]');
      if (await rnoInput.count()) {
        const value = (await rnoInput.inputValue()).trim();
        rno = value || null;
      }
    }

    return rno;
  });
}
