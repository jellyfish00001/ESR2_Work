/** 原中文檔名：斷言 TWQRP — 對帳虛擬帳號／金額與 HTML 文案 */
import { expect } from '@playwright/test';

export type TwqrpFields = {
  /** D1 交易金額（元，整數字串） */
  amount?: string;
  /** D6 虛擬帳號 */
  virtualAccount?: string;
};

/**
 * 從 TWQRP 字串（或 mailto / QR payload）抽出 D1／D6
 */
export function parseTwqrpFields(payload: string): TwqrpFields {
  const s = String(payload || '');
  const amount = s.match(/\bD1[=:]?\s*(\d+)/i)?.[1];
  const virtualAccount = s.match(/\bD6[=:]?\s*([0-9A-Za-z]+)/i)?.[1];
  return { amount, virtualAccount };
}

/**
 * 斷言 HTML 可見帳號與金額（VA／補繳信 body）
 */
export function assertVaOrMakeupHtmlAmounts(
  html: string,
  expected: { virtualAccount: string; amount: string | number },
  label: string,
): void {
  const h = String(html || '');
  const acct = String(expected.virtualAccount || '');
  const amt = String(expected.amount ?? '');
  expect(acct, `${label} expected virtualAccount`).toBeTruthy();
  expect(amt, `${label} expected amount`).toBeTruthy();
  expect(h.includes(acct), `${label} HTML should contain VA ${acct}`).toBeTruthy();
  // 金額可能千分位；至少含純數字本體
  const digits = amt.replace(/[^\d]/g, '');
  expect(digits, `${label} amount digits`).toBeTruthy();
  const hasAmount =
    h.includes(amt) ||
    h.includes(digits) ||
    h.replace(/,/g, '').includes(digits);
  expect(hasAmount, `${label} HTML should contain amount ${amt}`).toBeTruthy();
}

/**
 * 斷言 TWQRP payload 的 D1／D6 與明細／短缺額、虛擬帳號一致
 */
export function assertTwqrpMatches(
  payload: string,
  expected: { virtualAccount: string; amount: string | number },
  label: string,
): void {
  const fields = parseTwqrpFields(payload);
  const expectedAmt = String(expected.amount ?? '').replace(/[^\d]/g, '');
  expect(fields.virtualAccount, `${label} TWQRP D6`).toBe(String(expected.virtualAccount));
  expect(fields.amount, `${label} TWQRP D1`).toBe(expectedAmt);
}
