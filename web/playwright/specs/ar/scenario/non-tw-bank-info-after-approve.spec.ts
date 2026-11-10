/**
 * APV-39：非 TW（CN）Paid 同意後顯示銀行代碼／名稱與收款帳號（無承辦關亦可）
 */
import { test, expect } from '@playwright/test';
import { getSwitchUserKeyword } from '../../../utils/env';
import { apiSessionHeaders } from '../../../utils/api-session';
import { getApiBaseUrl } from '../../../utils/env';
import { 切換用戶 } from '../../../steps/common/switch-user';
import { 缺測資則略過 } from '../../../steps/common/skip-if-no-data';
import { 開啟既有開立頁 } from '../../../steps/ar/issue';

/** 回報單：WCQ Paid、無承辦、Department 已同意；可用 ERS_AR_CN_BANK_RNO 覆寫 */
const DEFAULT_CN_BANK_RNO = 'R26102100722';

test('[APV-39] @ar @scenario non-TW Paid shows bank name and account without PIC', async ({ page }) => {
  const rno = (process.env.ERS_AR_CN_BANK_RNO || DEFAULT_CN_BANK_RNO).trim();
  const applicant = (process.env.ERS_AR_CN_BANK_APPLICANT || 'K24020138').trim();

  await page.goto('/ers/home');
  await 切換用戶(page, applicant, { emplid: applicant });

  const apiBase = getApiBaseUrl().replace(/\/$/, '');
  const headers = await apiSessionHeaders(page);
  headers['Content-Type'] = 'application/json';
  // 本案固定以申請人檢視；勿沿用登入者 MockUserId
  headers.MockUserId = applicant;

  const res = await page.request.post(`${apiBase}/api/ArPaymentSlip/query`, {
    headers,
    data: { rno },
  });
  缺測資則略過(!res.ok(), `DATA_NOT_AVAILABLE：查單失敗 HTTP ${res.status()}（${rno}）`);
  const body = await res.json().catch(() => null);
  缺測資則略過(!body || body.status !== 1, `DATA_NOT_AVAILABLE：查單失敗 ${body?.message || 'unknown'}（${rno}）`);

  const head = body.data?.head || {};
  const details = Array.isArray(body.data?.details) ? body.data.details : [];
  缺測資則略過(details.length === 0, `DATA_NOT_AVAILABLE：單據無明細（${rno}）`);

  const company = String(head.company || '').toUpperCase();
  const looksTw =
    /^WHQ\b/.test(company) || company.includes('TW') || company.startsWith('WIH');
  缺測資則略過(looksTw, `DATA_NOT_AVAILABLE：${rno} 公司 ${company || '空'} 似 TW`);

  const detail = details[0];
  const stmtId = String(detail.stmt_id || '').trim();
  缺測資則略過(!stmtId, `DATA_NOT_AVAILABLE：${rno} 無 stmt_id，無法驗非 TW 銀行欄`);

  const bankName = String(detail.bank_name || '').trim();
  const bankAccount = String(detail.bank_account || '').trim();
  expect(bankName, '非 TW 應有銀行名稱（工商／建設／payer_bank）').toBeTruthy();
  expect(bankAccount, '非 TW 應有收款帳號（對帳單來源）').toBeTruthy();
  // 富邦 VA 為 16 碼純數字且以 10942 開頭；CN 收款帳號不應是該形態
  expect(bankAccount.startsWith('10942') && /^\d{16}$/.test(bankAccount), '不應寫入富邦虛擬帳號').toBeFalsy();

  await 開啟既有開立頁(page, JSON.stringify({ rno }));
  await expect(page.locator('app-payment-slip-body tr.ant-table-row').first()).toBeVisible({
    timeout: 30_000,
  });
  const bodyText = await page.locator('app-payment-slip-body').innerText();
  expect(bodyText.includes(bankName), `畫面應顯示銀行名稱 ${bankName}`).toBeTruthy();
  expect(bodyText.includes(bankAccount), `畫面應顯示收款帳號 ${bankAccount}`).toBeTruthy();
  // 非 TW：繳款帳號為純文字，不應以 link 按鈕開啟 QR
  const accountAsLink = page.locator('app-payment-slip-body button').filter({ hasText: bankAccount });
  expect(await accountAsLink.count(), '非 TW 收款帳號不應做成可點 QR 連結').toBe(0);

  // 還原預設切換用戶，避免影響後續案例
  await 切換用戶(page, getSwitchUserKeyword()).catch(() => undefined);
});
