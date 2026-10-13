import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/common/switch-user';
import {
  從Ledger認領單號,
  釋放Ledger單號認領,
} from '../../../steps/common/ledger';
import { 若無單號則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟繳款列表頁, 列表依單號查詢並點進開立 } from '../../../steps/ar/query';

/**
 * 半套：待簽核入賬列表＋點詳情（需 Post Review 測資；不含同意／駁回断言為主）
 */
test('[CRY-80] @ar @partial pending carry list and detail', async ({ page }) => {
  const entry = 從Ledger認領單號({
    expectedStatus: 'post_review',
    claimBy: '半套-待簽核入賬',
  });
  若無單號則略過(entry, 'DATA_NOT_AVAILABLE：無 Post Review 測資');

  try {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 列表依單號查詢並點進開立(page, 'pendingAccount', entry.rno);
    釋放Ledger單號認領(entry.rno, '待簽核入賬導頁完成');
  } catch (err) {
    釋放Ledger單號認領(entry!.rno, String(err));
    throw err;
  }
});

/**
 * 半套：待簽核 Reverse 列表＋點詳情
 */
test('[CRY-81] @ar @partial pending reverse list and detail', async ({ page }) => {
  const entry = 從Ledger認領單號({
    expectedStatus: 'reverse_review',
    claimBy: '半套-待簽核Reverse',
  });
  若無單號則略過(entry, 'DATA_NOT_AVAILABLE：無 Reverse Review 測資');

  try {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());
    await 列表依單號查詢並點進開立(page, 'pendingReverse', entry.rno);
    釋放Ledger單號認領(entry.rno, '待簽核 Reverse 導頁完成');
  } catch (err) {
    釋放Ledger單號認領(entry!.rno, String(err));
    throw err;
  }
});

/**
 * 半套：僅驗證列表頁可開啟（無測資時仍可確認頁面存在；有列再查）
 */
test('[CRY-80] @ar @partial pending carry page opens', async ({ page }) => {
  await page.goto('/ers/home');
  await 切換用戶(page, getSwitchUserKeyword());
  await 開啟繳款列表頁(page, 'pendingAccount');
  await expect(page.locator('input[formcontrolname="rno"]').first()).toBeVisible();
});
