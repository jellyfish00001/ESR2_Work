import { test, expect, Page } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶, 切換至簽核人若可 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟開立頁, 填寫開立表頭, 挑選含承辦之開立表頭, 送出開立 } from '../../../steps/ar/issue';
import { formItemByI18nKey } from '../../../utils/nz-form';
import { 讀取單據待簽核人, 讀取繳款單狀態 } from '../../../steps/ar/approval';
import {
  新增已繳款對帳單明細,
  啟動第二階段簽核,
  簽核至會計一關,
  查詢入帳明細,
  查詢入帳主檔清單,
  重產入帳明細,
  檢核入帳明細,
  編輯入帳明細,
  斷言入帳借貸平衡,
} from '../../../steps/ar/carry';

const COMPANY = 'WHQ';
const SOURCE = '入帳明細負向案例';

/**
 * N2：對帳單交易月（2026/09）≠ 開單月 → SA；進 Finance 1 產生 1 筆 SA 入帳主檔，
 * 先貸方 50 再加總產借方 40（customer_code）、借貸平衡；貸方 Assignment＝gl_account、Line Text 帶收款年月
 * 需先以 ERS_QR_STATEMENT_SET=202609 跑 upload-whq-qr-statement 上傳 AGENT-TEST-QR-004
 * 設 ERS_CARRY_SA_RNO 可沿用已綁 QR-004 的單（不再消耗對帳單）
 */
test('[CRY-32] @ar @partial @carry cross-month slip generates SA', async ({ page }) => {
  test.setTimeout(10 * 60_000);
  const persona = await 以申請人登入(page);

  const resumeRno = (process.env.ERS_CARRY_SA_RNO || '').trim();
  const rno =
    resumeRno ||
    (await 開立Paid對帳單單據(page, persona, {
      paymentSubject: 'CPBG NB/DT',
      paymentDate: '2026-09-30',
      rowKeyword: 'AGENT-TEST-QR-004',
      notes: 'N2 SA',
    }));

  expect(await 簽到會計一關(page, rno), `應停在 Finance 1 待簽（${rno}）`).toBeTruthy();

  await 切換至簽核人若可(page, { rno });
  const regenerated = await 重產入帳明細(page, rno);
  expect(regenerated.status, `重產應成功：${regenerated.message}`).toBe(1);

  const heads = await 查詢入帳主檔清單(page, rno);
  expect(heads, '應可查詢入帳主檔').not.toBeNull();
  expect(heads!.length, '整張單跨月只應有 1 筆 SA 主檔').toBe(1);
  const sa = heads![0];
  expect(sa.doctyp).toBe('SA');
  expect(sa.postStatus).toBe('Unposted');
  const lines = sa.carryDetails || [];
  const credits = lines.filter((l) => String(l.postKey) === '50');
  const debits = lines.filter((l) => String(l.postKey) === '40');
  expect(credits.length, 'SA 應有貸方 50').toBeGreaterThan(0);
  expect(debits.length, 'SA 應有加總借方 40').toBe(1);
  expect(String(debits[0].postKey)).toBe('40');
  for (const line of lines) {
    expect(line.docTyp).toBe('SA');
    expect(String(line.lineText || ''), 'Line Text 應帶收款年月 yyyy/MM').toMatch(/^20\d{2}\/\d{2} 收/);
  }
  expect(lines.map((l) => l.item)).toEqual(lines.map((_, i) => i + 1));
  await 斷言入帳借貸平衡(sa, 0);

  const validated = await 檢核入帳明細(page, rno);
  expect(validated.status, `Finance 1 檢核應通過：${validated.message}`).toBe(1);
  console.log(
    `[N2] rno=${rno} carryNo=${sa.carryNo} lines=${lines.length} ` +
    `debit40=${debits[0].actamt1} credits=${credits.length} ` +
    `asinmnt=${lines.map((l) => l.asinmnt).join(',')} lineText="${lines[0]?.lineText}"`,
  );
  記錄停在會計一關(rno, persona, `N2 cross-month SA; carryNo=${sa.carryNo}`);
});

