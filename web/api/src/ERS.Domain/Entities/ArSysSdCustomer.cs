using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 客戶主檔（ar_sys_sd_customer）
    /// </summary>
    [Table("ar_sys_sd_customer")]
    [Index(nameof(customer_code), Name = "ar_sys_sd_customer_idx_code")]
    public class ArSysSdCustomer : SuperBaseEntity
    {
        [Required]
        [StringLength(10)]
        [Comment("客戶代碼")]
        public string customer_code { get; set; }

        [StringLength(40)]
        [Comment("客戶名稱")]
        public string customer_name { get; set; }

        [StringLength(10)]
        [Comment("account group，分類客戶帳戶")]
        public string account_group { get; set; }

        [StringLength(4)]
        [Comment("公司代碼（BUKRS）")]
        public string company_code { get; set; }

        [Comment("客戶建立日（ERDAT）")]
        public DateTime? created_date { get; set; }

        [StringLength(1)]
        [Comment("凍結註記（LOEVM），X 為凍結")]
        public string is_block { get; set; }

        [StringLength(3)]
        [Comment("國別（COUNTRY）")]
        public string country_key { get; set; }

        [StringLength(20)]
        [Comment("增值稅登記號碼（STCEG）")]
        public string vat_no { get; set; }
    }
}
