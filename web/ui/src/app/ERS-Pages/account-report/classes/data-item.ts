export interface CashHeadDto {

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
  sysNo?: string; // 付款流水号
  actamt?: number; // 新增：實際金額，從詳細資料中獲取
  formName?: string; // 新增：表單名稱，根據語言字段顯示對應語言的名稱
  cuser?: string; // 新增：創建人
  cname?: string; // 新增：創建人名稱
  scenarioTypeName?: string; // 報銷情景
  signtime?: Date; // 新增：簽核時間
  formStatus?: string; // 新增：單據狀態（如：待審核、已批准等）
  tagStatus?: string; // 新增：用於顯示狀態標籤的字段
  stepName?: string; // 新增：當單據狀態為待審核時，顯示當前審核步驟名稱
  // 子資料，以清單形式表示 (List<CashCarryDetailDto>)
  cashCarryDetailDtos: CashCarryDetailDto[]; // 詳細資料列表

      /**
     * 是否可回转（前端动态赋值）
     */
    canReverseFlag?: boolean;
}

export interface CashCarryDetailDto {
  id?: string; // ID
  carryNo?: string; // Carry Number
  carryItem?: number; // Carry Item
  seq?: number; // Sequence
  docDate?: Date; // Document Date
  postDate?: Date; // Posting Date
  companySap?: string; // Company SAP
  baseCurr?: string; // Base Currency
  rate?: number; // Rate
  ref?: string; // Reference
  docHead?: string; // Document Header
  docTyp?: string; // Document Type
  postKey?: string; // Posting Key
  acctCode?: string; // Account Code
  specGl?: string; // Special GL
  actAmt1?: number; // Actual Amount 1
  actAmt2?: number; // Actual Amount 2
  payTerm?: string; // Payment Term
  payTyp?: string; // Payment Type
  baslineDate?: Date; // Baseline Date
  txtCode?: string; // Text Code
  taxAmt1?: number | null; // Tax Amount 1
  taxAmt2?: number | null; // Tax Amount 2
  wTaxTyp?: string; // Withholding Tax Type
  wTaxCode?: string; // Withholding Tax Code
  wTaxAmt1?: number | null; // Withholding Tax Amount 1
  wTaxAmt2?: number | null; // Withholding Tax Amount 2
  costCenter?: string; // Cost Center
  order?: string; // Order
  lineText?: string; // Line Text
  assignmnt?: string; // Assignment
  profitCenter1?: string; // Profit Center 1
  profitCenter2?: string; // Profit Center 2
  custerCode?: string; // Customer Code
  plant?: string; // Plant
  busiTyp?: string; // Business Type
  eCuster?: string; // E-Customer
  mtrlDiv?: string; // Material Division
  salsDiv?: string; // Sales Division
  ref1?: string; // Reference 1
  ref2?: string; // Reference 2
  ref3?: string; // Reference 3
  formCode?: string; // Form Code
  rNo?: string; // Request Number
  pstItem?: number; // Post Item
  stat?: string; // Status
  postStatus?: string; // Posting Status
  excelLine?: string; // Excel Line
  tradingPartner?: string; // Trading Partner
  acctAnt?: string; // Accountant
  bank?: string; // Bank
  unifyCode?: string; // Unify Code
  certificate?: string; // Certificate
  tableStatus?: string; // Table Status
  historyUpdate?: string; // History Update
  sapMessage?: string; // SAP Message
  costCenterStatus?: boolean; // Cost Center Status
}
