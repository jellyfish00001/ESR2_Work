import { TableColumnModel } from 'src/app/shared/models';
import { SignFormDetail } from './data-item';

export const DetailTableColumn: TableColumnModel[] = [
  {
    title: 'company-code',
    columnKey: 'companyCode',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.companyCode.localeCompare(b.companyCode),
  },
  {
    title: 'application-number',
    columnKey: 'rno',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.rno.localeCompare(b.rno),
  },
  {
    title: 'form-type-name',
    columnKey: 'formTypeName',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.formTypeName.localeCompare(b.formTypeName),
  },
  {
    title: 'state',
    columnKey: 'step',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.step.localeCompare(b.step),
  },
  {
    title: 'applied-dept',
    columnKey: 'appliedDept',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.appliedDept.localeCompare(b.appliedDept),
  },
  {
    title: 'applicant',
    columnKey: 'applicant',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.applicant.localeCompare(b.applicant),
  },
  {
    title: 'applicant-name',
    columnKey: 'applicantName',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.applicantName.localeCompare(b.applicantName),
  },
  {
    title: 'applied-date',
    columnKey: 'appliedDate',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.appliedDate.localeCompare(b.appliedDate),
  },
  {
    title: 'reimbursement-scene',
    columnKey: 'scenarioTypeName',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.scenarioTypeName.localeCompare(b.scenarioTypeName),
  },
  {
    title: 'col.expense-attribution-department',
    columnKey: 'dept',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.dept.localeCompare(b.dept),
  },
  {
    title: 'col.currency',
    columnKey: 'curr',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.curr.localeCompare(b.curr),
  },
  {
    title: 'actual-amount',
    columnKey: 'actualAmount',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.actualAmount.localeCompare(b.actualAmount),
  },
  {
    title: 'payment-date',
    columnKey: 'payment',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SignFormDetail, b: SignFormDetail) => a.payment.localeCompare(b.payment),
  },
];

/**
 * 獲取狀態列表
 */
export const dataInit: any[] = [
  {
    label: 'save-state',
    value: "temporary",
    checked: false
  },
  {
    label: 'signing',
    value: "pending_approval",
    checked: false
  },
  {
    label: 'approved',
    value: "approved",
    checked: false
  },
  {
    label: 'reject',
    value: "rejected",
    checked: false
  },
  {
    label: 'cancel',
    value: "canceled",
    checked: false
  },
  {
    label: ('return'),
    value: "returned",
    checked: false
  },
  {
    label: 'posted',
    value: "posted",
    checked: false
  },
  {
    label: 'confirmed_posted_approved',
    value: "confirmed_posted_approved",
    checked: false
  },
  {
    label: 'confirmed_posted_rejected',
    value: "confirmed_posted_rejected",
    checked: false
  },
  {
    label: 'pending_payment_approval',
    value: "pending_payment_approval",
    checked: false
  },
  {
    label: 'payment_approved',
    value: "payment_approved",
    checked: false
  },
];

/**
 * 憑證類型列表
 */
export const voucherTypeInit: any[] = [
  {
    label: 'electronic-invoice',
    value: "N",
    checked: false
  },
  {
    label: 'other-voucher',
    value: "H",
    checked: false
  },
  {
    label: 'many-reimbursement',
    value: "CASH_5",
    checked: false
  },
];
