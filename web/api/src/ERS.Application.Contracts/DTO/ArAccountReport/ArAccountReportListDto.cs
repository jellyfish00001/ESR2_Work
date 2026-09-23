using System;

namespace ERS.DTO.ArAccountReport
{
    /// <summary>
    /// 繳款入賬清單明細報表主表列
    /// </summary>
    public class ArAccountReportListDto
    {
        /// <summary>
        /// 入賬編號
        /// </summary>
        public string carryNo { get; set; }

        /// <summary>
        /// 申請單號
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 表單類型（固定繳款單）
        /// </summary>
        public string formType { get; set; }

        /// <summary>
        /// 繳款事項
        /// </summary>
        public string paymentSubject { get; set; }

        /// <summary>
        /// 申請人工號
        /// </summary>
        public string applicantEmplid { get; set; }

        /// <summary>
        /// 申請人中文名
        /// </summary>
        public string applicantName { get; set; }

        /// <summary>
        /// Reference
        /// </summary>
        public string reference { get; set; }

        /// <summary>
        /// 傳票號碼
        /// </summary>
        public string docNo { get; set; }

        /// <summary>
        /// 入賬狀態
        /// </summary>
        public string postStatus { get; set; }

        /// <summary>
        /// 表單狀態
        /// </summary>
        public string formStatus { get; set; }

        /// <summary>
        /// 入賬會計（工號/姓名）
        /// </summary>
        public string acctant { get; set; }

        /// <summary>
        /// 簽核時間（Finance 1）
        /// </summary>
        public DateTime? signTime { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 金額（detail actamt1 合計）
        /// </summary>
        public decimal amount { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string baseCurr { get; set; }

        /// <summary>
        /// 是否可 Reverse
        /// </summary>
        public bool canReverse { get; set; }

        /// <summary>
        /// 是否可更新傳票號
        /// </summary>
        public bool canUpdateDocNo { get; set; }
    }
}
