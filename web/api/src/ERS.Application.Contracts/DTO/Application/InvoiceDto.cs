﻿using System;
using System.ComponentModel.DataAnnotations;
namespace ERS.DTO.Application
{
    [IgnoreTimeZoneConvert]
    public class InvoiceDto
    {
        public Guid Id { get; set; }
        public string rno { get; set; }
        [Required]
        public int seq { get; set; }
        [Required]
        public int item { get; set; }
        /// <summary>
        /// 发票代码
        /// </summary>
        /// <value></value>
        public string invcode { get; set; }
        [StringLength(200)]
        /// <summary>
        /// 发票号码
        /// </summary>
        /// <value></value>
        public string invno { get; set; }
        /// <summary>
        /// 二段式發票号码
        /// </summary>
        /// <value></value>
        public string subinvno { get; set; }
        /// <summary>
        /// 开票金额（不含税）
        /// </summary>
        /// <value></value>
        public decimal? amount { get; set; }
        /// <summary>
        /// 开票日期
        /// </summary>
        /// <value></value>
        public DateTime? invdate { get; set; }
        /// <summary>
        /// 税额/營業稅/增值稅
        /// </summary>
        /// <value></value>
        public decimal? taxamount { get; set; }
        /// <summary>
        /// 价税合计金额
        /// </summary>
        /// <value></value>
        public decimal? oamount { get; set; }
        /// <summary>
        /// 发票状态，废弃
        /// </summary>
        /// <value></value>
        [StringLength(20)]
        public string invstat { get; set; }
        /// <summary>
        /// 异常报销金额
        /// </summary>
        /// <value></value>
        public decimal abnormalamount { get; set; }
        /// <summary>
        /// 税金损失
        /// </summary>
        /// <value></value>
        public decimal taxloss { get; set; }
        /// <summary>
        /// 币别
        /// </summary>
        /// <value></value>
        [StringLength(20)]
        public string curr { get; set; }
        /// <summary>
        /// 承担方
        /// </summary>
        /// <value></value>
        [StringLength(20)]
        public string undertaker { get; set; }
        public string underwriter { get; set; }
        [StringLength(200)]
        public string abnormalreason { get; set; }
        /// <summary>
        /// 付款方名称
        /// </summary>
        /// <value></value>
        public string paymentName { get; set; }
        /// <summary>
        /// 付款方证件号(銷售方稅號)
        /// </summary>
        /// <value></value>
        public string paymentNo { get; set; }
        /// <summary>
        /// 收款方名称
        /// </summary>
        /// <value></value>
        public string collectionName { get; set; }
        /// <summary>
        /// 收款方证件号
        /// </summary>
        /// <value></value>
        public string collectionNo { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        /// <value></value>
        public string expdesc { get; set; }
        /// <summary>
        /// 发票异常原因
        /// </summary>
        /// <value></value>
        public string expcode { get; set; }
        /// <summary>
        /// 发票名称显示
        /// </summary>
        /// <value></value>
        public string invdesc { get; set; }
        /// <summary>
        /// 請款狀態 true為可請款
        /// </summary>
        /// <value></value>
        public bool? paymentstat { get; set; }
        /// <summary>
        /// 文件與發票信息對應flag
        /// </summary>
        /// <value></value>
        public string flag { get; set; }
        /// <summary>
        /// 發票類型名稱
        /// </summary>
        /// <value></value>
        public string invtypename { get; set; }
        /// <summary>
        /// 銷售方稅號
        /// </summary>
        /// <value></value>
        public string salestaxno { get; set; }
        /// <summary>
        /// 銷售方名稱
        /// </summary>
        /// <value></value>
        public string salesname { get; set; }
        public string batchno { get; set; }
        /// <summary>
        /// 購買方稅號
        /// </summary>
        /// <value></value>
        public string buyertaxno { get; set; }
        /// <summary>
        /// 購貨方名稱
        /// </summary>
        /// <value></value>
        public string buyername { get; set; }
        /// <summary>
        /// 價稅合計
        /// </summary>
        /// <value></value>
        /// <summary>
        /// 校驗碼
        /// </summary>
        /// <value></value>
        public string verifycode { get; set; }
        /// <summary>
        /// 銷售方地址
        /// </summary>
        /// <value></value>
        public string salesaddress { get; set; }
        /// <summary>
        /// 銷售方開戶行及賬號
        /// </summary>
        /// <value></value>
        public string salesbank { get; set; }
        /// <summary>
        /// 購買方地址及電話
        /// </summary>
        /// <value></value>
        public string buyeraddress { get; set; }
        /// <summary>
        /// 購買方開戶行及賬號
        /// </summary>
        /// <value></value>
        public string buyerbank { get; set; }
        /// <summary>
        /// 備註
        /// </summary>
        /// <value></value>
        public string remark { get; set; }
        public string drawer { get; set; }
        public string payee { get; set; }
        public string reviewer { get; set; }
        public string machinecode { get; set; }
        public string machineno { get; set; }
        public string verifystat { get; set; }
        public string verifyStateDesc { get; set; }
        public string paymentStatDesc { get; set; }
        public DateTime? padatetime { get; set; }
        public DateTime? importdate { get; set; }
        /// <summary>
        /// 是否需要补全信息,true为需编辑
        /// </summary>
        /// <value></value>
        public bool? isfill { get; set; }
        /// <summary>
        /// 在发票池是否有数据
        /// </summary>
        /// <value></value>
        public bool? existpool { get; set; }
        /// <summary>
        /// 上傳方式1.全電票 2.鏈接 3.上傳檔案 4.手動輸入
        /// </summary>
        /// <value></value>
        /// <summary>
        /// 識別結果消息，無異常則為空
        /// </summary>
        /// <value></value>
        public string msg { get; set; }
        /// <summary>
        /// 税率
        /// </summary>
        /// <value></value>
        public decimal? taxrate { get; set; }
        /// <summary>
        /// 票夹发票id
        /// </summary>
        public Guid? invoiceid { get; set; }
        /// <summary>
        /// 是否异常报销上传的（Y/N）
        /// </summary>
        public string abnormal { get; set; }
        /// <summary>
        /// 發票異常原因
        /// </summary>
        /// <value></value>
        public string invabnormalreason { get; set; }
        /// <summary>
        /// 文件url
        /// </summary>
        /// <value></value>
        public string fileurl { get; set; }
        /// <summary>
        /// 异常信息描述
        /// </summary>
        /// <value></value>
        public string expinfo { get; set; }
        /// <summary>
        /// 本位幣金額（總金額）
        /// </summary>
        /// <value></value>
        public decimal? baseamt { get; set; }
        /// <summary>
        /// OCR模型model_id
        /// </summary>
        public string? modelid { get; set; }
        /// <summary>
        /// 出發地
        /// </summary>
        public string? startstation { get; set; }
        /// <summary>
        /// 目的地
        /// </summary>
        public string? endstation { get; set; }
        /// <summary>
        /// OCR識別記錄表ID
        /// </summary>
        public string? ocrid { get; set; }
        /// <summary>
        /// invoice pool/ocr/manual
        /// </summary>
        public string? source { get; set; }
        /// <summary>
        /// 存票據上唯一值識別碼
        /// </summary>
        public string? identificationno { get; set; }
        /// <summary>
        /// 發票標題
        /// </summary>
        public string? invoicetitle { get; set; }
        /// <summary>
        /// 營業/增值税基
        /// </summary>
        public decimal? taxbase { get; set; }
        /// <summary>
        /// 進口稅
        /// </summary>
        /// <value></value>
        public decimal? importtaxamount { get; set; }
        /// <summary>
        /// 服務費/推廣貿易服務費
        /// </summary>
        /// <value></value>
        public decimal? servicefee { get; set; }
        /// <summary>
        /// 運輸費
        /// </summary>
        /// <value></value>
        public decimal? shippingfee { get; set; }
        /// <summary>
        /// 手續費
        /// </summary>
        /// <value></value>
        public decimal? transactionfee { get; set; }
        /// <summary>
        /// 數量
        /// </summary>
        /// <value></value>
        public decimal? quantity { get; set; }
        /// <summary>
        /// 商品資訊
        /// </summary>
        public string? productinfo { get; set; }
        /// <summary>
        /// 發票類型
        /// </summary>
        public string? invoicecategory { get; set; }
        /// <summary>
        /// 備註
        /// </summary>
        public string? remarks { get; set; }

        /// <summary>
        /// 課稅別
        /// </summary>
        public string? taxtype { get; set; }
        /// <summary>
        /// 備註
        /// </summary>
        public string? responsibleparty { get; set; }

        /// <summary>
        /// 發票類型代碼
        /// </summary>
        public string? invtypecode { get; set; }
        /// <summary>
        /// 销售方税号，对应票夹发票表同名栏位
        /// </summary>
        public string sellerTaxId { get; set; }

        /// <summary>
        /// OCR辨識完返回的minio文件路径
        /// </summary>
        public string filepath { get; set; }
        /// <summary>
        /// 開票地
        /// </summary>
        public string region { get; set; }
        //给检查发票号码前后一码逻辑使用
        public string? originalInvno { get; set; }
        public string? costDept { get; set; }
        public string? projectCode { get; set; }

        /// <summary>
        /// 營業稅-台灣海關稅單
        /// </summary>
        /// <value></value>
        public decimal? businesstax { get; set; }

         /// <summary>
        /// 總里程數
        /// </summary>
        /// <value></value>
        public decimal? mileage { get; set; }

        /// <summary>
        /// 请款状态类型，unrequested/requested/recorded
        /// </summary>
        /// <value></value>
        public string paytype { get; set; }

        public OcrDeatilDto ocrDetail { get; set; }

        public string confidence { get; set; }

        public string filename { get; set; }

        /// <summary>
        /// 是否需要进行发票池检查
        /// </summary>
        public bool isCheckInvoicePool{ get; set; }
        /// <summary>
        /// 发票识别/新增错误信息，主要针对批量新增发票OCR识别使用
        /// </summary>
        public string exception { get; set; }

    }

    public class OcrDeatilDto{
        public string ocrid { get; set; }
        public string invoiceNo { get; set; }//發票號碼
        public decimal? amount { get; set; }//不含稅金額
        public decimal? taxamount { get; set; }//稅額
        public decimal? oamount { get; set; }//含稅總金額
        public string collectionNo { get; set; }//賣方稅號
    }
}
