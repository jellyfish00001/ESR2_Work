/**
 * 待簽核入賬清單主表列
 */
export interface AccountListItem {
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
  expand?: boolean;
  detailLoading?: boolean;
  detailRows?: AccountDetailItem[];
}

/**
 * 入賬明細列（對齊報銷 Detail）
 */
export interface AccountDetailItem {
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
