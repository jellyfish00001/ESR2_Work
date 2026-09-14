using System;
using ERS.DTO;

namespace ERS.DTO.Application
{
    public class Cash5ExcelDto
    {
        public string? rno { get; set; }  //報銷單號
        public Guid? senarioid { get; set; } // 報銷情景id
        public string? senarioname { get; set; }  // 報銷場景
        public string deptid { get; set; }  //費用歸屬部門
        public string? agentemplid { get; set; }  //承辦人 (待確認 NULL)
        public string? unifycode { get; set; }  //廠商統一編號
        public string? summary { get; set; }  //摘要
        public string? requestrno { get; set; }  //報單號碼
        public string? invoice { get; set; }  //稅單號碼/發票號碼/憑證號碼
        [IgnoreTimeZoneConvert]
        public DateTime? rdate { get; set; }  //稅單付訖日期/發票日期/憑證日期
        public decimal? pretaxamount { get; set; }  //發票稅前金額 = 進口稅/其他費用 + 推貿費
        public decimal? importtax { get; set; } //進口稅/其他費用
        public decimal? tradePromotionFee { get; set; } //推貿費
        public decimal? taxexpense { get; set; }  //營業稅
        public decimal? amount1 { get; set; }  //稅費合計
        public decimal? taxbaseamount { get; set; }  //稅基
        public string? expcode { get; set; }  //費用類別
        public string? expname { get; set; }  //費用類別名稱（依公司 area 自 bd_expense 取得）
        public string? acctcode { get; set; }  //會計科目
        public string? currency { get; set; }  // 幣別
        public decimal? rate { get; set; }  // 匯率
        public string? assignment { get; set; }  // assignment
        public string? pjcode { get; set; }  //Project Code
        public string? pjDescription { get; set; }  //Project 
        public decimal? baseamt { get; set; } // 本位幣
        public string? basecurr { get; set; }  // 本位幣別
        public bool? requiresattachment { get; set; } = false; // 是否需要附件
        public bool? requiresinvoice { get; set; } = false; // 是否需要紙本發票
        public bool? requirespaperattachment { get; set; } = false; // 是否需要紙本文件
        public string? attachmentname { get; set; } // 佐證文件類型
        public string? attachmentnotice { get; set; }  // 佐證文件說明
    }
}