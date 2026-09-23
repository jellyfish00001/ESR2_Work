import { TableColumnModel } from 'src/app/shared/models';
import { ReverseDetailItem, ReverseListItem } from './data-item';

/**
 * 文字欄位排序
 */
const compareText = (left: string, right: string): number => {
  const a = (left ?? '').toString();
  const b = (right ?? '').toString();
  return a.localeCompare(b);
};

/**
 * 待簽核 Reverse 主表欄位
 */
export const ReverseHeadTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.company, b.company),
  },
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.rno, b.rno),
  },
  {
    title: 'postingDate',
    columnKey: 'postDate',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.postDate, b.postDate),
  },
  {
    title: 'poststate',
    columnKey: 'postStatus',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.postStatus, b.postStatus),
  },
  {
    title: 'ar-payment-pending.form-type',
    columnKey: 'formType',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.formType, b.formType),
  },
  {
    title: 'ar-payment-pending.payment-type',
    columnKey: 'paymentType',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.paymentType, b.paymentType),
  },
  {
    title: 'ar-payment-pending.payment-subject',
    columnKey: 'paymentSubject',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.paymentSubject, b.paymentSubject),
  },
  {
    title: 'ar-payment-pending.currency',
    columnKey: 'baseCurr',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.baseCurr, b.baseCurr),
  },
  {
    title: 'ar-payment-pending.amount',
    columnKey: 'amount',
    columnWidth: '100px',
    align: 'right',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => (a.amount ?? 0) - (b.amount ?? 0),
  },
  {
    title: 'ar-payment-pending.applicant-emplid',
    columnKey: 'applicantEmplid',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.applicantEmplid, b.applicantEmplid),
  },
  {
    title: 'ar-payment-pending.applicant-name',
    columnKey: 'applicantName',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.applicantName, b.applicantName),
  },
  {
    title: 'ar-payment-pending.applicant-dept',
    columnKey: 'applicantDept',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.applicantDept, b.applicantDept),
  },
  {
    title: 'ReverseDocno',
    columnKey: 'reverseDocNo',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.reverseDocNo, b.reverseDocNo),
  },
  {
    title: 'ReverseReason',
    columnKey: 'reverseReason',
    columnWidth: '140px',
    align: 'left',
    sortFn: (a: ReverseListItem, b: ReverseListItem) => compareText(a.reverseReason, b.reverseReason),
  },
];

/**
 * 入賬明細欄位（對齊入賬待簽 Detail）
 */
export const ReverseDetailTableColumn: TableColumnModel[] = [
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
export type ReverseDetailColumnRow = ReverseDetailItem;
