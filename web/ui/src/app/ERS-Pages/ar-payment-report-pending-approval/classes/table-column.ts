import { TableColumnModel } from 'src/app/shared/models';
import { PendingListItem } from './data-item';

/**
 * 文字欄位排序
 */
const compareText = (left: string, right: string): number => {
  const a = (left ?? '').toString();
  const b = (right ?? '').toString();
  return a.localeCompare(b);
};

/**
 * 待簽核列表欄位定義
 */
export const PendingTableColumn: TableColumnModel[] = [
  {
    title: 'ar-payment-pending.company',
    columnKey: 'company',
    columnWidth: '70px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.company, b.company),
  },
  {
    title: 'ar-payment-pending.rno',
    columnKey: 'rno',
    columnWidth: '130px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.rno, b.rno),
  },
  {
    title: 'ar-payment-pending.form-type',
    columnKey: 'formType',
    columnWidth: '90px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.formType, b.formType),
  },
  {
    title: 'ar-payment-pending.payment-type',
    columnKey: 'paymentTypeName',
    columnWidth: '110px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.paymentTypeName, b.paymentTypeName),
  },
  {
    title: 'ar-payment-pending.payment-subject',
    columnKey: 'paymentSubject',
    columnWidth: '110px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.paymentSubject, b.paymentSubject),
  },
  {
    title: 'ar-payment-pending.currency',
    columnKey: 'currency',
    columnWidth: '70px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.currency, b.currency),
  },
  {
    title: 'ar-payment-pending.amount',
    columnKey: 'amount',
    columnWidth: '90px',
    align: 'right',
    sortFn: (a: PendingListItem, b: PendingListItem) => (a.amount ?? 0) - (b.amount ?? 0),
  },
  {
    title: 'ar-payment-pending.applicant-emplid',
    columnKey: 'applicantEmplid',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.applicantEmplid, b.applicantEmplid),
  },
  {
    title: 'ar-payment-pending.applicant-name',
    columnKey: 'applicantName',
    columnWidth: '90px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.applicantName, b.applicantName),
  },
  {
    title: 'ar-payment-pending.applicant-dept',
    columnKey: 'applicantDept',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.applicantDept, b.applicantDept),
  },
  {
    title: 'ar-payment-pending.apply-date',
    columnKey: 'applyDate',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.applyDate, b.applyDate),
  },
  {
    title: 'ar-payment-pending.step-name',
    columnKey: 'stepName',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: PendingListItem, b: PendingListItem) => compareText(a.stepName, b.stepName),
  },
  {
    title: 'ar-payment-pending.pending-days',
    columnKey: 'pendingDays',
    columnWidth: '90px',
    align: 'right',
    sortFn: (a: PendingListItem, b: PendingListItem) => a.pendingDays - b.pendingDays,
  },
];
