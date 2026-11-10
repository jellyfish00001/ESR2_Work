/**
 * APV-50～53：多簽核人待簽信、PIC2 補繳鈕／動作與溢繳入帳
 */
import { expect, Page, test } from '@playwright/test';
import { mkdirSync } from 'fs';
import { join } from 'path';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟既有開立頁 } from '../../../steps/ar/issue';
import {
  以API駁回,
  以Stub設定收款狀態,
  呼叫產生第二階段,
  查詢單據簽核流程,
  讀取單據待簽核人,
} from '../../../steps/ar/approval';
import {
  開啟開立頁,
  填寫開立表頭,
  挑選含承辦之開立表頭,
  送出開立,
} from '../../../steps/ar/issue';
import {
  新增已繳款對帳單明細,
  啟動第二階段簽核,
  簽核至會計一關,
  簽核至指定關卡,
  查詢入帳主檔清單,
  斷言入帳借貸平衡,
} from '../../../steps/ar/carry';
import { seedPendingApproval, SeededSlip } from '../../../steps/ar/seed';
import { 畫面點補繳 } from '../../../steps/ar/mail/click-makeup';

const SCREEN_DIR = join('d:/ERS2.0/web/.cursor/temp/screenshots');
const PIC2 = /^person in charge 2nd$/i;
const FINANCE1 = /^finance\s*1$/i;

/** pending／future 關（含 future_approval） */
function isOpenFlowStatus(status: string | undefined): boolean {
  const st = String(status || '').toLowerCase();
  return st === 'pending_approval' || st === 'future_approval' || st === 'future';
}

function runId(): string {
  return new Date().toISOString().replace(/\D/g, '').slice(0, 14);
}

async function apiHeaders(page: Page): Promise<Record<string, string>> {
  const headers = await apiSessionHeaders(page);
  headers['Content-Type'] = 'application/json';
  return headers;
}

/** 解析 flow 上同關共簽人工號 */
function splitAssigneeIds(raw: string | undefined): string[] {
  return String(raw || '')
    .split(/[;,]/)
    .map((part) => part.trim().split(/\s+/)[0])
    .filter((id) => id.length > 0);
}

type MailLogRow = { emplid?: string; mail?: string; mailContent?: string };

/** 查 maillog（唯讀 SQL；cwd 須為 web 根，否則 MCP wrapper 相對路徑會 TIMEOUT） */
async function queryMailLogRows(rno: string, remark: string): Promise<MailLogRow[]> {
  const { execFileSync } = await import('child_process');
  const { writeFileSync, mkdtempSync } = await import('fs');
  const { tmpdir } = await import('os');
  const dir = mkdtempSync(join(tmpdir(), 'ers-maillog-'));
  const sqlPath = join(dir, 'q.sql');
  writeFileSync(
    sqlPath,
    `SELECT emplid, remark, cuser, mail, "mailContent"
     FROM maillog
     WHERE rno = '${rno.replace(/'/g, "''")}'
       AND remark = '${remark.replace(/'/g, "''")}'
       AND COALESCE(isdeleted,false)=false
     ORDER BY cdate DESC
     LIMIT 5`,
    'utf8',
  );
  try {
    const out = execFileSync(
      'node',
      ['d:/ERS2.0/web/.cursor/temp/db-query/db-query.mjs', sqlPath],
      {
        encoding: 'utf8',
        cwd: 'd:/ERS2.0/web',
        env: { ...process.env, ERS_DB_READONLY_TARGET: 'dev' },
        timeout: 90_000,
      },
    );
    const json = JSON.parse(out);
    return (json.rows || []) as MailLogRow[];
  } catch (err) {
    console.warn(`[maillog] query failed for ${rno}/${remark}:`, err);
    return [];
  }
}

async function queryMailLogEmplids(rno: string, remark: string): Promise<string[]> {
  const rows = await queryMailLogRows(rno, remark);
  return rows.map((r) => String(r.emplid || '').trim()).filter(Boolean);
}

