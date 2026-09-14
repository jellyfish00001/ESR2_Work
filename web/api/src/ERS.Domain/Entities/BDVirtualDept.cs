using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("bd_virtual_department")]
    public class BDVirtualDept : BaseEntity
    {
        [Required]
        [StringLength(20)]
        [Comment("部門代碼")]
        public string deptid { get; set; }
    }
}