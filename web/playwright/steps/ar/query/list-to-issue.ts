/** 原中文檔名：列表導開立 — 列表依單號查詢並點進開立頁 */
import { Page, test, expect } from '@playwright/test';
import { 關閉切換用戶Modal若開啟 } from '../../common/switch-user';
import { 點查詢並等待單號列 } from './query-filters';

/** 列表頁路由與單號欄位名（多數用 formcontrolname=rno） */
export type ArListRouteKey =
  | 'submitted'
  | 'pending'
  | 'approved'
  | 'accountReport'
  | 'pendingAccount'
  | 'pendingReverse';

const ROUTE_MAP: Record<ArListRouteKey, { path: string; hostHint: string }> = {
  submitted: { path: '/ers/ar-payment-report-submitted', hostHint: 'app-ar-payment-report-submitted' },
  pending: {
    path: '/ers/ar-payment-report-pending-approval',
    hostHint: 'app-ar-payment-report-pending-approval',
  },
  approved: { path: '/ers/ar-payment-report-approved', hostHint: 'app-ar-payment-report-approved' },
  accountReport: { path: '/ers/ar-account-report', hostHint: 'app-ar-account-report' },
  pendingAccount: {
    path: '/ers/ar-finance-pending-account-list',
    hostHint: 'app-ar-finance-pending-account-list',
  },
  pendingReverse: {
    path: '/ers/ar-finance-pending-reverse-list',
    hostHint: 'app-ar-finance-pending-reverse-list',
  },
};

/**
 * 開啟指定繳款列表頁
 */
export async function 開啟繳款列表頁(page: Page, key: ArListRouteKey): Promise<void> {
  const route = ROUTE_MAP[key];
  await test.step(`open list page ${route.path}`, async () => {
    await 關閉切換用戶Modal若開啟(page);
    await page.goto(route.path);
    await page.waitForLoadState('domcontentloaded');
    await 關閉切換用戶Modal若開啟(page);
    const rnoInput = page.locator('input[formcontrolname="rno"]');
    await expect(rnoInput.first()).toBeVisible({ timeout: 30_000 });
  });
}

/**
 * 列表依單號查詢後點單號導開立頁
 * 已申請列表 openDetail 為 window.open，改同頁 data query；其餘同頁 router
 */
export async function 列表依單號查詢並點進開立(
  page: Page,
  key: ArListRouteKey,
  rno: string,
): Promise<void> {
  await 開啟繳款列表頁(page, key);
  await test.step(`list query and click rno ${rno}`, async () => {
    await page.locator('input[formcontrolname="rno"]').first().fill(rno);
    const row = page.locator('nz-table tbody tr').filter({ hasText: rno }).first();
    const found = await 點查詢並等待單號列(page, rno, 20_000).then(() => true, () => false);
    if (!found) {
      throw new Error(
        `DATA_NOT_AVAILABLE：列表 ${key} 查無 ${rno}（待簽核頁需簽核人帳號；可設 ERS_APPROVER_EMPLID）`,
      );
    }

    if (key === 'submitted') {
      const data = JSON.stringify({ rno, preUrl: 'form104' });
      await page.goto(`/ers/ar-payment-slip?data=${encodeURIComponent(data)}`);
    } else {
      await row.locator('a').filter({ hasText: rno }).click();
      await page.waitForURL(/ar-payment-slip/, { timeout: 30_000 });
    }

    await page.locator('nz-form-item').filter({ hasText: /公司別|Company/i }).first().waitFor({
      state: 'visible',
      timeout: 30_000,
    });
  });
}
