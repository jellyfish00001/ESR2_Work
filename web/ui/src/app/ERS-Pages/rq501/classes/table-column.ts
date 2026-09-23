import { TableColumnModel } from 'src/app/shared/models';
import { OverdueChargeAgainstDetail } from '../classes/data-item';
import { ExceptionDetail, GeneralExpenseInfo } from './data-item';

export const DetailTableColumn: TableColumnModel[] = [
  {
    title: ('invoice-code'), //發票代碼
    columnKey: 'invoiceCode',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) =>
      a.invoiceCode.localeCompare(b.invoiceCode),
  },
  {
    title: ('invoice-no'), //發票號碼
    columnKey: 'invoiceNo',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.invoiceNo.localeCompare(b.invoiceNo),
  },
  {
    title: ('total-amount-including-tax'), //含稅總金額
    columnKey: 'oamount',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.oamount - b.oamount,
  },
  {
    title: ('currency'), //含稅總金額
    columnKey: 'curr',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.curr.localeCompare(b.curr),
  },
  {
    title: ('tax-loss'), //稅金損失
    columnKey: 'taxLoss',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.taxLoss - b.taxLoss,
  },
  {
    title: ('price-excluding-tax'), //不含稅金額
    columnKey: 'amount',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.amount - b.amount,
  },
  {
    title: ('tax-amount'), //稅額
    columnKey: 'taxamount',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.taxamount - b.taxamount,
  },
  {
    title: ('afford-party'), //承擔方
    columnKey: 'affordParty',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.affordParty.localeCompare(b.affordParty),
  },
  {
    title: ('abnormalReason'), //異常原因
    columnKey: 'expdesc',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.expdesc.localeCompare(b.expdesc),
  },
  {
    title: ('isAbnormalInvoice'), //是否異常發票
    columnKey: 'isAbnormal',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.isAbnormal.localeCompare(b.isAbnormal),
  },
];

export const ExpenseTableColumn: TableColumnModel[] = [
  {
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => (a.seq || 0) - (b.seq || 0),
  },
  {
    title: ('date-of-expense'), //費用日期
    columnKey: 'feeDate',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.feeDate.localeCompare(b.feeDate),
  },
  {
    title: ('receiver-emplid'), //收款人員工號
    columnKey: 'payeeId',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeId.localeCompare(b.payeeId),
  },
  {
    title: ('payee-name'), //收款人
    columnKey: 'payeeName',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeName.localeCompare(b.payeeName),
  },
  {
    title: ('payee-deptid'), //收款人部門
    columnKey: 'payeeDeptid',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeDeptid.localeCompare(b.payeeDeptid),
  },
  {
    title: ('bank-name'), //銀行名稱
    columnKey: 'bankName',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.bankName.localeCompare(b.bankName),
  },
  {
    title: ('digest'), //摘要
    columnKey: 'digest',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.digest.localeCompare(b.digest),
  },
  {
    title: ('col.expense-attribution-department'), //費用歸屬部門
    columnKey: 'attribDept',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.attribDept.localeCompare(b.attribDept),
  },
  {
    title: ('col.currency'), //幣別
    columnKey: 'curr',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.curr.localeCompare(b.curr),
  },
  {
    title: ('reimbursement-amount'), //報銷金額
    columnKey: 'expenseAmt',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.expenseAmt - b.expenseAmt,
  },
  {
    title: ('col.exchange-rate'), //匯率
    columnKey: 'exchangeRate',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.exchangeRate - b.exchangeRate,
  },
  {
    title: ('col.conversion-to-local-currency'), //轉換為本地幣別
    columnKey: 'toLocalAmt',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.toLocalAmt - b.toLocalAmt,
  },
  {
    title: ('advance-fund-no'),
    columnKey: 'advanceRno',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.advanceRno.localeCompare(b.advanceRno),
  },
  {
    title: 'reversalAmount',
    columnKey: 'advanceAmount',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.advanceAmount - b.advanceAmount,
  },
  {
    title: ('invoice-no'), //發票號碼
    columnKey: 'invoice',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.invoice.localeCompare(b.invoice),
  },
];