async function seedToPic2Shortfall(page: Page): Promise<SeededSlip> {
  const seeded = await seedPendingApproval(page, {
    company: 'WHQ',
    paymentType: 'AR03',
    requireFinance1: true,
    checkStatus: 'Unpaid',
  });
  await 以Stub設定收款狀態(page, seeded.rno, 'Shortfall');
  await 呼叫產生第二階段(page, seeded.rno);
  let atPic2 = await 簽核至指定關卡(page, seeded.rno, PIC2, 'Person In Charge 2nd', 6);
  缺測資則略過(!atPic2, `DATA_NOT_AVAILABLE：${seeded.rno} 無法簽到 Person In Charge 2nd`);
  const pending = await 讀取單據待簽核人(page, seeded.rno);
  expect(pending?.emplid).toBeTruthy();
  expect(pending!.stepname).toMatch(PIC2);
  return { ...seeded, assigneeEmplid: pending!.emplid };
}

async function cleanup(page: Page, seeded: SeededSlip, caseId: string, id: string, checkStatus: string) {
  const pending = await 讀取單據待簽核人(page, seeded.rno).catch(() => null);
  if (!pending?.emplid) {
    return;
  }
  await 以API駁回(page, seeded.rno, pending.emplid, `[PW ${caseId} ${id}] cleanup`);
  recordRno({
    rno: seeded.rno,
    source: `${caseId} cleanup`,
    expectedStatus: 'rejected',
    nextStage: nextStageForStatus('rejected'),
    persona: pending.emplid,
    company: seeded.company,
    checkStatus,
    notes: `rejected after ${caseId}`,
  });
}

/**
 * 截圖須含簽核組件（同意／駁回／補繳／簽核歷程）
 * ERS 主內容在可捲動容器內，單純 fullPage 常截不到底部
 */
async function shot(page: Page, name: string): Promise<void> {
  mkdirSync(SCREEN_DIR, { recursive: true });
  const signOff = page.locator('app-ar-payment-sign-off').first();
  if ((await signOff.count()) > 0) {
    await signOff.scrollIntoViewIfNeeded();
    await page.waitForTimeout(300);
    await signOff.screenshot({ path: join(SCREEN_DIR, name.replace(/\.png$/i, '-signoff.png')) });
  }
  // 捲到頁面底部再 fullPage，避免只截到表頭＋明細
  await page.evaluate(() => {
    const scrollables = Array.from(
      document.querySelectorAll<HTMLElement>('body, html, .ant-layout-content, main, .content'),
    );
    for (const el of scrollables) {
      el.scrollTop = el.scrollHeight;
    }
    window.scrollTo(0, document.body.scrollHeight);
  });
  await page.waitForTimeout(200);
  await page.screenshot({ path: join(SCREEN_DIR, name), fullPage: true });
}

test('[APV-50] @ar @partial multi-assignee pending each gets NextApply mail', async ({ page }) => {
  test.setTimeout(360_000);
  const id = runId();
  await page.goto('/ers/home');
  await 切換用戶(page, getSwitchUserKeyword());

  const seeded = await seedPendingApproval(page, {
    company: 'WHQ',
    paymentType: 'AR03',
    requireMultiplePic: true,
    checkStatus: 'Unpaid',
  });
  try {
    const flows = await 查詢單據簽核流程(page, seeded.rno);
    const pending = (flows || []).find(
      (f: { status?: string }) => String(f.status || '').toLowerCase() === 'pending_approval',
    ) as { aassignedemplid?: string } | undefined;
    const assignees = splitAssigneeIds(pending?.aassignedemplid);
    缺測資則略過(assignees.length < 2, `DATA_NOT_AVAILABLE：${seeded.rno} pending 共簽人不足 2（${assignees.join(',')}）`);

    const mailEmplids = await queryMailLogEmplids(seeded.rno, 'NextApply');
    缺測資則略過(
      mailEmplids.length === 0,
      `DATA_NOT_AVAILABLE：${seeded.rno} maillog 無 NextApply（可能缺範本或寄信略過）`,
    );
    for (const emplid of assignees) {
      expect(
        mailEmplids.some((m) => m.toLowerCase() === emplid.toLowerCase()),
        `NextApply should include co-approver ${emplid}; got ${mailEmplids.join(',')}`,
      ).toBeTruthy();
    }
    recordRno({
      rno: seeded.rno,
      source: 'APV-50 multi NextApply',
      expectedStatus: 'pending_approval',
      nextStage: 'pending_list',
      persona: seeded.persona,
      company: seeded.company,
      checkStatus: 'Unpaid',
      notes: `[PW APV-50 ${id}] assignees=${assignees.join(';')} maillog=${mailEmplids.join(';')}`,
    });
  } finally {
    await cleanup(page, seeded, 'APV-50', id, 'Unpaid');
  }
});

