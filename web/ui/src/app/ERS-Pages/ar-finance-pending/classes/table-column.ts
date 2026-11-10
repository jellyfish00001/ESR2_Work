import { TableColumnModel } from 'src/app/shared/models';
import { AccountDetailItem, AccountListItem } from './data-item';
import { FormatService } from 'src/app/shared/service/format.service';

/**
 * 文字欄位排序
 */
const compareText = (left: string, right: string): number => {
  const a = (left ?? '').toString();
  const b = (right ?? '').toString();
  return a.localeCompare(b);
};

/**
 * 待簽核入賬主表欄位
 */
export const ArFinancePendingHeadTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.company, b.company),
  },
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.rno, b.rno),
  },
  {
    title: 'postingDate',
    columnKey: 'postDate',
    columnWidth: '110px',
    align: 'center',
    formatter: FormatService.formatDateOnly,
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.postDate, b.postDate),
  },
  {
    title: 'poststate',
    columnKey: 'postStatus',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.postStatus, b.postStatus),
  },
  {
    title: 'ar-payment-pending.form-type',
    columnKey: 'formType',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.formType, b.formType),
  },
  {
    title: 'ar-payment-pending.payment-type',
    columnKey: 'paymentType',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.paymentType, b.paymentType),
  },
  {
    title: 'ar-payment-pending.payment-subject',
    columnKey: 'paymentSubject',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.paymentSubject, b.paymentSubject),
  },
  {
    title: 'ar-payment-pending.currency',
    columnKey: 'baseCurr',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.baseCurr, b.baseCurr),
  },
  {
    title: 'ar-payment-pending.amount',
    columnKey: 'amount',
    columnWidth: '100px',
    align: 'right',
    sortFn: (a: AccountListItem, b: AccountListItem) => (a.amount ?? 0) - (b.amount ?? 0),
  },
  {
    title: 'ar-payment-pending.applicant-emplid',
    columnKey: 'applicantEmplid',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.applicantEmplid, b.applicantEmplid),
  },
  {
    title: 'ar-payment-pending.applicant-name',
    columnKey: 'applicantName',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.applicantName, b.applicantName),
  },
  {
    title: 'ar-payment-pending.applicant-dept',
    columnKey: 'applicantDept',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.applicantDept, b.applicantDept),
  },
  { 
    title: 'Reversal Document Number', 
    columnKey: 'reverseDocNo', 
    columnWidth: '120px', 
    align: 'center', 
    module:'reverse',
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.reverseDocNo, b.reverseDocNo),
  },
  { 
    title: 'Reversal Reason', 
    columnKey: 'reverseReason', 
    columnWidth: '150px', 
    align: 'left',  
    module:'reverse', 
    sortFn: (a: AccountListItem, b: AccountListItem) => compareText(a.reverseReason, b.reverseReason),
  },
];

/**
 * 入賬明細欄位（對齊報銷 finance-pending-account-list Detail）
 */
export const AccountDetailTableColumn: TableColumnModel[] = [
  {
    title: 'CarryNo',
    columnKey: 'carryNo',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: AccountDetailItem, b: AccountDetailItem) => compareText(a.carryNo, b.carryNo),
  },
  {
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: AccountDetailItem, b: AccountDetailItem) => (a.seq ?? 0) - (b.seq ?? 0),
  },
  {
    title: 'Item',
    columnKey: 'carryItem',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: AccountDetailItem, b: AccountDetailItem) => (a.carryItem ?? 0) - (b.carryItem ?? 0),
  },
  {
    title: 'DocNo',
    columnKey: 'docNo',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: AccountDetailItem, b: AccountDetailItem) => compareText(a.docNo, b.docNo),
  },
  {
    title: 'SapMessage',
    columnKey: 'sapMessage',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: AccountDetailItem, b: AccountDetailItem) => compareText(a.sapMessage, b.sapMessage),
  },
  {
    title: 'DocDate',
    columnKey: 'docDate',
    columnWidth: '80px',
    align: 'center',
    formatter: FormatService.formatDateOnly,
    sortFn: (a: AccountDetailItem, b: AccountDetailItem) => compareText(a.docDate, b.docDate),
  },
  {
    title: 'PostDate',
    columnKey: 'postDate',
    columnWidth: '80px',
    align: 'center',
    formatter: FormatService.formatDateOnly,
    sortFn: (a: AccountDetailItem, b: AccountDetailItem) => compareText(a.postDate, b.postDate),
  },
  {
    title: 'CompanySap',
    columnKey: 'companySap',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: AccountDetailItem, b: AccountDetailItem) => compareText(a.companySap, b.companySap),
  },
  {
    title: 'BaseCurr',
    columnKey: 'baseCurr',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: AccountDetailItem, b: AccountDetailItem) => compareText(a.baseCurr, b.baseCurr),
  },
];
