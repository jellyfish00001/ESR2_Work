using System;

namespace ERS.DTO.ArFinancePendingAccount
{
    /// <summary>
    /// 待簽核入賬清單查詢條件
    /// </summary>
    public class ArFinancePendingAccountQueryDto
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
        /// 入賬會計工號（比對 ar_cash_carryhead.acctant 斜線前工號）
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
        /// 繳款事項（精確）
        /// </summary>
        public string paymentSubject { get; set; }
    }
}
