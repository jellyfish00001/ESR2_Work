using System;

namespace ERS.DTO.ArFinancePendingReverse
{
    /// <summary>
    /// 待簽核 Reverse 清單查詢條件
    /// </summary>
    public class ArFinancePendingReverseQueryDto
    {
        /// <summary>
        /// 申請單號（模糊）
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 入賬會計工號（ar_cash_carryhead.acctant）
        /// </summary>
        public string acctant { get; set; }

        /// <summary>
        /// 入賬日期起
        /// </summary>
        public DateTime? startDate { get; set; }

        /// <summary>
        /// 入賬日期迄
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// 繳款類別
        /// </summary>
        public string paymentType { get; set; }

        /// <summary>
        /// 繳款事項（模糊）
        /// </summary>
        public string paymentSubject { get; set; }
    }
}
