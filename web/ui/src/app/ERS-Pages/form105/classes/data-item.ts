export interface ExceptionDetail {
  companyCode: string;
  rno: string;
  formTypeName: string;
  appliedDept: string;
  applicant: string;
  applicantName: string;
  disabled: boolean;
  id: number;
  appliedDate: string;
  scenarioTypeName: string;
  dept: string;
  curr: string;
  actualAmount: string;
  step: string;
  paymentDate: string;
  apid: string;
  status: string;
  invoiceDetailList: ExceptionInvoiceDetail[];

}
export interface ExceptionInvoiceDetail {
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
