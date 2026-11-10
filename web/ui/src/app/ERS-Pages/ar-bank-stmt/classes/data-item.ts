import { TableColumnModel } from 'src/app/shared/models';

// ====== QR 二維碼對賬單 ======
export interface ArBankStmtQrDetail {
  id?: string;
  stmtDate?: string;
  txnTime?: string;
  terminalId?: string;
  icbcOrderNo?: string;
  thirdPartyOrderNo?: string;
  merchantOrderNo?: string;
  txnType?: string;
  payType?: string;
  payMethod?: string;
  merchantExtra?: string;
  payerBank?: string;
  dcFlag?: string;
  cardNo?: string;
  merchantCustomData?: string;
  totalAmount?: number;
  paidAmount?: number;
  feeAmount?: number;
  installmentFee?: number;
  creditAmount?: number;
  bonusIncome?: number;
  bonusExpense?: number;
  couponAmount?: number;
  currency?: string;
  rno?: string;
  status?: string;
  company?: string;
  isdeleted?: boolean;
}

// ====== ICBC 工行對賬單 ======
export interface ArBankStmtIcbcDetail {
  id?: string;
  voucherNo?: string;
  ourAccount?: string;
  counterAccount?: string;
  txnTime?: string;
  dcFlag?: string;
  debitAmount?: number;
  creditAmount?: number;
  counterBankNo?: string;
  summary?: string;
  purpose?: string;
  counterName?: string;
  balance?: number;
  extraInfo?: string;
  rno?: string;
  currency?: string;
  status?: string;
  company?: string;
  isdeleted?: boolean;
}

// ====== CCB 建行對賬單 ======
export interface ArBankStmtCcbDetail {
  id?: string;
  txnTime?: string;
  debitAmount?: number;
  creditAmount?: number;
  balance?: number;
  currency?: string;
  counterName?: string;
  counterAccount?: string;
  counterBank?: string;
  postDate?: string;
  summary?: string;
  remark?: string;
  detailNo?: string;
  corpSeqNo?: string;
  voucherType?: string;
  voucherNo?: string;
  mediumNo?: string;
  rno?: string;
  status?: string;
  company?: string;
  isdeleted?: boolean;
}

// ====== 統一對賬單 ======
export interface ArBankStmtUnifiedDetail {
  id?: string;
  txnTime?: string;
  ourAccount?: string;
  counterAccount?: string;
  payerName?: string;
  payType?: string;
  payerBank?: string;
  dcFlag?: string;
  currency?: string;
  amount?: number;
  summary?: string;
  remark?: string;
  rno?: string;
  status?: string;
  company?: string;
  isdeleted?: boolean;
}
