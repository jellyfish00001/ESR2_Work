import { TableColumnModel } from 'src/app/shared/models';
import { getInvalidSortWeight, VenderInfo } from './data-item';

export const BDInfoTableColumn: TableColumnModel[] = [
  {
    title: 'unifyCode',
    columnKey: 'UnifyCode',
    columnWidth: '',
    align: 'center',
    sortFn: (a: VenderInfo, b: VenderInfo) => a.UnifyCode.localeCompare(b.UnifyCode),
  },
  {
    title: 'venderCode',
    columnKey: 'VenderCode',
    columnWidth: '',
    align: 'center',
    sortFn: (a: VenderInfo, b: VenderInfo) => a.VenderCode.localeCompare(b.VenderCode),
  },
  {
    title: 'venderName',
    columnKey: 'VenderName',
    columnWidth: '',
    align: 'center',
    sortFn: (a: VenderInfo, b: VenderInfo) => a.VenderName.localeCompare(b.VenderName),
  },
  {
    title: 'vendorTax',
    columnKey: 'VendorTax',
    columnWidth: '',
    align: 'center',
    sortFn: (a: VenderInfo, b: VenderInfo) => (a.VendorTax || '').localeCompare(b.VendorTax || ''),
  },
  {
    title: 'whether-invalid',
    columnKey: 'InvalidStatus',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: VenderInfo, b: VenderInfo) => getInvalidSortWeight(a) - getInvalidSortWeight(b),
  },
];
