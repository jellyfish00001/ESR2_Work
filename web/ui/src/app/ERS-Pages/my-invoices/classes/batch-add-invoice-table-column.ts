import { TableColumnModel } from 'src/app/shared/models';
import { InvoiceInfo } from "src/app/ERS-Pages/add-invoices/classes/data-item";

export const BatchAddInvoiceTableColumn: TableColumnModel[] = [
  {
    title: ('fileName'),
    columnKey: 'filename',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => a.filename.localeCompare(b.filename),
  },
  {
    title: ('invoice-date'),
    columnKey: 'invdate',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => new Date(a.invdate).getTime() - new Date(b.invdate).getTime(),
  },
  {
    title: ('exp-invoicecategory'),
    columnKey: 'invtypename',
    columnWidth: '160px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => a.invtypename.localeCompare(b.invtypename),
  },
  {
    title: ('invoice-no'),
    columnKey: 'invno',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => a.invno?.localeCompare(b.invno),
  },
  {
    title: ('total-amount-including-tax'),
    columnKey: 'oamount',
    columnWidth: '105px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => a.oamount - b.oamount,
  },
  {
    title: ('price-excluding-tax'),
    columnKey: 'amount',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => a.amount - b.amount,
  },
  {
    title: ('tax-amount'),
    columnKey: 'taxamount',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => a.taxamount - b.taxamount,
  },
  {
    title: ('col.currency'),
    columnKey: 'curr',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => a.curr.localeCompare(b.curr),
  },
  {
    title: ('invoiceSource'),
    columnKey: 'source',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => a.source.localeCompare(b.source),
  },
  {
    title: ('digest'),
    columnKey: 'remarks',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => a.remarks?.localeCompare(b.remarks),
  },
  {
    title: ('title.exception-warning'),
    columnKey: 'exception',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: InvoiceInfo, b: InvoiceInfo) => a.exception.localeCompare(b.exception),
  },
];
