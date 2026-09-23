using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款單收據（ar_payment_receipt）
    /// </summary>
    [Table("ar_payment_receipt")]
    [Index(nameof(rno), Name = "ar_payment_receipt_rno_idx")]
    public class ArPaymentReceipt : BaseEntity
    {
        [Required]
        [StringLength(20)]
        [Comment("繳款單號，FK → ar_payment_head.rno")]
        public string rno { get; set; }

        [StringLength(50)]
        [Comment("附件分類")]
        public string category { get; set; }

        [StringLength(100)]
        [Comment("文件類型，如 pdf/jpg/png")]
        public string filetype { get; set; }

        [StringLength(200)]
        [Comment("文件路徑")]
        public string path { get; set; }

        [StringLength(200)]
        [Comment("原始文件名")]
        public string filename { get; set; }
    }
}
