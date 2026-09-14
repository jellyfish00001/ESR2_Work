using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 簽核人員維護（ar_approver）
    /// </summary>
    [Table("ar_approver")]
    [Index(nameof(company), nameof(step_name), nameof(approver_emplid), Name = "ar_approver_idx")]
    public class ArApprover : BaseEntity
    {
        [StringLength(20)]
        [Comment("廠區/據點代碼")]
        public string plant { get; set; }

        [StringLength(20)]
        [Comment("簽核人工號")]
        public string approver_emplid { get; set; }

        [StringLength(50)]
        [Comment("簽核人姓名")]
        public string approver_name { get; set; }

        [StringLength(30)]
        [Comment("類別代碼")]
        public string category { get; set; }

        [StringLength(30)]
        [Comment("簽核步驟名稱")]
        public string step_name { get; set; }

        [StringLength(10)]
        [Comment("簽核層級")]
        public string signlevel { get; set; }
    }
}
