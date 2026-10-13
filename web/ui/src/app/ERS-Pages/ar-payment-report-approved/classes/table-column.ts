import { TableColumnModel } from 'src/app/shared/models';
import { ApprovedListItem } from './data-item';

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
 * 已簽核列表欄位定義
 */
export const ApprovedTableColumn: TableColumnModel[] = [
  {
    title: 'ar-payment-approved.company',
    columnKey: 'company',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ApprovedListItem, b: ApprovedListItem) => compareText(a.company, b.company),
  },
  {
    title: 'ar-payment-approved.rno',
    columnKey: 'rno',
    columnWidth: '140px',
    align: 'center',
    sortFn: (a: ApprovedListItem, b: ApprovedListItem) => compareText(a.rno, b.rno),
  },
  {
    title: 'ar-payment-approved.payment-type',
    columnKey: 'paymentTypeName',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ApprovedListItem, b: ApprovedListItem) =>
      compareText(a.paymentTypeName, b.paymentTypeName),
  },
  {
    title: 'ar-payment-approved.payment-subject',
    columnKey: 'paymentSubject',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ApprovedListItem, b: ApprovedListItem) =>
      compareText(a.paymentSubject, b.paymentSubject),
  },
  {
    title: 'ar-payment-approved.category',
    columnKey: 'category',
    columnWidth: '90px',
    align: 'center',
  },
  {
    title: 'ar-payment-approved.status',
    columnKey: 'statusDisplay',
    columnWidth: '140px',
    align: 'center',
    sortFn: (a: ApprovedListItem, b: ApprovedListItem) =>
      compareText(a.statusDisplay, b.statusDisplay),
  },
  {
    title: 'ar-payment-approved.check-status',
    columnKey: 'checkStatus',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ApprovedListItem, b: ApprovedListItem) =>
      compareText(a.checkStatus, b.checkStatus),
  },
  {
    title: 'ar-payment-approved.applicant-dept',
    columnKey: 'applicantDept',
    columnWidth: '100px',
    align: 'center',
  },
  {
    title: 'ar-payment-approved.applicant-emplid',
    columnKey: 'applicantEmplid',
    columnWidth: '100px',
    align: 'center',
  },
  {
    title: 'ar-payment-approved.applicant-name',
    columnKey: 'applicantName',
    columnWidth: '100px',
    align: 'center',
  },
  {
    title: 'ar-payment-approved.apply-date',
    columnKey: 'applyDate',
    columnWidth: '160px',
    align: 'center',
    sortFn: (a: ApprovedListItem, b: ApprovedListItem) => compareText(a.applyDate, b.applyDate),
  },
  {
    title: 'ar-payment-approved.currency',
    columnKey: 'currency',
    columnWidth: '70px',
    align: 'center',
  },
  {
    title: 'ar-payment-approved.total-amount',
    columnKey: 'totalAmount',
    columnWidth: '110px',
    align: 'right',
    sortFn: (a: ApprovedListItem, b: ApprovedListItem) =>
      (a.totalAmount ?? 0) - (b.totalAmount ?? 0),
    formatter: numberFormatter,
  },
];
