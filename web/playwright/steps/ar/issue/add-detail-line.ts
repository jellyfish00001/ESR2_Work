/** 原中文檔名：新增一筆明細 — 新增一筆明細 */
import { Page, test, expect } from '@playwright/test';
import { ArPaymentSlipDetailInput } from '../../../utils/env';
import { fillInModalByLabel, selectInModalNzOption } from '../../../utils/nz-form';
import { tRegex } from '../../../utils/i18n';

/**
 * 新增一筆 Unpaid 明細（手 key 金額；不含選已繳款單據）
 * 按鈕／標籤走 i18n key
 */
export async function 新增一筆明細(page: Page, data: ArPaymentSlipDetailInput): Promise<void> {
  await test.step('add one detail line', async () => {
    await page.getByRole('button', { name: tRegex('button.add') }).first().click();

    // ng-zorro modal wrap 有時 :visible 誤判；改以 title 鎖定
    const modal = page
      .locator('.ant-modal-wrap')
      .filter({ has: page.locator('.ant-modal-title', { hasText: tRegex('AddNewCashCarryDetail') }) })
      .locator('.ant-modal')
      .first();
    await expect(modal).toBeVisible({ timeout: 15_000 });

    if (data.currency) {
      await selectInModalNzOption(page, modal, tRegex('currency'), data.currency);
    }

    await fillInModalByLabel(modal, tRegex('payer-name'), data.payerName);
    await fillInModalByLabel(modal, tRegex('amount'), String(data.amount));

    if (data.description) {
      const descItem = modal.locator('nz-form-item').filter({ hasText: tRegex('description') }).first();
      if (await descItem.count()) {
        await descItem.locator('textarea').fill(data.description);
      }
    }

    const editableInputs = modal.locator(
      'nz-form-item input:not([readonly]):not([disabled]):not([type=checkbox]):not([type=date]), nz-form-item textarea:not([readonly]):not([disabled])',
    );
    const inputCount = await editableInputs.count();
    for (let i = 0; i < inputCount; i++) {
      const input = editableInputs.nth(i);
      const name = (await input.getAttribute('formcontrolname')) || '';
      const insideNumberInput = await input.evaluate((element) => !!element.closest('app-number-input'));
      if (insideNumberInput) {
        continue;
      }
      if (
        [
          'amount',
          'payer_name',
          'currency',
          'exchange_rate',
          'amount_lc',
          'amount_before_tax_lc',
          'slip_code',
          'payee_dept',
          'payment_date',
        ].includes(name)
      ) {
        continue;
      }
      const current = await input.inputValue().catch(() => '');
      if (!current) {
        await input.fill(`PW-${name || i}`);
      }
    }

    await modal.locator('.ant-modal-footer button.ant-btn-primary, button.ant-btn-primary').last().click();
    await expect(modal).toBeHidden({ timeout: 15_000 });

    // nz-table 常有隱藏的 measure row，勿用 tbody tr.first()
    await expect(
      page.locator('nz-table tbody tr.ant-table-row').filter({ hasNot: page.locator('[nz-table-measure-row]') }).first(),
    ).toBeVisible({ timeout: 15_000 });
  });
}
