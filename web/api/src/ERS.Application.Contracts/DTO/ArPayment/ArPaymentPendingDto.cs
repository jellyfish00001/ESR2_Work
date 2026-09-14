using System;
using System.Collections.Generic;

namespace ERS.DTO.ArPayment
{
    /// <summary>
    /// 繳款待簽核查詢條件
    /// </summary>
    public class ArPaymentPendingQueryDto
    {
        /// <summary>
        /// 申請單號（精確）
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 申請人工號
        /// </summary>
        public string applicantEmplid { get; set; }

        /// <summary>
        /// 開始日期
        /// </summary>
        public DateTime? startDate { get; set; }

        /// <summary>
        /// 結束日期
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// 繳款類別代碼
        /// </summary>
        public string paymentType { get; set; }

        /// <summary>
        /// 繳款事項（精確）
        /// </summary>
        public string paymentSubject { get; set; }
    }

    /// <summary>
    /// 繳款待簽核列表列
    /// </summary>
    public class ArPaymentPendingListDto
    {
        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 申請單號
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 表單類別
        /// </summary>
        public string formType { get; set; }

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
        /// 幣別
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 金額
        /// </summary>
        public decimal? amount { get; set; }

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
        /// 申請日期
        /// </summary>
        public DateTime? applyDate { get; set; }

        /// <summary>
        /// 步驟名稱
        /// </summary>
        public string stepName { get; set; }

        /// <summary>
        /// 停留天數
        /// </summary>
        public int pendingDays { get; set; }

        /// <summary>
        /// 是否可下載／上傳分攤（AR04＋承辦人二次簽核）
        /// </summary>
        public bool canAllocate { get; set; }
    }

    /// <summary>
    /// 待簽核下拉選項
    /// </summary>
    public class ArPaymentPendingOptionDto
    {
        /// <summary>
        /// 代碼
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 名稱
        /// </summary>
        public string name { get; set; }
    }

    /// <summary>
    /// 分攤下載篩選（可選指定單號清單）
    /// </summary>
    public class ArPaymentAllocateDownloadDto
    {
        /// <summary>
        /// 查詢條件（與列表相同）
        /// </summary>
        public ArPaymentPendingQueryDto query { get; set; }

        /// <summary>
        /// 指定單號（空則依查詢條件下載可分攤單據）
        /// </summary>
        public List<string> rnoList { get; set; }
    }
}