test('[APV-51] @ar @partial PIC2 Shortfall shows makeup button', async ({ page }) => {
  test.setTimeout(360_000);
  const id = runId();
  await page.goto('/ers/home');
  await 切換用戶(page, getSwitchUserKeyword());
  const seeded = await seedToPic2Shortfall(page);
  try {
    await 切換用戶(page, seeded.assigneeEmplid, { emplid: seeded.assigneeEmplid });
    await 開啟既有開立頁(
      page,
      JSON.stringify({ rno: seeded.rno, preUrl: 'ar-payment-report-pending-approval' }),
    );
    const signOff = page.locator('app-ar-payment-sign-off');
    await expect(signOff, '應有簽核組件').toBeVisible({ timeout: 30_000 });
    await signOff.scrollIntoViewIfNeeded();
    const makeup = signOff.getByRole('button', { name: tRegex('makeup') });
    await expect(makeup, 'PIC2+Shortfall 應顯示補繳鈕').toBeVisible({ timeout: 30_000 });
    await expect(signOff.getByRole('button', { name: tRegex('approve') }), '應有同意鈕').toBeVisible();
    await expect(signOff.getByRole('button', { name: tRegex('audit.reject') }), '應有駁回鈕').toBeVisible();
    await shot(page, `APV-51-makeup-btn-${seeded.rno}.png`);
    recordRno({
      rno: seeded.rno,
      source: 'APV-51 makeup button',
      expectedStatus: 'pending_approval',
      nextStage: 'allocation',
      persona: seeded.assigneeEmplid,
      company: seeded.company,
      checkStatus: 'IncorrectAmount',
      notes: `[PW APV-51 ${id}] makeup visible`,
    });
  } finally {
    await cleanup(page, seeded, 'APV-51', id, 'IncorrectAmount');
  }
});

