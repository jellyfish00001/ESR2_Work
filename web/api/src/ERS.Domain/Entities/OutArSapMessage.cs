using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("outsap_ers_ar_post_message")]
    [Index(nameof(zmesgid), Name = "out_ar_zmesgid_idx")]
    public class OutArSapMessage : SuperBaseEntity
    {
        [Required]
        [StringLength(24)]
        [Comment("每送一次到SAP產生一個唯一的號碼")]
        public string zmesgid { get; set; }
        [StringLength(1)]
        [Comment("数据状态S:success,E:Error")]
        public string zzstatus { get; set; }
        [StringLength(1)]
        [Comment(" Not sent X Sent")]
        public string sendflag { get; set; }
        [Required]
        [StringLength(10)]
        [Comment("固定ERS")]
        public string zsource { get; set; }
        [StringLength(10)]
        public string belnr { get; set; }
        [StringLength(16)]
        [Comment("發票號碼")]
        public string xblnr { get; set; }
        [StringLength(255)]
        public string zmes { get; set; }
        [StringLength(30)]
        public string zfield { get; set; }
        [StringLength(4)]
        public string bukrs { get; set; }
        [StringLength(4)]
        public string zsite { get; set; }
        [StringLength(60)]
        public string zfieldval { get; set; }
        public DateTime? zzcrdt { get; set; }
        public DateTime? zzcrtm { get; set; }
        public DateTime? sedat { get; set; }
        public DateTime? setim { get; set; }
        [Required]
        [StringLength(3)]
        [Comment("同一個message id 用流水號編碼")]
        public decimal? buzei { get; set; }
        [Required]
        [StringLength(3)]
        [Comment("當檢查立帳資料有錯誤, 系統會記錄沒每一條error message, 這個欄位是Error message的行數.")]
        public decimal? zline { get; set; }
        [StringLength(4)]
        public decimal? gjahr { get; set; }
        [StringLength(1)]
        [Comment("该数据是否被处理过Y/N")]
        public string status { get; set; }

        public string rno { get; set; }

        [StringLength(20)]
        [Comment("入帐会计")]
        public string accountId { get; set; }

        [Comment("發票/單據 號碼")]
        public string reference { get; set; }
    }
}
