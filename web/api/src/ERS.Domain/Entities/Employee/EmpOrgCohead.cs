using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("emp_org_cohead")]
    public class EmpOrgCohead : BaseEntity
    {
        [Required]
        [StringLength(20)]
        public string deptid { get; set; }
        [Required]
        [StringLength(20)]
        public string manager_id { get; set; }
        [StringLength(1)]
        public string seq { get; set; }
        public int flag { get; set; }
    }
}