export const ExpenseTableColumnMX: TableColumnModel[] = [
  {
    title: ('date-of-expense'), //費用日期
    columnKey: 'feeDate',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.feeDate.localeCompare(b.feeDate),
  },
  {
    title: ('receiver-emplid'), //收款人員工號
    columnKey: 'payeeId',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeId.localeCompare(b.payeeId),
  },
  {
    title: ('payee-name'), //收款人
    columnKey: 'payeeName',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeName.localeCompare(b.payeeName),
  },
  {
    title: ('payee-deptid'), //收款人部門
    columnKey: 'payeeDeptid',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeDeptid.localeCompare(b.payeeDeptid),
  },
  {
    title: ('bank-name'), //銀行名稱
    columnKey: 'bankName',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.bankName.localeCompare(b.bankName),
  },
  {
    title: ('digest'), //摘要
    columnKey: 'digest',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.digest.localeCompare(b.digest),
  },
  {
    title: ('col.expense-attribution-department'), //費用歸屬部門
    columnKey: 'attribDept',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.attribDept.localeCompare(b.attribDept),
  },
  {
    title: ('col.currency'), //幣別
    columnKey: 'curr',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.curr.localeCompare(b.curr),
  },
  {
    title: ('reimbursement-amount'), //報銷金額
    columnKey: 'expenseAmt',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.expenseAmt - b.expenseAmt,
  },
  {
    title: ('col.exchange-rate'), //匯率
    columnKey: 'exchangeRate',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.exchangeRate - b.exchangeRate,
  },
  {
    title: ('col.conversion-to-local-currency'), //轉換為本地幣別
    columnKey: 'toLocalAmt',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.toLocalAmt - b.toLocalAmt,
  },
  {
    title: ('tax-amount'), //稅額
    columnKey: 'taxexpense',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.taxexpense - b.taxexpense,
  },
  {
    title: ('invoice-no'), //發票號碼
    columnKey: 'invoice',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.invoice.localeCompare(b.invoice),
  },
  {
    title: ('retention-iva'), //Retention IVA
    columnKey: 'retentionIVA',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.retentionIVA - b.retentionIVA,
  },
  {
    title: ('retention-isr'), //Retention ISR
    columnKey: 'retentionISR',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.retentionISR - b.retentionISR,
  },
];

export const OvertimeMealExpenseTableColumn: TableColumnModel[] = [
  {
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => (a.seq || 0) - (b.seq || 0),
  },
  {
    title: ('date-of-expense'), //費用日期
    columnKey: 'feeDate',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.feeDate.localeCompare(b.feeDate),
  },
  {
    title: ('receiver-emplid'), //收款人員工號
    columnKey: 'payeeId',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeId.localeCompare(b.payeeId),
  },
  {
    title: ('payee'), //收款人
    columnKey: 'payeeName',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeName.localeCompare(b.payeeName),
  },
  {
    title: ('payee-deptid'), //收款人部門
    columnKey: 'payeeDeptid',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeDeptid.localeCompare(b.payeeDeptid),
  },
  {
    title: ('col.expense-attribution-department'), //費用歸屬部門
    columnKey: 'attribDept',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.attribDept.localeCompare(b.attribDept),
  },
  {
    title: ('bank-name'), //銀行名稱
    columnKey: 'bankName',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.bankName.localeCompare(b.bankName),
  },
  {
    title: ('city-on-business'), //城市
    columnKey: 'cityOnBusiness',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.cityOnBusiness.localeCompare(b.cityOnBusiness),
  },
  {
    title: ('start-time'), //開始時間
    columnKey: 'startingTime',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.startingTime.localeCompare(b.startingTime),
  },
  {
    title: ('back-time'), //結束時間
    columnKey: 'backTime',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.backTime.localeCompare(b.backTime),
  },
  {
    title: ('col.currency'), //幣別
    columnKey: 'curr',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.curr.localeCompare(b.curr),
  },
  {
    title: ('reimbursement-amount'), //報銷金額
    columnKey: 'expenseAmt',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.expenseAmt - b.expenseAmt,
  },
  {
    title: ('col.exchange-rate'), //匯率
    columnKey: 'exchangeRate',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.exchangeRate - b.exchangeRate,
  },
  {
    title: ('col.conversion-to-local-currency'), //轉換為本地幣別
    columnKey: 'toLocalAmt',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.toLocalAmt - b.toLocalAmt,
  },
  {
    title: ('digest'), //摘要
    columnKey: 'digest',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.digest.localeCompare(b.digest),
  },
];

