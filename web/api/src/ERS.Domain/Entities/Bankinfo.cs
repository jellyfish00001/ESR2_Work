using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("bankinfo")]
    public class Bankinfo : BaseEntity
    {
        [StringLength(20)]
        [Comment("工號")]
        [Column("emplid")]
         public string emplid { get; set; }

         [StringLength(50)]
         [Column("bank_desc")]
         public string bankDesc { get; set; }

         [StringLength(20)]
         [Column("bank_id")]
         public string bankId { get; set; }

         [Comment("生效日")]
         [StringLength(10)]
         [Column("bank_effdt")]
         public string bankEffdt { get; set; }

         [Comment("匯率")]
         [StringLength(10)]
         [Column("currency")]
         public string currency { get; set; }
         
    }
}