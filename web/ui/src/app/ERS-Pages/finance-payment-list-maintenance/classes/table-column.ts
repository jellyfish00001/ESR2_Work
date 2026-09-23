import { TableColumnModel } from 'src/app/shared/models';
import { CashPaymentDetail, CashPaymentHead } from './data-item';

export const CashPaymentHeadColumn: TableColumnModel[] = [
  {
    title: 'company-code',
    columnKey: 'company',
    columnWidth: '75px',
    align: 'center',
    sortFn: (a: CashPaymentHead, b: CashPaymentHead) => a.company.localeCompare(b.company),
  },
  {
    title: 'sysNo',
    columnKey: 'sysNo',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: CashPaymentHead, b: CashPaymentHead) => a.sysNo.localeCompare(b.sysNo),
  },
  {
    title: 'bank',
    columnKey: 'bank',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: CashPaymentHead, b: CashPaymentHead) => a.bank.localeCompare(b.bank),
  },
  {
    title: 'payment',
    columnKey: 'paymentDate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: CashPaymentHead, b: CashPaymentHead) => a.paymentDate.localeCompare(b.paymentDate),
  },
  {
    title: 'amount',
    columnKey: 'amt',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: CashPaymentHead, b: CashPaymentHead) => a.amt - b.amt,
  },
  {
    title: 'Identification',
    columnKey: 'identification',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: CashPaymentHead, b: CashPaymentHead) => a.identification.localeCompare(b.identification),
  },
  {
    title: 'state',
    columnKey: 'statusLabel',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: CashPaymentHead, b: CashPaymentHead) => (a.statusLabel || '').localeCompare(b.statusLabel || ''),
  },
  {
    title: 'create-user',
    columnKey: 'cuser',
    columnWidth: '75px',
    align: 'center',
    sortFn: (a: CashPaymentHead, b: CashPaymentHead) => a.cuser.localeCompare(b.cuser),
  },
  {
    title: 'create-date',
    columnKey: 'cdate',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CashPaymentHead, b: CashPaymentHead) => a.cdate.localeCompare(b.cdate),
  },
];

export const CashPaymentDetailColumn: TableColumnModel[] = [
  {
    title: "sysNo",
    columnKey: 'sysno',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.sysno.localeCompare(b.sysno),
  },
  {
    title: "docno",
    columnKey: 'docno',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.docno.localeCompare(b.docno),
  },
  {
    title: "Paymethod",
    columnKey: 'paymethod',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.paymethod.localeCompare(b.paymethod),
  },
  {
    title: "actual-amount",
    columnKey: 'actualAmount',
    columnWidth: '80px',
    align: 'right',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.actualAmount.localeCompare(b.actualAmount),
  },
  {
    title: "Paycurrency",
    columnKey: 'paycurrency',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) => a.paycurrency.localeCompare(b.paycurrency),
  },
  {
    title: "employee-id",
    columnKey: 'pemplid',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.pemplid.localeCompare(b.pemplid),
  },
  {
    title: "company",
    columnKey: 'company',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.company.localeCompare(b.company),
  },
  {
    title: "rno",
    columnKey: 'rno',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.rno.localeCompare(b.rno),
  },
  {
    title: "postingDate",
    columnKey: 'postdate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.postdate.localeCompare(b.postdate),
  },
  {
    title: "form-type",
    columnKey: 'formType',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.formType.localeCompare(b.formType),
  },
  {
    title: "reimbursement-scene",
    columnKey: 'scenarioTypeName',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.scenarioTypeName.localeCompare(b.scenarioTypeName),
  },
  {
    title: "signAccount",
    columnKey: 'entryAccount',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) =>
      a.entryAccount.localeCompare(b.entryAccount),
  },
  {
    title: "payee",
    columnKey: 'payeeId',//收款人
    columnWidth: '90px',
    align: 'left',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) => a.payeeId.localeCompare(b.payeeId),
  },
  {
    title: "payee-name",
    columnKey: 'payeename',//收款人姓名
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) => a.payeename.localeCompare(b.payeename),
  },
  {
    title: "applicant",
    columnKey: 'applicant',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) => a.applicant.localeCompare(b.applicant),
  },
  {
    title: "applicant-name",
    columnKey: 'applicantName',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) => a.applicantName.localeCompare(b.applicantName),
  },
  {
    title: "applied-date",
    columnKey: 'appliedDate',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: CashPaymentDetail, b: CashPaymentDetail) => a.appliedDate.localeCompare(b.appliedDate),
  },
];
