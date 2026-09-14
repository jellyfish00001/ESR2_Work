import { TableColumnModel } from 'src/app/shared/models';
import { detailInfo } from './data-item';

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
 * 數字格式化：千分位、最多兩位小數，不補 0（例如 1.5 顯示 1.5 而非 1.50）
 */
const numberFormatter = (value: any): string => {
  if (value === null || value === undefined) return '';
  const numericValue = parseFloat(value);
  return new Intl.NumberFormat('en-US', {
    minimumFractionDigits: 0,
    maximumFractionDigits: 2
  }).format(numericValue);
};

/**
 * 数字格式化函数 整數
 */
const numberFormatterInteger = (value: any): string => {
  if (value === null || value === undefined) return '';
  const numericValue = parseFloat(value);
  const integerValue = Math.round(numericValue);
  return new Intl.NumberFormat('en-US', {}).format(integerValue);
};

  // 表格
  export const arSysAccountInfoTableColumn: TableColumnModel[] = [
    {
      title: 'accounting-subject-code',
      columnKey: 'acctcode',
      columnWidth: '',
      align: 'center',
      sortFn: (a: detailInfo, b: detailInfo) => a.acctcode.localeCompare(b.acctcode),
    },
    {
      title: 'accounting-subject-name',
      columnKey: 'acctname',
      columnWidth: '',
      align: 'center',
      sortFn: (a: detailInfo, b: detailInfo) =>
        a.acctname.localeCompare(b.acctname)
    },
    {
      title: 'accounting-cuser',
      columnKey: 'cuser',
      columnWidth: '',
      align: 'center',
      sortFn: (a: detailInfo, b: detailInfo) =>
        a.cuser.localeCompare(b.cuser),
    },
    {
      title: 'accounting-cdate',
      columnKey: 'cdate',
      columnWidth: '',
      align: 'center',
      sortFn: (a: detailInfo, b: detailInfo) =>
        a.cdate.localeCompare(b.cdate),
    },
    {
      title: 'muser',
      columnKey: 'muser',
      columnWidth: '',
      align: 'center',
      sortFn: (a: detailInfo, b: detailInfo) =>
        a.muser.localeCompare(b.muser),
    },
    {
      title: 'mdate',
      columnKey: 'mdate',
      columnWidth: '',
      align: 'center',
      sortFn: (a: detailInfo, b: detailInfo) =>
        a.mdate.localeCompare(b.mdate),
    },
    {
      title: 'company',
      columnKey: 'company',
      columnWidth: '',
      align: 'center',
      sortFn: (a: detailInfo, b: detailInfo) =>
        a.company.localeCompare(b.company),
    }
  ];
