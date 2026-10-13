/** 原中文檔名：斷言明細虛擬帳號 — 斷言明細虛擬帳號／開立頁 QR */
import { Page, test, expect } from '@playwright/test';
import { getApiBaseUrl } from '../../../utils/env';
import { tRegex } from '../../../utils/i18n';

export interface 繳款單明細摘要 {
  bankAccounts: string[];
  company: string;
  status: string;
}

/**
 * 以 API 查詢繳款單明細的 bank_account 清單
 */
export async function 讀取繳款單明細虛擬帳號(page: Page, rno: string): Promise<繳款單明細摘要> {
  return await test.step(`read detail virtual accounts ${rno}`, async () => {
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
      throw new Error(`DATA_NOT_AVAILABLE：查單據明細失敗 HTTP ${res.status()}（${rno}）`);
    }
    const body = await res.json().catch(() => null);
    if (!body || body.status !== 1) {
      throw new Error(`DATA_NOT_AVAILABLE：查單據明細失敗：${body?.message || 'unknown'}（${rno}）`);
    }
    const head = body?.data?.head || {};
    const details = Array.isArray(body?.data?.details) ? body.data.details : [];
    const bankAccounts = details
      .map((d: { bank_account?: string }) => String(d?.bank_account || '').trim())
      .filter((v: string) => v.length > 0);
    return {
      bankAccounts,
      company: String(head.company || ''),
      status: String(head.status || '').toLowerCase(),
    };
  });
}

/**
 * 斷言明細應有（或不應有）虛擬帳號；可選檢查逾三萬拆帳分號形態
 */
export async function 斷言明細虛擬帳號(
  page: Page,
  rno: string,
  options: { expectPresent: boolean; expectSplitSemicolon?: boolean },
): Promise<string[]> {
  return await test.step(`assert detail virtual account present=${options.expectPresent}`, async () => {
    const summary = await 讀取繳款單明細虛擬帳號(page, rno);
    if (options.expectPresent) {
      expect(summary.bankAccounts.length, '應至少一筆 bank_account').toBeGreaterThan(0);
      if (options.expectSplitSemicolon) {
        const joined = summary.bankAccounts.join(';');
        expect(joined.includes(';') || summary.bankAccounts.length > 1, '逾三萬應拆多組帳號').toBeTruthy();
      }
    } else {
      expect(summary.bankAccounts.length, '不應寫入 bank_account').toBe(0);
    }
    return summary.bankAccounts;
  });
}

/**
 * 開立／唯讀頁可見虛擬帳號 QR 預覽鈕（TW 且 detail 有 bank_account）
 */
export async function 斷言開立頁可見虛擬帳號或QR(page: Page): Promise<void> {
  await test.step('assert issue page shows VA or QR', async () => {
    const btn = page.getByRole('button', { name: tRegex('virtual-account-qr') });
    await expect(btn.first()).toBeVisible({ timeout: 20_000 });
  });
}