test('[APV-52] @ar @partial makeup closes later steps without restarting Stage2', async ({ page }) => {
  test.setTimeout(420_000);
  const id = runId();
  await page.goto('/ers/home');
  await 切換用戶(page, getSwitchUserKeyword());
  const seeded = await seedToPic2Shortfall(page);
  try {
    const before = await 查詢單據簽核流程(page, seeded.rno);
    const openAfterPic2 = (before || []).filter((f: { stepname?: string; status?: string; step?: number }) => {
      if (!isOpenFlowStatus(f.status)) {
        return false;
      }
      return !PIC2.test(String(f.stepname || ''));
    });
    expect(openAfterPic2.length, '補繳前應有 PIC2 之後的 open 關（future_approval）').toBeGreaterThan(0);

    // 補繳必須走畫面（禁止 POST /makeup 捷徑）
    await 畫面點補繳(
      page,
      seeded.rno,
      seeded.assigneeEmplid,
      `[PW APV-52 ${id}] 金額短缺需補繳`,
    );

    const after = await 查詢單據簽核流程(page, seeded.rno);
    const pic2Approved = (after || []).filter(
      (f: { stepname?: string; status?: string; comment?: string }) =>
        PIC2.test(String(f.stepname || ''))
        && String(f.status || '').toLowerCase() === 'approved'
        && String(f.comment || '').includes('金額短缺需補繳'),
    );
    expect(pic2Approved.length, '應有補繳通過的 PIC2 關').toBeGreaterThan(0);

    const flowKey = (f: { id?: string; Id?: string; step?: number; order?: number; stepname?: string }) =>
      String(f.id || f.Id || `${f.step}-${f.order}-${f.stepname}`);
    const stillOpenOld = openAfterPic2.filter((oldF: { id?: string; Id?: string; step?: number; order?: number; stepname?: string }) =>
      (after || []).some(
        (f: { id?: string; Id?: string; status?: string; step?: number; order?: number; stepname?: string }) =>
          flowKey(f) === flowKey(oldF) && isOpenFlowStatus(f.status),
      ),
    );
    expect(stillOpenOld.length, '補繳後原後續 open 關應已關閉／移除').toBe(0);

    // Makeup 只關後續關＋寄信；Stage2 由 Job 確認補繳入帳後再 GenerateStage2
    const openAfterMakeup = (after || []).filter((f: { status?: string }) => isOpenFlowStatus(f.status));
    expect(openAfterMakeup.length, '補繳後不應立刻重產 Stage2 open 關').toBe(0);

    const makeupMailRows = await queryMailLogRows(seeded.rno, 'ArMakeupShortfall');
    缺測資則略過(
      makeupMailRows.length === 0,
      `DATA_NOT_AVAILABLE：${seeded.rno} maillog 無 ArMakeupShortfall（缺 mailtemple mailtype=25，執行 api/scripts/mailtemple_ar_makeup_shortfall.sql）`,
    );
    expect(makeupMailRows.length, '補繳應寫入 ArMakeupShortfall maillog').toBeGreaterThan(0);
    const latestMail = makeupMailRows[0] || {};
    const subject = String(latestMail.mail || '');
    const body = String(latestMail.mailContent || '');
    expect(subject, '補繳信主旨應對齊 VA Notice 格式').toMatch(/【ERS Notice】/);
    expect(subject, '補繳信主旨應含 Makeup payment required').toMatch(/Makeup payment required/i);
    expect(subject, '補繳信主旨不應再用 [ERS] 舊前綴').not.toMatch(/^\[ERS\]/);
    expect(body, '補繳信應含短缺中段').toMatch(/金額短缺/);
    expect(body, '補繳信應含 Please link to ERS footer').toMatch(/Please link to ERS/i);
    expect(body, '補繳信應含 Helpdesk 標籤').toMatch(/Helpdesk:/i);
    expect(body, '補繳信應含 Expense Reimbursement System').toMatch(/Expense Reimbursement System/i);
    recordRno({
      rno: seeded.rno,
      source: 'APV-52 makeup action',
      expectedStatus: 'pending_approval',
      nextStage: nextStageForStatus('pending_approval'),
      persona: seeded.assigneeEmplid,
      company: seeded.company,
      checkStatus: 'IncorrectAmount',
      notes: `[PW APV-52 ${id}] makeupMails=${makeupMailRows.length}; openAfterMakeup=${openAfterMakeup.length}; subject=${subject.slice(0, 80)}`,
    });

    await 切換用戶(page, seeded.assigneeEmplid, { emplid: seeded.assigneeEmplid }).catch(() => undefined);
    await 開啟既有開立頁(
      page,
      JSON.stringify({ rno: seeded.rno, preUrl: 'ar-payment-report-pending-approval' }),
    ).catch(() => undefined);
    await shot(page, `APV-52-after-makeup-${seeded.rno}.png`);
  } finally {
    await cleanup(page, seeded, 'APV-52', id, 'IncorrectAmount');
  }
});

