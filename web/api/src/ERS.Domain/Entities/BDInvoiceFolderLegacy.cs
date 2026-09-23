using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ERS.Entities
{
    [Table("bd_invoice_folder_legacy")]
     
    [Index(nameof(invno), Name = "bd_invoice_folder_legacy_idx_invno_idx")]
    public class BDInvoiceFolderLegacy : BaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [Required]
        [StringLength(50)]
        [Comment("發票號碼")]
        public string invno { get; set; }

        [StringLength(20)]
        [Comment("單據號碼")]
        public string rno { get; set; }

        [Required]
        [StringLength(20)]
        [Comment("發票歸屬人")]
        public string emplid { get; set; }
    }
}