export class InvoiceInfo {
  id: string;
  buyername: string;  // 购货方名称
  buyertaxno: string; // 购买方税号
  salesname: string;  // 销售方名称
  salestaxno: string;  // 销售方税号
  invcode: string;  // 发票代码
  invno: string;  // 发票号码
  invtypename: string;  // 发票类型名称
  invdate: Date;  // 发票日期
  oamount: number;  // 含税总金额
  taxamount: number;  // 税额/營業稅/增值稅
  amount: number;  // 不含税金额
  taxrate: number;  // 税率
  verifytype: string;  // 发票核验状态
  paytype: string;  // 发票请款状态
  abnormalreason: string;  // 异常原因
  rno: string;  // ERS报销单号
  filepath: string;  // 发票路径
  emplid: string;  //
  cuser: string;  // 申请人
  isfill: boolean;
  url: string;  // 发票图片url
  curr: string; // 币别
  cdate: string;  // 添加日期
  startstation: string; // 出发地
  endstation: string; // 到达地
  source: string; // 发票来源
  ocrid: string; //OCR識別記錄表ID
  identificationno: string; //存票據上唯一值識別碼
  invoicetitle: string; //發票標題
  taxbase: number; //營業/增值税基
  importtaxamount: number; //進口稅
  servicefee: number; //服務費/推廣貿易服務費
  shippingfee: number; //運輸費
  transactionfee: number; //手續費
  quantity: number; //數量
  productinfo: string; //商品資訊
  invoicecategory: string; //發票類型
  remarks: string; //備註
  responsibleparty: string; //負責方
  taxtype: string; //課稅別
  invtypecode: string; //發票類型代碼
  region: string; //開票地
  filename: string;  // 文件名稱
  seq: number; //发票序号，给批量新增发票前端删除用
  exception: string; //OCR辨识异常讯息
  existpool: boolean; //是否已存在发票池
}

export enum InvoiceFieldDefinition {
  invCode = 'invcode',
  invNo = 'invno',
  invDate = 'invdate',
  curr = 'curr',
  oAmount = 'oamount',
  amount = 'amount',
  taxAmount = 'taxamount',
  startStation = 'startstation',
  endStation = 'endstation',
  buyerTaxNo = 'buyertaxno',
  salesTaxNo = 'salestaxno',
  salesName = 'salesname',
  invoiceTitle = 'invoicetitle',
  taxRate = 'taxrate',
  taxBase = 'taxbase',
  importTaxAmount = 'importtaxamount',
  serviceFee = 'servicefee',
  shippingFee = 'shippingfee',
  transactionFee = 'transactionfee',
  quantity = 'quantity',
  productInfo = 'productinfo',
  taxType = 'taxtype',
  remarks = 'remarks',
  isAbnormal = 'isabnormal',
  abnormalReason = 'abnormalreason',
  responsibleParty = "responsibleparty",
  invTypeCode = 'invtypecode',
}

// 賣方稅號/統編 可設定00000000的發票類型
export const validTypesSalesTaxNo = ['快遞費收據', '其他收據', '昇恆昌收據', '采盟收據', '停車費(收據)','機打計程車​證明收據', '機票', '公車'];
