import { test } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 主檔輕量開啟編輯並取消, type MasterPageKey } from '../../../steps/ar/master';

const masters: { title: string; key: MasterPageKey }[] = [
  { title: 'payment item', key: 'paymentItem' },
  { title: 'payment account', key: 'account' },
  { title: 'mobile barcode', key: 'barcode' },
  { title: 'customer code', key: 'customer' },
];

for (const m of masters) {
  test(`[MST-02] @ar @master master light CRUD: ${m.title}`, async ({ page }) => {
    test.setTimeout(120_000);
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 主檔輕量開啟編輯並取消(page, m.key);
  });
}
