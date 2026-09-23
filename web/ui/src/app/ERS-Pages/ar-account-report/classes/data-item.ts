/**
 * 入賬清單明細報表主表列
 */
export interface AccountReportListItem {
  carryNo: string;
  rno: string;
  formType: string;
  paymentSubject: string;
  applicantEmplid: string;
  applicantName: string;
  reference: string;
  docNo: string;
  postStatus: string;
  formStatus: string;
  acctant: string;
  signTime: string;
  company: string;
  amount: number;
  baseCurr: string;
  canReverse: boolean;
  canUpdateDocNo: boolean;
  expand?: boolean;
  detailLoading?: boolean;
  detailRows?: AccountReportDetailItem[];
}

/**
 * 入賬明細列（對齊待簽核入賬 SAP 明細）
 */
export interface AccountReportDetailItem {
  rNo: string;
  docNo: string;
  documentDate: string;
  postingDate: string;
  companyCode: string;
  currencyKey: string;
  exchangeRate: string;
  reference: string;
  documentHeaderText: string;
  documentType: string;
  postingKey: string;
  accountNumber: string;
  specialGLIndicator: string;
  amountInDocCurrency: string;
  amountInLocalCurrency: string;
  paymentTerm: string;
  paymentMethod: string;
  baselineDate: string;
  taxCode: string;
  taxBaseAmount: string;
  lcTaxBaseAmount: string;
  withholdingTaxType: string;
  withholdingTaxCode: string;
  withholdingTaxBaseAmount: string;
  withholdingTaxAmount: string;
  costCenter: string;
  order: string;
  lineText: string;
  assignmentNumber: string;
  profitCenter: string;
  partnerProfitCenter: string;
  customerCode: string;
  plant: string;
  businessType: string;
  endCustomer: string;
  carryNo: string;
}
