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
 * 入賬明細欄位（columnKey 對齊後端 ArFinancePendingAccountDetailDto 的 camelCase JSON）
 */
export const AccountReportDetailTableColumn: TableColumnModel[] = [
  { title: 'Carry No', columnKey: 'carryNo', columnWidth: '90px', align: 'center' },
  { title: 'Carry Item', columnKey: 'carryItem', columnWidth: '70px', align: 'center' },
  { title: 'Seq', columnKey: 'seq', columnWidth: '60px', align: 'center' },
  { title: 'Item', columnKey: 'item', columnWidth: '60px', align: 'center' },
  { title: 'Posting Item', columnKey: 'pstItem', columnWidth: '70px', align: 'center' },
  { title: 'Rno', columnKey: 'rno', columnWidth: '120px', align: 'center' },
  { title: 'Document Number', columnKey: 'docNo', columnWidth: '100px', align: 'center' },
  { title: 'Document Date', columnKey: 'docDate', columnWidth: '100px', align: 'center' },
  { title: 'Posting Date', columnKey: 'postDate', columnWidth: '100px', align: 'center' },
  { title: 'Company Code', columnKey: 'companySap', columnWidth: '90px', align: 'center' },
  { title: 'Currency Key', columnKey: 'baseCurr', columnWidth: '80px', align: 'center' },
  { title: 'Exchange Rate', columnKey: 'rate', columnWidth: '80px', align: 'center' },
  { title: 'Reference', columnKey: 'ref', columnWidth: '100px', align: 'left' },
  { title: 'Document Header Text', columnKey: 'docHead', columnWidth: '120px', align: 'left' },
  { title: 'Document Type', columnKey: 'docTyp', columnWidth: '90px', align: 'center' },
  { title: 'Posting Key', columnKey: 'postKey', columnWidth: '80px', align: 'center' },
  { title: 'Account Number', columnKey: 'acctCode', columnWidth: '120px', align: 'center' },
  { title: 'Special GL Indicator', columnKey: 'specGl', columnWidth: '130px', align: 'center' },
  { title: 'Amount In Document Currency', columnKey: 'actamt2', columnWidth: '120px', align: 'right' },
  { title: 'Amount In Local Currency', columnKey: 'actamt1', columnWidth: '120px', align: 'right' },
  { title: 'Payment Term', columnKey: 'payTerm', columnWidth: '100px', align: 'center' },
  { title: 'Payment Method', columnKey: 'payTyp', columnWidth: '120px', align: 'center' },
  { title: 'Baseline Date', columnKey: 'basLinDate', columnWidth: '100px', align: 'center' },
  { title: 'Tax Code', columnKey: 'txtCode', columnWidth: '80px', align: 'center' },
  { title: 'Tax Base Amount', columnKey: 'taxAmt2', columnWidth: '100px', align: 'right' },
  { title: 'LC Tax Base Amount', columnKey: 'taxAmt1', columnWidth: '120px', align: 'right' },
  { title: 'Withholding Tax Type', columnKey: 'wTaxTyp', columnWidth: '100px', align: 'center' },
  { title: 'Withholding Tax Code', columnKey: 'wTaxCode', columnWidth: '100px', align: 'center' },
  { title: 'Withholding tax base amount', columnKey: 'wTaxAmt2', columnWidth: '120px', align: 'right' },
  { title: 'Withholding tax amount', columnKey: 'wTaxAmt1', columnWidth: '110px', align: 'right' },
  { title: 'Cost Center', columnKey: 'costCenter', columnWidth: '100px', align: 'center' },
  { title: 'Order', columnKey: 'orderNo', columnWidth: '100px', align: 'center' },
  { title: 'Line Text', columnKey: 'lineText', columnWidth: '150px', align: 'left' },
  { title: 'Assignment Number', columnKey: 'asinmnt', columnWidth: '120px', align: 'center' },
  { title: 'Profit Center', columnKey: 'profiCenter1', columnWidth: '100px', align: 'center' },
  { title: 'Partner Profit Center', columnKey: 'profiCenter2', columnWidth: '130px', align: 'center' },
  { title: 'Customer Code Bill To Party', columnKey: 'custerCode', columnWidth: '100px', align: 'center' },
  { title: 'Plant', columnKey: 'plant', columnWidth: '80px', align: 'center' },
  { title: 'Business Type', columnKey: 'busiTyp', columnWidth: '80px', align: 'center' },
  { title: 'End Customer', columnKey: 'eCuster', columnWidth: '100px', align: 'left' },
  { title: 'Reference 1', columnKey: 'ref1', columnWidth: '90px', align: 'center' },
  { title: 'Reference 2', columnKey: 'ref2', columnWidth: '110px', align: 'center' },
  { title: 'Reference 3', columnKey: 'ref3', columnWidth: '120px', align: 'center' },
  { title: 'Form Code', columnKey: 'formCode', columnWidth: '90px', align: 'center' },
  { title: 'Company', columnKey: 'company', columnWidth: '80px', align: 'center' },
  { title: 'Accountant', columnKey: 'acctant', columnWidth: '90px', align: 'center' },
  { title: 'Status', columnKey: 'stat', columnWidth: '60px', align: 'center' },
  { title: 'SAP Message', columnKey: 'sapMessage', columnWidth: '200px', align: 'left' },
  { title: 'Material Division', columnKey: 'mtrlDiv', columnWidth: '90px', align: 'center' },
  { title: 'Sales Division', columnKey: 'salsDiv', columnWidth: '90px', align: 'center' },
  { title: 'Trading Partner', columnKey: 'tradingPartner', columnWidth: '100px', align: 'center' },
  { title: 'Excel Line', columnKey: 'excelLine', columnWidth: '80px', align: 'center' },
];

/**
 * 明細欄位型別輔助（避免 unused import 警告）
 */
export type AccountReportDetailColumnRow = AccountReportDetailItem;
