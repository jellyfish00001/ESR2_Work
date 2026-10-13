import { test } from '@playwright/test';
import { getSwitchUserKeyword, loadIssueHeaderFromEnv } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟主檔頁, 客戶代碼主檔欄位檢查 } from '../../../steps/ar/master';
import { 開啟開立頁, 填寫開立表頭, 開立客戶代碼關鍵字搜尋 } from '../../../steps/ar/issue';

/**
 * 10/6 Word 變更：客戶代碼主檔加公司別＋兩欄；開立客戶代碼改後端搜尋（排除凍結客戶）
 */
const customerKeyword = process.env.ERS_CUSTOMER_KEYWORD || '0000207685';

test('[MST-03] @ar @master @customer customer code master: company filter and columns', async ({ page }) => {
  await page.goto('/ers/home');
  await 切換用戶(page, getSwitchUserKeyword());
  const ok = await 開啟主檔頁(page, 'customer');
  缺測資則略過(!ok, '無法開啟客戶代碼主檔（無權限或選單未掛）');
  await 客戶代碼主檔欄位檢查(page);
});

test('[MST-04] @ar @issue @customer issue customer code: server search by keyword', async ({ page }) => {
  await 開啟開立頁(page);
  await 填寫開立表頭(page, loadIssueHeaderFromEnv());
  await 開立客戶代碼關鍵字搜尋(page, customerKeyword);
});
