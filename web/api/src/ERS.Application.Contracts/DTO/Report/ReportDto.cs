using System;
using System.Collections.Generic;
using ERS.DTO;
using ERS.DTO.Application;
namespace ERS.Application.Contracts.DTO.Report
{
    public class ReportDto
    {
        /// <summary>
        /// 序號
        /// </summary>
        public decimal? item { get; set; }

        /// <summary>
        /// 公司别
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 申请单号
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 表单类型
        /// </summary>
        public string formcode { get; set; }

        /// <summary>
        /// 表單名稱
        /// </summary>
        public string formname { get; set; }

        /// <summary>
        /// 申请部门
        /// </summary>
        public string deptid { get; set; }

        /// <summary>
        /// 申请人
        /// </summary>
        public string cemplid { get; set; }

        /// <summary>
        /// 申请人名
        /// </summary>
        public string cname { get; set; }

        /// <summary>
        /// 申请日期
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 費用類別（明細列）
        /// </summary>
        public string expname { get; set; }

        /// <summary>
        /// 報銷情景
        /// </summary>
        public string scenarioTypeName { get; set; }

        /// <summary>
        /// 费用类型
        /// </summary>
        public string expensetype { get; set; }

        /// <summary>
        /// 费用归属部门
        /// </summary>
        public string expdeptid { get; set; }

        /// <summary>
        /// 币别
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 实际金额
        /// </summary>
        public decimal? actamt { get; set; }

        /// <summary>
        /// 步骤
        /// </summary>
        public decimal? step { get; set; }

        /// <summary>
        /// 步骤名
        /// </summary>
        public string stepname { get; set; }

        /// <summary>
        /// 摘要
        /// </summary>
        public string summary { get; set; }

        /// <summary>
        /// 費用/憑證日期
        /// </summary>
        [IgnoreTimeZoneConvert]
        public DateTime? rdate { get; set; }

        /// <summary>
        /// 发票号码
        /// </summary>
        public string invno { get; set; }

        /// <summary>
        /// 发票编码
        /// </summary>
        public string invcode { get; set; }

        /// <summary>
        /// 稅額
        /// </summary>
        public decimal? taxamount { get; set; }

        /// <summary>
        /// 税前总额
        /// </summary>
        public decimal? untaxamount { get; set; }

        /// <summary>
        /// 稅額
        /// </summary>
        public string untaxamountDisplay { get; set; }

        /// <summary>
        /// 税前总额
        /// </summary>
        public string taxamountDisplay { get; set; }

        /// <summary>
        /// 收款人
        /// </summary>
        public string payeeId { get; set; }

        /// <summary>
        /// 收款人姓名
        /// </summary>
        public string payeename { get; set; }

        /// <summary>
        /// projectcode
        /// </summary>
        public string projectcode { get; set; }

        /// <summary>
        /// vendor_code
        /// </summary>
        public string vendorCode { get; set; }

        /// <summary>
        /// vendor_code_name
        /// </summary>
        public string vendorCodeName { get; set; }

        /// <summary>
        /// Finance1 簽核意見
        /// </summary>
        public string Finance1_comment { get; set; }

        /// <summary>
        /// Finance 2 簽核意見
        /// </summary>
        public string Finance2_comment { get; set; }

        public DateTime? payment { get; set; }
        public string paymentdate { get; set; }// 付款日期
        public string apid { get; set; }
        public string status { get; set; }
        public List<InvoiceDto> invlist { get; set; }// 发票清单
        public List<string> invoices { get; set; }
        public List<string> attachments { get; set; }
        public string isAbnormal { get; set; }
        public List<string> abnormalReson { get; set; }
        public string strCdate { get; set; }
        public string documentNo { get; set; }//入账明细的document number，给查询画面显示用
        public string postStatus { get; set; }//入账明细的post status，给查询画面显示用
        public string sellerTaxId { get; set; } 
    }
}
