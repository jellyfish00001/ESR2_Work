import { TableColumnModel } from 'src/app/shared/models';
import { OverdueChargeAgainstDetail , DelayInfo} from './data-item';

export const ExpenseTableColumn: TableColumnModel[] = [
    {
      title: ('company-code'),
      columnKey: 'companyCode',
      columnWidth: '70px',
      align: 'center',
      sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
        a.companyCode.localeCompare(b.companyCode),
    },
    {
      title: ('advance-fund-no'),
      columnKey: 'advanceFundRno',
      columnWidth: '115px',
      align: 'center',
      sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
        a.advanceFundRno.localeCompare(b.advanceFundRno),
    },
    {
      title: ('digest'),
      columnKey: 'digest',
      columnWidth: '100px',
      align: 'left',
      sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
        a.digest.localeCompare(b.digest),
    },
    {
      title: ('col.applied-amount'),
      columnKey: 'appliedAmt',
      columnWidth: '85px',
      align: 'center',
      sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
        a.appliedAmt - b.appliedAmt,
    },
    {
      title: ('not-charge-against-amount'),
      columnKey: 'notChargeAgainstAmt',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
        a.notChargeAgainstAmt - b.notChargeAgainstAmt,
    },
    {
      title: ('open-days'),
      columnKey: 'openDays',
      columnWidth: '90px',
      align: 'center',
      sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
        a.openDays - b.openDays,
    },
    {
      title: ('delay-times'),
      columnKey: 'delayTimes',
      columnWidth: '85px',
      align: 'center',
      sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
        a.delayTimes - b.delayTimes,
    },
];

export const OvertimeMealExpenseTableColumn: TableColumnModel[] = [
    {
      title: ('advance-fund-no'),
      columnKey: 'rno',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: DelayInfo, b: DelayInfo) => a.rno.localeCompare(b.rno),
    },
    {
      title: ('digest'),
      columnKey: 'digest',
      columnWidth: '150px',
      align: 'center',
      sortFn: (a: DelayInfo, b: DelayInfo) => a.digest.localeCompare(b.digest),
    },
    {
      title: ('col.applied-amount'),
      columnKey: 'appliedAmt',
      columnWidth: '80px',
      align: 'center',
      sortFn: (a: DelayInfo, b: DelayInfo) => a.appliedAmt - b.appliedAmt,
    },
    {
      title: ('not-charge-against-amount'),
      columnKey: 'notChargeAgainstAmt',
      columnWidth: '80px',
      align: 'center',
      sortFn: (a: DelayInfo, b: DelayInfo) =>
        a.notChargeAgainstAmt - b.notChargeAgainstAmt,
    },
    {
      title: ('scheduled-debit-date'),
      columnKey: 'scheduledDebitDate',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: DelayInfo, b: DelayInfo) =>
        a.scheduledDebitDate.localeCompare(b.scheduledDebitDate),
    },
    {
      title: ('open-days'),
      columnKey: 'openDays',
      columnWidth: '80px',
      align: 'center',
      sortFn: (a: DelayInfo, b: DelayInfo) => a.openDays - b.openDays,
    },
    {
      title: ('delay-charge-against-days'),
      columnKey: 'delayChargeAgainstDays',
      columnWidth: '80px',
      align: 'center',
      sortFn: (a: DelayInfo, b: DelayInfo) =>
        a.delayChargeAgainstDays - b.delayChargeAgainstDays,
    },
    {
      title: ('after-date'),
      columnKey: 'afterDate',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: DelayInfo, b: DelayInfo) =>
        a.afterDate.localeCompare(b.afterDate),
    },
    {
      title: ('delay-reason'),
      columnKey: 'delayReason',
      columnWidth: '150px',
      align: 'center',
      sortFn: (a: DelayInfo, b: DelayInfo) =>
        a.delayReason.localeCompare(b.delayReason),
    },
];
