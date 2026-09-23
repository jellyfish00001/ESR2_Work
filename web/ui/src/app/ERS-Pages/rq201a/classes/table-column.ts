import { TableColumnModel } from "src/app/shared/models";
import { ExceptionDetail } from "./data-item";

export const DetailTableColumn: TableColumnModel[] = [
  {
    title: 'invoice-code', //發票代碼
    columnKey: 'invoiceCode',
    columnWidth: '175px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) =>
      a.invoiceCode.localeCompare(b.invoiceCode),
  },
  {
    title: 'invoice-no', //發票號碼
    columnKey: 'invoiceNo',
    columnWidth: '175px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.invoiceNo.localeCompare(b.invoiceNo),
  }, {
    title: 'invoice-date', //發票號碼
    columnKey: 'invdate',
    columnWidth: '175px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('currency'), //含稅總金額
    columnKey: 'curr',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.curr.localeCompare(b.curr),
  },
  {
    title: 'total-amount-including-tax', //含稅總金額
    columnKey: 'oamount',
    columnWidth: '175px',
    align: 'left',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.oamount - b.oamount,
  },
  {
    title: 'tax-loss', //稅金損失
    columnKey: 'taxLoss',
    columnWidth: '175px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.taxLoss - b.taxLoss,
  },
  {
    title: 'price-excluding-tax', //不含稅金額
    columnKey: 'amount',
    columnWidth: '175px',
    align: 'left',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.amount - b.amount,
  },
  {
    title: 'tax-amount', //稅額
    columnKey: 'taxamount',
    columnWidth: '175px',
    align: 'left',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.taxamount - b.taxamount,
  },
  {
    title: 'afford-party', //承擔方
    columnKey: 'affordParty',
    columnWidth: '175px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.affordParty.localeCompare(b.affordParty),
  },
  {
    title: 'abnormalReason', //異常原因
    columnKey: 'expdesc',
    columnWidth: '175px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.expdesc.localeCompare(b.expdesc),
  },
  {
    title: 'isAbnormalInvoice', //是否異常發票
    columnKey: 'isAbnormal',
    columnWidth: '175px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.isAbnormal.localeCompare(b.isAbnormal),
  },
];
