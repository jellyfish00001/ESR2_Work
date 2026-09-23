import { TableColumnModel } from 'src/app/shared/models';
import { OverdueChargeAgainstDetail, AdvanceFundInfo } from './data-item';

/**
 * 逾期未沖賬明細表格欄位定義
 */
export const ChargeAgainstTableColumn: TableColumnModel[] = [
  {
    // 公司代碼
    title: 'company-code',
    columnKey: 'companyCode',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.companyCode.localeCompare(b.companyCode),
  },
  {
    // 申請人姓名
    title: 'applicant-name',
    columnKey: 'applicantName',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.applicantName.localeCompare(b.applicantName),
  },
  {
    // 申請人工號
    title: 'applicant-emplid',
    columnKey: 'applicantId',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.applicantId.localeCompare(b.applicantId),
  },
  {
    // 收款人
    title: 'payee',
    columnKey: 'payeeName',
    columnWidth: '85px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.payeeName.localeCompare(b.payeeName),
  },
  {
    // 收款人工號
    title: 'receiver-emplid',
    columnKey: 'payeeId',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.payeeId.localeCompare(b.payeeId),
  },
  {
    // 預支單號
    title: 'advance-fund-no',
    columnKey: 'advanceFundRno',
    columnWidth: '115px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.advanceFundRno.localeCompare(b.advanceFundRno),
  },
  {
    // 摘要
    title: 'digest',
    columnKey: 'digest',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.digest.localeCompare(b.digest),
  },
  {
    // 申請金額
    title: 'col.applied-amount',
    columnKey: 'appliedAmt',
    columnWidth: '85px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.appliedAmt - b.appliedAmt,
  },
  {
    // 未沖賬金額
    title: 'not-charge-against-amount',
    columnKey: 'notChargeAgainstAmt',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.notChargeAgainstAmt - b.notChargeAgainstAmt,
  },
  {
    // 開立天數
    title: 'open-days',
    columnKey: 'openDays',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.openDays - b.openDays,
  },
  {
    // 延遲次數
    title: 'delay-times',
    columnKey: 'delayTimes',
    columnWidth: '85px',
    align: 'center',
    sortFn: (a: OverdueChargeAgainstDetail, b: OverdueChargeAgainstDetail) =>
      a.delayTimes - b.delayTimes,
  },
];

/**
 * 預支資訊表格欄位定義
 */
export const AdvanceTableColumn: TableColumnModel[] = [
  {
    title: 'Seq',
    columnKey: 'seq',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) => (a.seq || 0) - (b.seq || 0),
  },
  {
    // 費用名稱
    title: 'reimbursement-scene',
    columnKey: 'scenarioTypeName',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) =>
      a.scenarioTypeName.localeCompare(b.scenarioTypeName),
  },
  {
    // 需款日期
    title: 'required-payment-date',
    columnKey: 'requiredPaymentDate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) =>
      a.requiredPaymentDate > b.requiredPaymentDate,
  },
  {
    // 預支沖賬日期
    title: 'advance-charge-against-date',
    columnKey: 'advanceDate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) =>
      a.advanceDate > b.advanceDate,
  },
  {
    // 幣別
    title: 'col.currency',
    columnKey: 'curr',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) =>
      a.curr.localeCompare(b.curr),
  },
  {
    // 申請金額
    title: 'col.applied-amount',
    columnKey: 'appliedAmt',
    columnWidth: '85px',
    align: 'center',
    sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) =>
      a.appliedAmt - b.appliedAmt,
  },
  {
    // 折算本位幣
    title: 'col.conversion-to-local-currency',
    columnKey: 'toLocalAmt',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) =>
      a.toLocalAmt - b.toLocalAmt,
  },
  {
    // 匯率
    title: 'col.exchange-rate',
    columnKey: 'exchangeRate',
    columnWidth: '50px',
    align: 'center',
    sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) =>
      a.exchangeRate - b.exchangeRate,
  },
  {
    // 摘要
    title: 'digest',
    columnKey: 'digest',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) =>
      a.digest.localeCompare(b.digest),
  },
  {
    // 備註
    title: 'col.remark',
    columnKey: 'remark',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: AdvanceFundInfo, b: AdvanceFundInfo) =>
      a.remark.localeCompare(b.remark),
  },
];
