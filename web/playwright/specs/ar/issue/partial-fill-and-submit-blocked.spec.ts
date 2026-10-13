import { test } from '@playwright/test';
import { getSwitchUserKeyword, loadIssueHeaderFromEnv } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/common/switch-user';
import {
  開啟開立頁,
  逐步必填暫存阻擋,
  填寫開立表頭,
  斷言送出無明細應阻擋,
} from '../../../steps/ar/issue';

/**
 * 開立校驗：半填暫存矩陣 + 表頭齊無明細送出擋（嚴謹波；可 grep 開立校驗）
 */
test('[ISS-82] @ar @issue validation: partial save and submit without detail blocked', async ({ page }) => {
  test.setTimeout(180_000);
  const header = loadIssueHeaderFromEnv();
  header.checkStatus = header.checkStatus || 'Unpaid';
  const persona = getSwitchUserKeyword();

  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);
  await 逐步必填暫存阻擋(page, header);
  await 填寫開立表頭(page, header);
  await 斷言送出無明細應阻擋(page);
});
