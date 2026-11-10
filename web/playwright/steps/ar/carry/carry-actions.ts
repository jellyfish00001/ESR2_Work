/** 中文名稱：入帳明細動作 — 重產、Finance 1 檢核、會計編輯白名單欄位（皆走 /api/ArCashCarry） */
import { Page, test } from '@playwright/test';
import { getApiBaseUrl } from '../../../utils/env';
import { sessionHeaders } from './approve-to-finance1';

export type 入帳API結果<T = unknown> = {
  status: number;
  message: string;
  data?: T;
};

export type 入帳明細編輯 = {
  id: string;
  docDate?: string | Date;
  postDate?: string | Date;
  postKey?: string;
  acctCode?: string;
  actamt1?: number;
  actamt2?: number;
  txtCode?: string;
  taxAmt1?: number;
  taxAmt2?: number;
  costCenter?: string;
  lineText?: string;
  asinmnt?: string;
  profiCenter1?: string;
  custerCode?: string;
  tradingPartner?: string;
  /** 非白名單（腳本用來確認被忽略） */
  orderNo?: string;
  ref1?: string;
  [key: string]: unknown;
};

/**
 * POST /api/ArCashCarry/regenerate（限 Finance 1 待簽人或繳款管理角色）
 */
export async function 重產入帳明細(page: Page, rno: string): Promise<入帳API結果> {
  return await test.step(`regenerate carry ${rno}`, async () => {
    return postCarryApi(page, `regenerate?rno=${encodeURIComponent(rno)}`);
  });
}

/**
 * POST /api/ArCashCarry/validate，data 為錯誤訊息清單（空清單表示通過）
 */
export async function 檢核入帳明細(page: Page, rno: string): Promise<入帳API結果<string[]>> {
  return await test.step(`validate carry ${rno}`, async () => {
    return postCarryApi<string[]>(page, `validate?rno=${encodeURIComponent(rno)}`);
  });
}

export type 入帳明細新增 = {
  sourceId: string;
  docDate?: string | Date;
  postDate?: string | Date;
  postKey?: string;
  acctCode?: string;
  actamt1?: number;
  actamt2?: number;
  txtCode?: string;
  taxAmt1?: number;
  taxAmt2?: number;
  costCenter?: string;
  lineText?: string;
  asinmnt?: string;
  profiCenter1?: string;
  custerCode?: string;
  tradingPartner?: string;
  [key: string]: unknown;
};

export type 入帳明細存檔 = {
  updates?: 入帳明細編輯[];
  inserts?: 入帳明細新增[];
  deletes?: string[];
};

/**
 * POST /api/ArCashCarry/update-detail?rno=（updates／inserts／deletes；僅白名單欄位生效）
 */
export async function 編輯入帳明細(page: Page, rno: string, edits: 入帳明細編輯[]): Promise<入帳API結果> {
  return await test.step(`update carry detail ${rno}`, async () => {
    return 存檔入帳明細(page, rno, { updates: edits, inserts: [], deletes: [] });
  });
}

/**
 * POST /api/ArCashCarry/update-detail 完整存檔（複製／刪除／更新）
 */
export async function 存檔入帳明細(page: Page, rno: string, save: 入帳明細存檔): Promise<入帳API結果> {
  return await test.step(`save carry detail ${rno}`, async () => {
    return postCarryApi(page, `update-detail?rno=${encodeURIComponent(rno)}`, {
      updates: save.updates ?? [],
      inserts: save.inserts ?? [],
      deletes: save.deletes ?? [],
    });
  });
}

/**
 * 呼叫 /api/ArCashCarry 子路由，回傳 status／message／data（不丟例外，由呼叫端斷言）
 */
async function postCarryApi<T>(page: Page, path: string, data?: unknown): Promise<入帳API結果<T>> {
  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const headers = await sessionHeaders(page);
  if (data !== undefined) {
    headers['Content-Type'] = 'application/json';
  }
  const res = await page.request.post(`${apiBase}/api/ArCashCarry/${path}`, { headers, data });
  const body = await res.json().catch(() => null);
  return {
    status: Number(body?.status ?? -res.status()),
    message: String(body?.message ?? ''),
    data: body?.data as T,
  };
}
