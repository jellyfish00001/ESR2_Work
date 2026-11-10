import { TableColumnModel } from 'src/app/shared/models';
import { FormatService } from 'src/app/shared/service/format.service';
import { ArBankStmtQrDetail, ArBankStmtIcbcDetail, ArBankStmtCcbDetail, ArBankStmtUnifiedDetail } from './data-item';

// ====== QR 二維碼對賬單表格列定義 ======
export const ArBankStmtQrTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.company || '').localeCompare(b.company || ''),
  },
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.rno || '').localeCompare(b.rno || ''),
  },
  {
    title: 'status',
    columnKey: 'status',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.status || '').localeCompare(b.status || ''),
  },
  {
    title: 'stmtDate',
    columnKey: 'stmtDate',
    columnWidth: '180px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.stmtDate || '').localeCompare(b.stmtDate || ''),
    formatter: FormatService.formatDateOnly
  },
  {
    title: 'txnTime',
    columnKey: 'txnTime',
    columnWidth: '180px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.txnTime || '').localeCompare(b.txnTime || ''),
    formatter: FormatService.formatDateTime
  },
  {
    title: 'terminalId',
    columnKey: 'terminalId',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.terminalId || '').localeCompare(b.terminalId || ''),
  },
  {
    title: 'icbcOrderNo',
    columnKey: 'icbcOrderNo',
    columnWidth: '180px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.icbcOrderNo || '').localeCompare(b.icbcOrderNo || ''),
  },
  {
    title: 'thirdPartyOrderNo',
    columnKey: 'thirdPartyOrderNo',
    columnWidth: '180px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.thirdPartyOrderNo || '').localeCompare(b.thirdPartyOrderNo || ''),
  },
  {
    title: 'merchantOrderNo',
    columnKey: 'merchantOrderNo',
    columnWidth: '180px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.merchantOrderNo || '').localeCompare(b.merchantOrderNo || ''),
  },
  {
    title: 'txnType',
    columnKey: 'txnType',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.txnType || '').localeCompare(b.txnType || ''),
  },
  {
    title: 'payType',
    columnKey: 'payType',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.payType || '').localeCompare(b.payType || ''),
  },
  {
    title: 'payMethod',
    columnKey: 'payMethod',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.payMethod || '').localeCompare(b.payMethod || ''),
  },
  {
    title: 'merchantExtra',
    columnKey: 'merchantExtra',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.merchantExtra || '').localeCompare(b.merchantExtra || ''),
  },
  {
    title: 'payerBank',
    columnKey: 'payerBank',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.payerBank || '').localeCompare(b.payerBank || ''),
  },
  {
    title: 'dcFlag',
    columnKey: 'dcFlag',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.dcFlag || '').localeCompare(b.dcFlag || ''),
  },
  {
    title: 'cardNo',
    columnKey: 'cardNo',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.cardNo || '').localeCompare(b.cardNo || ''),
  },
  {
    title: 'merchantCustomData',
    columnKey: 'merchantCustomData',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.merchantCustomData || '').localeCompare(b.merchantCustomData || ''),
  },
  {
    title: 'totalAmount',
    columnKey: 'totalAmount',
    columnWidth: '150px',
    align: 'right',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.totalAmount ?? 0) - (b.totalAmount ?? 0),
  },
  {
    title: 'paidAmount',
    columnKey: 'paidAmount',
    columnWidth: '150px',
    align: 'right',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.paidAmount ?? 0) - (b.paidAmount ?? 0),
  },
  {
    title: 'feeAmount',
    columnKey: 'feeAmount',
    columnWidth: '150px',
    align: 'right',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.feeAmount ?? 0) - (b.feeAmount ?? 0),
  },
  {
    title: 'installmentFee',
    columnKey: 'installmentFee',
    columnWidth: '150px',
    align: 'right',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.installmentFee ?? 0) - (b.installmentFee ?? 0),
  },
  {
    title: 'creditAmount',
    columnKey: 'creditAmount',
    columnWidth: '150px',
    align: 'right',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.creditAmount ?? 0) - (b.creditAmount ?? 0),
  },
  {
    title: 'bonusIncome',
    columnKey: 'bonusIncome',
    columnWidth: '150px',
    align: 'right',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.bonusIncome ?? 0) - (b.bonusIncome ?? 0),
  },
  {
    title: 'bonusExpense',
    columnKey: 'bonusExpense',
    columnWidth: '150px',
    align: 'right',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.bonusExpense ?? 0) - (b.bonusExpense ?? 0),
  },
  {
    title: 'couponAmount',
    columnKey: 'couponAmount',
    columnWidth: '160px',
    align: 'right',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.couponAmount ?? 0) - (b.couponAmount ?? 0),
  },
  {
    title: 'currency',
    columnKey: 'currency',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ArBankStmtQrDetail, b: ArBankStmtQrDetail) =>
      (a.currency || '').localeCompare(b.currency || ''),
  },
];

