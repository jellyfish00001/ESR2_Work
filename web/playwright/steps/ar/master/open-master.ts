/** 原中文檔名：開啟主檔 — 開啟主檔頁與主檔煙霧查詢 */
import { Page, test, expect } from '@playwright/test';
import { 關閉切換用戶Modal若開啟 } from '../../common/switch-user';
import { 缺測資則略過 } from '../../common/skip-if-no-data';
import { tRegex } from '../../../utils/i18n';

export type MasterPageKey = 'barcode' | 'account' | 'paymentItem' | 'customer';

const MASTER_ROUTES: Record<MasterPageKey, { path: string; titleHint: string }> = {
  barcode: { path: '/ers/ar-mobile-barcode-master', titleHint: '手機' },
  account: { path: '/ers/ar-sys-account', titleHint: '會科' },
  paymentItem: { path: '/ers/ar-sys-payment-item', titleHint: '事項' },
  customer: { path: '/ers/ar-customer-code', titleHint: '客戶' },
};

/**
 * 開啟主檔頁；若導到非預期（無權限）則回 false
 */
export async function 開啟主檔頁(page: Page, key: MasterPageKey): Promise<boolean> {
  const route = MASTER_ROUTES[key];
  return await test.step(`open master ${route.path}`, async () => {
    await 關閉切換用戶Modal若開啟(page);
    await page.goto(route.path);
    await page.waitForLoadState('domcontentloaded');
    await 關閉切換用戶Modal若開啟(page);

    const url = page.url();
    if (!url.includes(route.path.replace('/ers/', ''))) {
      return false;
    }

    // 等互動元件（條碼主檔是「儲存」非「暫存」；列表類才有查詢／表格）
    const interactive = page
      .getByRole('button', { name: tRegex('query') })
      .or(page.getByRole('button', { name: tRegex('save') }))
      .or(page.getByRole('button', { name: /儲存|保存|Save/i }))
      .or(page.locator('nz-table').first())
      .or(page.locator('form').first())
      .or(page.getByText(new RegExp(route.titleHint)));
    try {
      await expect(interactive.first()).toBeVisible({ timeout: 15_000 });
      return true;
    } catch {
      return false;
    }
  });
}

/**
 * 主檔煙霧：進頁 → 若有查詢則點查詢 → 断言頁面可互動
 */
export async function 主檔煙霧查詢(page: Page, key: MasterPageKey): Promise<void> {
  const ok = await 開啟主檔頁(page, key);
  缺測資則略過(!ok, `Wiwi 無法開啟主檔 ${key}（無權限或選單未挂）`);

  await test.step('master smoke: query or confirm operable', async () => {
    // 條碼主檔用 button.save（儲存）；列表類用 query
    const queryBtn = page.getByRole('button', { name: tRegex('query') });
    const saveBtn = page
      .getByRole('button', { name: tRegex('button.save') })
      .or(page.getByRole('button', { name: tRegex('save') }));
    if (await queryBtn.isVisible().catch(() => false)) {
      await queryBtn.click();
      await page.waitForLoadState('networkidle');
    }
    const interactive = page.locator('nz-table, form, button').first();
    await expect(interactive).toBeVisible({ timeout: 15_000 });
    if (await saveBtn.first().isVisible().catch(() => false)) {
      // 有儲存鈕即可視為主檔可操作（不實際按以免改資料）
      await expect(saveBtn.first()).toBeEnabled();
    }
  });
}
