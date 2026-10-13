import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { loadRnoLedger, peekAvailableRnos } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { tRegex } from '../../../utils/i18n';
import {
  開啟已申請頁,
  已申請依單號查詢,
  已申請點編輯,
} from '../../../steps/ar/query';
import {
  點查詢重設,
  點查詢,
  已申請斷言單號優先,
} from '../../../steps/ar/query/query-filters';

/**
 * 查詢條件：已申請重設／單號優先／導開立
 */
test('[QRY-17] @ar @query filters: submitted reset and rno priority', async ({ page }) => {
  test.setTimeout(180_000);
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟已申請頁(page);

  const applicant = page.locator('input[formcontrolname="applicantEmplid"]').first();
  await expect(applicant).toBeVisible();
  const defaultApplicant = await applicant.inputValue();
  expect(defaultApplicant.length, '申請人預設當前用戶').toBeGreaterThan(0);

  const resetBtn = page.locator('button').filter({ hasText: tRegex('reset-query-params') }).first();
  await expect(resetBtn, '應有重設鈕').toBeVisible();
  await 點查詢重設(page);
  expect(await applicant.inputValue(), '重設後申請人回預設').toBe(defaultApplicant);

  const entry =
    peekAvailableRnos({ expectedStatus: 'temporary' })[0] || loadRnoLedger().entries[0] || null;
  缺測資則略過(!entry, 'ledger 無單號可驗證單號優先');
  await 已申請斷言單號優先(page, entry!.rno);
  await 點查詢(page);
  await 已申請依單號查詢(page, entry!.rno);
  await 已申請點編輯(page, entry!.rno);
  await expect(page.locator('nz-form-item').filter({ hasText: /公司別|Company/i }).first()).toBeVisible();
});
