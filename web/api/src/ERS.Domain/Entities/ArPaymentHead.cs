using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款單主檔（ar_payment_head）
    /// </summary>
    [Table("ar_payment_head")]
    [Index(nameof(rno), Name = "ar_payment_head_rno_idx")]
    public class ArPaymentHead : BaseEntity
    {
        [Required]
        [StringLength(15)]
        [Comment("繳款單號")]
        public string rno { get; set; }

        [Required]
        [StringLength(10)]
        [Comment("單據別")]
        public string formcode { get; set; }

        [Required]
        [StringLength(10)]
        [Comment("繳款方式，FK → ar_sys_payment_method")]
        public string payment_method { get; set; }

        [Required]
        [StringLength(10)]
        [Comment("繳款類別，FK → ar_sys_payment_type")]
        public string payment_type { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("繳款事項，FK → ar_sys_payment_item.payment_subject")]
        public string payment_subject { get; set; }

        [StringLength(10)]
        [Comment("繳款對象：員工/廠商")]
        public string category { get; set; }

        [StringLength(20)]
        [Comment("客戶代碼")]
        public string customer_code { get; set; }

        [StringLength(20)]
        [Comment("申請部門")]
        public string applicant_dept { get; set; }

        [StringLength(50)]
        [Comment("申請人姓名")]
        public string applicant_name { get; set; }

        [StringLength(20)]
        [Comment("手機條碼（TW）")]
        public string mobile_barcode { get; set; }

        [StringLength(5)]
        [Comment("捐贈發票（TW）N/Y")]
        public string donate_invoice { get; set; }

        [StringLength(5)]
        [Comment("是否列印發票（TW）N/Y")]
        public string print_invoice { get; set; }

        [StringLength(10)]
        [Comment("愛心碼（TW），勾選是時放入設定的 charity_id")]
        public string charity_id { get; set; }

        [Column(TypeName = "numeric(15, 2)")]
        [Comment("繳款總金額")]
        public decimal? total_amount { get; set; }

        [Required]
        [StringLength(50)]
        [Comment("狀態：FormStatus Description（temporary／pending_approval／approved／rejected…）")]
        public string status { get; set; }

        [StringLength(20)]
        [Comment("繳款狀態：Unpaid／Paid／IncorrectAmount")]
        public string check_status { get; set; }
    }
}