// ====== ICBC 工行對賬單表格列定義 ======
export const ArBankStmtIcbcTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.company || '').localeCompare(b.company || ''),
  },
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.rno || '').localeCompare(b.rno || ''),
  },
  {
    title: 'status',
    columnKey: 'status',
    columnWidth: '170px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.status || '').localeCompare(b.status || ''),
  },
  {
    title: 'voucherNo',
    columnKey: 'voucherNo',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.voucherNo || '').localeCompare(b.voucherNo || ''),
  },
  {
    title: 'ourAccount',
    columnKey: 'ourAccount',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.ourAccount || '').localeCompare(b.ourAccount || ''),
  },
  {
    title: 'counterAccount',
    columnKey: 'counterAccount',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.counterAccount || '').localeCompare(b.counterAccount || ''),
  },
  {
    title: 'txnTime',
    columnKey: 'txnTime',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.txnTime || '').localeCompare(b.txnTime || ''),
    formatter: FormatService.formatDateTime,
  },
  {
    title: 'dcFlag',
    columnKey: 'dcFlag',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.dcFlag || '').localeCompare(b.dcFlag || ''),
  },
  {
    title: 'debitAmount',
    columnKey: 'debitAmount',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.debitAmount ?? 0) - (b.debitAmount ?? 0),
  },
  {
    title: 'creditAmount',
    columnKey: 'creditAmount',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.creditAmount ?? 0) - (b.creditAmount ?? 0),
  },
  {
    title: 'counterBankNo',
    columnKey: 'counterBankNo',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.counterBankNo || '').localeCompare(b.counterBankNo || ''),
  },
  {
    title: 'digest',
    columnKey: 'summary',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.summary || '').localeCompare(b.summary || ''),
  },
  {
    title: 'purpose',
    columnKey: 'purpose',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.purpose || '').localeCompare(b.purpose || ''),
  },
  {
    title: 'counterName',
    columnKey: 'counterName',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.counterName || '').localeCompare(b.counterName || ''),
  },
  {
    title: 'balance',
    columnKey: 'balance',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.balance ?? 0) - (b.balance ?? 0),
  },
  {
    title: 'extraInfo',
    columnKey: 'extraInfo',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.extraInfo || '').localeCompare(b.extraInfo || ''),
  },
  {
    title: 'currency',
    columnKey: 'currency',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ArBankStmtIcbcDetail, b: ArBankStmtIcbcDetail) =>
      (a.currency || '').localeCompare(b.currency || ''),
  },
];

