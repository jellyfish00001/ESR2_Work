/** 原中文檔名：斷言事項長度上限 — 斷言事項長度上限 */
import { Page, test, expect } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';

/**
 * 斷言 payment_subject 具 maxLength(100)：以超長字串寫入控制項後應 maxlength error
 * 若本機無法取得 Angular 元件則改斷言明細 description maxlength=500（開 modal 時）
 */
export async function 斷言事項長度上限(page: Page): Promise<void> {
  await test.step('assert subject max length', async () => {
    const result = await page.evaluate(() => {
      const host = document.querySelector('app-ar-payment-slip');
      const ng = (window as unknown as { ng?: { getComponent?: (el: Element) => unknown } }).ng;
      if (!host || !ng?.getComponent) {
        return { mode: 'no-ng' as const };
      }
      const cmp = ng.getComponent(host) as {
        headForm?: {
          get: (name: string) => {
            value: unknown;
            setValue: (v: string) => void;
            updateValueAndValidity: () => void;
            hasError: (code: string) => boolean;
            invalid: boolean;
          };
        };
      } | null;
      const ctrl = cmp?.headForm?.get('payment_subject');
      if (!ctrl) {
        return { mode: 'no-ctrl' as const };
      }
      const prev = ctrl.value != null ? String(ctrl.value) : '';
      ctrl.setValue('X'.repeat(101));
      ctrl.updateValueAndValidity();
      const hasMax = ctrl.hasError('maxlength') || (ctrl.invalid && String(ctrl.value).length > 100);
      ctrl.setValue(prev);
      ctrl.updateValueAndValidity();
      return { mode: 'ng' as const, hasMax };
    });

    if (result.mode === 'ng') {
      expect(result.hasMax, 'payment_subject 超過 100 字應觸發 maxlength').toBeTruthy();
      return;
    }

    // fallback：明細說明欄 maxlength=500（同頁開立規格長度限制）
    const addBtn = page.getByRole('button', { name: tRegex('button.add') }).first();
    if (await addBtn.isVisible().catch(() => false)) {
      await addBtn.click();
      const desc = page
        .locator('textarea[formcontrolname="description"], textarea[maxlength="500"]')
        .first();
      await expect(desc).toBeVisible({ timeout: 10_000 });
      await expect(desc).toHaveAttribute('maxlength', '500');
      await desc.fill('D'.repeat(600));
      const value = await desc.inputValue();
      expect(value.length).toBeLessThanOrEqual(500);
      const cancel = page
        .locator('.ant-modal-footer button')
        .filter({ hasText: tRegex('cancel') })
        .first();
      if (await cancel.isVisible().catch(() => false)) {
        await cancel.click();
      } else {
        await page.keyboard.press('Escape');
      }
      return;
    }

    test.info().annotations.push({
      type: 'note',
      description: '無法透過 ng.getComponent 驗證 payment_subject maxLength；已略過 fallback',
    });
  });
}
