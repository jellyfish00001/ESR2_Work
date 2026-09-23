using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities;

namespace ERS.Entities
{
    /// <summary>
    /// 客戶主檔訂閱暫存（sub_sd_customer）
    /// </summary>
    [Table("sub_sd_customer")]
    [Index(nameof(KUNNR), Name = "sub_sd_customer_idx_kunnr")]
    public class SubSdCustomer : IEntity<string>
    {
        [Key]
        [Required]
        [StringLength(10)]
        [Column("KUNNR")]
        [Comment("客戶代碼")]
        public string KUNNR { get; set; }

        [StringLength(40)]
        [Column("NAME1")]
        [Comment("客戶名稱")]
        public string NAME1 { get; set; }

        [StringLength(10)]
        [Column("KTOKD")]
        [Comment("account group")]
        public string KTOKD { get; set; }

        /// <summary>
        /// ABP 主鍵對應 KUNNR
        /// </summary>
        [NotMapped]
        public string Id
        {
            get => KUNNR;
            set => KUNNR = value;
        }

        public object[] GetKeys() => new object[] { KUNNR };
    }
}
