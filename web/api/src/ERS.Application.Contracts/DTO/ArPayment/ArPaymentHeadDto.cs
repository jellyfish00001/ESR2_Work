using System;
using System.ComponentModel.DataAnnotations;

namespace ERS.DTO.ArPayment
{
    /// <summary>
    /// 繳款單主檔 Dto
    /// </summary>
    public class ArPaymentHeadDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 繳款單號
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 單據別
        /// </summary>
        public string formcode { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 公司 SAP
        /// </summary>
        public string companysap { get; set; }

        /// <summary>
        /// 繳款方式
        /// </summary>
        public string payment_method { get; set; }

        /// <summary>
        /// 繳款類別
        /// </summary>
        public string payment_type { get; set; }

        /// <summary>
        /// 繳款事項（FormData 以 JSON 字串傳 head，勿用 Required 以免綁定階段誤判）
        /// </summary>
        [StringLength(100)]
        public string payment_subject { get; set; }

        /// <summary>
        /// 繳款對象
        /// </summary>
        public string category { get; set; }

        /// <summary>
        /// 客戶代碼
        /// </summary>
        public string customer_code { get; set; }

        /// <summary>
        /// 申請部門
        /// </summary>
        public string applicant_dept { get; set; }

        /// <summary>
        /// 申請人姓名
        /// </summary>
        public string applicant_name { get; set; }

        /// <summary>
        /// 手機條碼
        /// </summary>
        public string mobile_barcode { get; set; }

        /// <summary>
        /// 捐贈發票
        /// </summary>
        public string donate_invoice { get; set; }

        /// <summary>
        /// 是否列印發票
        /// </summary>
        public string print_invoice { get; set; }

        /// <summary>
        /// 愛心碼（TW）
        /// </summary>
        [StringLength(10)]
        public string charity_id { get; set; }

        /// <summary>
        /// 愛心碼名稱
        /// </summary>
        public string charity_name { get; set; }

        /// <summary>
        /// 繳款總金額
        /// </summary>
        public decimal? total_amount { get; set; }

        /// <summary>
        /// 狀態
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 繳款狀態（Unpaid／Paid／IncorrectAmount）
        /// </summary>
        public string check_status { get; set; }

        /// <summary>
        /// 建立時間（申請日期）
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 建立人（申請人工號）
        /// </summary>
        public string cuser { get; set; }

        /// <summary>
        /// 修改時間
        /// </summary>
        public DateTime? mdate { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string muser { get; set; }

        public string area { get; set; }
    }
}
