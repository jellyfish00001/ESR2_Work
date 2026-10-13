/** 中文名稱：上傳銀行對帳單 — 以目前登入 session 呼叫 /api/ArBankStmt/upload（同 ar-bank-stmt 頁上傳） */
import { readFileSync } from 'node:fs';
import { basename } from 'node:path';
import { Page, test } from '@playwright/test';
import { getApiBaseUrl } from '../../../utils/env';

export interface 對帳單上傳參數 {
  company: string;
  /** qr／icbc／ccb／unified */
  stmtType: string;
  /** qr／icbc 不帶幣別（同頁面行為，送空字串） */
  currency?: string;
  filePath: string;
}

/**
 * 上傳銀行對帳單 Excel，回傳 API message（成功時為匯入筆數訊息）
 */
export async function 上傳銀行對帳單(page: Page, param: 對帳單上傳參數): Promise<string> {
  return await test.step(`upload bank statement ${param.company}/${param.stmtType}`, async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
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

    const res = await page.request.post(`${apiBase}/api/ArBankStmt/upload`, {
      headers,
      multipart: {
        company: param.company,
        stmtType: param.stmtType,
        currency: param.currency ?? '',
        file: {
          name: basename(param.filePath),
          mimeType: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
          buffer: readFileSync(param.filePath),
        },
      },
    });
    const body = await res.json().catch(() => null);
    if (!res.ok() || !body || body.status !== 1) {
      throw new Error(`對帳單上傳失敗 HTTP ${res.status()}：${body?.message || 'unknown'}`);
    }
    return String(body.message || body.data || '');
  });
}
