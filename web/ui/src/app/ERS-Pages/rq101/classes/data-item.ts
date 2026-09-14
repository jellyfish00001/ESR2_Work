export interface OverdueChargeAgainstDetail {
  companyCode: string;
  applicantName: string;
  applicantId: string;
  payeeName: string;
  payeeId: string;
  advanceFundRno: string;
  digest: string;
  appliedAmt: number;
  notChargeAgainstAmt: number;
  openDays: number;
  delayTimes: number;
  sceneCode: string;
  scenarioTypeName: string;
  file: any;
  disabled: boolean;
  senarioid: string;
  currency: string;
}
export interface ExceptionDetail {
  seq?: number; // 對應明細的 seq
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
  expenseAmt: number;//记录选择这笔发票时user填的这笔费用的报销金额，方便计算个税
  scenarioTypeName: string;
  ocrid: string;
  rno: string;
  baseamt: number;
}

export interface GeneralExpenseInfo {
  seq?: number;
  advanceRno: string;
  advanceAmount: number;
  advanceCurrency: string;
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
  whiteRemark: string;
  taxexpense: number;
  /** 不含稅金額（明細用，存 DB；有 rno 時從 API 帶入，編輯時重算或帶入發票） */
  exclusiveTaxAmt?: number;
  senarioid: string;
  remarks: string;
}
