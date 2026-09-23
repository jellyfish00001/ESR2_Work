using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("tosap_log")]
    public class ToSapLog : SuperBaseEntity
    {
        [StringLength(20)]
        [Column("rno")]
        [Comment("单号")]
        public string rno { get; set; }

        [Column("log_type")]
        [Comment("head/line")]
        public string logType { get; set; }

        [Column("seq")]
        [Comment("序號")]
        public int seq { get; set; }

        [StringLength(500)]
        [Column("tosapmessage", TypeName = "text")]
        [Comment("抛送Sap錯誤訊息")]
        public string tosapmessage { get; set; }
    }
}

