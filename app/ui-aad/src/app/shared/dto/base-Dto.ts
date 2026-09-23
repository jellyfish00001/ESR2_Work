export interface Employee {
  cname: string;  // 中文名字
  company: string; // 公司代号
  deptid: string; // 部门代号
  email: string; // 邮箱
  emplid : string; // 工号
  ename : string; // 英文名字
  isaccount : boolean; // 是否账号激活
  phone : string; // 电话号码
}
export interface BDInvoiceFolder {
  id: string; /// 发票ID
  buyername: string; /// 買方名稱
  buyertaxno: string; /// 購買方稅號
  salestaxno: string; /// 销售方税号
  salesname: string; /// 銷售方名稱
  invcode: string; /// 发票代码
  invno: string; /// 发票号码
  invtypename: string; /// 发票类型
  invdate?: Date; /// 发票日期
  amount?: number; /// 不含税金额
  taxamount?: number; /// 税额
  oamount?: number; /// 含税总金额
  verifytype: string; /// 发票核验状态
  paytype: string; /// 发票请款状态
  abnormalreason: string; /// 异常原因
  rno: string; /// ERS报销单号
  filepath: string; /// 发票路径
  emplid: string;
  cuser: string; /// 申请人
  isfill: boolean; /// 是否补全信息
  url: string; /// 发票文件url
  curr: string; /// 幣別
  cdate?: Date; /// 創建時間
  taxrate?: number;  /// 税率
  remark: string;  /// 備註
  invoicecategory: string; /// 發票類型：A,B,C,D,E
  startstation: string; /// 出發站
  endstation: string; /// 抵達站
  invoicetitle: string; /// 發票標題
  taxbase?: number; /// 營業/增值税基
  importtaxamount?: number; /// 進口稅
  servicefee?: number; /// 服務費/推廣貿易服務費
  shippingfee?: number; /// 運輸費
  transactionfee?: number; /// 手續費
  quantity?: number; /// 數量
  productinfo: string;
  remarks: string;
  responsibleparty: string; /// 承擔方
  taxtype: string; /// 課稅別
  ocrid: string;
  source: string;
  region: string;
  invtypecode: string; /// 发票类型代码
  uploadmethod: number; /// 1.全電票 2.鏈接 3.上傳檔案 4.手動輸入
  company: string;
  flag: string; /// 文件與發票信息對應flag
}
