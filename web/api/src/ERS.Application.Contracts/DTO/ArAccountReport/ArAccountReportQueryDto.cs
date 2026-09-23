using System;

namespace ERS.DTO.ArAccountReport
{
    /// <summary>
    /// 繳款入賬清單明細報表查詢條件
    /// </summary>
    public class ArAccountReportQueryDto
    {
        /// <summary>
        /// 申請單號（模糊）
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 傳票號碼（模糊，head 或 detail）
        /// </summary>
        public string docNo { get; set; }

        /// <summary>
        /// 繳款類別
        /// </summary>
        public string paymentType { get; set; }

        /// <summary>
        /// 繳款事項（模糊）
        /// </summary>
        public string paymentSubject { get; set; }

        /// <summary>
        /// 入賬會計工號
        /// </summary>
        public string acctant { get; set; }

        /// <summary>
        /// 申請人工號
        /// </summary>
        public string cuser { get; set; }

        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 入賬狀態（含 Failed／Pending 對應）
        /// </summary>
        public string postStatus { get; set; }

        /// <summary>
        /// 入賬日期起
        /// </summary>
        public DateTime? startDate { get; set; }

        /// <summary>
        /// 入賬日期迄
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// 會計審核日期起（Finance 1）
        /// </summary>
        public DateTime? signTimeStart { get; set; }

        /// <summary>
        /// 會計審核日期迄（Finance 1）
        /// </summary>
        public DateTime? signTimeEnd { get; set; }
    }
}
