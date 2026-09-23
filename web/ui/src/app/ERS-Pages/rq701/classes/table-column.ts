import { TableColumnModel } from 'src/app/shared/models';
import { CashXTemplateListItem, SalaryInfo } from './data-item';

export const SalaryTableColumn: TableColumnModel[] = [
  {
    // 項目（明細編號）
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => (a.seq || 0) - (b.seq || 0),
  },
  {
    // 公司类别
    title: 'company',
    columnKey: 'companyCategory',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) =>
      a.companyCategory.localeCompare(b.companyCategory),
  },
  {
    // 公司代碼
    title: 'companyCode',
    columnKey: 'companyCode',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) =>
      a.companyCode.localeCompare(b.companyCode),
  },
  {
    // 決核部門
    title: 'Decision-making department',
    columnKey: 'expenseAttribDept',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.expenseAttribDept.localeCompare(b.expenseAttribDept),
  },
  {
    // 費用歸屬部門
    title: 'col.expense-attribution-department',
    columnKey: 'costdeptid',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => (a.costdeptid || '').localeCompare(b.costdeptid || ''),
  },
  {
    // 报销场景
    title: 'reimbursement-scene',
    columnKey: 'scenarioTypeName',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) =>
      a.scenarioTypeName.localeCompare(b.scenarioTypeName),
  },
  {
    // 需款日期
    title: 'required-salary-date',
    columnKey: 'feeDate',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) =>
      a.feeDate.localeCompare(b.feeDate),
  },
  {
    // 费用所属期
    title: 'expenses-period',
    columnKey: 'salaryMonth',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) =>
      a.salaryMonth.localeCompare(b.salaryMonth),
  },
  {
    // 付款對象
    title: 'vendor-name',
    columnKey: 'vendorName',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.vendorName.localeCompare(b.vendorName),
  },
  {
    // 银行
    title: 'bank',
    columnKey: 'bank',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.bank.localeCompare(b.bank),
  },
  {
    // 請款方式
    title: 'request-payment',
    columnKey: 'requestPaymentName',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) =>
      a.requestPayment.localeCompare(b.requestPayment),
  },
  {
    // 币别
    title: 'col.currency',
    columnKey: 'curr',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.curr.localeCompare(b.curr),
  },
  {
    // 申请金额
    title: 'col.applied-amount',
    columnKey: 'appliedAmount',
    columnWidth: '130px',
    align: 'right',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.appliedAmount - b.appliedAmount,
  },
  {
    // 折算本位币
    title: 'col.conversion-to-local-currency',
    columnKey: 'toLocalAmt',
    columnWidth: '100px',
    align: 'right',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.toLocalAmt - b.toLocalAmt,
  },
  {
    // 汇率
    title: 'col.exchange-rate',
    columnKey: 'exchangeRate',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.exchangeRate - b.exchangeRate,
  },
  {
    // 摘要
    title: 'digest',
    columnKey: 'digest',
    columnWidth: '150px',
    align: 'left',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.digest.localeCompare(b.digest),
  },
];

/** 選擇模板彈窗表格欄位 */
export const TemplateSelectTableColumn: TableColumnModel[] = [
  {
    title: '',
    columnKey: '_select',
    columnWidth: '56px',
    align: 'center',
  },
  {
    title: 'template-name',
    columnKey: 'templateName',
    columnWidth: '220px',
    align: 'left',
    sortFn: (a: CashXTemplateListItem, b: CashXTemplateListItem) =>
      (a.templateName).localeCompare(b.templateName),
  },
  {
    title: 'expense-account-no',
    columnKey: 'rno',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: CashXTemplateListItem, b: CashXTemplateListItem) =>
      (a.rno).localeCompare(b.rno),
  },
  {
    title: 'reimbursement-scene',
    columnKey: 'senarioName',
    columnWidth: '260px',
    align: 'left',
    sortFn: (a: CashXTemplateListItem, b: CashXTemplateListItem) =>
      (a.senarioName).localeCompare(b.senarioName),
  },
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '220px',
    align: 'center',
    sortFn: (a: CashXTemplateListItem, b: CashXTemplateListItem) =>
      (a.company).localeCompare(b.company),
  },
  {
    title: 'action',
    columnKey: '_action',
    columnWidth: '100px',
    align: 'center',
  },
];
