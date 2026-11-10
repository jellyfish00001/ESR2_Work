/** 以 API 改收款狀態（DEBUG stub）並產生第二階段簽核 */
import { Page, test, expect } from '@playwright/test';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl } from '../../../utils/env';

/**
 * 組帶畫面實際 Bearer／MockUserId 的 API headers（MSAL 下勿讀 localStorage accessToken）
 */
async function buildApiHeaders(page: Page): Promise<Record<string, string>> {
  const headers = await apiSessionHeaders(page);
  headers['Content-Type'] = 'application/json';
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
 * 呼叫產生第二階段並回傳 API 結果（不斷言成功；供預期失敗的案例）
 */
export async function 呼叫產生第二階段取結果(
  page: Page,
  rno: string,
): Promise<{ status?: number; message?: string }> {
  return await test.step(`generate stage2 ${rno} expecting result`, async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const url = `${apiBase}/api/ArPaymentApproval/stage2?rno=${encodeURIComponent(rno)}`;
    const res = await page.request.post(url, { headers: await buildApiHeaders(page) });
    expect(res.ok(), `stage2 HTTP ${res.status()}`).toBeTruthy();
    return (await res.json()) as { status?: number; message?: string };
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
