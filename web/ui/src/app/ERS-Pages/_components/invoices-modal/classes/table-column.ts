import { TableColumnModel } from 'src/app/shared/models';
import { InvoiceDetail } from '../classes/data-item';

export const DetailTableColumn: TableColumnModel[] = [
  {
    title: ('invoice-date'),  //發票日期
    columnKey: 'invdate',
    columnWidth: '90px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.invdate.localeCompare(b.invdate),
  },
  {
    title: ('rno'), //序號
    columnKey: 'rno',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.rno.localeCompare(b.rno),
  },
  {
    title: ('exp-invoicecategory'), //發票類別
    columnKey: 'invtype',
    columnWidth: '90px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.invtype.localeCompare(b.invtype),
  },
  {
    title: ('invoice-no'), //發票號碼
    columnKey: 'invno',
    columnWidth: '175px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.invno.localeCompare(b.invno),
  },
  {
    title: ('col.total-invoice-value'), //發票金額
    columnKey: 'oamount',
    columnWidth: '175px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.oamount - b.oamount,
  },
  {
    title: ('col.currency'), //幣別
    columnKey: 'curr',
    columnWidth: '175px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.curr.localeCompare(b.curr),
  },
  {
    title: ('digest'), //備註
    columnKey: 'remarks',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.remarks.localeCompare(b.remarks),
  },
  {
    title: ('amount'), //金額
    columnKey: 'amount',
    columnWidth: '175px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.amount - b.amount,
  },
  {
    title: ('tax-amount'), //稅額
    columnKey: 'taxamount',
    columnWidth: '175px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.taxamount - b.taxamount,
  },
  {
    title: ('purchaser-name'), //買方名稱
    columnKey: 'paymentName',
    columnWidth: '185px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.paymentName.localeCompare(b.paymentName),
  },
  {
    title: ('seller-name'), //賣方名稱
    columnKey: 'collectionName',
    columnWidth: '200px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.collectionName.localeCompare(b.collectionName),
  },
  {
    title: ('invoiceSource'), //發票來源
    columnKey: 'source',
    columnWidth: '200px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.source.localeCompare(b.source),
  },
  {
    title: ('causes-of-exceptions'), //異常原因
    columnKey: 'expdesc',
    columnWidth: '160px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.expdesc.localeCompare(b.expdesc),
  },
  {
    title: ('afford-party'), //負擔方
    columnKey: 'responsibleparty',
    columnWidth: '160px',
    align: 'left',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.affordParty.localeCompare(b.affordParty),
  },
  {
    title: ('tax-loss'), //稅損
    columnKey: 'taxloss',
    columnWidth: '105px',
    align: 'right',
    sortFn: (a: InvoiceDetail, b: InvoiceDetail) => a.taxloss - b.taxloss,
  }
];
