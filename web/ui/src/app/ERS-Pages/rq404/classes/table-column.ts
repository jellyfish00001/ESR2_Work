import { TableColumnModel } from 'src/app/shared/models';
import { AdvanceFundInfo } from './data-item';

export const ExpenseTableColumn: TableColumnModel[] = [
    {
      // 序號
      title: 'Seq',
      columnKey: 'seq',
      columnWidth: '40px',
      align: 'center',
      sortFn: null,
    },
    {
      title: ('advance-situation'),
      columnKey: 'scenarioTypeName',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) =>
        a.scenarioTypeName.localeCompare(b.scenarioTypeName),
    },
    {
      title: ('required-payment-date'),
      columnKey: 'requiredPaymentDate',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) => a.requiredPaymentDate > b.requiredPaymentDate,
    },
    {
      title: ('advance-charge-against-date'),
      columnKey: 'advanceDate',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) => a.advanceDate > b.advanceDate,
    },
    {
      title: ('request-payment'),
      columnKey: 'requestPaymentName',
      columnWidth: '70px',
      align: 'center',
      sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) => a.requestPaymentName.localeCompare(b.requestPaymentName),
    },
    {
      title: ('col.currency'),
      columnKey: 'curr',
      columnWidth: '50px',
      align: 'center',
      sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) => a.curr.localeCompare(b.curr),
    },
    {
      title: ('col.applied-amount'),
      columnKey: 'appliedAmt',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) => a.appliedAmt - b.appliedAmt,
    },
    {
      title: ('col.conversion-to-local-currency'),
      columnKey: 'toLocalAmt',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) => a.toLocalAmt - b.toLocalAmt,
    },
    {
      title: ('col.exchange-rate'),
      columnKey: 'exchangeRate',
      columnWidth: '50px',
      align: 'center',
      sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) => a.exchangeRate - b.exchangeRate,
    },
    {
      title: ('digest'),
      columnKey: 'digest',
      columnWidth: '150px',
      align: 'center',
      sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) => a.digest.localeCompare(b.digest),
    },
    {
      title: ('col.remark'),
      columnKey: 'remark',
      columnWidth: '150px',
      align: 'center',
      sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) => a.remark.localeCompare(b.remark),
    },
];
