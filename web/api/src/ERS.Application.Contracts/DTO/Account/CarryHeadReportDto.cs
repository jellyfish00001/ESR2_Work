using System;

namespace ERS.DTO.Account
{
    /// <summary>
    /// 导出入账清单Exceldto
    /// </summary>
    public class CarryHeadReportDto
    {
        public string CarryNo { get; set; }

        /// 入帳傳票號
        public int Seq { get; set; }

        /// 入賬時間
        public DateTime? PostDate { get; set; }

        /// 入賬會計
        public string Acctant { get; set; }

        /// 公司代碼
        public string CompanyCode { get; set; }

        /// 銀行別
        public string Bank { get; set; }

        /// Status; Y: available, N: Not available
        public string Stat { get; set; }

        /// 關聯號碼
        public string Reference { get; set; }

        /// 文件類型
        public string Doctyp { get; set; }

        /// 憑證時間
        public DateTime? DocDate { get; set; }

        /// 本位幣別
        public string BaseCurr { get; set; }

        /// 匯率
        public decimal? Rate { get; set; }

        /// 報銷單號
        public string Rno { get; set; }

        /// SAP公司代碼
        public string CompanySap { get; set; }

        /// 入賬狀態
        public string PostStatus { get; set; }

        /// 傳票號碼
        public string DocNo { get; set; }

        /// 每送一次到SAP產生一個唯一的號碼
        public string zmesgid { get; set; }

        /// 付款流水号
        public string SysNo { get; set; }

        /// 回转时备份上一次的傳票號碼
        public string ReverseDocNo { get; set; }

        //2026/03/10新CR,添加栏位
        //单据类型
        public string formname { get; set; }
        //申请人姓名
        public string cname { get; set; }
        //申请人工号
        public string cuser { get; set; }
        //费用类型
        public string expname { get; set; }
        //会计签核时间
        public DateTime? signtime { get; set; }
    }
}