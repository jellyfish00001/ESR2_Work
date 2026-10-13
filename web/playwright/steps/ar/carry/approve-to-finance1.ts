/** 中文名稱：簽核至會計一關 — 啟動第二階段簽核並連續同意，停在 Finance 1 待簽（進關即產生入帳明細） */
import { Page, test } from '@playwright/test';
import { getApiBaseUrl } from '../../../utils/env';
import { apiSessionHeaders } from '../../../utils/api-session';
import { 切換至簽核人若可 } from '../../common/switch-user';
import { 讀取單據待簽核人 } from '../approval/read-pending-approvers';
import { 待簽核點進並同意 } from '../approval/approval-chain';

const FINANCE1_STEP = /^finance\s*1$/i;

/**
 * 呼叫 POST /api/ArPaymentApproval/stage2（目前無 Job，測試直接觸發）
 */
export async function 啟動第二階段簽核(page: Page, rno: string): Promise<void> {
  await test.step(`generate stage2 ${rno}`, async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const res = await page.request.post(
      `${apiBase}/api/ArPaymentApproval/stage2?rno=${encodeURIComponent(rno)}`,
      { headers: await sessionHeaders(page) },
    );
    const body = await res.json().catch(() => null);
    if (!res.ok() || !body || body.status !== 1) {
      throw new Error(`第二階段簽核產生失敗 HTTP ${res.status()}：${body?.message || 'unknown'}（${rno}）`);
    }
  });
}

/**
 * 依目前待簽人連續同意，直到待簽關為 Finance 1；回傳是否到達
 */
export async function 簽核至會計一關(page: Page, rno: string, maxRounds = 4): Promise<boolean> {
  return await 簽核至指定關卡(page, rno, FINANCE1_STEP, 'Finance 1', maxRounds);
}

/**
 * 依目前待簽人連續同意，直到待簽關名稱符合 step；回傳是否到達
 */
export async function 簽核至指定關卡(
  page: Page,
  rno: string,
  step: RegExp,
  stepLabel: string,
  maxRounds = 4,
): Promise<boolean> {
  return await test.step(`approve until ${stepLabel} pending ${rno}`, async () => {
    for (let i = 0; i < maxRounds; i++) {
      const assignee = await 讀取單據待簽核人(page, rno);
      if (!assignee?.emplid) {
        return false;
      }
      if (step.test(assignee.stepname)) {
        return true;
      }
      const switched = await 切換至簽核人若可(page, { rno });
      if (!switched) {
        return false;
      }
      await 待簽核點進並同意(page, rno, `Playwright 簽至 ${stepLabel} #${i + 1}`);
    }
    const last = await 讀取單據待簽核人(page, rno);
    return step.test(last?.stepname || '');
  });
}

/**
 * 以目前登入 session 組 API header（Bearer／MockUserId）
 */
export async function sessionHeaders(page: Page): Promise<Record<string, string>> {
  return await apiSessionHeaders(page);
}
