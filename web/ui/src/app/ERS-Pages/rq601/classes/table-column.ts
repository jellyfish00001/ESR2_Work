import { TableColumnModel } from 'src/app/shared/models';
import { ReturnTaiwanInfo, ExceptionDetail } from './data-item';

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
 * 数字格式化函数
 * 自动处理千分位，且根据是否有小数动态显示小数点（最多保留两位小数）
 */
const numberFormatter = (value: any): string => {
  if (value === null || value === undefined) return ''; // 如果是 null 或 undefined 返回空字符串
  const numericValue = parseFloat(value);               // 转为浮点数

  // 判断是否有小数位
  const hasDecimal = numericValue % 1 !== 0;            // 如果余数不是 0，说明有小数

  // 使用 Intl.NumberFormat 格式化，自动处理千分位
  return new Intl.NumberFormat('en-US', {
    minimumFractionDigits: hasDecimal ? 2 : 0,          // 如果有小数部分，显示两位小数；否则显示整数
    maximumFractionDigits: 2                            // 最多保留两位小数
  }).format(numericValue);
};

export const ReturnTaiwanTableColumn: TableColumnModel[] = [
  {
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => (a.seq || 0) - (b.seq || 0),
  },
  {
    title: 'col.datetime',
    columnKey: 'feeDate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => a.feeDate.localeCompare(b.feeDate),
  },
  {
    title: 'reimbursement-scene',
    columnKey: 'scenarioTypeName',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => a.scenarioTypeName.localeCompare(b.scenarioTypeName),
  },
  {
    title: 'col.expense-attribution-department',
    columnKey: 'expenseAttribDept',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => a.expenseAttribDept.localeCompare(b.expenseAttribDept),
  },
  {
    title: 'col.currency',
    columnKey: 'curr',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => a.curr.localeCompare(b.curr),
  },
  {
    title: 'col.applied-amount',
    columnKey: 'appliedAmount',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => a.appliedAmount - b.appliedAmount,
    formatter: numberFormatter,
  },
  {
    title: 'col.exchange-rate',
    columnKey: 'exchangeRate',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => a.exchangeRate - b.exchangeRate,
  },
  {
    title: 'col.conversion-to-local-currency',
    columnKey: 'toLocalCurrAmount',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => a.toLocalCurrAmount - b.toLocalCurrAmount,
    formatter: numberFormatter,
  },
  {
    title: 'digest',
    columnKey: 'digest',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => a.digest.localeCompare(b.digest),
  },
  {
    title: 'col.remark',
    columnKey: 'remark',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => a.remark.localeCompare(b.remark),
  },
  {
    title: ('actual-reimbursable-amount'),
    columnKey: 'actualAmt',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ReturnTaiwanInfo, b: ReturnTaiwanInfo) => a.actualAmt - b.actualAmt,
    formatter: numberFormatter,
  },
];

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
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.fileUrl.localeCompare(b.fileUrl),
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
