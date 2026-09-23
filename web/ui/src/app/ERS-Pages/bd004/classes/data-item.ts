export interface AuditorInfo {
  id: string;
  company: string;
  formCode: string;
  formName: string;
  emplid: string;
  name: string;
  deptid: string;
  auditEmplid: string;
  auditName: string;
  startDate: string;
  endDate: string;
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
