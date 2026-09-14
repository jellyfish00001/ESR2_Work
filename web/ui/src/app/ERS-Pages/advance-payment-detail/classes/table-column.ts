import { TableColumnModel } from 'src/app/shared/models';
import { CashDetailDto } from './data-item';
import { ChargeAgainstAdvanceFundInfo } from './data-item';

export const CashCarryTableColumn: TableColumnModel[] = [
  {
    title: ('reversalDocNo'),
    columnKey: 'rno',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: CashDetailDto, b: CashDetailDto) => a.rno.localeCompare(b.rno),
  },
  {
    title: ('reversalAmount'),
    columnKey: 'advancebaseamount',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: CashDetailDto, b: CashDetailDto) => (a.advancebaseamount || 0) - (b.advancebaseamount || 0),
  },
  {
    title: ('reversalDate'),
    columnKey: 'strRdate',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: CashDetailDto, b: CashDetailDto) => a.strRdate.localeCompare(b.strRdate),
  },
  {
    title: ('reversalPIC'),
    columnKey: 'payeename',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: CashDetailDto, b: CashDetailDto) => a.payeename.localeCompare(b.payeename),
  },
  {
    title: ('reversalType'),
    columnKey: 'reversalType',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: CashDetailDto, b: CashDetailDto) => a.reversalType.localeCompare(b.reversalType),
  }
];

export const BdInfoTableColumn: TableColumnModel[] = [
  {
    title: 'company-code',
    columnKey: 'companyCode',
    columnWidth: '',
    align: 'center',
    sortFn: (
      a: ChargeAgainstAdvanceFundInfo,
      b: ChargeAgainstAdvanceFundInfo
    ) => a.companyCode.localeCompare(b.companyCode),
  },
  {
    title: 'advance-fund-no',
    columnKey: 'rno',
    columnWidth: '150px',
    align: 'center',
    sortFn: (
      a: ChargeAgainstAdvanceFundInfo,
      b: ChargeAgainstAdvanceFundInfo
    ) => a.rno.localeCompare(b.rno),
  },
  {
    title: 'reimbursement-scene',
    columnKey: 'scenarioTypeName',
    columnWidth: '',
    align: 'center',
    sortFn: (
      a: ChargeAgainstAdvanceFundInfo,
      b: ChargeAgainstAdvanceFundInfo
    ) => a.scenarioTypeName.localeCompare(b.scenarioTypeName),
  },
  {
    title: 'create-date',
    columnKey: 'createDate',
    columnWidth: '',
    align: 'center',
    sortFn: (
      a: ChargeAgainstAdvanceFundInfo,
      b: ChargeAgainstAdvanceFundInfo
    ) => a.createDate.localeCompare(b.createDate),
  },
  {
    title: 'total-application-amount',
    columnKey: 'amount',
    columnWidth: '',
    align: 'center',
    sortFn: (
      a: ChargeAgainstAdvanceFundInfo,
      b: ChargeAgainstAdvanceFundInfo
    ) => a.amount - b.amount,
  },
  {
    title: 'remainingReversalAmount',
    columnKey: 'actamt',
    columnWidth: '',
    align: 'center',
    sortFn: (
      a: ChargeAgainstAdvanceFundInfo,
      b: ChargeAgainstAdvanceFundInfo
    ) => a.actamt - b.actamt,
  },
  {
    title: 'currency',
    columnKey: 'currency',
    columnWidth: '',
    align: 'center',
    sortFn: (
      a: ChargeAgainstAdvanceFundInfo,
      b: ChargeAgainstAdvanceFundInfo
    ) => a.currency.localeCompare(b.currency),
  },
  {
    title: 'advance-charge-against-date',
    columnKey: 'revsdate',
    columnWidth: '150px',
    align: 'center',
    sortFn: (
      a: ChargeAgainstAdvanceFundInfo,
      b: ChargeAgainstAdvanceFundInfo
    ) => a.revsdate.localeCompare(b.revsdate),
  },
  {
    title: 'delay-days',
    columnKey: 'delaydays',
    columnWidth: '',
    align: 'center',
    sortFn: (
      a: ChargeAgainstAdvanceFundInfo,
      b: ChargeAgainstAdvanceFundInfo
    ) => a.delaydays - b.delaydays,
  },
];
