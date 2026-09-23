export interface AccountantInfo {
  id: string;
  company: string;
  companyCode: string;
  category: string;
  step_name: string;
  approver_emplid: string;
  plant: string;
  signlevel: string;
  signlevelLabel: string;
  emplid_level: string;
  creator: string;
  createDate: string;
  updateUser: string;
  updateDate: string;
  disabled: boolean;
}

export interface Approver {
  emplid: string; // 工號
  name: string; // 中文名
  nameA: string; // 英文名
  display: string; // 顯示Label 顯示為英文名(若無，則顯示中文名)
}

export interface treelevelInfo {
  levelname: string;
  leveltwname: string;
  levelcnname: string;
  levelnum: number;
}
