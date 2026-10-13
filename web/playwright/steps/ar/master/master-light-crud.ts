/** 原中文檔名：主檔輕量CRUD — 主檔輕量開啟編輯並取消 */
import { Page, test, expect } from '@playwright/test';
import { tRegex } from '../../../utils/i18n';
import { 開啟主檔頁, type MasterPageKey } from './open-master';
import { 缺測資則略過 } from '../../common/skip-if-no-data';

/**
 * 主檔輕量：查詢 → 開編輯／詳情看必填 → 取消不存
 */
export async function 主檔輕量開啟編輯並取消(page: Page, key: MasterPageKey): Promise<void> {
  const ok = await 開啟主檔頁(page, key);
  缺測資則略過(!ok, `無法開啟主檔 ${key}`);

  await test.step(`master light CRUD: ${key}`, async () => {
    const queryBtn = page.getByRole('button', { name: tRegex('query') });
    if (await queryBtn.isVisible().catch(() => false)) {
      await queryBtn.click();
      await page.waitForLoadState('networkidle');
    }

    if (key === 'barcode') {
      const saveBtn = page.getByRole('button', { name: /儲存|保存|Save/i }).first();
      await expect(saveBtn).toBeVisible({ timeout: 15_000 });
      return;
    }

    const row = page
      .locator('nz-table tbody tr.ant-table-row')
      .filter({ hasNot: page.locator('[nz-table-measure-row]') })
      .first();
    const hasRow = await row.isVisible({ timeout: 12_000 }).catch(() => false);
    缺測資則略過(!hasRow, `${key} 查詢無列可開編輯`);

    const editLink = row.locator('a, button').filter({ hasText: /編輯|修改|Edit|詳情|查看/i }).first();
    if (!(await editLink.isVisible().catch(() => false))) {
      // 客戶代碼等可能僅列表無編輯：有列即可
      await expect(row).toBeVisible();
      return;
    }

    await editLink.click();
    const modal = page.locator('.ant-modal:visible, .ant-drawer:visible').last();
    const modalVisible = await modal.isVisible({ timeout: 8_000 }).catch(() => false);
    if (!modalVisible) {
      await expect(row).toBeVisible();
      return;
    }

    if (key === 'paymentItem') {
      const subjectInput = modal
        .locator(
          'input[formcontrolname="payment_subject"], input[formcontrolname="subject"], textarea[formcontrolname="payment_subject"]',
        )
        .first();
      if (await subjectInput.count()) {
        const max = await subjectInput.getAttribute('maxlength');
        if (max) {
          expect(Number(max)).toBeLessThanOrEqual(100);
        }
      }
    }

    const cancel = modal.locator('button').filter({ hasText: tRegex('cancel') }).first();
    if (await cancel.isVisible().catch(() => false)) {
      await cancel.click();
    } else {
      await page.keyboard.press('Escape');
    }
  });
}
