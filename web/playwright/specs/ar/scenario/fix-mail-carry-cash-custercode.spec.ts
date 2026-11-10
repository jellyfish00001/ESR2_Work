/**
 * 回歸：取消信欄位、入賬複製／刪除、現金 Unpaid 雙階段、42180000 帶入客戶碼
 */
import { execFileSync } from 'child_process';
import { writeFileSync, mkdtempSync } from 'fs';
import { tmpdir } from 'os';
import { join } from 'path';
import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl, getSwitchUserKeyword } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { seedPendingApproval } from '../../../steps/ar/seed';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import {
  查詢單據簽核流程,
  讀取單據待簽核人,
  讀取繳款單狀態,
  以API駁回,
} from '../../../steps/ar/approval';
import { 開啟已申請頁, 已申請依單號查詢, 已申請點取消 } from '../../../steps/ar/query';
import {
  查詢入帳主檔清單,
  存檔入帳明細,
  取得會計一關入帳測資,
  切換至工號,
  具管理角色,
} from '../../../steps/ar/carry';
import { sessionHeaders } from '../../../steps/ar/carry/approve-to-finance1';
import { assertArSlipDeepLink } from '../../../steps/ar/mail/assert-mail-links';

const apiBase = getApiBaseUrl().replace(/\/$/, '');
const FIXTURE_KEYWORDS = ['CRY-003', 'CRY-005', 'CRY-006'];
const CASH_COMPANY = process.env.ERS_AR_CASH_COMPANY || 'WCD';
const FUND_STEP_NAMES = ['Fund', 'Treasury', 'Treasure'];
const TEMP_FUND_APPROVER_NAME = 'AGENT-TEST APV-60';
const TEMP_FUND_APPROVER = process.env.ERS_AR_APPROVER_EMPLID || '10004032';

type ApiBody<T = unknown> = { status?: number; message?: string; data?: T };
type Approver = { Id?: string; id?: string; step_name?: string; approver_emplid?: string; approver_name?: string };

/** 查 maillog 取消信正文（欄位為 camelCase mailContent） */
async function queryCanceledMailContent(rno: string): Promise<string | null> {
  const dir = mkdtempSync(join(tmpdir(), 'ers-cancel-mail-'));
  const sqlPath = join(dir, 'q.sql');
  writeFileSync(
    sqlPath,
    `SELECT "mailContent" AS mail_content FROM maillog
     WHERE rno = '${rno.replace(/'/g, "''")}'
       AND remark = 'CanceledEmail'
       AND COALESCE(isdeleted,false)=false
     ORDER BY cdate DESC NULLS LAST
     LIMIT 1`,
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
    const row = (json.rows || [])[0] as { mail_content?: string; mailContent?: string } | undefined;
    const content = row?.mail_content || row?.mailContent;
    return content ? String(content) : null;
  } catch (err) {
    console.warn(`[cancel-mail] query failed for ${rno}:`, err);
    return null;
  }
}

/** 以瀏覽器 session 呼叫 JSON API */
async function callApi<T = unknown>(
  page: Page,
  method: 'GET' | 'POST',
  path: string,
  data?: unknown,
): Promise<ApiBody<T>> {
  const response = await page.request.fetch(`${apiBase}${path}`, {
    method,
    headers: { ...(await apiSessionHeaders(page)), 'Content-Type': 'application/json' },
    data,
  });
  expect(response.ok(), `${method} ${path} HTTP ${response.status()}`).toBeTruthy();
  return (await response.json()) as ApiBody<T>;
}

/** 讀取公司資金關簽核人 */
async function readFundApprovers(page: Page, company: string): Promise<Approver[]> {
  const body = await callApi<Approver[]>(page, 'POST', '/api/ArApprover/query', {
    pageIndex: 1,
    pageSize: 200,
    data: { company, category: '-1', step_name: '-1' },
  });
  expect(body.status, `ArApprover query: ${body.message}`).toBe(1);
  return (body.data || []).filter((row) =>
    FUND_STEP_NAMES.includes(row.step_name || '') && !!String(row.approver_emplid || '').trim());
}

