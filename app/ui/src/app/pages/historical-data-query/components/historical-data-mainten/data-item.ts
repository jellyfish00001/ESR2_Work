export interface FormDetail {
  companyCode: string;
  rno: string;
  formTypeName: string;
  appliedDept: string;
  applicant: string;
  applicantName: string;
  disabled: boolean;
  id: number;
  appliedDate: string;
  expenseType: string;
  dept: string;
  curr: string;
  actualAmount: string;
  step: string;
  paymentDate: string;
  apid: string;
  status: string;
  statu: string;
  payeeId: string;
  payeename: string;
  invoiceNum: number;
}

export interface HeadData {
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
  sceneName: string;
  file: any;
  disabled: boolean;
}
export interface ExceptionDetail {
  invoiceCode: string;
  invoiceNo: string;
  amount: number;
  taxLoss: number;
  curr: string;
  affordParty: string;
  disabled: boolean;
  // id: number;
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
}

export interface GeneralExpenseInfo {
  advanceRno: string;
  scene: string;
  sceneName: string;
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
}

