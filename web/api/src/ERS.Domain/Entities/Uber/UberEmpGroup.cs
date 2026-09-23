using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities.Uber
{
    [Table("uber_emp_group")]
    public class UberEmpGroup : BaseEntity
    {
        [StringLength(12)]
        [Comment("員工工號")]
        [Column("emplid")]
        public string emplid { get; set; }

         [StringLength(6)]
        [Comment("部門代碼")]
        [Column("deptid")]
        public string deptid { get; set; }

        [StringLength(6)]
        [Comment("site id(例WHQ/WIH/WKH)")]
        [Column("site")]
        public string site { get; set; }

        [StringLength(5)]
        [Comment("群組編號(G01,G02...)")]
        [Column("seq")]
        public string seq { get; set; }
        
        [StringLength(50)]
        [Comment("群組名稱")]
        [Column("group_name")]
        public string groupname { get; set; }

        [StringLength(6)]
        [Comment("add/remove")]
        [Column("action")]
        public string action { get; set; }
    }
}