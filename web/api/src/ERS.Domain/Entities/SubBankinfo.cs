using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace ERS.Entities
{
    [Table("sub_bankinfo")]
    public class SubBankinfo : BaseEntity
    {
        [JsonProperty("EMPLID")]
        [StringLength(20)]
        [Comment("工號")]
        [Column("emplid")]
         public string emplid { get; set; }

        [JsonProperty("BANK_DESC")]
         [StringLength(50)]
         [Column("bank_desc")]
         public string bankDesc { get; set; }

         [JsonProperty("BANK_ID")]
         [StringLength(20)]
         [Column("bank_id")]
         public string bankId { get; set; }

         [JsonProperty("BANK_EFFDT")]
         [Comment("生效日")]
         [StringLength(10)]
         [Column("bank_effdt")]
         public string bankEffdt { get; set; }

         [JsonProperty("CURRENCY")]
         [Comment("匯率")]
         [StringLength(10)]
         [Column("currency")]
         public string currency { get; set; }

         public SubBankinfo(){
          company = ""; // 預設值
         }
    }
}