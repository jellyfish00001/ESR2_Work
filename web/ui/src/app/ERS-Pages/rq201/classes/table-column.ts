import { TableColumnModel } from 'src/app/shared/models';
import { ExpenseInfo, ExceptionDetail } from './data-item';

export const DetailTableColumn: TableColumnModel[] = [
  {
    title: ('invoice-no'),
    columnKey: 'invoiceNo',
    columnWidth: '20%',
    align: 'left',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.invoiceNo.localeCompare(b.invoiceNo),
  },
  {
    title: ('invoice-amount'),
    columnKey: 'oamount',
    columnWidth: '20%',
    align: 'left',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.oamount - b.oamount,
  },
  {
    title: ('currency'), //含稅總金額
    columnKey: 'curr',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.curr.localeCompare(b.curr),
  },
  {
    title: ('invoice-date'),
    columnKey: 'invdate',
    columnWidth: '20%',
    align: 'left',
    sortFn: null,
  },
    {
    title: ('col.invoice-file'),
    columnKey: 'fileurl',
    columnWidth: '20%',
    align: 'left',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.fileurl.localeCompare(b.fileurl),
  },
  {
    title: ('causes-of-exceptions'),
    columnKey: 'reason',
    columnWidth: '23%',
    align: 'left',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.reason.localeCompare(b.reason),
  },
  {
    title: ('invoiceSource'),
    columnKey: 'source',
    columnWidth: '20%',
    align: 'left',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) =>
      a.invoiceSource.localeCompare(b.invoiceSource),
  },
];

export const ExpenseTableColumn: TableColumnModel[] = [
  {
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => (a.seq || 0) - (b.seq || 0),
  },
  {
    title: 'col.datetime',
    columnKey: 'feeDate',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) =>
      a.feeDate > b.feeDate,
  },
  {
    title: 'col.currency',
    columnKey: 'curr',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.curr.localeCompare(b.curr),
  },
  {
    title: 'col.applied-amount',
    columnKey: 'appliedAmount',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.appliedAmount - b.appliedAmount,
  },
  {
    title: 'col.conversion-to-local-currency',
    columnKey: 'toLocalCurrAmount',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.toLocalCurrAmount - b.toLocalCurrAmount,
  },
  {
    title: 'col.exchange-rate',
    columnKey: 'exchangeRate',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.exchangeRate - b.exchangeRate,
  },
  {
    title: 'col.expense-attribution-department',
    columnKey: 'expenseAttribDept',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.expenseAttribDept.localeCompare(b.expenseAttribDept),
  },
  {
    title: 'col.host-object',
    columnKey: 'entertainObject',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.entertainObject.localeCompare(b.entertainObject),
  },
  {
    title: 'col.company-escort',
    columnKey: 'accompany',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.accompany.localeCompare(b.accompany),
  },
  {
    title: 'digest',
    columnKey: 'digest',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.digest.localeCompare(b.digest),
  },
  {
    title: 'col.total-invoice-value',
    columnKey: 'invoiceTotalAmount',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.invoiceTotalAmount - b.invoiceTotalAmount,
  },
  {
    title: 'col.entertain-date',
    columnKey: 'entertainDate',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.entertainDate > b.entertainDate,
  },
  {
    title: ('actual-reimbursable-amount'),
    columnKey: 'actualAmt',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.actualAmt - b.actualAmt,
  },
    {
      title: ('advance-fund-no'),
      columnKey: 'advanceRno',
      columnWidth: '120px',
      align: 'center',
      sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.advanceRno.localeCompare(b.advanceRno),
    },
    {
      title: 'reversalAmount',
      columnKey: 'advanceAmount',
      columnWidth: '120px',
      align: 'center',
      sortFn: (a: ExpenseInfo, b: ExpenseInfo) => a.advanceAmount - b.advanceAmount,
    },
];