/**
 * 同單當月＋跨月明細混合 → 進 Finance 1 產生 DR 與 SA 各 1 筆入帳主檔
 * 需先以 ERS_QR_STATEMENT_SET=202609C 上傳 AGENT-TEST-QR-004-C01；當月行用 20261012CRY 未綁列
 */
test('[CRY-33] @ar @partial @carry same slip mixes DR and SA', async ({ page }) => {
  test.setTimeout(10 * 60_000);
  const persona = await 以申請人登入(page);

  const rno = await 開立Paid對帳單單據(page, persona, {
    paymentSubject: 'CPBG NB/DT',
    paymentDate: '2026-10-12',
    rowKeyword: 'AGENT-TEST-QR-20261012-CRY-003',
    notes: 'CRY-33 DR+SA',
    extraLines: [{ paymentDate: '2026-09-29', rowKeyword: 'AGENT-TEST-QR-004-C01' }],
  });

  expect(await 簽到會計一關(page, rno), `應停在 Finance 1 待簽（${rno}）`).toBeTruthy();

  await 切換至簽核人若可(page, { rno });
  const regenerated = await 重產入帳明細(page, rno);
  expect(regenerated.status, `重產應成功：${regenerated.message}`).toBe(1);

  const heads = await 查詢入帳主檔清單(page, rno);
  expect(heads, '應可查詢入帳主檔').not.toBeNull();
  expect(heads!.map((h) => h.doctyp).sort(), '當月＋跨月應各產 1 筆 DR、SA 主檔').toEqual(['DR', 'SA']);
  const dr = heads!.find((h) => h.doctyp === 'DR')!;
  const sa = heads!.find((h) => h.doctyp === 'SA')!;
  expect(dr.carryNo, 'DR 與 SA 應為不同入帳單號').not.toBe(sa.carryNo);

  await 斷言入帳借貸平衡(dr, 0);
  for (const line of dr.carryDetails || []) {
    expect(String(line.lineText || ''), 'DR 不應帶跨月收款年月').not.toMatch(/^2026\/09 收/);
  }
  const saLines = sa.carryDetails || [];
  const saCredits = saLines.filter((l) => String(l.postKey) === '50');
  const saDebits = saLines.filter((l) => String(l.postKey) === '40');
  expect(saCredits.length, 'SA 應有貸方 50').toBeGreaterThan(0);
  expect(saDebits.length, 'SA 應有加總借方 40').toBe(1);
  for (const line of saLines) {
    expect(String(line.lineText || ''), 'SA Line Text 應帶 2026/09').toMatch(/^2026\/09 收/);
  }
  await 斷言入帳借貸平衡(sa, 0);

  const validated = await 檢核入帳明細(page, rno);
  expect(validated.status, `Finance 1 檢核應通過：${validated.message}`).toBe(1);
  console.log(`[CRY-33] rno=${rno} dr=${dr.carryNo}(${dr.carryDetails?.length}) sa=${sa.carryNo}(${saLines.length})`);
  記錄停在會計一關(rno, persona, `CRY-33 DR ${dr.carryNo} + SA ${sa.carryNo}`);
});

/**
 * N3：AR01 承辦人二次同意後由系統結案，產生 post_status＝NoNeedPost 的入賬明細，重產後仍是 NoNeedPost
 * 設 ERS_CARRY_AR01_RNO 可沿用已結案的 AR01 單（不再消耗對帳單）
 */
