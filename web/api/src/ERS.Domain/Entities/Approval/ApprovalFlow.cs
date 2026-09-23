using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities.Approval
{
    [Table("approval_flow")]
    [Comment("簽核流程主檔")]
    [Index(nameof(rno), Name = "rno_idx")]
    [Index(nameof(rno), nameof(count), Name = "rno_count_idx")]
    [Index(nameof(rno), nameof(count), nameof(order), Name = "rno_count_order_idx")]
    public class ApprovalFlow : BaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [Required]
        [StringLength(200)]
        [Comment("報銷單號")]
        public string rno { get; set; }

        [Required]
        [Column(TypeName = "decimal(8, 0)")]
        [Comment("步驟順序")]
        public decimal step { get; set; }

        [StringLength(100)]
        [Comment("步驟名稱")]
        [Column("step_name")]
        public string stepname { get; set; }

        [StringLength(100)]
        [Comment("實際簽核人工號")]
        [Column("approver_emplid")]
        public string approveremplid { get; set; }

        [StringLength(100)]
        [Comment("實際簽核人姓名")]
        [Column("approver_name")]
        public string approvername { get; set; }

        [StringLength(100)]
        [Comment("實際簽核人部門代碼")]
        [Column("approver_deptid")]
        public string approverdeptid { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("可簽核人工號")]
        [Column("aassigned_emplid")]
        public string aassignedemplid { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("可簽核人姓名")]
        [Column("assigned_name")]
        public string assignedname { get; set; }

        [StringLength(100)]
        [Comment("可簽核人部門代碼")]
        [Column("assigned_deptid")]
        public string assigneddeptid { get; set; }

        [Required]
        [StringLength(50)]
        [Comment("簽核狀態")]
        public string status { get; set; }
        [Comment("下一步驟簽核流程ID")]
        [Column("next_flowid")]
        public Guid nextflowid { get; set; }

        [StringLength(200)]
        [Comment("簽核意見")]
        public string comment { get; set; }
        [Comment("簽核時間")]
        [Column("approve_date")]
        public DateTime? approvedate { get; set; }

        [Comment("生成签核次数")]
        [Column(TypeName = "decimal(8, 0)")]
        public decimal count { get; set; }

        [Comment("顯示順序")]
        [Column(TypeName = "decimal(8, 0)")]
        public decimal order { get; set; }
    }
}