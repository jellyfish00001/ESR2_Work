import { test } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import { 主檔煙霧查詢, type MasterPageKey } from '../../../steps/繳款/主檔';

const masters: { title: string; key: MasterPageKey }[] = [
  { title: '手機條碼主檔', key: 'barcode' },
  { title: '繳款會科維護', key: 'account' },
  { title: '繳款事項維護', key: 'paymentItem' },
  { title: '客戶代碼主檔', key: 'customer' },
];

for (const m of masters) {
  test(`主檔煙霧：${m.title}`, async ({ page }) => {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 主檔煙霧查詢(page, m.key);
  });
}
