using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("bd_contact_window")]
    public class BDContactWindow : BaseEntity
    {
        [Required]
        [StringLength(20)]
        [Comment("人員工號")]
        public string emplid { get; set; }

        [StringLength(30)]
        [Comment("角色 Key")]
        public string rolekey { get; set; }

        [StringLength(50)]
        [Comment("人員姓名")]
        public string name { get; set; }

        [StringLength(50)]
        [Comment("人員英文姓名")]
        public string name_a { get; set; }

        [StringLength(100)]
        [Comment("備註")]
        public string remark { get; set; }

        [StringLength(70)]
        [Column("email_address_a")]
        [Comment("信箱")]
        public string email { get; set; }

        [StringLength(100)]
        [Column("module")]
        [Comment("模組")]
        public string module { get; set; }
    }
}

