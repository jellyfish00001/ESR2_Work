using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款單明細（ar_payment_detail）
    /// </summary>
    [Table("ar_payment_detail")]
    [Index(nameof(rno), nameof(line_no), Name = "ar_payment_detail_rno_line_idx")]
    public class ArPaymentDetail : SuperBaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [Required]
        [StringLength(15)]
        [Comment("繳款單號，FK → ar_payment_head.rno")]
        public string rno { get; set; }

        [Required]
        [StringLength(10)]
        [Comment("明細行號")]
        public string line_no { get; set; }

        [StringLength(300)]
        [Comment("項目說明")]
        public string item_desc { get; set; }

        [StringLength(20)]
        [Comment("收款部門")]
        public string payee_dept { get; set; }

        [Comment("對帳單id，對齊銀行對帳單 Table 的 Id")]
        public Guid? stmt_id { get; set; }

        [Column(TypeName = "numeric(15, 2)")]
        [Comment("繳款金額")]
        public decimal? amount { get; set; }

        [Column(TypeName = "numeric(15, 2)")]
        [Comment("稅額")]
        public decimal? tax_amount { get; set; }

        [StringLength(100)]
        [Comment("繳款人/廠商名稱")]
        public string payer_name { get; set; }

        [StringLength(50)]
        [Comment("預支金經辦人")]
        public string advance_agent { get; set; }

        [StringLength(200)]
        [Comment("預支事項")]
        public string advance_item { get; set; }

        [StringLength(15)]
        [Comment("預支單號")]
        public string advance_rno { get; set; }

        [StringLength(50)]
        [Comment("社保辦理人")]
        public string social_agent { get; set; }

        [StringLength(20)]
        [Comment("社保辦理人部門")]
        public string social_agent_dept { get; set; }

        [StringLength(100)]
        [Comment("廠商名稱")]
        public string vendor_name { get; set; }

        [StringLength(50)]
        [Comment("理賠人")]
        public string claim_person { get; set; }

        [StringLength(20)]
        [Comment("理賠人部門")]
        public string claim_person_dept { get; set; }

        [StringLength(20)]
        [Comment("培訓費掛賬部門")]
        public string training_dept { get; set; }

        [StringLength(50)]
        [Comment("料號")]
        public string material_no { get; set; }

        [StringLength(15)]
        [Comment("報廢單號")]
        public string scrap_rno { get; set; }

        [StringLength(100)]
        [Comment("政府單位")]
        public string gov_unit { get; set; }

        [StringLength(200)]
        [Comment("補助事項")]
        public string subsidy_item { get; set; }

        [StringLength(15)]
        [Comment("訂單編號")]
        public string order_no { get; set; }

        [StringLength(200)]
        [Comment("產品名稱")]
        public string product_name { get; set; }

        [StringLength(6)]
        [Comment("薪資歸屬年月，繳款類別=薪資繳回以 SA 分錄入帳")]
        public string payroll_month { get; set; }

        [StringLength(5)]
        [Comment("開立收據")]
        public string issue_receipt { get; set; }

        [Comment("繳款日期")]
        public DateTime? payment_date { get; set; }

        [StringLength(20)]
        [Comment("繳款狀態：Unpaid／Even／Overpaid／Shortfall")]
        public string check_status { get; set; }

        [Required]
        [StringLength(10)]
        [Comment("幣別")]
        public string currency { get; set; }

        [StringLength(100)]
        [Comment("銀行名稱")]
        public string bank_name { get; set; }

        [StringLength(170)]
        [Comment("虛擬帳號/收款帳號")]
        public string bank_account { get; set; }

        [StringLength(20)]
        [Comment("專案代碼")]
        public string project_code { get; set; }

        [StringLength(500)]
        [Comment("備註說明")]
        public string description { get; set; }
    }
}