test('[CRY-22] @ar @partial @carry AR01 closes with NoNeedPost carry', async ({ page }) => {
  test.setTimeout(10 * 60_000);
  const persona = await 以申請人登入(page);

  const resumeRno = (process.env.ERS_CARRY_AR01_RNO || '').trim();
  const rno =
    resumeRno ||
    (await 開立Paid對帳單單據(page, persona, {
      paymentSubject: '汐止及高雄-RD設備類',
      paymentDate: '2026-10-13',
      rowKeyword: 'AGENT-TEST-QR-20261013-ISS59-001',
      notes: 'N3 AR01',
    }));

  if (!resumeRno) {
    expect(await 簽核至會計一關(page, rno), 'AR01 不應停在 Finance 1').toBeFalsy();
    await 切換用戶(page, persona);
    const midway = await 讀取繳款單狀態(page, rno);
    if (midway !== 'approved') {
      await 啟動第二階段簽核(page, rno);
      expect(await 簽核至會計一關(page, rno), 'AR01 承辦同意後應由系統結案，不應停在 Finance 1').toBeFalsy();
      await 切換用戶(page, persona);
    }
  }

  const status = await 讀取繳款單狀態(page, rno);
  expect(status, `AR01 第二階段後應結案（${rno}）`).toBe('approved');
  await 切換用戶(page, persona);
  const carry = await 查詢入帳明細(page, rno);
  expect(carry, 'AR01 應產生入賬明細').not.toBeNull();
  expect(carry!.postStatus, 'AR01 入賬狀態應為 NoNeedPost').toBe('NoNeedPost');

  const regenerated = await 重產入帳明細(page, rno);
  expect(regenerated.status, `AR01 重產應成功：${regenerated.message}`).toBe(1);
  const rewritten = await 查詢入帳明細(page, rno);
  expect(rewritten?.postStatus, '重產後仍應為 NoNeedPost').toBe('NoNeedPost');
  console.log(`[N3] rno=${rno} status=${status} postStatus=${rewritten?.postStatus}`);

  recordRno({
    rno,
    source: SOURCE,
    expectedStatus: status,
    nextStage: nextStageForStatus(status),
    persona,
    company: COMPANY,
    checkStatus: 'Paid',
    notes: 'N3 AR01 closed by system with NoNeedPost carry',
  });
});

/**
 * N6：明細無 stmt_id 且虛擬帳號查無富邦明細 → 重產回錯含 rno 與行號，既有入帳明細不變
 * 需設 ERS_CARRY_NO_STMT_RNO（dev 測資 03-detail-185-no-stmt.sql 解除 stmt_id 的單）
 */
test('[CRY-24] @ar @partial @carry negative: no txn_time keeps existing carry', async ({ page }) => {
  const rno = (process.env.ERS_CARRY_NO_STMT_RNO || '').trim();
  缺測資則略過(!rno, 'DATA_NOT_AVAILABLE：未設 ERS_CARRY_NO_STMT_RNO（需無 stmt_id 的 Paid 單）');
  await 以申請人登入(page);
  await 切換至Finance1待簽人(page, rno);

  const before = await 查詢入帳明細(page, rno);
  缺測資則略過(!before, `DATA_NOT_AVAILABLE：${rno} 無入帳明細`);
  缺測資則略過(before!.postStatus !== 'Unposted', `DATA_NOT_AVAILABLE：${rno} 非 Unposted`);

  const regenerated = await 重產入帳明細(page, rno);
  expect(regenerated.status, `重產應失敗：${regenerated.message}`).not.toBe(1);
  expect(regenerated.message).toContain(rno);
  expect(regenerated.message, '訊息應含行號').toMatch(/\b1\b/);

  const after = await 查詢入帳明細(page, rno);
  expect(after?.carryNo, '重產失敗不應刪除既有入帳明細').toBe(before!.carryNo);
  console.log(`[N6] rno=${rno} regenerate="${regenerated.message}" carryNo=${after?.carryNo}`);
});

/**
 * N1＋N5（鎖定）：非 Unposted 入帳明細不可重產、不可編輯，資料不變
 * 需設 ERS_CARRY_POSTED_RNO（dev 測資 02-carry-182-posted.sql 改為 Posted 的單）
 */
