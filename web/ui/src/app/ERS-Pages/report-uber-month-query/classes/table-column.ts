import { TableColumnModel } from 'src/app/shared/models';
import { UberMonthlyStatus,CheckStatusDetail } from './data-item';

/**
 * 日期格式化函数
 */
const dateFormatter = (value: any): string => {
  if (!value) return ''; // 防止空值时报错
  return new Date(value).toLocaleDateString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit'
  });
};

/**
 * True = Y  False = N
 */
const boolFormatter = (value: any): string => {
  if (value === true) return 'Y';
  if (value === false) return 'N';
  return ''; // 不是 boolean 時回傳空字串
};

const compareText = (left: string, right: string): number => {
  const a = (left ?? '').toString();
  const b = (right ?? '').toString();
  return a.localeCompare(b);
};

const toNumber = (value: string): number => {
  const normalized = (value ?? '').toString().split(',').join('');
  const parsed = Number(normalized);
  return Number.isNaN(parsed) ? 0 : parsed;
};

export const UberMonthTableColum: TableColumnModel[] = [
  {
    title: 'company-code',
    columnKey: 'company',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: UberMonthlyStatus, b: UberMonthlyStatus) => compareText(a.company, b.company),
  },
  {
    title: 'uberMonthFTP',
    columnKey: 'monthly',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: UberMonthlyStatus, b: UberMonthlyStatus) => compareText(a.monthly, b.monthly),
  },
  {
    title: 'uberMMonthDate',
    columnKey: 'cdate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: UberMonthlyStatus, b: UberMonthlyStatus) => {
      const dateA = new Date(a.cdate).getTime();
      const dateB = new Date(b.cdate).getTime();
      return dateA - dateB; // 升序，如果要降序就反過來
    },
    formatter: dateFormatter,
  },
  {
    title: 'uberMonthUploadUser',
    columnKey: 'cuser',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: UberMonthlyStatus, b: UberMonthlyStatus) => compareText(a.cuser, b.cuser),
  },
  {
    title: 'status',
    columnKey: 'status',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: UberMonthlyStatus, b: UberMonthlyStatus) => compareText(a.status, b.status),
  },
  {
    title: 'col.invoice-file',
    columnKey: 'fileName',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: UberMonthlyStatus, b: UberMonthlyStatus) => compareText(a.fileName, b.fileName),
  },
]


export const CheckUberMonthTableColum: TableColumnModel[] = [
  {
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => a.seq - b.seq,
  },
  {
    title: 'company-code',
    columnKey: 'company',
    columnWidth: '120px',
    align: 'center',
  },
  {
    title: 'status',
    columnKey: 'status',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => {
      // true 會被視為 1，false 視為 0
      return Number(a.status) - Number(b.status);
      // 如果要讓 true 在前面，就反過來：Number(b.status) - Number(a.status)
    },
  },
  {
    title: 'UberID.day',
    columnKey: 'dayTripId',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => compareText(a.dayTripId, b.dayTripId),
  },
  {
    title: 'UberID.month',
    columnKey: 'monthTripId',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => compareText(a.monthTripId, b.monthTripId),
  },
  {
    title: 'Uber.pay.day',
    columnKey: 'day_TransactionAmountInHomeCurrency',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => a.day_TransactionAmountInHomeCurrency - b.day_TransactionAmountInHomeCurrency,
  },
  {
    title: 'Uber.pay.month',
    columnKey: 'month_TransactionAmountInHomeCurrency',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => a.month_TransactionAmountInHomeCurrency - b.month_TransactionAmountInHomeCurrency,
  },
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => compareText(a.rno, b.rno),
  },
  {
    title: 'formstate',
    columnKey: 'signStatus',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => compareText(a.signStatus, b.signStatus),
  },
  {
    title: 'dropOffDate',
    columnKey: 'dropOffDate',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => {
      const dateA = new Date(a.dropOffDate).getTime();
      const dateB = new Date(b.dropOffDate).getTime();
      return dateA - dateB; // 升序，如果要降序就反過來
    },
    formatter: dateFormatter,
  },
  {
    title: 'email',
    columnKey: 'email',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => compareText(a.email, b.email),
  },
  {
    title: 'program',
    columnKey: 'program',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => compareText(a.program, b.program),
  },
  {
    title: 'col.expense-attribution-department',
    columnKey: 'expenseCode',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => compareText(a.dept, b.dept),
  },
  {
    title: 'UberIsList',
    columnKey: 'islist',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CheckStatusDetail, b: CheckStatusDetail) => {
      // true 會被視為 1，false 視為 0
      return Number(a.islist) - Number(b.islist);
      // 如果要讓 true 在前面，就反過來：Number(b.status) - Number(a.status)
    },
    formatter: boolFormatter,
  },
];
