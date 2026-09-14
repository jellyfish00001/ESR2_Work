using System;

namespace ERS.DTO.ArPayment
{
    /// <summary>
    /// 繳款已申請列表列
    /// </summary>
    public class ArPaymentSubmittedListDto
    {
        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 繳款單號
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 繳款類別代碼
        /// </summary>
        public string paymentType { get; set; }

        /// <summary>
        /// 繳款類別名稱
        /// </summary>
        public string paymentTypeName { get; set; }

        /// <summary>
        /// 繳款事項
        /// </summary>
        public string paymentSubject { get; set; }

        /// <summary>
        /// 繳款對象
        /// </summary>
        public string category { get; set; }

        /// <summary>
        /// 單據狀態
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 單據狀態顯示（審核中含步驟；已依語系本地化）
        /// </summary>
        public string statusDisplay { get; set; }

        /// <summary>
        /// 目前簽核步驟名稱
        /// </summary>
        public string stepName { get; set; }

        /// <summary>
        /// 繳款狀態
        /// </summary>
        public string checkStatus { get; set; }

        /// <summary>
        /// 繳款狀態顯示（已依語系本地化）
        /// </summary>
        public string checkStatusDisplay { get; set; }

        /// <summary>
        /// 申請部門
        /// </summary>
        public string applicantDept { get; set; }

        /// <summary>
        /// 申請人工號
        /// </summary>
        public string applicantEmplid { get; set; }

        /// <summary>
        /// 申請人姓名
        /// </summary>
        public string applicantName { get; set; }

        /// <summary>
        /// 申請日期
        /// </summary>
        public DateTime? applyDate { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 繳款總金額
        /// </summary>
        public decimal? totalAmount { get; set; }
    }
}