test('[CRY-23] @ar @partial @carry negative: posted carry is locked', async ({ page }) => {
  const rno = (process.env.ERS_CARRY_POSTED_RNO || '').trim();
  缺測資則略過(!rno, 'DATA_NOT_AVAILABLE：未設 ERS_CARRY_POSTED_RNO（需 Posted 入帳明細）');
  await 以申請人登入(page);
  await 切換至Finance1待簽人(page, rno);

  const before = await 查詢入帳明細(page, rno);
  缺測資則略過(!before, `DATA_NOT_AVAILABLE：${rno} 無入帳明細`);
  缺測資則略過(before!.postStatus === 'Unposted', `DATA_NOT_AVAILABLE：${rno} 仍為 Unposted`);

  const regenerated = await 重產入帳明細(page, rno);
  expect(regenerated.status, `重產應被拒：${regenerated.message}`).not.toBe(1);
  expect(regenerated.message).toContain(rno);

  const target = (before!.carryDetails || [])[0];
  const edited = await 編輯入帳明細(page, rno, [{ id: String(target.id), lineText: 'AGENT-TEST N5 locked' }]);
  expect(edited.status, `編輯應被拒：${edited.message}`).not.toBe(1);
  expect(edited.message).toContain(rno);

  const after = await 查詢入帳明細(page, rno);
  expect(after?.carryNo, '入帳明細不應被重產').toBe(before!.carryNo);
  const line = (after?.carryDetails || []).find((d) => d.id === target.id);
  expect(line?.lineText, '行項目文字不應被改').toBe(target.lineText);
  console.log(`[N1] rno=${rno} regenerate="${regenerated.message}" edit="${edited.message}"`);
});

/**
 * N5：Unposted 入帳明細可改白名單欄位（history_update 有記錄、Id 不變），非白名單欄位忽略
 * 需設 ERS_CARRY_RNO 為已產生且 Unposted 的單（例 generate-carry-on-finance1 產出的 rno）
 */
test('[CRY-16] @ar @partial @carry negative: update-detail whitelist only', async ({ page }) => {
  const rno = (process.env.ERS_CARRY_RNO || '').trim();
  缺測資則略過(!rno, 'DATA_NOT_AVAILABLE：未設 ERS_CARRY_RNO（需 Unposted 入帳明細）');
  await 以申請人登入(page);
  await 切換至Finance1待簽人(page, rno);

  const before = await 查詢入帳明細(page, rno);
  缺測資則略過(!before, `DATA_NOT_AVAILABLE：${rno} 無入帳明細`);
  缺測資則略過(before!.postStatus !== 'Unposted', `DATA_NOT_AVAILABLE：${rno} 非 Unposted`);
  const target = (before!.carryDetails || []).find((d) => String(d.postKey) === '50');
  expect(target, '應有 50 貸方行').toBeTruthy();

  const lineText = `AGENT-TEST N5 ${Date.now() % 100000}`;
  // acctCode 已入白名單；改送非白名單 orderNo／ref1 確認被忽略
  const updated = await 編輯入帳明細(page, rno, [
    { id: String(target!.id), lineText, orderNo: 'SHOULDNOT', ref1: 'HACKREF1' },
  ]);
  expect(updated.status, `編輯應成功：${updated.message}`).toBe(1);

  const after = await 查詢入帳明細(page, rno);
  const line = (after?.carryDetails || []).find((d) => d.id === target!.id);
  expect(line, 'Id 不變').toBeTruthy();
  expect(line!.lineText).toBe(lineText);
  expect(line!.orderNo, '非白名單 orderNo 不應變更').toBe(target!.orderNo);
  expect(line!.ref1, '非白名單 ref1 不應變更').toBe(target!.ref1);
  expect(String(line!.historyUpdate || ''), 'history_update 應記錄欄位').toContain('linetext');
  console.log(`[N5] rno=${rno} history="${line!.historyUpdate}"`);
});

/**
 * 以申請人身分進首頁，回傳 persona
 */
async function 以申請人登入(page: Page): Promise<string> {
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);
  return persona;
}

/**
 * 切換至 flows 指派的 Finance 1 待簽人；操作權限由 API 再驗證管理角色
 */
async function 切換至Finance1待簽人(page: Page, rno: string): Promise<void> {
  const pending = await 讀取單據待簽核人(page, rno);
  缺測資則略過(
    !pending || !/^Finance\s*1$/i.test(pending.stepname),
    `DATA_NOT_AVAILABLE：${rno} 無 Finance 1 待簽人`,
  );
  const switched = await 切換至簽核人若可(page, { rno });
  缺測資則略過(!switched, `DATA_NOT_AVAILABLE：無法切換至 ${rno} 的 Finance 1 待簽人`);
}