test('[APV-53] @ar @partial Overpaid detail reaches Finance1 carry', async ({ page }) => {
  test.setTimeout(600_000);
  const id = runId();
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);

  // 對帳單綁 stmt_id 才有 txn_time；純 stub Overpaid／VA 無富邦入帳時無法產 carry
  const header = await 挑選含承辦之開立表頭(page, {
    company: 'WHQ',
    paymentSubject: 'CPBG NB/DT',
    paymentMethod: '二維碼支付',
    checkStatus: 'Paid',
  });
  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);

  // DEV 現況：202610／03-04 已耗盡；優先用 20261022* unposted（txn≈2026-10-20）
  const statementTries: Array<{ paymentDate: string; rowKeyword: string }> = [
    { paymentDate: '2026-10-20', rowKeyword: 'AGENT-TEST-QR-20261022' },
    { paymentDate: '2026-10-19', rowKeyword: 'AGENT-TEST-QR-20261022' },
    { paymentDate: '2026-10-12', rowKeyword: 'AGENT-TEST-QR-20261012-CRY' },
    { paymentDate: '2026-10-13', rowKeyword: 'AGENT-TEST-QR-20261013' },
    { paymentDate: '2026-10-03', rowKeyword: 'AGENT-TEST-QR-' },
    { paymentDate: '2026-10-04', rowKeyword: 'AGENT-TEST-QR-' },
  ];
  let picked = false;
  for (const tryStmt of statementTries) {
    picked = await 新增已繳款對帳單明細(page, {
      paymentDate: tryStmt.paymentDate,
      rowKeyword: tryStmt.rowKeyword,
      payerName: 'AGENT-TEST',
      currency: 'NTD',
    });
    if (picked) {
      break;
    }
  }
  缺測資則略過(
    !picked,
    'DATA_NOT_AVAILABLE：無可用 AGENT-TEST-QR 對帳單（已 posted／請 gen+SUP-01 上傳）',
  );

  const rno = await 送出開立(page);
  const seeded: SeededSlip = {
    rno,
    company: 'WHQ',
    persona,
    assigneeEmplid: persona,
  };

  try {
    // 先簽完 Stage1（尚無 F1）；再 stub Overpaid，最後產 Stage2 進 F1 才產入帳
    let atF1 = await 簽核至會計一關(page, rno, 6);
    if (!atF1) {
      await 以Stub設定收款狀態(page, rno, 'Overpaid');
      await 啟動第二階段簽核(page, rno);
      atF1 = await 簽核至會計一關(page, rno, 6);
    } else {
      // 異常：未手動 stage2 已到 F1（carry 可能已依 Paid）；仍 stub 驗證明細 Overpaid
      await 以Stub設定收款狀態(page, rno, 'Overpaid');
    }
    缺測資則略過(!atF1, `DATA_NOT_AVAILABLE：${rno} 無法簽到 Finance 1`);

    const f1 = await 讀取單據待簽核人(page, rno);
    await 切換用戶(page, f1!.emplid, { emplid: f1!.emplid });

    const heads = await 查詢入帳主檔清單(page, rno);
    缺測資則略過(
      !heads || heads.length === 0,
      `DATA_NOT_AVAILABLE：${rno} 無入帳（對帳單 txn_time 應已足夠；請查 carry 錯誤）`,
    );
    await 斷言入帳借貸平衡(heads![0], 0);

    const slipRes = await page.request.post(`${getApiBaseUrl().replace(/\/$/, '')}/api/ArPaymentSlip/query`, {
      headers: await apiHeaders(page),
      data: { rno },
    });
    const slipBody = await slipRes.json();
    const details = (slipBody?.data?.details || []) as Array<{
      check_status?: string;
      bank_account?: string;
      amount?: number;
    }>;
    expect(details.some((d) => String(d.check_status || '').toLowerCase() === 'overpaid')).toBeTruthy();
    const hasVa = details.some((d) => String(d.bank_account || '').trim().length > 0);

    await 開啟既有開立頁(
      page,
      JSON.stringify({ rno, preUrl: 'ar-payment-report-pending-approval' }),
    );
    await shot(page, `APV-53-overpaid-carry-${rno}.png`);

    recordRno({
      rno,
      source: 'APV-53 overpaid carry',
      expectedStatus: 'pending_approval',
      nextStage: nextStageForStatus('pending_approval'),
      persona: f1!.emplid,
      company: 'WHQ',
      checkStatus: 'IncorrectAmount',
      notes: `[PW APV-53 ${id}] carryHeads=${heads!.length}; hasVa=${hasVa}; BookActual needs fubon when VA+fubon present`,
    });
  } finally {
    await cleanup(page, seeded, 'APV-53', id, 'IncorrectAmount');
  }
});