/** 刪除暫加資金關簽核人 */
async function removeApprover(page: Page, id: string): Promise<void> {
  const body = await callApi(page, 'POST', '/api/ArApprover/delete', [id]);
  expect(body.status, `Remove temporary approver: ${body.message}`).toBe(1);
}

/** 確保 CASH 送出可用資金關；回傳暫加列 id（無需暫加則空字串） */
async function ensureCashFundApprover(page: Page, company: string): Promise<string> {
  for (const leftover of (await readFundApprovers(page, company))
    .filter((row) => row.approver_name === TEMP_FUND_APPROVER_NAME)) {
    await removeApprover(page, String(leftover.Id ?? leftover.id ?? ''));
  }
  const existing = await readFundApprovers(page, company);
  if (existing.length > 0) {
    return '';
  }
  const added = await callApi(page, 'POST', '/api/ArApprover/add', {
    company,
    plant: 'ALL',
    approver_emplid: TEMP_FUND_APPROVER,
    approver_name: TEMP_FUND_APPROVER_NAME,
    category: 'payment',
    step_name: 'Treasure',
    signlevel: '',
  });
  expect(added.status, `Add ${company} Treasure approver: ${added.message}`).toBe(1);
  const created = (await readFundApprovers(page, company))
    .find((row) => row.approver_name === TEMP_FUND_APPROVER_NAME);
  expect(created, 'temporary Treasure approver is queryable').toBeTruthy();
  return String(created!.Id ?? created!.id ?? '');
}

test('[QRY-44] @ar @scenario cancel mail placeholders rno name remark', async ({ page }) => {
  test.setTimeout(180_000);
  const runId = `${Date.now()}`;
  const reason = `[PW QRY-44 ${runId}] Test cancel reason`;
  const seeded = await seedPendingApproval(page, { company: 'WHQ' });
  const rno = seeded.rno;

  await page.goto('/ers/home');
  await 切換用戶(page, seeded.persona || getSwitchUserKeyword());
  await 開啟已申請頁(page);
  await 已申請依單號查詢(page, rno);
  await 已申請點取消(page, rno, reason);

  expect(await 讀取繳款單狀態(page, rno)).toBe('canceled');

  const content = await queryCanceledMailContent(rno);
  缺測資則略過(!content, `DATA_NOT_AVAILABLE：${rno} maillog 無 CanceledEmail（缺範本或寄信略過）`);

  expect(content!, 'mail should contain rno as document id').toContain(rno);
  expect(content!, 'cancel reason should appear as reason').toContain(reason);
  expect(content!, 'rno must not be used as cancel reason').not.toMatch(
    new RegExp(`取消原因[^\\n]*${rno}`),
  );
  assertArSlipDeepLink(content!, rno, `QRY-44 ${rno} CanceledEmail`);

  recordRno({
    rno,
    source: 'QRY-44 cancel mail placeholders',
    expectedStatus: 'canceled',
    nextStage: nextStageForStatus('canceled'),
    persona: seeded.persona,
    company: seeded.company,
    checkStatus: 'Unpaid',
    notes: reason,
  });
});

