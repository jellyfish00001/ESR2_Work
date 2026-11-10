using System;
using System.ComponentModel.DataAnnotations;

namespace ERS.DTO.ArPayment
{
    public class ArPaymentPriviewDto
    {
        /// <summary>
        /// 繳款單號
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 繳款事項（FormData 以 JSON 字串傳 head，勿用 Required 以免綁定階段誤判）
        /// </summary>
        [StringLength(100)]
        public string payment_subject { get; set; }

        /// <summary>
        /// 申請人姓名
        /// </summary>
        public string applicant_name { get; set; }

        /// <summary>
        /// 繳款狀態
        /// </summary>
        public string check_status { get; set; }

        /// <summary>
        /// 建立時間（申請日期）
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 未稅金額
        /// </summary>
        public decimal? amount { get; set; }

        /// <summary>
        /// 明細行數
        /// </summary>
        public string detailCount { get; set; }

    }
}
