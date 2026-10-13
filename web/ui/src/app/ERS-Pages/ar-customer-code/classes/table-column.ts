import { TableColumnModel } from 'src/app/shared/models';
import { detailInfo } from './data-item';

/** 客戶代碼主檔列表欄位 */
export const arCustomerCodeTableColumn: TableColumnModel[] = [
  {
    title: 'ar-customer-code.customer-code',
    columnKey: 'customer_code',
    columnWidth: '200px',
    align: 'left',
    sortFn: (a: detailInfo, b: detailInfo) =>
      (a.customer_code || '').localeCompare(b.customer_code || ''),
  },
  {
    title: 'ar-customer-code.customer-name',
    columnKey: 'customer_name',
    columnWidth: '320px',
    align: 'left',
    sortFn: (a: detailInfo, b: detailInfo) =>
      (a.customer_name || '').localeCompare(b.customer_name || ''),
  },
  {
    title: 'ar-customer-code.account-group',
    columnKey: 'account_group',
    columnWidth: '160px',
    align: 'left',
    sortFn: (a: detailInfo, b: detailInfo) =>
      (a.account_group || '').localeCompare(b.account_group || ''),
  },
  {
    title: 'ar-customer-code.company-code',
    columnKey: 'company_code',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: detailInfo, b: detailInfo) =>
      (a.company_code || '').localeCompare(b.company_code || ''),
  },
  {
    title: 'ar-customer-code.vat-no',
    columnKey: 'vat_no',
    columnWidth: '200px',
    align: 'left',
    sortFn: (a: detailInfo, b: detailInfo) =>
      (a.vat_no || '').localeCompare(b.vat_no || ''),
  },
];
