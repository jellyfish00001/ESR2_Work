export interface ExpensesInfo {
  seq?: number;
  id: number;
  feeDate: string;
  entertainObject: string;
  accompany: string;
  remark: string;
  digest: string;
  expenseAttribDept: string;
  curr: string;
  appliedAmount: number;
  toLocalCurrAmount: number;
  exchangeRate: number;
  selfAffordAmt: number;
  companyAffordAmt: number;
  whiteRemark: string;
  selfTaxAmt: number;
  actualAmt: number;
  advanceRno: string;
  advanceAmount: number;
  senarioname: string;
  invoiceDetailList: any[];
  /** 賣方稅號/統編（用於明細表顯示/入帳欄位） */
  unifycode?: string;
  taxexpense?: number;
  /** 不含稅金額（明細從 DB 帶出） */
  exclusiveTaxAmt?: number;
}

export interface SignLogList {
  step: string;
  signUser: string;
  signDate: string;
  status: string;
  remark: string;
}
export interface SignList {
  step: string;
  signUser: string;
  status: string;
  company: string;
}

export interface ApprovalParams {
  company: string;
  rno: string;
  remark: string;
  inviteMethod: number;
  inviteUser: string;
  paperSign: boolean;
  toEmplid1: string;
  toEmplid2: string;
  toEmplid3: string;
  detail: any[];
}

export interface Accountant {
  Id: string;
  companyCode: string;
  fincategory: string;
  plant: string;
  rv1: string;
  rv2: string;
  rv3: string;
}

export interface GeneralExpenseInfo {
  advanceRno: string;
  advanceAmount: number;
  scene: string;
  scenarioTypeName: string;
  attribDept: string;
  attribDeptList: any[];
  startingPlace: string;
  cityOnBusiness: string;
  feeDate: string;
  carType: string;
  carTypeName: string;
  kil: number;
  digest: string;
  startingTime: string;
  backTime: string;
  curr: string;
  expenseAmt: number;
  exchangeRate: number;
  toLocalAmt: number;
  attachList: any[];
  fileList: any[];
  invoiceDetailList: ExceptionDetail[];
  fileCategory: string;
  id: number;
  disabled: boolean;
  selfTaxAmt: number;
  actualAmt: number;
  accountingRemarks: string;
  taxexpense: number;
  invoiceNo: string;
  companyCode: string;
  cashDetailId: string;
}

export interface ExceptionDetail {
  invoiceCode: string;
  invoiceNo: string;
  amount: number;
  taxLoss: number;
  curr: string;
  affordParty: string;
  disabled: boolean;
  index: string;
  uid: string;
  exTips: string;
  toLocalTaxLoss: number;
  affordPartyValue: string;
  reason: string;
  invdate: Date;
  taxamount: number;
  oamount: number;
  invstat: string;
  abnormalamount: number;
  paymentName: string;
  paymentNo: string;
  collectionName: string;
  collectionNo: string;
  expdesc: string;
  expcode: string;
  invdesc: string;
  invoiceSource: string;
  fileUrl: string;
  taxrate: number;
}
