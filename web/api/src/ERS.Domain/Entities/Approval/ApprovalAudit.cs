using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities.Approval
{
    [Table("approval_audit")]
    public class ApprovalAudit : BaseEntity
    {
        [Required]
        [StringLength(20)]
        public string formcode { get; set; }
        [Required]
        [StringLength(20)]
        public string emplid { get; set; }

        [StringLength(100)]
        [Comment("姓名")]
        [Column("name")]
        public string Name { get; set; }
        [Required]
        [StringLength(20)]
        public string deptid { get; set; }
        [Required]
        [StringLength(20)]
        public string auditid { get; set; }

        [StringLength(100)]
        [Comment("Audit姓名")]
        [Column("audit_name")]
        public string AuditName { get; set; }
        public DateTime sdate { get; set; }
        public DateTime edate { get; set; }
    }
}
