import { TableColumnModel } from 'src/app/shared/models';

export const InvoiceEditTableColumn: TableColumnModel[] = [
  {
    title: 'sales_tax_no',
    columnKey: 'sellertaxid',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: any, b: any) => (a.sellertaxid || '').localeCompare(b.sellertaxid || ''),
  },
  {
    title: 'invoice-no',
    columnKey: 'invno',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: any, b: any) => (a.invno || '').localeCompare(b.invno || ''),
  },
  {
    title: 'invoice-date',
    columnKey: 'invdate',
    columnWidth: '180px',
    align: 'center',
    sortFn: (a: any, b: any) => new Date(a.invdate || 0).getTime() - new Date(b.invdate || 0).getTime(),
  }
];
