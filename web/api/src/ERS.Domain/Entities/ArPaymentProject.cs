using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款單專案分攤（ar_payment_project）
    /// </summary>
    [Table("ar_payment_project")]
    [Index(nameof(rno), nameof(line_no), nameof(project_code), Name = "ar_payment_project_idx")]
    public class ArPaymentProject : BaseEntity
    {
        [Required]
        [StringLength(15)]
        [Comment("繳款單號，FK → ar_payment_head.rno")]
        public string rno { get; set; }

        [Required]
        [StringLength(10)]
        [Comment("明細行號")]
        public string line_no { get; set; }

        [Required]
        [StringLength(20)]
        [Comment("專案代碼")]
        public string project_code { get; set; }

        [Required]
        [StringLength(20)]
        [Comment("部門代碼")]
        public string deptid { get; set; }

        [Required]
        [Column(TypeName = "numeric(15, 2)")]
        [Comment("分攤總金額")]
        public decimal amount { get; set; }

        [Required]
        [Column(TypeName = "numeric(15, 2)")]
        [Comment("分攤稅金")]
        public decimal tax_amount { get; set; }

        [Required]
        [Column(TypeName = "numeric(15, 2)")]
        [Comment("分攤淨額")]
        public decimal net_amount { get; set; }
    }
}