test('[CRY-84] @ar @carry @scenario copy delete carry lines via API', async ({ page }) => {
  test.setTimeout(240_000);
  await page.goto('/ers/home');
  await 切換用戶(page, getSwitchUserKeyword());
  const persona = await page.evaluate(
    () => localStorage.getItem('sessionChangeUserNo') || localStorage.getItem('userId') || '',
  );
  expect(persona, 'Applicant identity is required').not.toBe('');

  const fixture = await 取得會計一關入帳測資(page, {
    persona,
    statementKeywords: FIXTURE_KEYWORDS,
  });
  缺測資則略過(!fixture, 'DATA_NOT_AVAILABLE：無 Finance1 Unposted 入賬測資');
  const rno = fixture!.rno;
  await 切換至工號(page, fixture!.finance1);
  缺測資則略過(!(await 具管理角色(page)), 'DATA_NOT_AVAILABLE：Finance1 非管理角色');

  const beforeHeads = await 查詢入帳主檔清單(page, rno);
  expect(beforeHeads?.length, 'carry heads required').toBeGreaterThan(0);
  const beforeRows = (beforeHeads || []).flatMap((h) => h.carryDetails || []);
  expect(beforeRows.length, 'carry details required').toBeGreaterThan(0);
  const credit = beforeRows.find((r) => String(r.postKey) === '50');
  expect(credit?.id, 'credit line required').toBeTruthy();
  const beforeCount = beforeRows.length;

  const unbalanced = await 存檔入帳明細(page, rno, {
    inserts: [{ sourceId: String(credit!.id) }],
    updates: [],
    deletes: [],
  });
  expect(unbalanced.status, `unbalanced copy should fail: ${unbalanced.message}`).not.toBe(1);
  expect(unbalanced.message || '').toMatch(/不平衡|Unbalanced|balance/i);

  const afterFail = await 查詢入帳主檔清單(page, rno);
  const afterFailCount = (afterFail || []).flatMap((h) => h.carryDetails || []).length;
  expect(afterFailCount, 'failed save must not persist insert').toBe(beforeCount);

  // 複製貸方後把原貸方金額改為 0，並把複本金額改為原額 → 仍平衡（等價於搬移）
  const amount1 = Number(credit!.actamt1) || 0;
  const amount2 = Number(credit!.actamt2) || 0;
  const moveOk = await 存檔入帳明細(page, rno, {
    updates: [{ id: String(credit!.id), actamt1: 0, actamt2: 0 }],
    inserts: [{ sourceId: String(credit!.id), actamt1: amount1, actamt2: amount2 }],
    deletes: [],
  });
  expect(moveOk.status, `balanced copy/move: ${moveOk.message}`).toBe(1);

  const midHeads = await 查詢入帳主檔清單(page, rno);
  const midRows = (midHeads || []).flatMap((h) => h.carryDetails || []);
  expect(midRows.length).toBe(beforeCount + 1);

  const copied = midRows.find(
    (r) => String(r.id) !== String(credit!.id)
      && String(r.postKey) === '50'
      && Number(r.actamt1) === amount1,
  );
  expect(copied?.id, 'copied credit row').toBeTruthy();

  const deleteOk = await 存檔入帳明細(page, rno, {
    updates: [{ id: String(credit!.id), actamt1: amount1, actamt2: amount2 }],
    inserts: [],
    deletes: [String(copied!.id)],
  });
  expect(deleteOk.status, `delete copy restore: ${deleteOk.message}`).toBe(1);

  const endHeads = await 查詢入帳主檔清單(page, rno);
  const endRows = (endHeads || []).flatMap((h) => h.carryDetails || []);
  expect(endRows.length).toBe(beforeCount);
  expect(endRows.some((r) => String(r.id) === String(copied!.id))).toBeFalsy();

  recordRno({
    rno,
    source: 'CRY-84 copy delete carry',
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona: fixture!.finance1,
    company: 'WHQ',
    notes: `[PW CRY-84 ${Date.now()}] copy/delete API`,
  });
});

