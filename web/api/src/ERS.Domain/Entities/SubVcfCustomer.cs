using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 客戶主檔訂閱暫存（sub_vcf_customer）
    /// </summary>
    [Table("sub_vcf_customer")]
    [Index(nameof(customer_code), Name = "sub_vcf_customer_idx_code")]
    public class SubVcfCustomer : SuperBaseEntity
    {
        [StringLength(4)]
        [Comment("帳戶群組")]
        public string acct_group { get; set; }

        [StringLength(40)]
        [Comment("城市")]
        public string city { get; set; }

        [StringLength(10)]
        [Comment("企業集團")]
        public string corp_group { get; set; }

        [StringLength(3)]
        [Comment("國家代碼")]
        public string country_code { get; set; }

        [StringLength(3)]
        [Comment("國家")]
        public string cty_key { get; set; }

        [StringLength(60)]
        [Comment("客戶地址1")]
        public string customer_add1 { get; set; }

        [StringLength(40)]
        [Comment("客戶地址2")]
        public string customer_add2 { get; set; }

        [StringLength(40)]
        [Comment("客戶地址3")]
        public string customer_add3 { get; set; }

        [StringLength(40)]
        [Comment("客戶地址4")]
        public string customer_add4 { get; set; }

        [StringLength(40)]
        [Comment("客戶地址5")]
        public string customer_add5 { get; set; }

        [Required]
        [StringLength(10)]
        [Comment("客戶代碼")]
        public string customer_code { get; set; }

        [StringLength(40)]
        [Comment("客戶名稱1")]
        public string customer_name1 { get; set; }

        [StringLength(40)]
        [Comment("客戶名稱2")]
        public string customer_name2 { get; set; }

        [StringLength(40)]
        [Comment("客戶名稱3")]
        public string customer_name3 { get; set; }

        [StringLength(40)]
        [Comment("客戶名稱4")]
        public string customer_name4 { get; set; }

        [StringLength(6)]
        [Comment("電子發票類型")]
        public string e_invoice_type { get; set; }

        [StringLength(241)]
        [Comment("電子信箱")]
        public string email { get; set; }

        [StringLength(10)]
        [Comment("門牌號碼")]
        public string house_number { get; set; }

        [StringLength(2)]
        [Comment("語言")]
        public string lang_key { get; set; }

        [Comment("最後更新時間")]
        public DateTime? last_update { get; set; }

        [StringLength(30)]
        [Comment("電話1")]
        public string phone1 { get; set; }

        [StringLength(30)]
        [Comment("電話2")]
        public string phone2 { get; set; }

        [StringLength(10)]
        [Comment("郵遞區號")]
        public string post_code { get; set; }

        [StringLength(10)]
        [Comment("預客戶代碼")]
        public string pre_customer_code { get; set; }

        [StringLength(3)]
        [Comment("區域")]
        public string region { get; set; }

        [StringLength(20)]
        [Comment("搜尋詞1")]
        public string search_term1 { get; set; }

        [StringLength(20)]
        [Comment("搜尋詞2")]
        public string search_term2 { get; set; }

        [StringLength(6)]
        [Comment("時區")]
        public string time_zone { get; set; }

        [StringLength(6)]
        [Comment("貿易夥伴")]
        public string trade_partner { get; set; }

        [StringLength(4)]
        [Comment("無法投遞標記")]
        public string undeliverable { get; set; }

        [StringLength(20)]
        [Comment("增值稅號碼")]
        public string vat_no { get; set; }

        [StringLength(10)]
        [Comment("供應商代碼")]
        public string vendor_code { get; set; }
    }
}
