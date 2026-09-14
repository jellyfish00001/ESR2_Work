using System;

namespace ERS.DTO.SubVcfCustomer
{
    /// <summary>
    /// 客戶主檔訂閱暫存 Dto
    /// </summary>
    public class SubVcfCustomerDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 帳戶群組
        /// </summary>
        public string acct_group { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string city { get; set; }

        /// <summary>
        /// 企業集團
        /// </summary>
        public string corp_group { get; set; }

        /// <summary>
        /// 國家代碼
        /// </summary>
        public string country_code { get; set; }

        /// <summary>
        /// 國家
        /// </summary>
        public string cty_key { get; set; }

        /// <summary>
        /// 客戶地址1
        /// </summary>
        public string customer_add1 { get; set; }

        /// <summary>
        /// 客戶地址2
        /// </summary>
        public string customer_add2 { get; set; }

        /// <summary>
        /// 客戶地址3
        /// </summary>
        public string customer_add3 { get; set; }

        /// <summary>
        /// 客戶地址4
        /// </summary>
        public string customer_add4 { get; set; }

        /// <summary>
        /// 客戶地址5
        /// </summary>
        public string customer_add5 { get; set; }

        /// <summary>
        /// 客戶代碼
        /// </summary>
        public string customer_code { get; set; }

        /// <summary>
        /// 客戶名稱1
        /// </summary>
        public string customer_name1 { get; set; }

        /// <summary>
        /// 客戶名稱2
        /// </summary>
        public string customer_name2 { get; set; }

        /// <summary>
        /// 客戶名稱3
        /// </summary>
        public string customer_name3 { get; set; }

        /// <summary>
        /// 客戶名稱4
        /// </summary>
        public string customer_name4 { get; set; }

        /// <summary>
        /// 電子發票類型
        /// </summary>
        public string e_invoice_type { get; set; }

        /// <summary>
        /// 電子信箱
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// 門牌號碼
        /// </summary>
        public string house_number { get; set; }

        /// <summary>
        /// 語言
        /// </summary>
        public string lang_key { get; set; }

        /// <summary>
        /// 最後更新時間
        /// </summary>
        public DateTime? last_update { get; set; }

        /// <summary>
        /// 電話1
        /// </summary>
        public string phone1 { get; set; }

        /// <summary>
        /// 電話2
        /// </summary>
        public string phone2 { get; set; }

        /// <summary>
        /// 郵遞區號
        /// </summary>
        public string post_code { get; set; }

        /// <summary>
        /// 預客戶代碼
        /// </summary>
        public string pre_customer_code { get; set; }

        /// <summary>
        /// 區域
        /// </summary>
        public string region { get; set; }

        /// <summary>
        /// 搜尋詞1
        /// </summary>
        public string search_term1 { get; set; }

        /// <summary>
        /// 搜尋詞2
        /// </summary>
        public string search_term2 { get; set; }

        /// <summary>
        /// 時區
        /// </summary>
        public string time_zone { get; set; }

        /// <summary>
        /// 貿易夥伴
        /// </summary>
        public string trade_partner { get; set; }

        /// <summary>
        /// 無法投遞標記
        /// </summary>
        public string undeliverable { get; set; }

        /// <summary>
        /// 增值稅號碼
        /// </summary>
        public string vat_no { get; set; }

        /// <summary>
        /// 供應商代碼
        /// </summary>
        public string vendor_code { get; set; }
    }
}
