/** 以 API 改收款狀態（DEBUG stub）並產生第二階段簽核 */
import { Page, test, expect } from '@playwright/test';
import { getApiBaseUrl } from '../../../utils/env';

/**
 * 組帶瀏覽器 Bearer／MockUserId 的 API headers
 */
async function buildApiHeaders(page: Page): Promise<Record<string, string>> {
  const session = await page
    .evaluate(() => ({
      token: localStorage.getItem('accessToken') || sessionStorage.getItem('accessToken') || '',
      mockUserId: localStorage.getItem('MockUserId') || localStorage.getItem('userId') || '',
    }))
    .catch(() => ({ token: '', mockUserId: '' }));

  const headers: Record<string, string> = {
    Accept: 'application/json',
    'Content-Type': 'application/json',
  };
  if (session.token) {
    headers.Authorization = `Bearer ${session.token}`;
  }
  if (session.mockUserId) {
    headers.MockUserId = session.mockUserId;
  }
  return headers;
}

/**
 * PUT /api/ArPaymentApproval/stub/check-status（僅本機 DEBUG）
 */
export async function 以Stub設定收款狀態(page: Page, rno: string, checkStatus: string): Promise<void> {
  await test.step(`stub check-status ${rno} → ${checkStatus}`, async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const url =
      `${apiBase}/api/ArPaymentApproval/stub/check-status` +
      `?rno=${encodeURIComponent(rno)}&check_status=${encodeURIComponent(checkStatus)}`;
    const res = await page.request.put(url, { headers: await buildApiHeaders(page) });
    expect(res.ok(), `stub/check-status HTTP ${res.status()}`).toBeTruthy();
    const body = await res.json().catch(() => null);
    expect(body?.status, `stub/check-status：${body?.message || 'unknown'}`).toBe(1);
  });
}

/**
 * POST /api/ArPaymentApproval/reject（指定簽核人工號；測後清理用）
 */
export async function 以API駁回(page: Page, rno: string, approverEmplid: string, comment: string): Promise<void> {
  await test.step(`reject ${rno} by ${approverEmplid}`, async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const res = await page.request.post(`${apiBase}/api/ArPaymentApproval/reject`, {
      headers: await buildApiHeaders(page),
      data: { rno, approveremplid: approverEmplid, comment },
    });
    expect(res.ok(), `reject HTTP ${res.status()}`).toBeTruthy();
    const body = await res.json().catch(() => null);
    expect(body?.status, `reject：${body?.message || 'unknown'}`).toBe(1);
  });
}

/**
 * POST /api/ArPaymentApproval/return（UI 返回鈕隱藏時用於流程測試）
 */
export async function 以API返回(page: Page, rno: string, approverEmplid: string, comment: string): Promise<void> {
  await test.step(`return ${rno} by ${approverEmplid}`, async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const res = await page.request.post(`${apiBase}/api/ArPaymentApproval/return`, {
      headers: await buildApiHeaders(page),
      data: { rno, approveremplid: approverEmplid, comment },
    });
    expect(res.ok(), `return HTTP ${res.status()}`).toBeTruthy();
    const body = await res.json().catch(() => null);
    expect(body?.status, `return：${body?.message || 'unknown'}`).toBe(1);
  });
}

/**
 * POST /api/ArPaymentApproval/stage2?rno=
 */
export async function 呼叫產生第二階段(page: Page, rno: string): Promise<void> {
  await test.step(`generate stage2 ${rno}`, async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const url = `${apiBase}/api/ArPaymentApproval/stage2?rno=${encodeURIComponent(rno)}`;
    const res = await page.request.post(url, { headers: await buildApiHeaders(page) });
    expect(res.ok(), `stage2 HTTP ${res.status()}`).toBeTruthy();
    const body = await res.json().catch(() => null);
    expect(body?.status, `stage2：${body?.message || 'unknown'}`).toBe(1);
  });
}
