/**
 * 環境變數與開立預設資料
 */
export function getUiBaseUrl(): string {
  return process.env.ERS_UI_BASE_URL || 'http://localhost:4200';
}

/** API base（簽核清單 flows 等）；預設本機 Host */
export function getApiBaseUrl(): string {
  return process.env.ERS_API_BASE_URL || 'http://localhost:5000';
}

/** 非 PRD 右上角切換用戶關鍵字（顯示名或工號片段）；預設 Wiwi */
export function getSwitchUserKeyword(): string {
  return emptyToUndefined(process.env.ERS_SWITCH_USER) || 'Wiwi';
}

/** 切換用戶優先用工號搜尋（QueryEmployeeInfos）；空則改用顯示名關鍵字 */
export function getSwitchUserEmplid(): string | undefined {
  return emptyToUndefined(process.env.ERS_SWITCH_EMPLID);
}

export interface ArPaymentSlipHeaderInput {
  company?: string;
  paymentMethod?: string;
  paymentType?: string;
  paymentSubject?: string;
  checkStatus?: string;
}

export interface ArPaymentSlipDetailInput {
  amount: number;
  payerName: string;
  currency?: string;
  description?: string;
}

/** 自 .env 組裝開立表頭；空字串視為未指定（步驟內選第一筆） */
export function loadIssueHeaderFromEnv(): ArPaymentSlipHeaderInput {
  return {
    company: emptyToUndefined(process.env.ERS_AR_COMPANY),
    paymentMethod: emptyToUndefined(process.env.ERS_AR_PAYMENT_METHOD),
    paymentType: emptyToUndefined(process.env.ERS_AR_PAYMENT_TYPE),
    paymentSubject: emptyToUndefined(process.env.ERS_AR_PAYMENT_SUBJECT),
    checkStatus: emptyToUndefined(process.env.ERS_AR_CHECK_STATUS) || 'Unpaid',
  };
}

/** 自 .env 組裝明細預設 */
export function loadIssueDetailFromEnv(): ArPaymentSlipDetailInput {
  const amountRaw = process.env.ERS_AR_DETAIL_AMOUNT;
  const amount = amountRaw ? Number(amountRaw) : 100;
  return {
    amount: Number.isFinite(amount) && amount > 0 ? amount : 100,
    payerName: process.env.ERS_AR_DETAIL_PAYER_NAME || 'Playwright測試付款人',
    currency: emptyToUndefined(process.env.ERS_AR_DETAIL_CURRENCY),
    description: 'Playwright 開立腳本自動明細',
  };
}

function emptyToUndefined(value?: string): string | undefined {
  if (value == null) {
    return undefined;
  }
  const trimmed = value.trim();
  return trimmed.length > 0 ? trimmed : undefined;
}
