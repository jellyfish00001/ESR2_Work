using System;

namespace ERS.DTO.ArFinancePendingAccount
{
    /// <summary>
    /// 待簽核入賬清單主表列
    /// </summary>
    public class ArFinancePendingAccountListDto
    {
        /// <summary>
        /// ID
        /// </summary>
        public Guid? carryHeadId { get; set; }

        /// <summary>
        /// 入賬編號
        /// </summary>
        public string carryNo { get; set; }

        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 申請單號
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 入賬日期
        /// </summary>
        public DateTime? postDate { get; set; }

        /// <summary>
        /// 入賬狀態（head.post_status）
        /// </summary>
        public string postStatus { get; set; }

        /// <summary>
        /// 表單類別（固定繳款單）
        /// </summary>
        public string formType { get; set; }

        /// <summary>
        /// 繳款類別
        /// </summary>
        public string paymentType { get; set; }

        /// <summary>
        /// 繳款事項
        /// </summary>
        public string paymentSubject { get; set; }

        /// <summary>
        /// 基準幣別
        /// </summary>
        public string baseCurr { get; set; }

        /// <summary>
        /// 金額（detail actamt1 合計）
        /// </summary>
        public decimal amount { get; set; }

        /// <summary>
        /// 申請人工號
        /// </summary>
        public string applicantEmplid { get; set; }

        /// <summary>
        /// 申請人姓名
        /// </summary>
        public string applicantName { get; set; }

        /// <summary>
        /// 申請人部門
        /// </summary>
        public string applicantDept { get; set; }

        /// <summary>
        /// 入賬會計
        /// </summary>
        public string acctant { get; set; }

        /// <summary>
        /// 待簽核 Reverse 傳票號
        /// </summary>
        public string reverseDocNo { get; set; }

        /// <summary>
        /// 待簽核 Reverse 原因（ar_approval_flow.comment）
        /// </summary>
        public string reverseReason { get; set; }
    }
}
