export interface Cash5ExcelDto {
  id: number; //主键
  seq?: number; // 明細序號
  rno: string;  //報銷單號
  senarioid: number; // 報銷ID
  senarioname: string; // 報銷場景
  expname: string;  //費用類別
  deptid: string;  //費用歸屬部門
  agentemplid: string;  //承辦人
  unifycode: string;  //廠商統一編號
  summary: string;  //提單號碼/費用摘要
  requestrno: string; //報單號碼
  invoice: string;  //稅單號碼/發票號碼/憑證號碼
  rdate: Date  //稅單付訖日期/發票日期/憑證日期
  pretaxamount: number; //發票稅前金額 = 進口稅/其他費用 + 推貿費
  importtax: number; //進口稅/其他費用 (後端待確認)
  tradePromotionFee: number; //推貿費 (後端待確認)
  taxexpense: number;  //營業稅
  amount1: number;  //稅費合計
  taxbaseamount: number; //稅基
  expcode: string;  // 費用類別編號
  acctcode: string;  //會計科目
  projectcode: string; // Project Code
  projectcodeDisplay: string // Project Name
  whiteRemark: string; // 簽核備住
  currency: string; // 幣別
  rate: number; // 匯率
  assignment: string; // assignment
  baseamt: number; // 折算本位幣
  basecurr: string; // 本位幣別
  requirespaperattachment: boolean; // 是否需要紙本附件
  requiresinvoice: boolean; // 是否需要發票
  requiresattachment: boolean; // 是否需要附件
  attachmentname: string; // 佐證附件類型
  attachmentnotice: string; // 佐證附件提示說明
}

export interface Cash5Invoice {
  invtype: string; //發票類型
  invdate: Date; //發票日期
  amount: number; //發票金額
  curr: string; //幣別
  buyertaxid: string; //買方稅號/統編
  sellertaxid: string; //賣方稅號/統編
  importtax: number; //進口稅​
  tradePromotionFee: number; //推廣貿易服務費​
  businessTax: number; //營業稅
  businessTaxBase: number; //營業稅稅基
  remark: string; //備註
}
