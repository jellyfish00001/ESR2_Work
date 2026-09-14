using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities.Uber
{
    [Table("uber_group")]
    public class UberGroup : BaseEntity
    {
        [StringLength(5)]
        [Comment("群組編號(G01,G02...)")]
        [Column("seq")]
        public string seq { get; set; }

        [StringLength(50)]
        [Comment("群組名稱")]
        [Column("group_name")]
        public string groupname { get; set; }

        [StringLength(10)]        
        [Comment("SFTP帳號")]
        [Column("sftp")]
        public string sftp { get; set; }

        [StringLength(60)]        
        [Comment("site")]
        [Column("site")]
        public string site { get; set; }

        [Comment("是否啟動")]
        [Column("enable")]
        public bool enable { get; set; }
    }
}
