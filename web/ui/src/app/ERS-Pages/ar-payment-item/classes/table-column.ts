import { TableColumnModel } from 'src/app/shared/models';
import { ArSysPaymentItem } from './data-item';

export const PaymentItemTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) => (a.company || '').localeCompare(b.company || ''),
  },
  {
    title: 'ar-sys-payment-item.payment-type',
    columnKey: 'payment_type_name',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.payment_type_name || '').localeCompare(b.payment_type_name || ''),
  },
  {
    title: 'ar-sys-payment-item.payment-subject',
    columnKey: 'payment_subject',
    columnWidth: '220px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.payment_subject || '').localeCompare(b.payment_subject || ''),
  },
  {
    title: 'ar-sys-payment-item.payment-subject-module',
    columnKey: 'payment_subject_module_text',
    columnWidth: '280px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.payment_subject_module_text || '').localeCompare(b.payment_subject_module_text || ''),
  },
  {
    title: 'ar-sys-payment-item.invoice-name',
    columnKey: 'invoice_name',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.invoice_name || '').localeCompare(b.invoice_name || ''),
  },
  {
    title: 'ar-sys-payment-item.gl-account',
    columnKey: 'gl_account',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) => (a.gl_account || '').localeCompare(b.gl_account || ''),
  },
  {
    title: 'ar-sys-payment-item.tax-gl-account',
    columnKey: 'tax_gl_account',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.tax_gl_account || '').localeCompare(b.tax_gl_account || ''),
  },
  {
    title: 'ar-sys-payment-item.tax-rate',
    columnKey: 'tax_rate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) => (a.tax_rate ?? 0) - (b.tax_rate ?? 0),
  },
  {
    title: 'ar-sys-payment-item.tax-code',
    columnKey: 'tax_code',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) => (a.tax_code || '').localeCompare(b.tax_code || ''),
  },
  {
    title: 'ar-sys-payment-item.assignment',
    columnKey: 'assignment',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.assignment || '').localeCompare(b.assignment || ''),
  },
  {
    title: 'ar-sys-payment-item.cost-center',
    columnKey: 'cost_center',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.cost_center || '').localeCompare(b.cost_center || ''),
  },
  {
    title: 'ar-sys-payment-item.profit-center',
    columnKey: 'profit_center',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.profit_center || '').localeCompare(b.profit_center || ''),
  },
  {
    title: 'ar-sys-payment-item.customer-code',
    columnKey: 'customer_code',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.customer_code || '').localeCompare(b.customer_code || ''),
  },
  {
    title: 'ar-sys-payment-item.finance1',
    columnKey: 'finance1_pic_name',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.finance1_pic_name || '').localeCompare(b.finance1_pic_name || ''),
  },
  {
    title: 'ar-sys-payment-item.finance2',
    columnKey: 'finance2_pic_name',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.finance2_pic_name || '').localeCompare(b.finance2_pic_name || ''),
  },
  {
    title: 'ar-sys-payment-item.person-in-charge',
    columnKey: 'person_in_charge_name',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.person_in_charge_name || '').localeCompare(b.person_in_charge_name || ''),
  },
  {
    title: 'ar-sys-payment-item.sop',
    columnKey: 'sop_filename',
    columnWidth: '180px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.sop_filename || '').localeCompare(b.sop_filename || ''),
  },
  {
    title: 'ar-sys-payment-item.comments',
    columnKey: 'comments',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) => (a.comments || '').localeCompare(b.comments || ''),
  },
  {
    title: 'ar-sys-payment-item.isenable',
    columnKey: 'isenable',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ArSysPaymentItem, b: ArSysPaymentItem) =>
      (a.isenable || '').localeCompare(b.isenable || ''),
  },
];
