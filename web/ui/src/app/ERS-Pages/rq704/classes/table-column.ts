import { TableColumnModel } from 'src/app/shared/models';
import { SalaryInfo } from './data-item';

export const SalaryTableColumn: TableColumnModel[] = [
  {
    // 序號
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => (a.seq) - (b.seq),
  },
  {
    title: 'col-company',
    columnKey: 'company',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.company.localeCompare(b.company),
  },
  {
    title: 'reimbursement-scene',
    columnKey: 'scenarioTypeName',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.scenarioTypeName.localeCompare(b.scenarioTypeName),
  },
  {
    title: 'Decision-making department',
    columnKey: 'expenseAttribDept',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.expenseAttribDept.localeCompare(b.expenseAttribDept),
  },
  {
    title: 'col.expense-attribution-department',
    columnKey: 'costdeptid',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => (a.costdeptid || '').localeCompare(b.costdeptid || ''),
  },
  {
    title: 'required-salary-date',
    columnKey: 'feeDate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.feeDate.localeCompare(b.feeDate),
  },
  {
    title: 'expenses-period',
    columnKey: 'salaryMonth',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.salaryMonth.localeCompare(b.salaryMonth),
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
    title: 'bank',
    columnKey: 'bank',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.bank.localeCompare(b.bank),
  },
  {
    title: 'request-payment',
    columnKey: 'requestPaymentName',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.requestPayment.localeCompare(b.requestPayment),
  },
  {
    title: 'col.currency',
    columnKey: 'curr',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.curr.localeCompare(b.curr),
  },
  {
    title: 'col.exchange-rate',
    columnKey: 'exchangeRate',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => (a.exchangeRate || 0) - (b.exchangeRate || 0),
  },
  {
    title: 'col.applied-amount',
    columnKey: 'appliedAmount',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.appliedAmount - b.appliedAmount,
  },
  {
    title: 'payment-amount',
    columnKey: 'actualAmount',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.actualAmount - b.actualAmount,
  },
  {
    title: 'digest',
    columnKey: 'digest',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: SalaryInfo, b: SalaryInfo) => a.digest.localeCompare(b.digest),
  }
];