export const DriveFuelExpenseTableColumn: TableColumnModel[] = [
  {
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => (a.seq || 0) - (b.seq || 0),
  },
  {
    title: ('date-of-expense'), //費用日期
    columnKey: 'feeDate',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.feeDate.localeCompare(b.feeDate),
  },
  {
    title: ('receiver-emplid'), //收款人員工號
    columnKey: 'payeeId',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeId.localeCompare(b.payeeId),
  },
  {
    title: ('payee'), //收款人
    columnKey: 'payeeName',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeName.localeCompare(b.payeeName),
  },
  {
    title: ('payee-deptid'), //收款人部門
    columnKey: 'payeeDeptid',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.payeeDeptid.localeCompare(b.payeeDeptid),
  },
  {
    title: ('col.expense-attribution-department'), //費用歸屬部門
    columnKey: 'attribDept',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.attribDept.localeCompare(b.attribDept),
  },
  {
    title: ('bank-name'), //銀行名稱
    columnKey: 'bankName',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.bankName.localeCompare(b.bankName),
  },
  {
    title: ('starting-place'), //起始地點
    columnKey: 'startingPlace',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.startingPlace.localeCompare(b.startingPlace),
  },
  {
    title: ('vehicle-type'), //車輛類型
    columnKey: 'carTypeName',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.carTypeName.localeCompare(b.carTypeName),
  },
  {
    title: ('kil'), //公里數
    columnKey: 'kil',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.kil - b.kil,
  },
  {
    title: ('col.currency'), //幣別
    columnKey: 'curr',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.curr.localeCompare(b.curr),
  },
  {
    title: ('reimbursement-amount'), //報銷金額
    columnKey: 'expenseAmt',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.expenseAmt - b.expenseAmt,
  },
  {
    title: ('col.exchange-rate'), //匯率
    columnKey: 'exchangeRate',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.exchangeRate - b.exchangeRate,
  },
  {
    title: ('col.conversion-to-local-currency'), //轉換為本地幣別
    columnKey: 'toLocalAmt',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.toLocalAmt - b.toLocalAmt,
  },
  {
    title: ('digest'), //摘要
    columnKey: 'digest',
    columnWidth: '',
    align: 'center',
    sortFn: (a: GeneralExpenseInfo, b: GeneralExpenseInfo) => a.digest.localeCompare(b.digest),
  },
];
export const chargeAgainstTableColumn: TableColumnModel[] = [
  {
    title: ('company-code'),
    columnKey: 'companyCode',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.companyCode.localeCompare(b.companyCode),
  },
  {
    title: ('reimbursement-scene'),
    columnKey: 'scenarioTypeName',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.scenarioTypeName.localeCompare(b.scenarioTypeName),
  },
  {
    title: ('applicant-name'),
    columnKey: 'applicantName',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) => a.applicantName.localeCompare(b.applicantName),
  },
  {
    title: ('applicant-emplid'),
    columnKey: 'applicantId',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) => a.applicantId.localeCompare(b.applicantId),
  },
  {
    title: ('payee'),
    columnKey: 'payeeName',
    columnWidth: '85px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) => a.payeeName.localeCompare(b.payeeName),
  },
  {
    title: ('receiver-emplid'),
    columnKey: 'payeeId',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) => a.payeeId.localeCompare(b.payeeId),
  },
  {
    title: ('advance-fund-no'),
    columnKey: 'advanceFundRno',
    columnWidth: '115px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) => a.advanceFundRno.localeCompare(b.advanceFundRno),
  },
  {
    title: ('digest'),
    columnKey: 'digest',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) => a.digest.localeCompare(b.digest),
  },
  {
    title: ('col.applied-amount'),
    columnKey: 'appliedAmt',
    columnWidth: '85px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) => a.appliedAmt - b.appliedAmt,
  },
  {
    title: ('not-charge-against-amount'),
    columnKey: 'notChargeAgainstAmt',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) => a.notChargeAgainstAmt - b.notChargeAgainstAmt,
  },
  {
    title: ('open-days'),
    columnKey: 'openDays',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) => a.openDays - b.openDays,
  },
  {
    title: ('delay-times'),
    columnKey: 'delayTimes',
    columnWidth: '85px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) => a.delayTimes - b.delayTimes,
  }
];
