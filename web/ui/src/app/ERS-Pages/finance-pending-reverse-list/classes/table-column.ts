import { TableColumnModel } from "src/app/shared/models";
import {
  DetailForm,
  HeadForm
} from "./data-item";

export const HeadTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.company.localeCompare(b.company)
  },
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.rno.localeCompare(b.rno)
  },
  {
    title: 'ReverseReason',
    columnKey: 'reverseReason',
    columnWidth: '170px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.reverseReason.localeCompare(b.reverseReason)
  },
  {
    title: 'postingDate',
    columnKey: 'postdate',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.postdate.localeCompare(b.postdate)
  },
  {
    title: 'poststate',
    columnKey: 'status',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.status.localeCompare(b.status)
  },
  {
    title: 'invoice-type',
    columnKey: 'invoiceType',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.invoiceType.localeCompare(b.invoiceType)
  },
  {
    title: 'form-type',
    columnKey: 'formType',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.formType.localeCompare(b.formType)
  },
  {
    title: 'reimbursement-scene',
    columnKey: 'scenarioTypeName',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.scenarioTypeName.localeCompare(b.scenarioTypeName)
  },
  {
    title: 'Paycurrency',
    columnKey: 'paycurrency',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.paycurrency.localeCompare(b.paycurrency)
  },
  {
    title: 'actual-amount',
    columnKey: 'actualAmount',
    columnWidth: '90px',
    align: 'center',
      sortFn: (a: HeadForm, b: HeadForm) => Number(a.actualAmount) - Number(b.actualAmount)
  },
  {
    title: 'signAccount',
    columnKey: 'signaccount',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.signaccount.localeCompare(b.signaccount)
  },
  {
    title: 'payee',
    columnKey: 'payeeId',
    columnWidth: '90px',
    align: 'left',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.payeeId.localeCompare(b.payeeId)
  },
  {
    title: 'payee-name',
    columnKey: 'payeename',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.payeename.localeCompare(b.payeename)
  },
  {
    title: 'applicant',
    columnKey: 'applicant',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.applicant.localeCompare(b.applicant)
  },
  {
    title: 'applicant-name',
    columnKey: 'applicantName',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.applicantName.localeCompare(b.applicantName)
  },
  {
    title: 'applied-date',
    columnKey: 'appliedDate',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.appliedDate.localeCompare(b.appliedDate)
  },
  {
    title: 'Paymethod',
    columnKey: 'paymethod',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: HeadForm,
      b: HeadForm) => a.paymethod.localeCompare(b.paymethod)
  },

];

