/** 原中文檔名：送出開立 — 送出開立 */
import { Page, test, expect } from '@playwright/test';
import { 讀取單據待簽核人 } from '../approval/read-pending-approvers';
import { formItemByI18nKey } from '../../../utils/nz-form';

/**
 * 點確認送出；成功 modal 會顯示 Request NO
 * 送出後一併讀簽核清單，確認 Stage1 已寫入指派人
 */
export async function 送出開立(page: Page): Promise<string> {
  return await test.step('submit issue', async () => {
    await assertHeaderSelected(page);

    const submitResponsePromise = page.waitForResponse(
      (res) => /ArPaymentSlip\/submit/i.test(res.url()) && res.request().method() !== 'OPTIONS',
      { timeout: 60_000 },
    );

    await page.getByRole('button', { name: '確認送出' }).click({ timeout: 15_000 });

    const toastLocator = page
      .locator('.ant-message-error, .ant-message-warning, .ant-notification-notice')
      .first();
    const responseResult = submitResponsePromise
      .then((res) => ({ res, toast: '' }))
      .catch(() => null);
    const toastResult = toastLocator
      .waitFor({ state: 'visible', timeout: 60_000 })
      .then(async () => {
        const toast = await toastLocator.innerText({ timeout: 3_000 }).catch(() => '');
        return { res: null, toast };
      })
      .catch(() => null);
    const raced = await Promise.race([responseResult, toastResult]);
    const submitRes = raced?.res ?? null;
    if (!submitRes) {
      const toast = raced?.toast || '';
      const headDump = await dumpHeadForm(page);
      throw new Error(
        `送出未發出／未完成 ArPaymentSlip/submit。toast=${toast || '(無)'} head=${headDump}`,
      );
    }

    const status = submitRes.status();
    const body = await submitRes.json().catch(() => null);
    if (status >= 400 || body?.status !== 1) {
      const toast = await page
        .locator('.ant-message-error, .ant-notification-notice-error')
        .first()
        .innerText({ timeout: 3_000 })
        .catch(() => '');
      throw new Error(
        `送出失敗 HTTP ${status} apiStatus=${body?.status} message=${body?.message || toast || '(無)'}`,
      );
    }

    const modal = page
      .locator('.ant-modal-confirm, .ant-modal-wrap:visible .ant-modal')
      .filter({ hasText: /Request NO|成功|submit/i })
      .first();
    await expect(modal).toBeVisible({ timeout: 30_000 });

    const bodyText = await modal.innerText();
    const match =
      bodyText.match(/Request NO:\s*([A-Za-z0-9_-]+)/i) || bodyText.match(/([A-Z]{2,}\d{6,})/);
    const rno = match?.[1] || String(body?.message || '');
    expect(rno, '送出成功應回傳單號').toBeTruthy();

    const ok = modal.getByRole('button').first();
    if (await ok.count()) {
      await ok.click();
    }

    const assignee = await 讀取單據待簽核人(page, rno).catch(() => null);
    if (assignee?.emplid) {
      console.log(
        `[送出開立] rno=${rno} 待簽核人=${assignee.name}（${assignee.emplid}）步驟=${assignee.stepname}`,
      );
    } else {
      console.warn(`[送出開立] rno=${rno} 簽核清單尚無 pending 指派人（Stage1 可能未寫入關卡）`);
    }

    return rno;
  });
}

/**
 * 送出前確認必填下拉已有選取值（避免 headForm.invalid 只跳 toast）
 */
async function assertHeaderSelected(page: Page): Promise<void> {
  const keys = ['company', 'payment-method', 'payment-type', 'payment-item'];
  for (const key of keys) {
    const item = formItemByI18nKey(page, key);
    const selected = item.locator('.ant-select-selection-item').first();
    const visible = await selected.isVisible().catch(() => false);
    const text = visible ? (await selected.innerText()).trim() : '';
    if (!text) {
      // payment-item 標籤備援
      if (key === 'payment-item') {
        const alt = formItemByI18nKey(page, 'payment-subject')
          .locator('.ant-select-selection-item')
          .first();
        const altText = (await alt.innerText().catch(() => '')).trim();
        if (altText) {
          continue;
        }
      }
      const dump = await dumpHeadForm(page);
      throw new Error(`DATA_NOT_AVAILABLE：表頭「${key}」未選取。head=${dump}`);
    }
  }
}

/**
 * 從畫面選取項粗略還原表頭（除錯用）
 */
async function dumpHeadForm(page: Page): Promise<string> {
  const keys = [
    'company',
    'payment-method',
    'payment-type',
    'payment-item',
    'payment-subject',
    'payee-type',
    'customer-code',
    'ar-payment-submitted.check-status',
  ];
  const parts: string[] = [];
  for (const key of keys) {
    const text = await formItemByI18nKey(page, key)
      .locator('.ant-select-selection-item')
      .first()
      .innerText({ timeout: 3_000 })
      .catch(() => '');
    if (text.trim()) {
      parts.push(`${key}=${text.trim()}`);
    }
  }
  return parts.join('; ') || '(empty)';
}
