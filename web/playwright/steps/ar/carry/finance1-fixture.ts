/** 中文名稱：會計一關入帳測資 — 取得停在 Finance 1 待簽、入帳 Unposted 且待簽人具管理角色的 WHQ Paid 單（沿用 ledger 或走真實流程新建） */
import { expect, Page, test } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl } from '../../../utils/env';
import { loadRnoLedger, nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶 } from '../../common/switch-user';
import { 缺測資則略過 } from '../../common/skip-if-no-data';
import { 開啟開立頁, 填寫開立表頭, 挑選含承辦之開立表頭, 送出開立 } from '../issue';
import { 讀取單據待簽核人, 讀取繳款單狀態 } from '../approval';
import { 新增已繳款對帳單明細 } from './add-paid-statement-line';
import { 啟動第二階段簽核, 簽核至會計一關 } from './approve-to-finance1';

/** 與 carry-view-edit 共用的 ledger 來源字串，兩邊建立的 fixture 互通 */
export const 會計一關測資來源 = 'CRY group10 carry fixture';
const 已送出來源 = `${會計一關測資來源} submitted`;
const COMPANY = 'WHQ';
const STATEMENT_DATE = '2026-10-12';
const MANAGE_ROLES = ['Admin', 'AR_Finance', 'AR_FinanceAdmin'];
const FINANCE1_STEP = /^finance\s*1$/i;

export type 會計一關測資 = {
  rno: string;
  finance1: string;
};

export type 會計一關測資選項 = {
  /** 申請人 persona（工號） */
  persona: string;
  /** 依序嘗試的 AGENT-TEST-QR 對帳單關鍵字 */
  statementKeywords: string[];
  /** 排除的單號（例如已被其他案例改壞） */
  excludeRnos?: string[];
};

/**
 * 沿用 ledger 中仍有效的 fixture；沒有則以真實流程開 Paid 單、簽至 Finance 1 並驗證
 */
export async function 取得會計一關入帳測資(page: Page, options: 會計一關測資選項): Promise<會計一關測資> {
  return await test.step('resolve Finance 1 carry fixture', async () => {
    const excluded = new Set(options.excludeRnos || []);
    const entries = loadRnoLedger().entries.filter((entry) => entry.lifecycle === 'available' && !excluded.has(entry.rno));
    for (const entry of entries.filter((candidate) => candidate.source === 會計一關測資來源)) {
      const verified = await 驗證會計一關測資(page, entry.rno);
      if (verified) {
        return verified;
      }
    }
    for (const entry of entries.filter((candidate) => candidate.source === 已送出來源)) {
      if (await 讀取繳款單狀態(page, entry.rno) === 'pending_approval') {
        return await 簽至會計一關並驗證(page, entry.rno, 'resumed from submitted ledger entry');
      }
    }
    return await 新建會計一關測資(page, options);
  });
}

/**
 * 以 Finance 1 待簽人身分確認：具管理角色、可編輯、入帳全為 Unposted；不符回 null
 */
export async function 驗證會計一關測資(page: Page, rno: string): Promise<會計一關測資 | null> {
  const assignee = await 讀取單據待簽核人(page, rno).catch(() => null);
  if (!assignee?.emplid || !FINANCE1_STEP.test(assignee.stepname)) {
    return null;
  }
  await 切換至工號(page, assignee.emplid);
  if (!await 具管理角色(page)) {
    return null;
  }
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const response = await page.request.get(`${apiBase}/api/ArCashCarry/detail?rno=${encodeURIComponent(rno)}`, {
    headers: await apiSessionHeaders(page),
  });
  const body = await response.json().catch(() => null);
  const heads: { postStatus?: string }[] = body?.data?.heads || [];
  if (body?.status !== 1 || !body.data.canEdit || heads.length === 0 || heads.some((head) => head.postStatus !== 'Unposted')) {
    return null;
  }
  return { rno, finance1: assignee.emplid };
}

/**
 * 切換至指定工號並確認 session 身分已變更
 */
export async function 切換至工號(page: Page, emplid: string): Promise<void> {
  expect(String(emplid || '').trim(), '切換工號不可為空').not.toBe('');
  await page.goto('/ers/home');
  await 切換用戶(page, emplid, { emplid });
  const current = await page.evaluate(() => localStorage.getItem('sessionChangeUserNo') || localStorage.getItem('userId') || '');
  expect(String(current || '').trim().toLowerCase(), `Switch must change identity to ${emplid}`)
    .toBe(emplid.trim().toLowerCase());
}

/**
 * 目前身分是否具繳款管理角色（需瀏覽器 session，匿名一律 false）
 */
export async function 具管理角色(page: Page): Promise<boolean> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const response = await page.request.post(`${apiBase}/api/Auth/isAuthRole`, {
    headers: await apiSessionHeaders(page), data: MANAGE_ROLES,
  });
  expect(response.ok(), 'Role lookup HTTP').toBeTruthy();
  return (await response.json()) === true;
}

/**
 * 真實流程：WHQ／二維碼支付／CPBG NB/DT Paid 單綁 AGENT-TEST 對帳單送出
 */
async function 新建會計一關測資(page: Page, options: 會計一關測資選項): Promise<會計一關測資> {
  await 切換至工號(page, options.persona);
  const header = await 挑選含承辦之開立表頭(page, {
    company: COMPANY, paymentSubject: 'CPBG NB/DT', paymentMethod: '二維碼支付', checkStatus: 'Paid',
  });
  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);
  let picked = '';
  for (const keyword of options.statementKeywords) {
    if (await 新增已繳款對帳單明細(page, {
      paymentDate: STATEMENT_DATE, rowKeyword: keyword, payerName: 'AGENT-TEST CRY', currency: 'NTD',
    })) {
      picked = keyword;
      break;
    }
  }
  缺測資則略過(!picked, `DATA_NOT_AVAILABLE：${options.statementKeywords.join('/')} statements are all bound; ` +
    'regenerate with gen-whq-qr-statement.mjs and upload via SUP-01');
  const rno = await 送出開立(page);
  recordRno({
    rno, source: 已送出來源, expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'), persona: options.persona, company: COMPANY, checkStatus: 'Paid',
    notes: `statement ${picked} consumed`,
  });
  return await 簽至會計一關並驗證(page, rno, `statement ${picked}`);
}

/**
 * 簽至 Finance 1 並驗證入帳可由管理角色待簽人編輯，成功後寫入 ledger
 */
async function 簽至會計一關並驗證(page: Page, rno: string, note: string): Promise<會計一關測資> {
  await page.goto('/ers/home');
  let atFinance1 = await 簽核至會計一關(page, rno);
  if (!atFinance1) {
    await 啟動第二階段簽核(page, rno);
    atFinance1 = await 簽核至會計一關(page, rno);
  }
  expect(atFinance1, `Fixture ${rno} must reach Finance 1`).toBe(true);
  const verified = await 驗證會計一關測資(page, rno);
  expect(verified, `Fixture ${rno} must have a manager Finance 1 assignee and Unposted carry ` +
    '(see 04-finance1-manager-role.sql)').not.toBeNull();
  recordRno({
    rno, source: 會計一關測資來源, expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'), persona: verified!.finance1, company: COMPANY,
    checkStatus: 'Paid', notes: `Finance 1 pending with Unposted carry; ${note}`,
  });
  return verified!;
}
