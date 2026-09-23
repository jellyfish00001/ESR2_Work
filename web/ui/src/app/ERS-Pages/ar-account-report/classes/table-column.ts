import { TableColumnModel } from 'src/app/shared/models';
import { AccountReportDetailItem, AccountReportListItem } from './data-item';

/**
 * 文字欄位排序
 */
const compareText = (left: string, right: string): number => {
  const a = (left ?? '').toString();
  const b = (right ?? '').toString();
  return a.localeCompare(b);
};

/**
 * 入賬清單明細報表主表欄位
 */
export const AccountReportHeadTableColumn: TableColumnModel[] = [
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '140px',
    align: 'center',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) => compareText(a.rno, b.rno),
  },
  {
    title: 'formname',
    columnKey: 'formType',
    columnWidth: '90px',
    align: 'center',
  },
  {
    title: 'ar-payment-pending.payment-subject',
    columnKey: 'paymentSubject',
    columnWidth: '140px',
    align: 'left',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) =>
      compareText(a.paymentSubject, b.paymentSubject),
  },
  {
    title: 'cuser',
    columnKey: 'applicantEmplid',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) =>
      compareText(a.applicantEmplid, b.applicantEmplid),
  },
  {
    title: 'cname',
    columnKey: 'applicantName',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) =>
      compareText(a.applicantName, b.applicantName),
  },
  {
    title: 'reference',
    columnKey: 'reference',
    columnWidth: '110px',
    align: 'left',
  },
  {
    title: 'docno',
    columnKey: 'docNo',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) => compareText(a.docNo, b.docNo),
  },
  {
    title: 'poststate',
    columnKey: 'postStatus',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) =>
      compareText(a.postStatus, b.postStatus),
  },
  {
    title: 'ar-account-report.form-status',
    columnKey: 'formStatus',
    columnWidth: '140px',
    align: 'center',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) =>
      compareText(a.formStatus, b.formStatus),
  },
  {
    title: 'signAccount',
    columnKey: 'acctant',
    columnWidth: '140px',
    align: 'center',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) => compareText(a.acctant, b.acctant),
  },
  {
    title: 'ar-account-report.sign-time',
    columnKey: 'signTime',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) =>
      compareText(a.signTime, b.signTime),
  },
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) => compareText(a.company, b.company),
  },
  {
    title: 'amount',
    columnKey: 'amount',
    columnWidth: '110px',
    align: 'right',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) => (a.amount ?? 0) - (b.amount ?? 0),
  },
  {
    title: 'ar-payment-pending.currency',
    columnKey: 'baseCurr',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: AccountReportListItem, b: AccountReportListItem) =>
      compareText(a.baseCurr, b.baseCurr),
  },
];

/**
 * 入賬明細欄位（對齊待簽核入賬 SAP 明細）
 */
export const AccountReportDetailTableColumn: TableColumnModel[] = [
  { title: 'Rno', columnKey: 'rNo', columnWidth: '120px', align: 'center' },
  { title: 'Document Number', columnKey: 'docNo', columnWidth: '100px', align: 'center' },
  { title: 'Document Date', columnKey: 'documentDate', columnWidth: '100px', align: 'center' },
  { title: 'Posting Date', columnKey: 'postingDate', columnWidth: '100px', align: 'center' },
  { title: 'Company Code', columnKey: 'companyCode', columnWidth: '90px', align: 'center' },
  { title: 'Currency Key', columnKey: 'currencyKey', columnWidth: '80px', align: 'center' },
  { title: 'Exchange Rate', columnKey: 'exchangeRate', columnWidth: '80px', align: 'center' },
  { title: 'Reference', columnKey: 'reference', columnWidth: '100px', align: 'left' },
  { title: 'Document Header Text', columnKey: 'documentHeaderText', columnWidth: '120px', align: 'left' },
  { title: 'Document Type', columnKey: 'documentType', columnWidth: '90px', align: 'center' },
  { title: 'Posting Key', columnKey: 'postingKey', columnWidth: '80px', align: 'center' },
  { title: 'Account Number', columnKey: 'accountNumber', columnWidth: '120px', align: 'center' },
  { title: 'Special GL Indicator', columnKey: 'specialGLIndicator', columnWidth: '130px', align: 'center' },
  { title: 'Amount In Document Currency', columnKey: 'amountInDocCurrency', columnWidth: '120px', align: 'right' },
  { title: 'Amount In Local Currency', columnKey: 'amountInLocalCurrency', columnWidth: '120px', align: 'right' },
  { title: 'Payment Term', columnKey: 'paymentTerm', columnWidth: '100px', align: 'center' },
  { title: 'Payment Method', columnKey: 'paymentMethod', columnWidth: '120px', align: 'center' },
  { title: 'Baseline Date', columnKey: 'baselineDate', columnWidth: '100px', align: 'center' },
  { title: 'Tax Code', columnKey: 'taxCode', columnWidth: '80px', align: 'center' },
  { title: 'Tax Base Amount', columnKey: 'taxBaseAmount', columnWidth: '100px', align: 'right' },
  { title: 'LC Tax Base Amount', columnKey: 'lcTaxBaseAmount', columnWidth: '120px', align: 'right' },
  { title: 'Withholding Tax Type', columnKey: 'withholdingTaxType', columnWidth: '100px', align: 'center' },
  { title: 'Withholding Tax Code', columnKey: 'withholdingTaxCode', columnWidth: '100px', align: 'center' },
  { title: 'Withholding tax base amount', columnKey: 'withholdingTaxBaseAmount', columnWidth: '120px', align: 'right' },
  { title: 'Withholding tax amount', columnKey: 'withholdingTaxAmount', columnWidth: '110px', align: 'right' },
  { title: 'Cost Center', columnKey: 'costCenter', columnWidth: '100px', align: 'center' },
  { title: 'Order', columnKey: 'order', columnWidth: '100px', align: 'center' },
  { title: 'Line Text', columnKey: 'lineText', columnWidth: '150px', align: 'left' },
  { title: 'Assignment Number', columnKey: 'assignmentNumber', columnWidth: '120px', align: 'center' },
  { title: 'Profit Center', columnKey: 'profitCenter', columnWidth: '100px', align: 'center' },
  { title: 'Partner Profit Center', columnKey: 'partnerProfitCenter', columnWidth: '130px', align: 'center' },
  { title: 'Customer Code Bill To Party', columnKey: 'customerCode', columnWidth: '100px', align: 'center' },
  { title: 'Plant', columnKey: 'plant', columnWidth: '80px', align: 'center' },
  { title: 'Business Type', columnKey: 'businessType', columnWidth: '80px', align: 'center' },
  { title: 'End Customer', columnKey: 'endCustomer', columnWidth: '100px', align: 'left' },
];

/**
 * 明細欄位型別輔助（避免 unused import 警告）
 */
export type AccountReportDetailColumnRow = AccountReportDetailItem;
