/** 原中文檔名：讀取繳款單狀態 — 讀取繳款單狀態 */
import { Page, test } from '@playwright/test';
import { getApiBaseUrl } from '../../../utils/env';

/**
 * 以 API 查詢繳款單 head.status（POST /api/ArPaymentSlip/query）
 */
export async function 讀取繳款單狀態(page: Page, rno: string): Promise<string> {
  return await test.step(`read slip status ${rno}`, async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const url = `${apiBase}/api/ArPaymentSlip/query`;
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
    const res = await page.request.post(url, { headers, data: { rno } });
    if (!res.ok()) {
      throw new Error(`DATA_NOT_AVAILABLE：查單據狀態失敗 HTTP ${res.status()}（${rno}）`);
    }
    const body = await res.json().catch(() => null);
    if (!body || body.status !== 1) {
      throw new Error(`DATA_NOT_AVAILABLE：查單據狀態失敗：${body?.message || 'unknown'}（${rno}）`);
    }
    const status = body?.data?.head?.status || '';
    return String(status).toLowerCase();
  });
}
