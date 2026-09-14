using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款事項簽核流程（ar_sys_payment_approval_step）
    /// </summary>
    [Table("ar_sys_payment_approval_step")]
    [Index(nameof(payment_subject_id), nameof(step), Name = "ar_sys_payment_approval_step_idx")]
    public class ArSysPaymentApprovalStep : BaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [Required]
        [Comment("關聯繳款事項")]
        public Guid payment_subject_id { get; set; }

        [Required]
        [StringLength(10)]
        [Comment("簽核步驟序號")]
        public string step { get; set; }

        [Required]
        [StringLength(100)]
        [Column("step_name")]
        [Comment("簽核步驟名稱")]
        public string step_name { get; set; }

        [Required]
        [StringLength(20)]
        [Column("approver_emplid")]
        [Comment("簽核人工號")]
        public string approver_emplid { get; set; }

        [StringLength(50)]
        [Column("approver_name")]
        [Comment("簽核人姓名")]
        public string approver_name { get; set; }
    }
}
