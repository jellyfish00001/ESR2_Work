
export interface DetailForm {
  rNo?: string; // 申请单号
  docNo?: string; // 传票号
  documentDate?: string; // 单据日期
  postingDate?: string; // 过账日期
  companyCode?: string; // 公司代码
  currencyKey?: string; // 货币键
  exchangeRate?: string; // 汇率
  reference?: string; // 参考
  documentHeaderText?: string; // 单据抬头文本
  documentType?: string; // 单据类型
  postingKey?: string; // 过账码
  accountNumber?: string; // 科目编号（总账/客户/供应商）
  specialGLIndicator?: string; // 特别总账标识
  amountInDocCurrency?: string; // 单据货币金额（含税金额）
  amountInLocalCurrency?: string; // 本位货币金额（含税金额）
  paymentTerm?: string; // 付款条件
  paymentMethod?: string; // 付款方式
  baselineDate?: string; // 基准日期
  taxCode?: string; // 税码
  taxBaseAmount?: string; // 税基金额
  lcTaxBaseAmount?: string; // 本位货币税基金额
  withholdingTaxType?: string; // 扣缴税类型
  withholdingTaxCode?: string; // 扣缴税代码
  withholdingTaxBaseAmount?: string; // 扣缴税基金额
  withholdingTaxAmount?: string; // 扣缴税金额
  costCenter?: string; // 成本中心
  order?: string; // 订单
  lineText?: string; // 行项目文本
  assignmentNumber?: string; // 分配编号
  profitCenter?: string; // 利润中心
  partnerProfitCenter?: string; // 合作方利润中心
  customerCode?: string; // 客户代码（如：账单方）
  plant?: string; // 工厂
  businessType?: string; // 业务类型
  endCustomer?: string; // 最终客户
  materialDivision?: string; // 物料领域
  salesDivision?: string; // 销售部门
  reference1?: string; // 参考1
  reference2?: string; // 参考2
  reference3?: string; // 参考3
  unifyCode?: string; // 统一代码
  certificate?: string; // 证书
}
export interface HeadForm {
  sysno: string;
  cuser: string;
  amt: string;
  bank: string;
  payment: string;
  paymentStatus: string; // 支付状态
  status: string; // 状态
  company: string;
  signaccount: string;
  docno?: string;
  pemplid?: string;
  expcode?: string; // 费用类别
  accountname?: string;
  rno?: string;
  postdate?: string;
  formType?: string;
  invoiceType?: string;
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
  checked?: boolean; // 用于表格勾选
  reverseReason?: string; // Reverse原因
}
