import { TableColumnModel } from 'src/app/shared/models';
import { FormDetail } from './data-item';

export const DetailTableColumn: TableColumnModel[] = [
  {
    title: 'rno', // 單據編號
    columnKey: 'rno',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.rno || '').localeCompare(b.rno || ''),
  },
  {
    title: 'tripId', // 單據編號
    columnKey: 'tripId',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.tripId || '').localeCompare(b.tripId || ''),
  },
  {
    title: 'signStatus', // 簽核狀態
    columnKey: 'signStatus',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.signStatus || '').localeCompare(b.signStatus || ''),
  },
  {
    title: 'request-Date',  // 預約日期
    columnKey: 'requestDate',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.requestDate || '').localeCompare(b.requestDate || ''),
  },
  {
    title: 'city', // 城市
    columnKey: 'city',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.city || '').localeCompare(b.city || ''),
  },
  {
    title: 'pickupAddress', // 上車地點
    columnKey: 'pickupAddress',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.pickupAddress || '').localeCompare(b.pickupAddress || ''),
  },
  {
    title: 'dropOffAddress', // 下車地點
    columnKey: 'dropOffAddress',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.dropOffAddress || '').localeCompare(b.dropOffAddress || ''),
  },
  {
    title: 'requestDate',  // 預約日期
    columnKey: 'requestDate',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.requestDate || '').localeCompare(b.requestDate || ''),
  },
  {
    title: 'requestTime', // 預約時間
    columnKey: 'requestTime',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.requestTime || '').localeCompare(b.requestTime || ''),
  },
    {
    title: 'dropOffDate',  // 下車日期
    columnKey: 'dropOffDate',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.dropOffDate || '').localeCompare(b.dropOffDate || ''),
  },
  {
    title: 'dropOffTime', // 下車時間
    columnKey: 'dropOffTime',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.dropOffTime || '').localeCompare(b.dropOffTime || ''),
  },
  {
    title: 'firstName', // 姓
    columnKey: 'firstName',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.firstName || '').localeCompare(b.firstName || ''),
  },
  {
    title: 'lastName', // 名字
    columnKey: 'lastName',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.lastName || '').localeCompare(b.lastName || ''),
  },
  {
    title: 'employeeId', // 員工ID
    columnKey: 'employeeId',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.employeeId || '').localeCompare(b.employeeId || ''),
  },
  {
    title: 'expenseCode', // 費用代碼
    columnKey: 'expenseCode',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.expenseCode || '').localeCompare(b.expenseCode || ''),
  },
  {
    title: 'expenseMemo',// 費用說明
    columnKey: 'expenseMemo',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.expenseMemo || '').localeCompare(b.expenseMemo || ''),
  },
  {
    title: 'program', // 搭乘方案
    columnKey: 'program',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.program || '').localeCompare(b.program || ''),
  },
  {
    title: 'group', // 乘車組別
    columnKey: 'group',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.group || '').localeCompare(b.group || ''),
  },

  {
    title: 'localCurrencyCode',
    columnKey: 'localCurrencyCode',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.localCurrencyCode || '').localeCompare(b.localCurrencyCode || ''),
  },
  {
    title: 'transactionAmountInHomeCurrency',
    columnKey: 'transactionAmountInHomeCurrency',
    columnWidth: '160px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.transactionAmountInHomeCurrency ?? 0) - (b.transactionAmountInHomeCurrency ?? 0),
  },
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => (a.company || '').localeCompare(b.company || ''),
  },
];
