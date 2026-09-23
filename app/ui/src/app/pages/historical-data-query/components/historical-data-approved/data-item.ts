export interface HeadData {
  companyCode: string;
  applicantName: string;
  applicantId: string;
  applicantDate: string;
  payeeName: string;
  payeeId: string;
  deptid: string;
  rno: string;
  projectCode: string;
  status: string;
  statu: string;
  file: any;
  updateDate: string;
  paymentdate: string;
  signeddate: string;
  rejectdate: string;
  rejectuser: string;
  rejectremark: string;
}
export interface InvoiceDetail {
  rno: string;
  seq: number;
  item: number;
  invcode: string;
  invno: string;
  amount: number;
  invdate: Date;
  taxamount: number;
  oamount: number;
  invstat: string;
  abnormalamount: number;
  taxloss: number;
  curr: string;
  undertaker: string | null;
  underwriter: string | null;
  reason: string | null;
  abnormal: string;
  paymentName: string | null;
  paymentNo: string | null;
  collectionName: string | null;
  collectionNo: string | null;
  expdesc: string | null;
  expcode: string | null;
  invdesc: string | null;
  paymentStat: string | null;
  flag: string | null;
  invtype: string;
  salestaxno: string | null;
  salesname: string | null;
  batchno: string | null;
  buyertaxno: string | null;
  buyername: string | null;
  tlprice: string | null;
  verifycode: string | null;
  salesaddress: string | null;
  salesbank: string | null;
  buyeraddress: string | null;
  buyerbank: string | null;
  pwarea: string | null;
  remark: string | null;
  drawer: string | null;
  payee: string | null;
  reviewer: string | null;
  machinecode: string | null;
  machineno: string | null;
  verifystat: string | null;
  verifyStateDesc: string | null;
  paymentStatDesc: string | null;
  padatetime: string | null;
  isfill: string | null;
  existautopa: string | null;
  uploadmethod: number;
  msg: string | null;
  taxrate: string | null;
  invoiceid: string;
  invabnormalreason: string | null;
  fileurl: string;
  expinfo: string | null;
  baseamt: number;
}

export interface FileInfo {
  url: string;
  filename: string;
}

export interface GeneralExpenseInfo {
  title: string;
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
  summary: string;
  startingTime: string;
  backTime: string;
  curr: string;
  expenseAmt: number;
  exchangeRate: number;
  toLocalAmt: number;
  attachList: any[];
  fileList: any[];
  invoiceDetailList: InvoiceDetail[];
  fileCategory: string;
  id: number;
  disabled: boolean;
  selfTaxAmt: number;
  actualAmt: number;
  whiteRemark: string;
  taxexpense: number;
  invoiceUrls: FileInfo[];
  attachmentUrls: FileInfo[];
}

export interface SignLogList {
  step: string;
  signUser: string;
  signDate: string;
  status: string;
  remark: string;
}
