export interface ArApproverInfo {
  id?: string;
  company: string;
  plant: string;
  approver_emplid: string;
  approver_name: string;
  category: string;
  step_name: string;
  signlevel: string;
  cuser?: string;
  cdate?: string;
  muser?: string;
  mdate?: string;
  approver?: string;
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