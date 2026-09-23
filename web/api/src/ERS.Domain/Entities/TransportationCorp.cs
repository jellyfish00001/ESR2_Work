using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace ERS.Entities
{
    [Table("transportation_corp")]
    [Index(nameof(unifiedNo), Name = "transportation_corp_idx_unifiedNo")]
    public class TransportationCorp : BaseEntity
    {
        [Required]
        [StringLength(100)]
        [Comment("統一編號")]
        [Column("unified_no")]
        public string unifiedNo { get; set; }

        [StringLength(100)]
        [Comment("營業人名稱")]
        [Column("name")]
        public string name { get; set; }

        [StringLength(1)]
        [Comment("使用統一發票")]
        [Column("uses_invoice")]
        public string usesInvoice { get; set; }

        [StringLength(500)]
        [Comment("資料更新時間")]
        [Column("update_time")]
        public string updateTime { get; set; }

        [StringLength(100)]
        [Comment("資料更新時間")]
        [Column("inv_type")]
        public string invType { get; set; }
    }
}