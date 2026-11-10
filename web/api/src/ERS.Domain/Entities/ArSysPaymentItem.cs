using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款事項（ar_sys_payment_item）
    /// </summary>
    [Table("ar_sys_payment_item")]
    [Index(nameof(company), nameof(payment_type_code), nameof(payment_subject), Name = "ar_sys_payment_item_idx_uk")]
    public class ArSysPaymentItem : BaseEntity
    {
        [Required]
        [StringLength(10)]
        [Comment("繳款類別代碼")]
        public string payment_type_code { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("繳款事項")]
        public string payment_subject { get; set; }

        [Required]
        [StringLength(3)]
        [Comment("維護事項客製模組：繳款事項在繳款單套用哪種額外的輸入項")]
        public string payment_subject_module { get; set; }

        [StringLength(20)]
        [Comment("客戶代碼")]
        public string customer_code { get; set; }

        [StringLength(256)]
        [Comment("發票品名")]
        public string invoice_name { get; set; }

        [StringLength(50)]
        [Comment("會計科目")]
        public string gl_account { get; set; }

        [StringLength(50)]
        [Comment("稅金科目")]
        public string tax_gl_account { get; set; }

        [Column(TypeName = "numeric(15, 2)")]
        [Comment("稅率")]
        public decimal? tax_rate { get; set; }

        [StringLength(10)]
        [Comment("稅碼")]
        public string tax_code { get; set; }

        [StringLength(20)]
        [Comment("任務")]
        public string assignment { get; set; }

        [Required]
        [StringLength(500)]
        [Comment("財務1工號")]
        public string finance1_pic { get; set; }

        [StringLength(500)]
        [Comment("財務2工號")]
        public string finance2_pic { get; set; }

        [StringLength(500)]
        [Comment("承辦人工號")]
        public string person_in_charge { get; set; }

        [StringLength(200)]
        [Comment("備註（填單提示）")]
        public string comments { get; set; }

        [Required]
        [StringLength(1)]
        [Comment("是否生效")]
        public string isenable { get; set; }

        [StringLength(20)]
        [Comment("成本中心")]
        public string cost_center { get; set; }

        [StringLength(20)]
        [Comment("利潤中心")]
        public string profit_center { get; set; }

        [StringLength(200)]
        [Comment("SOP檔案 MinIO 存放路徑")]
        public string sop_path { get; set; }

        [StringLength(200)]
        [Comment("SOP檔案原始名稱")]
        public string sop_filename { get; set; }
    }
}
