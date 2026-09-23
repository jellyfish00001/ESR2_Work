import { test } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import { 主檔輕量開啟編輯並取消, type MasterPageKey } from '../../../steps/繳款/主檔';

const masters: { title: string; key: MasterPageKey }[] = [
  { title: '繳款事項', key: 'paymentItem' },
  { title: '繳款會科', key: 'account' },
  { title: '手機條碼', key: 'barcode' },
  { title: '客戶代碼', key: 'customer' },
];

for (const m of masters) {
  test(`主檔輕量CRUD：${m.title}`, async ({ page }) => {
    test.setTimeout(120_000);
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 主檔輕量開啟編輯並取消(page, m.key);
  });
}
