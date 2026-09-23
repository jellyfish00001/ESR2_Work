import { CashCarryDetailDto } from "../../account-report/classes/data-item";

export interface ChargeAgainstAdvanceFundInfo {
  id: number;
  companyCode: string;
  rno: string;
  amount: number;
  actamt: number;
  creator: string;
  createDate: string;
  updateUser: string;
  updateDate: string;
  disabled: boolean;
  scenarioTypeName: string;
  reversalDocNo: string;
  reversalType: string;
  reversalAmount: number;
  reversalDate: string;
  reversalPIC: string;
  usedAdvanceDetails: any[]; // 詳細資料列表
  revsdate: string; // 预定沖銷日期
  delaydays: number; // 延遲天數
  currency: string; // 幣別
}

export interface CashDetailDto {
  carryNo : string;  // 入賬清單流水號
  acctant : string;  // 入賬會計 Name
  companyCode : string;  // 公司別
  bank : string;  // 銀行別
  stat : string;  // 傳票是否可用 ( Y / N)
  reference : string; // 關聯單據 rno 編號
  baseCurr : string;  // 本位幣別
  rate: number;  // 匯率
  rno: string;  // 報銷單號
  postStatus: string;  // 入賬狀態
  docNo: string;  // 傳票號碼
  sapStatus: boolean; // 是否拋過SAP
  apid?: string; // 新增：表單類型ID，用於導航到對應的單據頁面
  baseamt: number;  // 本位幣金額
  advancebaseamount?: number;  // 預支金本位幣金額（advanceamount * rate）
  // 子資料，以清單形式表示 (List<CashCarryDetailDto>)
  usedAdvanceDetails: any[]; // 詳細資料列表
  rdate: string;  // 報銷日期
  payeename: string;  // 付款對象名稱
  strRdate: string; // 格式化的報銷日期
  reversalType: string; //沖銷類型
}
