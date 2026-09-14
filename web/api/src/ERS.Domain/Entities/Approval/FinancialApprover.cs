using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace ERS.Entities
{
    [Table("financial_approver")]
    [Index(nameof(approver_emplid), Name = "approver_emplid_idx")]
    [Index(nameof(step_name), Name = "step_name_idx")]
    public class FinancialApprover : BaseEntity
    {
        [StringLength(20)]
        public string plant { get; set; } //廠別

        [StringLength(30)]
        public string category { get; set; } //單據類別，0：報銷預支；1：薪資請款；2：廠商與總務報銷

        [StringLength(30)]
        public string step_name { get; set; } //步驟名稱

        [StringLength(20)]
        public string approver_emplid { get; set; } //簽核人工號
        [StringLength(50)]
        [Comment("簽核人姓名")]
        [Column("approver_name")]
        public string ApproverName { get; set; } //簽核人姓名

        [StringLength(10)]
        public string signlevel { get; set; }  //簽核層級
    }
}
