using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities.Approval
{
    /// <summary>
    /// 繳款簽核流程主檔（ar_approval_flow）
    /// </summary>
    [Table("ar_approval_flow")]
    [Comment("繳款簽核流程主檔")]
    [Index(nameof(rno), Name = "ar_approval_flow_rno_idx")]
    [Index(nameof(rno), nameof(count), Name = "ar_approval_flow_rno_count_idx")]
    [Index(nameof(rno), nameof(count), nameof(order), Name = "ar_approval_flow_rno_count_order_idx")]
    public class ArApprovalFlow : BaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [Required]
        [StringLength(200)]
        [Comment("單號")]
        public string rno { get; set; }

        [Required]
        [Column(TypeName = "decimal(8, 0)")]
        [Comment("簽核步驟")]
        public decimal step { get; set; }

        [StringLength(100)]
        [Comment("步驟名稱")]
        [Column("step_name")]
        public string stepname { get; set; }

        [StringLength(100)]
        [Comment("簽核人帳號")]
        [Column("approver_emplid")]
        public string approveremplid { get; set; }

        [StringLength(100)]
        [Comment("簽核人姓名")]
        [Column("approver_name")]
        public string approvername { get; set; }

        [StringLength(100)]
        [Comment("簽核人部門")]
        [Column("approver_deptid")]
        public string approverdeptid { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("指派人帳號")]
        [Column("aassigned_emplid")]
        public string aassignedemplid { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("指派人姓名")]
        [Column("assigned_name")]
        public string assignedname { get; set; }

        [StringLength(100)]
        [Comment("指派部門")]
        [Column("assigned_deptid")]
        public string assigneddeptid { get; set; }

        [Required]
        [StringLength(50)]
        [Comment("簽核狀態")]
        public string status { get; set; }

        [Required]
        [Comment("下一流程ID")]
        [Column("next_flowid")]
        public Guid nextflowid { get; set; }

        [StringLength(500)]
        [Comment("備註")]
        public string comment { get; set; }

        [Comment("簽核時間")]
        [Column("approve_date")]
        public DateTime? approvedate { get; set; }

        [Required]
        [Comment("計數")]
        [Column(TypeName = "decimal(8, 0)")]
        public decimal count { get; set; }

        [Required]
        [Comment("排序")]
        [Column(TypeName = "decimal(8, 0)")]
        public decimal order { get; set; }
    }
}
