import { TableColumnModel } from 'src/app/shared/models';
import { detailInfo } from './data-item';

/** 客戶代碼主檔列表欄位（僅兩欄） */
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
    columnWidth: '400px',
    align: 'left',
    sortFn: (a: detailInfo, b: detailInfo) =>
      (a.customer_name || '').localeCompare(b.customer_name || ''),
  },
];