export const DetailTableColumn: TableColumnModel[] = [
  {
    title: 'Rno',
    columnKey: 'rNo',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.rNo.localeCompare(b.rNo || '')
  },
  {
    title: 'Document Number',
    columnKey: 'docNo',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.docNo.localeCompare(b.docNo || '')
  },
  {
    title: 'Document Date',
    columnKey: 'documentDate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm, b: DetailForm) => a.documentDate.localeCompare(b.documentDate || '')
  },
  {
    title: 'Posting Date',
    columnKey: 'postingDate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.postingDate.localeCompare(b.postingDate || '')
  },
  {
    title: 'Company Code',
    columnKey: 'companyCode',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.companyCode.localeCompare(b.companyCode || '')
  },
  {
    title: 'Currency Key',
    columnKey: 'currencyKey',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.currencyKey.localeCompare(b.currencyKey || '')
  },
  {
    title: 'Exchange Rate',
    columnKey: 'exchangeRate',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.exchangeRate.localeCompare(b.exchangeRate || '')
  },
  {
    title: 'Reference',
    columnKey: 'reference',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.reference.localeCompare(b.reference || '')
  },
  {
    title: 'Document Header Text',
    columnKey: 'documentHeaderText',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.documentHeaderText.localeCompare(b.documentHeaderText || '')
  },
  {
    title: 'Document Type',
    columnKey: 'documentType',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.documentType.localeCompare(b.documentType || '')
  },
  {
    title: 'Posting Key',
    columnKey: 'postingKey',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.postingKey.localeCompare(b.postingKey || '')
  },
  {
    title: 'Account Number',
    columnKey: 'accountNumber',
    columnWidth: '170px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.accountNumber.localeCompare(b.accountNumber || '')
  },
  {
    title: 'Special GL Indicator',
    columnKey: 'specialGLIndicator',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.specialGLIndicator.localeCompare(b.specialGLIndicator || '')
  },
  {
    title: 'Amount In Document Currency',
    columnKey: 'amountInDocCurrency',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.amountInDocCurrency.localeCompare(b.amountInDocCurrency || '')
  },
  {
    title: 'Amount In Local Currency',
    columnKey: 'amountInLocalCurrency',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.amountInLocalCurrency.localeCompare(b.amountInLocalCurrency || '')
  },
  {
    title: 'Payment Term',
    columnKey: 'paymentTerm',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.paymentTerm.localeCompare(b.paymentTerm || '')
  },
  {
    title: 'Payment Method',
    columnKey: 'paymentMethod',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.paymentMethod.localeCompare(b.paymentMethod || '')
  },
  {
    title: 'Baseline Date',
    columnKey: 'baselineDate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.baselineDate.localeCompare(b.baselineDate || '')
  },
  {
    title: 'Tax Code',
    columnKey: 'taxCode',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.taxCode.localeCompare(b.taxCode || '')
  },
  {
    title: 'Tax Base Amount',
    columnKey: 'taxBaseAmount',
    columnWidth: '100px',
    align: 'right',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.taxBaseAmount.localeCompare(b.taxBaseAmount || '')
  },
  {
    title: 'LC Tax Base Amount',
    columnKey: 'lcTaxBaseAmount',
    columnWidth: '200px',
    align: 'right',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.lcTaxBaseAmount.localeCompare(b.lcTaxBaseAmount || '')
  },
  {
    title: 'Withholding Tax Type',
    columnKey: 'withholdingTaxType',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.withholdingTaxType.localeCompare(b.withholdingTaxType || '')
  },
  {
    title: 'Withholding Tax Code',
    columnKey: 'withholdingTaxCode',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.withholdingTaxCode.localeCompare(b.withholdingTaxCode || '')
  },
  {
    title: 'Withholding tax base amount',
    columnKey: 'withholdingTaxBaseAmount',
    columnWidth: '120px',
    align: 'right',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.withholdingTaxBaseAmount.localeCompare(b.withholdingTaxBaseAmount || '')
  },
  {
    title: 'Withholding tax amount',
    columnKey: 'withholdingTaxAmount',
    columnWidth: '110px',
    align: 'right',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.withholdingTaxAmount.localeCompare(b.withholdingTaxAmount || '')
  },
  {
    title: 'Cost Center',
    columnKey: 'costCenter',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.costCenter.localeCompare(b.costCenter || '')
  },
  {
    title: 'Order',
    columnKey: 'order',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.order.localeCompare(b.order || '')
  },
  {
    title: 'Line Text',
    columnKey: 'lineText',
    columnWidth: '150px',
    align: 'left',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.lineText.localeCompare(b.lineText || '')
  },
  {
    title: 'Assignment Number',
    columnKey: 'assignmentNumber',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.assignmentNumber.localeCompare(b.assignmentNumber || '')
  },
  {
    title: 'Profit Center',
    columnKey: 'profitCenter',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.profitCenter.localeCompare(b.profitCenter || '')
  },
  {
    title: 'Partner Profit Center',
    columnKey: 'partnerProfitCenter',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.partnerProfitCenter.localeCompare(b.partnerProfitCenter || '')
  },
  {
    title: 'Customer Code Bill To Party',
    columnKey: 'customerCode',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.customerCode.localeCompare(b.customerCode || '')
  },
  {
    title: 'Plant',
    columnKey: 'plant',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.plant.localeCompare(b.plant || '')
  },
  {
    title: 'Business Type',
    columnKey: 'businessType',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.businessType.localeCompare(b.businessType || '')
  },
  {
    title: 'End Customer',
    columnKey: 'endCustomer',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.endCustomer.localeCompare(b.endCustomer || '')
  },
  {
    title: 'Material Division',
    columnKey: 'materialDivision',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.materialDivision.localeCompare(b.materialDivision || '')
  },
  {
    title: 'Sales Division',
    columnKey: 'salesDivision',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.salesDivision.localeCompare(b.salesDivision || '')
  },
  {
    title: 'Reference 1',
    columnKey: 'reference1',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.reference1.localeCompare(b.reference1 || '')
  },
  {
    title: 'Reference 2',
    columnKey: 'reference2',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.reference2.localeCompare(b.reference2 || '')
  },
  {
    title: 'Reference 3',
    columnKey: 'reference3',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.reference3.localeCompare(b.reference3 || '')
  },
  {
    title: 'Unify Code',
    columnKey: 'unifyCode',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.unifyCode.localeCompare(b.unifyCode || '')
  },
  {
    title: 'Certificate',
    columnKey: 'certificate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: DetailForm,
      b: DetailForm) => a.certificate.localeCompare(b.certificate || '')
  },
];
