import { test } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 主檔煙霧查詢, type MasterPageKey } from '../../../steps/ar/master';

const masters: { title: string; key: MasterPageKey }[] = [
  { title: 'mobile barcode', key: 'barcode' },
  { title: 'payment account', key: 'account' },
  { title: 'payment item', key: 'paymentItem' },
  { title: 'customer code', key: 'customer' },
];

for (const m of masters) {
  test(`[MST-01] @ar @master master smoke: ${m.title}`, async ({ page }) => {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 主檔煙霧查詢(page, m.key);
  });
}
