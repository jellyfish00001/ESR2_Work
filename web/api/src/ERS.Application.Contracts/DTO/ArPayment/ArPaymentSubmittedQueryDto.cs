using System;
using System.Collections.Generic;

namespace ERS.DTO.ArPayment
{
    /// <summary>
    /// 繳款已申請查詢條件
    /// </summary>
    public class ArPaymentSubmittedQueryDto
    {
        /// <summary>
        /// 申請開始日期
        /// </summary>
        public DateTime? startDate { get; set; }

        /// <summary>
        /// 申請結束日期
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// 繳款單號（模糊）
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 繳款類別代碼
        /// </summary>
        public string paymentType { get; set; }

        /// <summary>
        /// 繳款事項（模糊）
        /// </summary>
        public string paymentSubject { get; set; }

        /// <summary>
        /// 申請人工號（模糊）
        /// </summary>
        public string applicantEmplid { get; set; }

        /// <summary>
        /// 繳款狀態複選（Unpaid／Paid／IncorrectAmount）
        /// </summary>
        public List<string> checkStatus { get; set; }

        /// <summary>
        /// 單據狀態（FormStatus Description）
        /// </summary>
        public List<string> status { get; set; }

        /// <summary>
        /// 公司別
        /// </summary>
        public List<string> company { get; set; }

        /// <summary>
        /// 排序欄位
        /// </summary>
        public string sortField { get; set; }

        /// <summary>
        /// 排序方向（asc／desc）
        /// </summary>
        public string sortOrder { get; set; }
    }
}
