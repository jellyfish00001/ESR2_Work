/** 中文名稱：查詢入帳明細 — 呼叫 GET /api/ArCashCarry/detail 取回入帳主檔與明細（DR、SA 各最多一筆） */
import { Page, test } from '@playwright/test';
import { getApiBaseUrl } from '../../../utils/env';
import { sessionHeaders } from './approve-to-finance1';

export type 入帳明細列 = {
  item?: number;
  seq?: number;
  docTyp?: string;
  postKey?: string;
  acctCode?: string;
  actamt1?: number;
  actamt2?: number;
  ref2?: string;
  lineText?: string;
  asinmnt?: string;
  acctant?: string;
  [key: string]: unknown;
};

export type 入帳主檔 = {
  carryNo?: string;
  rno?: string;
  seq?: number;
  doctyp?: string;
  companyCode?: string;
  postDate?: string;
  docDate?: string;
  baseCurr?: string;
  postStatus?: string;
  acctant?: string;
  carryDetails?: 入帳明細列[];
  [key: string]: unknown;
};

/**
 * 取回全部入帳主檔（依 seq，各含 carryDetails）；查無回空陣列，失敗回 null
 */
export async function 查詢入帳主檔清單(page: Page, rno: string): Promise<入帳主檔[] | null> {
  return await test.step(`query carry heads ${rno}`, async () => {
    const apiBase = getApiBaseUrl().replace(/\/$/, '');
    const res = await page.request.get(
      `${apiBase}/api/ArCashCarry/detail?rno=${encodeURIComponent(rno)}`,
      { headers: await sessionHeaders(page) },
    );
    const body = await res.json().catch(() => null);
    if (!res.ok() || !body || body.status !== 1) {
      console.warn(`[查詢入帳明細] ${rno} HTTP ${res.status()}：${body?.message || 'no data'}`);
      return null;
    }
    const heads = body.data?.heads;
    return Array.isArray(heads) ? heads : [];
  });
}

/**
 * 取回第一筆入帳主檔（seq 最小，含 carryDetails）；查無或失敗回 null
 */
export async function 查詢入帳明細(page: Page, rno: string): Promise<入帳主檔 | null> {
  const heads = await 查詢入帳主檔清單(page, rno);
  return heads?.[0] ?? null;
}
