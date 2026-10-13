import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword, loadIssueDetailFromEnv, loadIssueHeaderFromEnv } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import {
  開啟開立頁,
  填寫開立表頭,
  逐步必填暫存阻擋,
  斷言事項長度上限,
  新增一筆明細,
  暫存開立,
} from '../../../steps/ar/issue';

/**
 * 劇本：開立 Unpaid 繳款單並暫存（後續簽核／查詢腳本可先靠此產生 temporary 單）
 * 內嵌：逐欄暫存阻擋 + payment_subject maxlength
 */
test('[ISS-80] @ar @scenario issue slip and save draft', async ({ page }) => {
  test.setTimeout(180_000);
  const header = loadIssueHeaderFromEnv();
  header.checkStatus = header.checkStatus || 'Unpaid';
  const detail = loadIssueDetailFromEnv();
  const persona = getSwitchUserKeyword();

  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  await 開啟開立頁(page);
  await 逐步必填暫存阻擋(page, header);
  await 斷言事項長度上限(page);
  await 填寫開立表頭(page, header);
  await 新增一筆明細(page, detail);

  const rno = await 暫存開立(page);
  await test.step('assert draft got rno and write ledger', async () => {
    expect(rno).toBeTruthy();
    expect(rno!.length).toBeGreaterThan(3);
    recordRno({
      rno: rno!,
      source: '開立繳款單並暫存',
      expectedStatus: 'temporary',
      nextStage: nextStageForStatus('temporary'),
      persona,
      company: header.company,
      checkStatus: header.checkStatus || 'Unpaid',
    });
    console.log(`[開立暫存] rno=${rno} → fixtures/rno-ledger.json`);
  });

  await test.step('assert save toast shows rno', async () => {
    await expect(
      page.locator('.ant-message-success').filter({ hasText: rno! }).first(),
      'Save toast shows the generated rno',
    ).toBeVisible({ timeout: 10_000 });
  });
});
