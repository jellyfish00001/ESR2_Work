import { TableColumnModel } from 'src/app/shared/models';
import { SubmittedListItem } from './data-item';

/**
 * 文字欄位排序
 */
const compareText = (left: string, right: string): number => {
  const a = (left ?? '').toString().toLowerCase();
  const b = (right ?? '').toString().toLowerCase();
  return a.localeCompare(b);
};

const numberFormatter = (value: number): string =>
  value == null ? '' : Number(value).toLocaleString('en-US');


/**
 * 已申請列表欄位定義
 */
export const SubmittedTableColumn: TableColumnModel[] = [
  {
    title: 'ar-payment-submitted.company',
    columnKey: 'company',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SubmittedListItem, b: SubmittedListItem) => compareText(a.company, b.company),
  },
  {
    title: 'ar-payment-submitted.rno',
    columnKey: 'rno',
    columnWidth: '140px',
    align: 'center',
    sortFn: (a: SubmittedListItem, b: SubmittedListItem) => compareText(a.rno, b.rno),
  },
  {
    title: 'ar-payment-submitted.payment-type',
    columnKey: 'paymentTypeName',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: SubmittedListItem, b: SubmittedListItem) =>
      compareText(a.paymentTypeName, b.paymentTypeName),
  },
  {
    title: 'ar-payment-submitted.payment-subject',
    columnKey: 'paymentSubject',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: SubmittedListItem, b: SubmittedListItem) =>
      compareText(a.paymentSubject, b.paymentSubject),
  },
  {
    title: 'ar-payment-submitted.category',
    columnKey: 'category',
    columnWidth: '90px',
    align: 'center',
  },
  {
    title: 'ar-payment-submitted.status',
    columnKey: 'statusDisplay',
    columnWidth: '140px',
    align: 'center',
    sortFn: (a: SubmittedListItem, b: SubmittedListItem) =>
      compareText(a.statusDisplay, b.statusDisplay),
  },
  {
    title: 'ar-payment-submitted.check-status',
    columnKey: 'checkStatusDisplay',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: SubmittedListItem, b: SubmittedListItem) =>
      compareText(a.checkStatusDisplay, b.checkStatusDisplay),
  },
  {
    title: 'ar-payment-submitted.applicant-dept',
    columnKey: 'applicantDept',
    columnWidth: '100px',
    align: 'center',
  },
  {
    title: 'ar-payment-submitted.applicant-emplid',
    columnKey: 'applicantEmplid',
    columnWidth: '100px',
    align: 'center',
  },
  {
    title: 'ar-payment-submitted.applicant-name',
    columnKey: 'applicantName',
    columnWidth: '100px',
    align: 'center',
  },
  {
    title: 'ar-payment-submitted.apply-date',
    columnKey: 'applyDate',
    columnWidth: '160px',
    align: 'center',
    sortFn: (a: SubmittedListItem, b: SubmittedListItem) => compareText(a.applyDate, b.applyDate),
  },
  {
    title: 'ar-payment-submitted.currency',
    columnKey: 'currency',
    columnWidth: '70px',
    align: 'center',
  },
  {
    title: 'ar-payment-submitted.total-amount',
    columnKey: 'totalAmount',
    columnWidth: '110px',
    align: 'right',
    sortFn: (a: SubmittedListItem, b: SubmittedListItem) =>
      (a.totalAmount ?? 0) - (b.totalAmount ?? 0),
    formatter: numberFormatter,
  },
  {
    title: 'ar-payment-submitted.actions',
    columnKey: 'actions',
    columnWidth: '120px',
    align: 'center',
  },
];