/**
 * 第一階段簽到無待簽人後啟動第二階段，再簽到 Finance 1；回傳是否停在 Finance 1
 */
async function 簽到會計一關(page: Page, rno: string): Promise<boolean> {
  if (await 簽核至會計一關(page, rno)) {
    return true;
  }
  await 啟動第二階段簽核(page, rno);
  return await 簽核至會計一關(page, rno);
}

/**
 * 記錄停在 Finance 1 待簽的負向案例單
 */
function 記錄停在會計一關(rno: string, persona: string, notes: string): void {
  recordRno({
    rno,
    source: SOURCE,
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona,
    company: COMPANY,
    checkStatus: 'Paid',
    notes,
  });
}

/**
 * 事項沒有預設客戶代碼時欄位會打開且必填；已鎖定或已有值則不改
 */
async function 補上客戶代碼若空白(page: Page): Promise<void> {
  const select = formItemByI18nKey(page, 'customer-code').locator('nz-select').first();
  const visible = await select.isVisible().catch(() => false);
  if (!visible) {
    return;
  }
  const disabled = await select
    .evaluate((el) => el.classList.contains('ant-select-disabled'))
    .catch(() => true);
  const chosen = await select.locator('.ant-select-selection-item').count();
  if (disabled || chosen > 0) {
    return;
  }
  await select.click({ timeout: 8_000 });
  const option = page
    .locator('.cdk-overlay-pane:visible')
    .last()
    .locator('nz-option-item:not(.ant-select-item-option-disabled)')
    .first();
  const hasOption = await option.isVisible({ timeout: 15_000 }).catch(() => false);
  if (!hasOption) {
    await page.keyboard.press('Escape');
    缺測資則略過(true, 'DATA_NOT_AVAILABLE：客戶代碼為必填但無可選項');
  }
  await option.click({ timeout: 8_000 });
}

type Paid單據參數 = {
  paymentSubject: string;
  paymentDate: string;
  rowKeyword: string;
  notes: string;
  /** 同單再加的對帳單明細行（如 CRY-33 當月＋跨月混合） */
  extraLines?: Array<{ paymentDate: string; rowKeyword: string }>;
};

/**
 * 申請人開立 WHQ／二維碼支付 Paid 單並選指定 AGENT-TEST-QR 對帳單送出，回傳 rno；找不到對帳單則略過
 */
async function 開立Paid對帳單單據(page: Page, persona: string, param: Paid單據參數): Promise<string> {
  const header = await 挑選含承辦之開立表頭(page, {
    company: COMPANY,
    paymentSubject: param.paymentSubject,
    paymentMethod: '二維碼支付',
    checkStatus: 'Paid',
  });
  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);
  await 補上客戶代碼若空白(page);

  const picked = await 新增已繳款對帳單明細(page, {
    paymentDate: param.paymentDate,
    rowKeyword: param.rowKeyword,
    payerName: `AGENT-TEST ${param.notes}`,
    currency: 'NTD',
  });
  缺測資則略過(!picked, `DATA_NOT_AVAILABLE：無可用 ${param.rowKeyword} 對帳單（${param.paymentDate}）`);
  for (const line of param.extraLines ?? []) {
    const extraPicked = await 新增已繳款對帳單明細(page, {
      paymentDate: line.paymentDate,
      rowKeyword: line.rowKeyword,
      payerName: `AGENT-TEST ${param.notes}`,
      currency: 'NTD',
    });
    缺測資則略過(!extraPicked, `DATA_NOT_AVAILABLE：無可用 ${line.rowKeyword} 對帳單（${line.paymentDate}）`);
  }

  const rno = await 送出開立(page);
  recordRno({
    rno,
    source: SOURCE,
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona,
    company: COMPANY,
    checkStatus: 'Paid',
    notes: param.notes,
  });
  return rno;
}
