/** 原中文檔名：簽核主鏈組裝 — 簽核主鏈組裝：送出後切簽核人、連續同意至核准 */
import { Page, expect, test } from '@playwright/test';
import {
  getSwitchUserKeyword,
  loadIssueDetailFromEnv,
  loadIssueHeaderFromEnv,
} from '../../../utils/env';
import type { ArPaymentSlipDetailInput, ArPaymentSlipHeaderInput } from '../../../utils/env';
import { nextStageForStatus, recordRno } from '../../../utils/rno-ledger';
import { 切換用戶, 切換至簽核人若可 } from '../../common/switch-user';
import { 缺測資則略過 } from '../../common/skip-if-no-data';
import {
  開啟開立頁,
  開啟既有開立頁,
  填寫開立表頭,
  挑選含承辦之開立表頭,
  新增一筆明細,
  送出開立,
} from '../issue';
import { 讀取單據待簽核人, 查詢單據簽核流程 } from './read-pending-approvers';
import { 斷言可見簽核動作鈕, 填寫簽核意見, 同意簽核 } from './approval-actions';
import { 讀取繳款單狀態 } from './read-slip-status';
import { 斷言明細虛擬帳號 } from './assert-detail-virtual-account';
import { 簽核流程是否含主管關 } from './approval-step-check';

export interface 送出並切至簽核人結果 {
  rno: string;
  persona: string;
  assigneeEmplid: string;
  company: string;
  header: ArPaymentSlipHeaderInput;
}

/**
 * 申請人開立送出 → 讀待簽人 → 切換簽核人（含承辦事項）
 */
export async function 開立送出並切至簽核人(
  page: Page,
  options?: {
    source?: string;
    headerOverrides?: ArPaymentSlipHeaderInput;
    detailOverrides?: Partial<ArPaymentSlipDetailInput>;
  },
): Promise<送出並切至簽核人結果> {
  const persona = getSwitchUserKeyword();
  await page.goto('/ers/home');
  await 切換用戶(page, persona);

  const header = await 挑選含承辦之開立表頭(page, {
    ...loadIssueHeaderFromEnv(),
    checkStatus: 'Unpaid',
    ...options?.headerOverrides,
  });
  const detail = { ...loadIssueDetailFromEnv(), ...options?.detailOverrides };

  await 開啟開立頁(page);
  await 填寫開立表頭(page, header);
  await 新增一筆明細(page, detail);

  const rno = await 送出開立(page);
  const assignee = await 讀取單據待簽核人(page, rno);
  缺測資則略過(!assignee?.emplid, `DATA_NOT_AVAILABLE：送出後無 pending 指派人（${rno}）`);

  const source = options?.source || '開立送出並切至簽核人';
  recordRno({
    rno,
    source,
    expectedStatus: 'pending_approval',
    nextStage: nextStageForStatus('pending_approval'),
    persona,
    company: header.company,
    checkStatus: 'Unpaid',
  });

  const switched = await 切換至簽核人若可(page, { rno });
  缺測資則略過(!switched, `DATA_NOT_AVAILABLE：無法切換至簽核人 ${assignee!.emplid}`);

  return {
    rno,
    persona,
    assigneeEmplid: assignee!.emplid,
    company: header.company || '',
    header,
  };
}

/**
 * 以同頁 data query 開啟開立並同意（避開待簽核列表初始查詢競態）
 */
export async function 待簽核點進並同意(page: Page, rno: string, comment?: string): Promise<void> {
  await 開啟既有開立頁(
    page,
    JSON.stringify({ rno, preUrl: 'ar-payment-report-pending-approval' }),
  );
  await 斷言可見簽核動作鈕(page);
  if (comment) {
    await 填寫簽核意見(page, comment);
  }
  await 同意簽核(page);
}

/**
 * 同意後斷言關卡推進＋依 TW／主管關斷言 VA
 */
export async function 斷言同意後關卡與虛擬帳號(
  page: Page,
  rno: string,
  options: { companyHint?: string; source?: string; persona?: string },
): Promise<{ status: string; hasManagerGate: boolean }> {
  return await test.step('assert step and VA after approve', async () => {
    const afterFlows = await 查詢單據簽核流程(page, rno);
    const hasApproved = afterFlows.some((f) => String(f.status || '').toLowerCase() === 'approved');
    expect(hasApproved, '應至少有一筆 approved 關卡').toBeTruthy();

    const status = await 讀取繳款單狀態(page, rno);
    expect(['pending_approval', 'approved']).toContain(status);

    const hasManagerGate = await 簽核流程是否含主管關(page, rno);
    const company = (options.companyHint || '').toUpperCase();
    const isLikelyTw = !company || /^WHQ\b/.test(company) || company.includes('TW');

    if (status === 'approved') {
      if (isLikelyTw) {
        await 斷言明細虛擬帳號(page, rno, { expectPresent: true });
      } else {
        await 斷言明細虛擬帳號(page, rno, { expectPresent: false });
      }
    } else if (hasManagerGate && isLikelyTw) {
      await 斷言明細虛擬帳號(page, rno, { expectPresent: false });
    }

    recordRno({
      rno,
      source: options.source || '斷言同意後關卡與虛擬帳號',
      expectedStatus: status,
      nextStage: nextStageForStatus(status),
      persona: options.persona,
      company: options.companyHint,
      checkStatus: 'Unpaid',
      notes: `hasManagerGate=${hasManagerGate}`,
    });

    return { status, hasManagerGate };
  });
}

/**
 * 連續切簽核人並同意，直到無 pending 關、approved 或達上限；可指定簽核意見前綴
 * 每一輪都依 flows 切到當前待簽人（含第一輪，避免換身狀態漂移）
 */
export async function 連續同意至核准(
  page: Page,
  rno: string,
  maxRounds = 6,
  commentPrefix = 'Playwright 連續同意',
): Promise<string> {
  return await test.step(`approve repeatedly until approved ${rno}`, async () => {
    for (let i = 0; i < maxRounds; i++) {
      const status = await 讀取繳款單狀態(page, rno);
      if (status === 'approved') {
        return status;
      }
      const assignee = await 讀取單據待簽核人(page, rno);
      if (!assignee?.emplid) {
        return status;
      }
      const switched = await 切換至簽核人若可(page, { rno });
      if (!switched) {
        return status;
      }
      await 待簽核點進並同意(page, rno, `${commentPrefix} #${i + 1}`);
    }
    return 讀取繳款單狀態(page, rno);
  });
}

/**
 * 切到該單任一已同意關的簽核人（已簽核列表非管理帳號預設依簽核人過濾）
 */
export async function 切換至曾簽核人若可(page: Page, rno: string): Promise<boolean> {
  return await test.step(`switch to previous approver ${rno}`, async () => {
    const flows = await 查詢單據簽核流程(page, rno);
    const signed = flows.find((f) => {
      const st = String(f.status || '').toLowerCase();
      return st === 'approved' && !!(f.approveremplid || '').trim();
    });
    if (!signed?.approveremplid) {
      return false;
    }
    const emplid = String(signed.approveremplid)
      .split(/[;,]/)
      .map((s) => s.trim())
      .find(Boolean);
    if (!emplid) {
      return false;
    }
    const name = String(signed.approvername || emplid).split(/[;,]/)[0]?.trim() || emplid;
    await 切換用戶(page, name, { emplid });
    return true;
  });
}
