using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 手機條碼主檔（ar_sys_barcode）
    /// </summary>
    [Table("ar_sys_barcode")]
    [Index(nameof(emplid), Name = "ar_sys_barcode_idx_emplid")]
    public class ArSysBarcode : SuperBaseEntity
    {
        [Required]
        [StringLength(11)]
        [Comment("員工代號")]
        public string emplid { get; set; }

        [Required]
        [StringLength(20)]
        [Comment("載具條碼／手機條碼")]
        public string barcode_id { get; set; }

        [Required]
        [StringLength(1)]
        [Comment("捐贈標識 Y/N")]
        public string donate_indicator { get; set; }

        [Required]
        [StringLength(7)]
        [Comment("愛心碼ID")]
        public string charity_id { get; set; }

        [Required]
        [StringLength(1)]
        [Comment("打印標識 Y/N")]
        public string print_indicator { get; set; }

        [Required]
        [StringLength(1)]
        [Comment("已申報標識 Y/N")]
        public string reported_flag { get; set; }
    }
}
