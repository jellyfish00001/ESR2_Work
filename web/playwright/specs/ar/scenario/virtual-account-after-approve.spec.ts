import { test, expect } from '@playwright/test';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { getSwitchUserKeyword } from '../../../utils/env';
import { 開啟既有開立頁 } from '../../../steps/ar/issue';
import {
  開立送出並切至簽核人,
  待簽核點進並同意,
  連續同意至核准,
  斷言明細虛擬帳號,
  斷言開立頁可見虛擬帳號或QR,
  簽核流程是否含主管關,
  讀取單據待簽核人,
  讀取繳款單狀態,
} from '../../../steps/ar/approval';

/**
 * TW：無主管關 → 承辦同意後應有虛擬帳號；逾三萬拆帳
 */
test('[APV-30] @ar @scenario VA after approve: TW without manager', async ({ page }) => {
  const ctx = await 開立送出並切至簽核人(page, {
    source: '簽核同意後TW虛擬帳號_無主管',
    headerOverrides: { company: 'WHQ' },
    detailOverrides: { amount: 70000 },
  });

  const hasManager = await 簽核流程是否含主管關(page, ctx.rno);
  缺測資則略過(hasManager, 'DATA_NOT_AVAILABLE：此單含主管關，改跑有主管案例');

  await 待簽核點進並同意(page, ctx.rno, 'Playwright TW 無主管同意');
  const status = await 讀取繳款單狀態(page, ctx.rno);
  // Unpaid 於 Stage1 結束後 head 可能仍 pending（待 Paid→Stage2）；VA 才是本案核心
  expect(['approved', 'pending_approval']).toContain(status);
  await 斷言明細虛擬帳號(page, ctx.rno, { expectPresent: true, expectSplitSemicolon: true });
  // 簽核人畫面的公司別可能不在其可選公司內而顯示空白（QR 欄只在 TW 公司顯示），改回申請人開啟開立頁檢查
  await 切換用戶(page, ctx.persona || getSwitchUserKeyword());
  await 開啟既有開立頁(page, JSON.stringify({ rno: ctx.rno }));
  await expect(page.locator('app-payment-slip-body tr.ant-table-row').first()).toBeVisible({ timeout: 30_000 });
  await 斷言開立頁可見虛擬帳號或QR(page);

  recordRno({
    rno: ctx.rno,
    source: '簽核同意後TW虛擬帳號_無主管',
    expectedStatus: 'approved',
    nextStage: nextStageForStatus('approved'),
    persona: ctx.assigneeEmplid,
    company: ctx.company || 'WHQ',
    checkStatus: 'Unpaid',
    notes: 'TW VA after PIC approve; amount=70000',
  });
});

/**
 * TW：有主管關 → 承辦同意不產號；主管同意才產號
 */
test('[APV-30] @ar @scenario VA after approve: TW with manager', async ({ page }) => {
  const ctx = await 開立送出並切至簽核人(page, {
    source: '簽核同意後TW虛擬帳號_有主管',
    headerOverrides: { company: 'WHQ' },
    detailOverrides: { amount: 1000 },
  });

  const hasManager = await 簽核流程是否含主管關(page, ctx.rno);
  缺測資則略過(!hasManager, 'DATA_NOT_AVAILABLE：此單無主管關，改跑無主管案例');

  await 待簽核點進並同意(page, ctx.rno, 'Playwright PIC 同意（不應產號）');
  await 斷言明細虛擬帳號(page, ctx.rno, { expectPresent: false });

  const nextAssignee = await 讀取單據待簽核人(page, ctx.rno);
  缺測資則略過(!nextAssignee?.emplid, 'DATA_NOT_AVAILABLE：主管關無 pending 指派人');

  await 切換用戶(page, getSwitchUserKeyword());
  const switched = await 切換至簽核人若可(page, { rno: ctx.rno });
  缺測資則略過(!switched, `DATA_NOT_AVAILABLE：無法切換主管 ${nextAssignee!.emplid}`);

  await 待簽核點進並同意(page, ctx.rno, 'Playwright 主管同意（應產號）');
  const status = await 讀取繳款單狀態(page, ctx.rno);
  // Stage1 結束可能仍 pending（若還有後續）或 approved
  if (status === 'approved') {
    await 斷言明細虛擬帳號(page, ctx.rno, { expectPresent: true });
  } else {
    // 主管同意後規格應已產號（Stage1 VA 時機）
    await 斷言明細虛擬帳號(page, ctx.rno, { expectPresent: true });
  }

  recordRno({
    rno: ctx.rno,
    source: '簽核同意後TW虛擬帳號_有主管',
    expectedStatus: status,
    nextStage: nextStageForStatus(status),
    persona: nextAssignee!.emplid,
    company: ctx.company || 'WHQ',
    checkStatus: 'Unpaid',
  });
});

/**
 * 非 TW：同意後不寫 bank_account（無非 TW 公司則 skip）
 */
test('[APV-34] @ar @scenario VA after approve: non-TW none', async ({ page }) => {
  // 先以預設開立，再檢查實際公司是否非 TW；強制 WZS 常無選項
  const ctx = await 開立送出並切至簽核人(page, {
    source: '簽核同意後非TW無虛擬帳號',
  });

  const company = (ctx.company || '').toUpperCase();
  const looksTw =
    /^WHQ\b/.test(company) ||
    company.includes('TW') ||
    company.startsWith('WIH') ||
    !company;
  缺測資則略過(
    looksTw,
    `DATA_NOT_AVAILABLE：實際公司為 ${company || '空'}（似 TW），無法驗證非 TW 無 VA`,
  );

  const status = await 連續同意至核准(page, ctx.rno);
  const stillPending = await 讀取單據待簽核人(page, ctx.rno);
  缺測資則略過(
    !!stillPending?.emplid,
    `DATA_NOT_AVAILABLE：未能收斂簽核（${status}），略過非 TW VA 斷言`,
  );

  await 斷言明細虛擬帳號(page, ctx.rno, { expectPresent: false });
  recordRno({
    rno: ctx.rno,
    source: '簽核同意後非TW無虛擬帳號',
    expectedStatus: 'approved',
    nextStage: nextStageForStatus('approved'),
    company: ctx.company,
    checkStatus: 'Unpaid',
  });
});
