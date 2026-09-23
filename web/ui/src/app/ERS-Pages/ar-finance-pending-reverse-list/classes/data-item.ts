/**
 * 待簽核 Reverse 清單主表列
 */
export interface ReverseListItem {
  carryNo: string;
  company: string;
  rno: string;
  postDate: string;
  postStatus: string;
  formType: string;
  paymentType: string;
  paymentSubject: string;
  baseCurr: string;
  amount: number;
  applicantEmplid: string;
  applicantName: string;
  applicantDept: string;
  acctant: string;
  reverseDocNo: string;
  reverseReason: string;
  expand?: boolean;
  detailLoading?: boolean;
  detailRows?: ReverseDetailItem[];
}

/**
 * 入賬明細列（對齊入賬待簽 Detail）
 */
export interface ReverseDetailItem {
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
