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
  formStatusLabel: string;
  acctant: string;
  signTime: string;
  company: string;
  amount: number;
  baseCurr: string;
  canReverse: boolean;
  canUpdateDocNo: boolean;
  expand?: boolean;
  detailLoading?: boolean;
  detailLoaded?: boolean;
  detailRows?: AccountReportDetailItem[];
}

/**
 * 入賬明細列（鍵對齊後端 ArFinancePendingAccountDetailDto 的 camelCase JSON）
 */
export interface AccountReportDetailItem {
  carryNo: string;
  seq: number | null;
  item: number | null;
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
  sapMessage: string;
  carryItem: number | null;
  pstItem: number | null;
  ref1: string;
  ref2: string;
  ref3: string;
  mtrlDiv: string;
  salsDiv: string;
  tradingPartner: string;
  formCode: string;
  stat: string;
  excelLine: string;
  acctant: string;
  company: string;
}
