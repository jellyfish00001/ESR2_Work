import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword, loadIssueDetailFromEnv, loadIssueHeaderFromEnv } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import {
  開啟開立頁,
  填寫開立表頭,
  挑選含承辦之開立表頭,
  逐步必填暫存阻擋,
  斷言事項長度上限,
  斷言送出無明細應阻擋,
  新增一筆明細,
  送出開立,
} from '../../../steps/ar/issue';
import { 讀取單據待簽核人 } from '../../../steps/ar/approval';

/**
 * 劇本：開立 Unpaid 繳款單並送出簽核（產生 pending_approval，供簽核腳本銜接）
 * 優先選有 person_in_charge 的繳款事項；內嵌逐欄暫存阻擋、無明細送出擋、maxlength
 */
test('[ISS-81] @ar @scenario issue slip and submit for approval', async ({ page }) => {
  test.setTimeout(180_000);
  await page.goto('/ers/home');
  const persona = getSwitchUserKeyword();
  await 切換用戶(page, persona);

  const header = await 挑選含承辦之開立表頭(page, {
    ...loadIssueHeaderFromEnv(),
    checkStatus: 'Unpaid',
  });
  const detail = loadIssueDetailFromEnv();

  await 開啟開立頁(page);
  await 逐步必填暫存阻擋(page, header);
  await 斷言事項長度上限(page);
  await 填寫開立表頭(page, header);
  await 斷言送出無明細應阻擋(page);
  await 新增一筆明細(page, detail);

  const rno = await 送出開立(page);
  const assignee = await 讀取單據待簽核人(page, rno);
  await test.step('assert submit got rno and write ledger', async () => {
    expect(rno).toBeTruthy();
    expect(assignee?.emplid, '送出後簽核清單應有 pending 指派人').toBeTruthy();
    recordRno({
      rno,
      source: '開立繳款單並送出簽核',
      expectedStatus: 'pending_approval',
      nextStage: nextStageForStatus('pending_approval'),
      persona,
      company: header.company,
      checkStatus: 'Unpaid',
      notes: assignee
        ? `待簽核人 ${assignee.name}（${assignee.emplid}）步驟 ${assignee.stepname}`
        : undefined,
    });
    console.log(`[開立送出] rno=${rno} → fixtures/rno-ledger.json`);
  });
});
