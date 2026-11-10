/** 中文名稱：新增已繳款對帳單明細 — Paid 單於明細視窗依繳款日期查對帳單、勾選後帶入金額與 stmt_id */
import { Locator, Page, test, expect } from '@playwright/test';
import { fillInModalByLabel, selectInModalNzOption } from '../../../utils/nz-form';
import { tRegex } from '../../../utils/i18n';

export interface 已繳款對帳單明細參數 {
  /** 繳款日期 yyyy-MM-dd，需等於對帳單 txn_time 日期 */
  paymentDate: string;
  /** 對帳單列需包含的文字（例 merchantOrderNo／icbcOrderNo 前綴） */
  rowKeyword: string;
  payerName?: string;
  currency?: string;
}

/**
 * 新增一筆 Paid 明細並選已繳款對帳單；回傳是否找到可選列（找不到時已關閉視窗）
 */
export async function 新增已繳款對帳單明細(page: Page, data: 已繳款對帳單明細參數): Promise<boolean> {
  return await test.step(`add paid detail with statement ${data.paymentDate}`, async () => {
    await page.getByRole('button', { name: tRegex('button.add') }).first().click();

    const modal = page
      .locator('.ant-modal-wrap')
      .filter({ has: page.locator('.ant-modal-title', { hasText: tRegex('AddNewCashCarryDetail') }) })
      .locator('.ant-modal')
      .first();
    await expect(modal).toBeVisible({ timeout: 15_000 });

    const dateInput = modal.locator('nz-date-picker input').first();
    await dateInput.click();
    await dateInput.fill(data.paymentDate);
    await dateInput.press('Enter');

    if (data.payerName) {
      await fillInModalByLabel(modal, tRegex('payer-name'), data.payerName);
    }
    if (data.currency) {
      await selectInModalNzOption(page, modal, tRegex('currency'), data.currency);
    }

    await modal.getByRole('button', { name: tRegex('select-paid-documents') }).click();

    const docModal = page
      .locator('.ant-modal-wrap')
      .filter({ has: page.locator('.ant-modal-title', { hasText: tRegex('select-paid-documents') }) })
      .locator('.ant-modal')
      .first();
    const opened = await docModal
      .waitFor({ state: 'visible', timeout: 15_000 })
      .then(() => true)
      .catch(() => false);
    if (!opened) {
      await closeModal(modal);
      return false;
    }

    const row = docModal.locator('tbody tr.ant-table-row').filter({ hasText: data.rowKeyword }).first();
    const hasRow = await row
      .waitFor({ state: 'visible', timeout: 10_000 })
      .then(() => true)
      .catch(() => false);
    if (!hasRow) {
      await closeModal(docModal);
      await closeModal(modal);
      return false;
    }
    await row.locator('label.ant-checkbox-wrapper, input[type=checkbox]').first().click();
    await docModal.locator('.ant-modal-footer button.ant-btn-primary').click();
    await expect(docModal).toBeHidden({ timeout: 15_000 });

    const amount = modal.locator('app-number-input[formcontrolname="amount"] input');
    await expect(amount, '選單後應帶入金額').not.toHaveValue(/^(0|)$/, { timeout: 10_000 });

    await modal.locator('.ant-modal-footer button.ant-btn-primary').last().click();
    await expect(modal).toBeHidden({ timeout: 15_000 });
    await expect(page.locator('nz-table tbody tr.ant-table-row').first()).toBeVisible({ timeout: 15_000 });
    return true;
  });
}

/**
 * 關閉 ng-zorro modal（取消鈕優先，退而按右上 X）
 */
async function closeModal(modal: Locator): Promise<void> {
  const cancel = modal.locator('.ant-modal-footer button:not(.ant-btn-primary)').first();
  if (await cancel.isVisible().catch(() => false)) {
    await cancel.click();
    return;
  }
  await modal.locator('.ant-modal-close').first().click().catch(() => undefined);
}
