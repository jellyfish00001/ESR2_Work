import { test } from '@playwright/test';
import { getSwitchUserKeyword, loadIssueDetailFromEnv, loadIssueHeaderFromEnv } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/共用/切換用戶';
import {
  開啟開立頁,
  填寫開立表頭,
  斷言明細必填確認應失敗,
  新增一筆明細,
} from '../../../steps/繳款/開立';

/**
 * 開立校驗：明細 modal 必填（嚴謹波）
 */
test('開立校驗：明細必填', async ({ page }) => {
  test.setTimeout(180_000);
  const header = loadIssueHeaderFromEnv();
  header.checkStatus = header.checkStatus || 'Unpaid';
  const detail = loadIssueDetailFromEnv();
  const persona = getSwitchUserKeyword();

  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);
  await 斷言明細必填確認應失敗(page);
  await 新增一筆明細(page, detail);
});
