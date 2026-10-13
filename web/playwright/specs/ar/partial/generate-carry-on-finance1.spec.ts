import { test, expect, Page } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟開立頁, 填寫開立表頭, 挑選含承辦之開立表頭, 送出開立 } from '../../../steps/ar/issue';
import {
  讀取繳款單狀態,
  讀取單據待簽核人,
  待簽核點進並同意,
} from '../../../steps/ar/approval';
import {
  新增已繳款對帳單明細,
  啟動第二階段簽核,
  簽核至會計一關,
  查詢入帳明細,
  斷言入帳借貸平衡,
} from '../../../steps/ar/carry';

/** 上傳檔 whq-qr-statement-202610.xlsx 的交易日期（每筆對帳單綁定後即 posted，只能用一次） */
const STATEMENT_DATES = ['2026-10-03', '2026-10-04'];
const STATEMENT_KEYWORD = 'AGENT-TEST-QR-';
const COMPANY = 'WHQ';
const TW_AMOUNT_DECIMALS = 0;
const SOURCE = '進入會計一關產生入帳明細';

/**
 * 半套：WHQ Paid（QR）單選對帳單送出 → 第一階段簽完 → 第二階段簽到 Finance 1 → 斷言已產生入帳明細且借貸平衡
 * 設 ERS_CARRY_RNO 可沿用既有 Paid 單續跑（不再消耗對帳單）
 */
test('[CRY-40] @ar @partial @carry generate carry on entering Finance 1', async ({ page }) => {
  test.setTimeout(10 * 60_000);
  const runId = new Date().toISOString().replace(/\D/g, '').slice(0, 12);
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);

  const resumeRno = (process.env.ERS_CARRY_RNO || '').trim();
  const rno = resumeRno || (await 開立Paid對帳單單據(page, persona));

  // 第一階段簽到無待簽人即停（Paid 單 head 仍為 pending_approval，等第二階段）；續跑時若已在 Finance 1 直接沿用
  let atFinance1 = await 簽核至會計一關(page, rno);
  if (!atFinance1) {
    await 啟動第二階段簽核(page, rno);
    atFinance1 = await 簽核至會計一關(page, rno);
  }
  expect(atFinance1, `應停在 Finance 1 待簽（${rno}）`).toBeTruthy();

  const finance1 = await 讀取單據待簽核人(page, rno);
  expect(finance1?.emplid, `Finance 1 應有待簽人（${rno}）`).toBeTruthy();
  const switchedToFinance1 = await 切換至簽核人若可(page, { rno });
  expect(switchedToFinance1, `應切換至 Finance 1 待簽人（${rno}）`).toBeTruthy();

  const carry = await 查詢入帳明細(page, rno);
  expect(carry, `進入 Finance 1 應已產生入帳明細（${rno}）`).not.toBeNull();
  expect(carry!.rno).toBe(rno);
  expect(carry!.postStatus).toBe('Unposted');
  await 斷言入帳借貸平衡(carry!, TW_AMOUNT_DECIMALS);
  console.log(
    `[入帳明細] rno=${rno} carryNo=${carry!.carryNo} lines=${carry!.carryDetails?.length} postDate=${carry!.postDate}`,
  );

  await test.info().attach('carry-before-finance1.json', {
    body: JSON.stringify(carry, null, 2),
    contentType: 'application/json',
  });

  // Finance 1 同意（含 validate）後 ch／cd.acctant 回壓為同意人
  await 切換至簽核人若可(page, { rno });
  await 待簽核點進並同意(page, rno, `[PW CRY-40 ${runId}] Finance 1 同意`);
  const afterApprove = await 查詢入帳明細(page, rno);
  expect(afterApprove?.acctant, 'ch.acctant 應為 Finance 1 同意人').toBe(finance1!.emplid);
  for (const line of afterApprove?.carryDetails || []) {
    expect(line.acctant, `cd item ${line.item} acctant 應為 Finance 1 同意人`).toBe(finance1!.emplid);
  }

  const status = await 讀取繳款單狀態(page, rno);
  recordRno({
    rno,
    source: SOURCE,
    expectedStatus: status,
    nextStage: nextStageForStatus(status),
    persona: finance1!.emplid,
    company: COMPANY,
    checkStatus: 'Paid',
    notes: `carryNo=${carry!.carryNo}; lines=${carry!.carryDetails?.length}`,
  });
});

/**
 * 申請人開立 WHQ／二維碼支付／CPBG NB/DT Paid 單並選 AGENT-TEST-QR 對帳單送出，回傳 rno
 */
async function 開立Paid對帳單單據(page: Page, persona: string): Promise<string> {
  const header = await 挑選含承辦之開立表頭(page, {
    company: COMPANY,
    paymentSubject: 'CPBG NB/DT',
    paymentMethod: '二維碼支付',
    checkStatus: 'Paid',
  });

  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);

  let picked = false;
  for (const paymentDate of STATEMENT_DATES) {
    picked = await 新增已繳款對帳單明細(page, {
      paymentDate,
      rowKeyword: STATEMENT_KEYWORD,
      payerName: 'AGENT-TEST',
      currency: 'NTD',
    });
    if (picked) {
      console.log(`[入帳明細] 已選對帳單 paymentDate=${paymentDate}`);
      break;
    }
  }
  缺測資則略過(
    !picked,
    `DATA_NOT_AVAILABLE：無可用 ${STATEMENT_KEYWORD} 對帳單（已全部 posted，請重產上傳檔並重跑 upload-whq-qr-statement）`,
  );

  const rno = await 送出開立(page);
  recordRno({
    rno,
    source: SOURCE,
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona,
    company: COMPANY,
    checkStatus: 'Paid',
  });
  return rno;
}
