using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("bd_allowed_department")]
    public class BDAllowedDept : BaseEntity
    {
        [Required]
        [StringLength(20)]
        [Comment("部門代碼")]
        public string deptid { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("部門名稱")]
        public string deptname { get; set; }
    }
}