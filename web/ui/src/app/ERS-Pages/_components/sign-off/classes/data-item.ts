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
  deptid: string;
  status: string;
  company: string;
}

export interface ApprovalParams {
  rno: string;
  approverEmplid: string;
  inviteEmplid: string;
  inviteMethod: number; // -1:前置邀簽 1: 後置邀簽
  paperSign: boolean;
  comment: string;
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