// ====== CCB 建行對賬單表格列定義 ======
export const ArBankStmtCcbTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.company || '').localeCompare(b.company || ''),
  },
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.rno || '').localeCompare(b.rno || ''),
  },
  {
    title: 'status',
    columnKey: 'status',
    columnWidth: '170px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.status || '').localeCompare(b.status || ''),
  },
  {
    title: 'txnTime',
    columnKey: 'txnTime',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.txnTime || '').localeCompare(b.txnTime || ''),
    formatter: FormatService.formatDateTime,
  },
  {
    title: 'debitAmount',
    columnKey: 'debitAmount',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.debitAmount ?? 0) - (b.debitAmount ?? 0),
  },
  {
    title: 'creditAmount',
    columnKey: 'creditAmount',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.creditAmount ?? 0) - (b.creditAmount ?? 0),
  },
  {
    title: 'balance',
    columnKey: 'balance',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.balance ?? 0) - (b.balance ?? 0),
  },
  {
    title: 'currency',
    columnKey: 'currency',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.currency || '').localeCompare(b.currency || ''),
  },
  {
    title: 'counterName',
    columnKey: 'counterName',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.counterName || '').localeCompare(b.counterName || ''),
  },
  {
    title: 'counterAccount',
    columnKey: 'counterAccount',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.counterAccount || '').localeCompare(b.counterAccount || ''),
  },
  {
    title: 'counterBank',
    columnKey: 'counterBank',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.counterBank || '').localeCompare(b.counterBank || ''),
  },
  {
    title: 'postDate',
    columnKey: 'postDate',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.postDate || '').localeCompare(b.postDate || ''),
    formatter: FormatService.formatDateOnly,
  },
  {
    title: 'digest',
    columnKey: 'summary',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.summary || '').localeCompare(b.summary || ''),
  },
  {
    title: 'col.remark',
    columnKey: 'remark',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.remark || '').localeCompare(b.remark || ''),
  },
  {
    title: 'detailNo',
    columnKey: 'detailNo',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.detailNo || '').localeCompare(b.detailNo || ''),
  },
  {
    title: 'corpSeqNo',
    columnKey: 'corpSeqNo',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.corpSeqNo || '').localeCompare(b.corpSeqNo || ''),
  },
  {
    title: 'voucherType',
    columnKey: 'voucherType',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.voucherType || '').localeCompare(b.voucherType || ''),
  },
  {
    title: 'voucherNo',
    columnKey: 'voucherNo',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.voucherNo || '').localeCompare(b.voucherNo || ''),
  },
  {
    title: 'mediumNo',
    columnKey: 'mediumNo',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtCcbDetail, b: ArBankStmtCcbDetail) =>
      (a.mediumNo || '').localeCompare(b.mediumNo || ''),
  },
];

// ====== 統一對賬單表格列定義 ======
export const ArBankStmtUnifiedTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.company || '').localeCompare(b.company || ''),
  },
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.rno || '').localeCompare(b.rno || ''),
  },
  {
    title: 'status',
    columnKey: 'status',
    columnWidth: '170px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.status || '').localeCompare(b.status || ''),
  },
  {
    title: 'txnTime',
    columnKey: 'txnTime',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.txnTime || '').localeCompare(b.txnTime || ''),
    formatter: FormatService.formatDateTime
  },
  {
    title: 'ourAccount',
    columnKey: 'ourAccount',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.ourAccount || '').localeCompare(b.ourAccount || ''),
  },
  {
    title: 'counterAccount',
    columnKey: 'counterAccount',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.counterAccount || '').localeCompare(b.counterAccount || ''),
  },
  {
    title: 'payerName',
    columnKey: 'payerName',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.payerName || '').localeCompare(b.payerName || ''),
  },
  {
    title: 'payType',
    columnKey: 'payType',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.payType || '').localeCompare(b.payType || ''),
  },
  {
    title: 'payerBank',
    columnKey: 'payerBank',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.payerBank || '').localeCompare(b.payerBank || ''),
  },
  {
    title: 'dcFlag',
    columnKey: 'dcFlag',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.dcFlag || '').localeCompare(b.dcFlag || ''),
  },
  {
    title: 'currency',
    columnKey: 'currency',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.currency || '').localeCompare(b.currency || ''),
  },
  {
    title: 'amount',
    columnKey: 'amount',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.amount ?? 0) - (b.amount ?? 0),
  },
  {
    title: 'digest',
    columnKey: 'summary',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.summary || '').localeCompare(b.summary || ''),
  },
  {
    title: 'col.remark',
    columnKey: 'remark',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArBankStmtUnifiedDetail, b: ArBankStmtUnifiedDetail) =>
      (a.remark || '').localeCompare(b.remark || ''),
  },
];

/** 對帳單金額欄，畫面用 numberPipeFormatByCurrency */
export const arBankStmtAmountKeys = new Set([
  'totalAmount', 'paidAmount', 'feeAmount', 'installmentFee', 'debitAmount', 'creditAmount', 'amount',
]);
