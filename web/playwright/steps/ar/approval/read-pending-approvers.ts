/** 原中文檔名：讀取單據待簽核人 — 讀取單據待簽核人與簽核流程 */
import { Page, test } from '@playwright/test';
import { getApiBaseUrl } from '../../../utils/env';

export type 單據待簽核人 = {
  emplid: string;
  name: string;
  stepname: string;
};

type ArApprovalFlowRow = {
  status?: string;
  step?: number;
  order?: number;
  stepname?: string;
  step_name?: string;
  aapproverrole?: string;
  aassignedemplid?: string;
  assignedname?: string;
  approveremplid?: string;
  approvername?: string;
  approvedate?: string;
  count?: number;
};

/**
 * 自單據簽核清單（ArPaymentApproval/flows）取目前 pending 關的指派人
 * 待簽核列表依 aassignedemplid 過濾，故切換帳號應對齊指派人而非已簽 approver
 */
export async function 讀取單據待簽核人(page: Page, rno: string): Promise<單據待簽核人 | null> {
  return await test.step(`read pending approvers ${rno}`, async () => {
    const flows = await 查詢單據簽核流程(page, rno);
    const pending = flows
      .filter((f) => String(f.status || '').toLowerCase() === 'pending_approval')
      .sort((a, b) => Number(a.order || a.step || 0) - Number(b.order || b.step || 0));

    const row = pending[0];
    if (!row) {
      return null;
    }

    const emplid = firstAssigneeId(row.aassignedemplid) || firstAssigneeId(row.approveremplid);
    const name =
      firstAssigneeName(row.assignedname) ||
      firstAssigneeName(row.approvername) ||
      emplid;
    if (!emplid) {
      return null;
    }

    return {
      emplid,
      name: name || emplid,
      stepname: String(row.stepname || '').trim(),
    };
  });
}

/**
 * 呼叫 GET /api/ArPaymentApproval/flows?rno=
 * 優先帶瀏覽器 Bearer；本機 DEBUG AllowAnonymous 時亦可無 token
 */
export async function 查詢單據簽核流程(page: Page, rno: string): Promise<ArApprovalFlowRow[]> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const url = `${apiBase}/api/ArPaymentApproval/flows?rno=${encodeURIComponent(rno)}`;

  const session = await page
    .evaluate(() => ({
      token: localStorage.getItem('accessToken') || sessionStorage.getItem('accessToken') || '',
      mockUserId: localStorage.getItem('MockUserId') || localStorage.getItem('userId') || '',
    }))
    .catch(() => ({ token: '', mockUserId: '' }));

  const headers: Record<string, string> = { Accept: 'application/json' };
  if (session.token) {
    headers.Authorization = `Bearer ${session.token}`;
  }
  if (session.mockUserId) {
    headers.MockUserId = session.mockUserId;
  }

  const res = await page.request.get(url, { headers });
  if (!res.ok()) {
    throw new Error(`DATA_NOT_AVAILABLE：查簽核清單失敗 HTTP ${res.status()}（${rno}）`);
  }

  const body = await res.json().catch(() => null);
  if (!body || body.status !== 1) {
    throw new Error(
      `DATA_NOT_AVAILABLE：查簽核清單失敗：${body?.message || 'unknown'}（${rno}）`,
    );
  }

  return Array.isArray(body.data) ? (body.data as ArApprovalFlowRow[]) : [];
}

function firstAssigneeId(raw?: string): string {
  if (!raw) {
    return '';
  }
  return String(raw)
    .split(/[;,]/)
    .map((s) => s.trim())
    .find(Boolean) || '';
}

function firstAssigneeName(raw?: string): string {
  if (!raw) {
    return '';
  }
  return String(raw)
    .split(/[;,]/)
    .map((s) => s.trim())
    .find(Boolean) || '';
}
