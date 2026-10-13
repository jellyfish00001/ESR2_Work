using System;

namespace ERS.DTO.ArSysSdCustomer
{
    /// <summary>
    /// 客戶主檔 Dto
    /// </summary>
    public class ArSysSdCustomerDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 客戶代碼
        /// </summary>
        public string customer_code { get; set; }

        /// <summary>
        /// 客戶名稱
        /// </summary>
        public string customer_name { get; set; }

        /// <summary>
        /// account group
        /// </summary>
        public string account_group { get; set; }

        /// <summary>
        /// 公司代碼（查詢時為公司別精確篩選）
        /// </summary>
        public string company_code { get; set; }

        /// <summary>
        /// 客戶建立日
        /// </summary>
        public DateTime? created_date { get; set; }

        /// <summary>
        /// 凍結註記（X 為凍結）
        /// </summary>
        public string is_block { get; set; }

        /// <summary>
        /// 國別
        /// </summary>
        public string country_key { get; set; }

        /// <summary>
        /// 增值稅登記號碼
        /// </summary>
        public string vat_no { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 建立人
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
    }
}
