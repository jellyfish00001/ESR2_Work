// 公司別資料介面
export interface BDcompanyCategory {
  company: string;
  companyCategory: string;
  primary: boolean;
  baseCurrency: string;
  area: string;
  vatrate: number;
  companySap: string;
  incomeTaxRate: number;
  identificationNo: string;
  companyDesc: string;
}

// 模糊(人員)查詢資料介面
export interface EmplidData {
  emplid: string; // 工號
  name: string; // 中文名
  nameA: string; // 英文名
  display: string; // 顯示Label 顯示為英文名(若無，則顯示中文名)
}
