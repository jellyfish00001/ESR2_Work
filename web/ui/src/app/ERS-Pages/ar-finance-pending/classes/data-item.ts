/**
 * 待簽核入賬清單主表列
 */
export interface AccountListItem {
  carryHeadId: string;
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
  reverseDocNo: string;
  reverseReason: string;
  detailLoading?: boolean;
  detailRows?: AccountDetailItem[];
}

/**
 * 入賬明細列（對齊報銷 Detail；API JSON 為 camelCase）
 */
export interface AccountDetailItem {
  rno: string;
  docNo: string;
  docDate: string;
  postDate: string;
  companySap: string;
  baseCurr: string;
  rate: string;
  ref: string;
  docHead: string;
  docTyp: string;
  postKey: string;
  acctCode: string;
  specGl: string;
  actamt2: string;
  actamt1: string;
  payTerm: string;
  payTyp: string;
  basLinDate: string;
  txtCode: string;
  taxAmt2: string;
  taxAmt1: string;
  wTaxTyp: string;
  wTaxCode: string;
  wTaxAmt2: string;
  wTaxAmt1: string;
  costCenter: string;
  orderNo: string;
  lineText: string;
  asinmnt: string;
  profiCenter1: string;
  profiCenter2: string;
  custerCode: string;
  plant: string;
  busiTyp: string;
  eCuster: string;
  carryNo: string;
  seq?: number;
  carryItem?: number;
  item?: number;
  sapMessage: string;
}
