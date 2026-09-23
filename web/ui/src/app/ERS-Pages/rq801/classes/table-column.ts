import { TableColumnModel } from 'src/app/shared/models';
import { Cash5ExcelDto } from './data-item';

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


export const InvoiceTableColumn: TableColumnModel[] = [
  {
    title: ('invoice-type'),  //發票類型
    columnKey: 'invtype',
    columnWidth: '40px',
    align: 'center',
    sortFn: null
  },
  {
    title: ('invoice-date'), //發票日期
    columnKey: 'invdate',
    columnWidth: '30px',
    align: 'center',
    sortFn: null
  },
  {
    title: ('invoice-amount'), //發票金額
    columnKey: 'amount',
    columnWidth: '50px',
    align: 'center',
    sortFn: null
  },
  {
    title: ('currency'), //幣別
    columnKey: 'curr',
    columnWidth: '20px',
    align: 'center',
    sortFn: null
  },
  {
    title: ('buyer_tax_no'), //買方稅號/統編
    columnKey: 'buyertaxid',
    columnWidth: '50px',
    align: 'center',
    sortFn: null
  },
  {
    title: ('sales_tax_no'), //賣方稅號/統編
    columnKey: 'sellertaxid',
    columnWidth: '50px',
    align: 'center',
    sortFn: null
  },
  {
    title: ('import-tax'), //進口稅​
    columnKey: 'importtax',
    columnWidth: '50px',
    align: 'center',
    sortFn: null
  },
  {
    title: ('tradePromotionFee'), //推廣貿易服務費​
    columnKey: 'tradePromotionFee',
    columnWidth: '50px',
    align: 'center',
    sortFn: null
  },
  {
    title: ('businessTax'), //營業稅
    columnKey: 'businessTax',
    columnWidth: '30px',
    align: 'center',
    sortFn: null
  },
  {
    title: ('businessTaxBase'), //營業稅稅基
    columnKey: 'businessTaxBase',
    columnWidth: '50px',
    align: 'center',
    sortFn: null
  },
  {
    title: ('col.remark'), //備註
    columnKey: 'remark',
    columnWidth: '50px',
    align: 'center',
    sortFn: null
  }
];

export const ExcelTableColumn: TableColumnModel[] = [
  {
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '40px',
    align: 'center',
    sortFn: (a: Cash5ExcelDto, b: Cash5ExcelDto) => (a.seq || 0) - (b.seq || 0),
  },
  {
    title: ('reimbursement-scene'),  //報銷情景
    columnKey: 'senarioname',
    columnWidth: '60px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('expense-category'),  //費用類別
    columnKey: 'expcode',
    columnWidth: '60px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('accounting-subject'),  //會計科目
    columnKey: 'acctcode',
    columnWidth: '70px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('col.expense-attribution-department'),  //費用歸屬部門
    columnKey: 'deptid',
    columnWidth: '60px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('digest'),  // 摘要
    columnKey: 'summary',
    columnWidth: '90px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('vendor-unifyCode'), //廠商統一編號
    columnKey: 'unifycode',
    columnWidth: '70px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('reportNumber'),  //報單號碼
    columnKey: 'requestrno',
    columnWidth: '70px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('taxInvoiceOrVoucherNumber'),  //稅單號碼/發票號碼/憑證號碼
    columnKey: 'invoice',
    columnWidth: '110px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('paymentOrInvoiceOrVoucherDate'),  //稅單付訖日期/發票日期/憑證日期
    columnKey: 'rdate',
    columnWidth: '100px',
    align: 'center',
    sortFn: null,
    formatter: dateFormatter
  },
  {
    title: ('importTaxOrOtherFees'),  //進口稅/其它費用
    columnKey: 'importtax',
    columnWidth: '80px',
    align: 'center',
    sortFn: null,
    formatter: numberFormatter
  },
  {
    title: ('tradePromotionFee'), //推廣貿易服務費​
    columnKey: 'tradePromotionFee',
    columnWidth: '80px',
    align: 'center',
    sortFn: null,
    formatter: numberFormatter
  },
  {
    title: ('businessTax'),  //營業稅
    columnKey: 'taxexpense',
    columnWidth: '80px',
    align: 'center',
    sortFn: null,
    formatter: numberFormatter
  },
  {
    title: ('totalTaxAndFees'),  //稅費合計
    columnKey: 'amount1',
    columnWidth: '80px',
    align: 'center',
    sortFn: null,
    formatter: numberFormatter
  },
  {
    title: ('taxbase'),  //稅基
    columnKey: 'taxbaseamount',
    columnWidth: '80px',
    align: 'center',
    sortFn: null,
    formatter: numberFormatter
  },
  {
    title: ('currency'),  //幣別
    columnKey: 'currency',
    columnWidth: '40px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('col.tax-rate'),  // 匯率
    columnKey: 'rate',
    columnWidth: '50px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('Assignment'),  // assignment
    columnKey: 'assignment',
    columnWidth: '50px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('project-code'),  // project code
    columnKey: 'projectcode',
    columnWidth: '80px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('col.conversion-to-local-currency'),  // 折算本未幣
    columnKey: 'baseamt',
    columnWidth: '80px',
    align: 'center',
    sortFn: null,
    formatter: numberFormatterInteger
  },
];
