namespace ERS.DTO.Application
{
    public class CashAmountDto
    {
        /// <summary>
        /// 表單類型
        /// </summary>
        public string formcode { get; set; }
        /// <summary>
        /// 單號
        /// </summary>
        public string rno { get; set; }
        /// <summary>
        /// 幣別
        /// </summary>
        public string currency { get; set; }
        /// <summary>
        /// 請款總計金額
        /// </summary>
        public decimal amount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string actpay { get; set; }
        /// <summary>
        /// 承擔稅金金額
        /// </summary>
        public decimal actamt { get; set; }
        /// <summary>
        /// 税金损失/個人承擔稅金
        /// </summary>
        public decimal taxloss { get; set; }
        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        public string cuser { get; set; }

        /// <summary>
        /// 外幣幣別
        /// </summary>
        public string? forex { get; set; }
        /// <summary>
        /// 外幣申請金額總計
        /// </summary>
        public decimal? forexamount { get; set; }
        /// <summary>
        /// 外幣實際金額總計
        /// </summary>
        public decimal? forexactamt { get; set; }
    }
}
