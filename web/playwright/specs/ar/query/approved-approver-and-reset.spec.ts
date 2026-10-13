import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { loadRnoLedger, peekAvailableRnos } from '../../../utils/rno-ledger';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import {
  開啟已簽核頁,
  點查詢重設,
  點查詢,
  已簽核斷言單號優先保留簽核人,
} from '../../../steps/ar/query/query-filters';

/**
 * 查詢條件：已簽核簽核人鎖定／單號優先／重設
 */
test('[QRY-23] @ar @query filters: approved approver and reset', async ({ page }) => {
  test.setTimeout(180_000);
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);

  const approved =
    peekAvailableRnos({ expectedStatus: 'approved' })[0] ||
    loadRnoLedger().entries.find((e) => e.expectedStatus === 'approved') ||
    null;
  if (approved) {
    await 切換至簽核人若可(page, { rno: approved.rno });
  }

  await 開啟已簽核頁(page);
  const approver = page.locator('input[formcontrolname="approverEmplid"]').first();
  await expect(approver).toBeVisible();
  const defaultApprover = await approver.inputValue();
  expect(defaultApprover.length, '簽核人預設當前').toBeGreaterThan(0);

  // 重設：以事項欄探測（避免單號優先副作用干擾）
  const subject = page.locator('input[formcontrolname="paymentSubject"]').first();
  await subject.click();
  await subject.press('Control+A');
  await subject.pressSequentially('PW-RESET-PROBE', { delay: 20 });
  await 點查詢重設(page);
  await expect.poll(async () => subject.inputValue(), { timeout: 10_000 }).toBe('');
  expect(await approver.inputValue()).toBe(defaultApprover);

  const entry = approved || loadRnoLedger().entries[0] || null;
  缺測資則略過(!entry, 'ledger 無單號');
  await 已簽核斷言單號優先保留簽核人(page, entry!.rno);
  await 點查詢(page);
});