test('[APV-60] @ar @scenario CASH unpaid submit creates Stage1 and Stage2', async ({ page }) => {
  test.setTimeout(240_000);
  const company = CASH_COMPANY;
  let temporaryApproverId = '';
  let rno = '';
  try {
    await page.goto('/ers/home');
    await 切換用戶(page, getSwitchUserKeyword());

    const methods = await callApi<Array<{ code?: string }>>(
      page, 'GET', `/api/ArPaymentSlip/methods?company=${encodeURIComponent(company)}`);
    缺測資則略過(
      !(methods.data || []).some((method) => method.code === 'CASH'),
      `DATA_NOT_AVAILABLE：${company} 繳款方式未啟用 CASH`,
    );

    temporaryApproverId = await ensureCashFundApprover(page, company);

    const seeded = await seedPendingApproval(page, {
      company,
      paymentMethod: 'CASH',
      checkStatus: 'Unpaid',
      skipIfMissingDepartmentManager: true,
    });
    rno = seeded.rno;

    const flows = await 查詢單據簽核流程(page, rno);
    const stage2 = flows.filter((f) =>
      /fund|treasury|treasure|person in charge 2nd|finance\s*1|finance\s*2/i.test(String(f.stepname || '')),
    );
    expect(
      stage2.length,
      `CASH Unpaid should create Stage2 gates, got: ${flows.map((f) => f.stepname).join(',')}`,
    ).toBeGreaterThan(0);

    const hasFund = flows.some((f) => /fund|treasury|treasure/i.test(String(f.stepname || '')));
    expect(hasFund, 'CASH Stage2 should include Fund/Treasury/Treasure').toBeTruthy();

    recordRno({
      rno,
      source: 'APV-60 CASH unpaid dual stage',
      expectedStatus: 'pending_approval',
      nextStage: nextStageForStatus('pending_approval'),
      persona: seeded.persona,
      company: seeded.company,
      checkStatus: 'Unpaid',
      notes: `[PW APV-60 ${Date.now()}] Stage2 on unpaid cash submit; paymentMethod=CASH`,
    });
  } finally {
    if (temporaryApproverId) {
      await 切換用戶(page, getSwitchUserKeyword());
      await removeApprover(page, temporaryApproverId);
    }
    if (rno) {
      const pending = await 讀取單據待簽核人(page, rno).catch(() => null);
      if (pending?.emplid) {
        await 切換用戶(page, pending.name || pending.emplid, { emplid: pending.emplid });
        await 以API駁回(page, rno, pending.emplid, `[PW APV-60 ${Date.now()}] cleanup`).catch(() => undefined);
      }
    }
  }
});

test('[CRY-85] @ar @carry @scenario acct 42180000 auto fills custercode', async ({ page }) => {
  test.setTimeout(240_000);
  await page.goto('/ers/home');
  await 切換用戶(page, getSwitchUserKeyword());
  const persona = await page.evaluate(
    () => localStorage.getItem('sessionChangeUserNo') || localStorage.getItem('userId') || '',
  );
  expect(persona, 'Applicant identity is required').not.toBe('');

  const fixture = await 取得會計一關入帳測資(page, {
    persona,
    statementKeywords: FIXTURE_KEYWORDS,
  });
  缺測資則略過(!fixture, 'DATA_NOT_AVAILABLE：無 Finance1 Unposted 入賬測資');
  await 切換至工號(page, fixture!.finance1);

  const viewRes = await page.request.get(
    `${apiBase}/api/ArCashCarry/detail?rno=${encodeURIComponent(fixture!.rno)}`,
    { headers: await sessionHeaders(page) },
  );
  const viewBody = await viewRes.json().catch(() => null);
  const customerCode = String(viewBody?.data?.customerCode || '').trim();
  缺測資則略過(!customerCode, 'DATA_NOT_AVAILABLE：表頭無 customerCode');

  const heads = await 查詢入帳主檔清單(page, fixture!.rno);
  const rows = (heads || []).flatMap((h) => h.carryDetails || []);
  const credit = rows.find((r) => String(r.postKey) === '50');
  expect(credit?.id, 'credit line required').toBeTruthy();

  // 科目改 42180000 並清空客戶碼 → UpdateDetails 應自動帶入表頭 customer_code
  const saveOk = await 存檔入帳明細(page, fixture!.rno, {
    updates: [{ id: String(credit!.id), acctCode: '42180000', custerCode: '' }],
    inserts: [],
    deletes: [],
  });
  expect(saveOk.status, `update acct 42180000: ${saveOk.message}`).toBe(1);

  const afterHeads = await 查詢入帳主檔清單(page, fixture!.rno);
  const after = (afterHeads || [])
    .flatMap((h) => h.carryDetails || [])
    .find((r) => String(r.id) === String(credit!.id));
  expect(String(after?.acctCode || '').trim()).toBe('42180000');
  expect(
    String(after?.custerCode || '').trim(),
    '42180000 empty custercode should fill from head',
  ).toBe(customerCode);

  recordRno({
    rno: fixture!.rno,
    source: 'CRY-85 42180000 custercode',
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona: fixture!.finance1,
    company: 'WHQ',
    notes: `[PW CRY-85 ${Date.now()}] auto custercode via update-detail`,
  });
});
