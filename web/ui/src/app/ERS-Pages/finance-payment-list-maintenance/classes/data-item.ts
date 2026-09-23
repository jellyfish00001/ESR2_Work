export interface CashPaymentHead {
  company: string;
  sysNo: string;
  sysItem: number;
  bank: string;
  paymentDate?: string; // ISO string for DateTime?
  amt: number;
  paymentRecipient: string;//付款对象
  cuser: string;
  cdate: string; // ISO string for DateTime?
  identification: string;
  paymentStatus: string;
  paymentDocNo: string;
  status: string;
  statusLabel?: string; // 多语言状态
  assignedEmplid: string;
  assignedName: string;
  approverEmplid: string;
  approverName: string;
  approverDate?: string; // ISO string for DateTime?
  approverRemark?: string; // Changed to string, as DateTime? is not suitable for remarks
}
export interface CashPaymentDetail {
  sysno: string;
  cuser: string;
  amt: string;
  bank: string;
  payment: string;
  paymentStatus: string; // 支付状态
  status: string; // 状态
  company: string;
  identification: string;
  docno?: string;
  pemplid?: string;
  expcode?: string; // 费用类别
  accountname?: string;
  rno?: string;
  postdate?: string;
  formType?: string;
  voucherType?: string;
  scenarioTypeName?: string;
  paymethod?: string;
  actualAmount?: string;
  curr?: string;
  paycurrency?: string;
  accountant?: string;
  entryAccount?: string;
  payeeId?: string; // 收款人ID
  payeename?: string; // 收款人姓名
  applicant?: string; // 申请人
  applicantName?: string; // 申请人姓名
  appliedDate?: string; // 申请日期
  apid?: string; // 动态页面ID
}
