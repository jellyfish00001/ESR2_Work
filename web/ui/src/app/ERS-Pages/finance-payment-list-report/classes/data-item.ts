
export interface DetailForm {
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
  assignedName?: string; // 当前审批人
  approvedName?: string; // 最终审批人
  approverDate?: string; // 当前审批人
  approverRemark?: string; // 当前审批人备注
}
