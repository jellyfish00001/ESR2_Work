using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 客戶主檔（ar_sys_vcf_customer）
    /// </summary>
    [Table("ar_sys_vcf_customer")]
    [Index(nameof(customer_code), Name = "ar_sys_vcf_customer_idx_code")]
    public class ArSysVcfCustomer : SuperBaseEntity
    {
        [Required]
        [StringLength(10)]
        [Comment("客戶代碼")]
        public string customer_code { get; set; }

        [StringLength(40)]
        [Comment("客戶名稱")]
        public string customer_name { get; set; }
    }
}
