import { TableColumnModel } from 'src/app/shared/models';
import { DataInfo } from './data-item';

export const BDInfoTableColumn: TableColumnModel[] = [
  {
    title: 'unifyCode',
    columnKey: 'UnifiedNo',
    columnWidth: '',
    align: 'center',
    sortFn: (a: DataInfo, b: DataInfo) => a.UnifiedNo.localeCompare(b.UnifiedNo),
  },
  {
    title: 'dictionaryName',
    columnKey: 'Name',
    columnWidth: '',
    align: 'center',
    sortFn: (a: DataInfo, b: DataInfo) => a.Name.localeCompare(b.Name),
  },
  {
    title: 'UsesInvoice',
    columnKey: 'UsesInvoice',
    columnWidth: '',
    align: 'center',
    sortFn: (a: DataInfo, b: DataInfo) => a.UsesInvoice.localeCompare(b.UsesInvoice),
  },

];
