using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("cash_carrydetail")]
    [Index(nameof(CarryNo), Name = "carryno_idx")]
    public class CashCarrydetail : BaseEntity, ICloneable
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [Required]
        [StringLength(20)]
        [Column("carryno")]
        [Comment("入賬清單流水號")]
        public string CarryNo { get; set; }

        [Required]
        [Column("carritem")]
        [Comment("關聯cash_detail seq")]
        public int CarryItem { get; set; }

        [Column("cashcarryheadid")]
        [Comment("傳票 Header ID")]
        public Guid CashCarryHeadID { get; set; }

        [Required]
        [Column("seq")]
        [Comment("序號")]
        public int seq { get; set; }

        [Required]
        [Column("item")]
        [Comment("KR：carryhead下seq的排序, SA: rno下面所有sa排序")]
        public int item { get; set; }

        [Column("docdate")]
        [Comment("費用發生日期")]
        public DateTime? docdate { get; set; }

        [Column("postdate")]
        [Comment("入帳日期")]
        public DateTime? postdate { get; set; }

        [Required]
        [StringLength(20)]
        [Column("company_sap")]
        [Comment("SAP公司代碼")]
        public string companysap { get; set; }

        [Required]
        [StringLength(20)]
        [Column("basecurr")]
        [Comment("本位幣別")]
        public string basecurr { get; set; }

        [Column("rate", TypeName = "decimal(10, 5)")]
        [Comment("匯率,默認為1")]
        public decimal rate { get; set; } = 1;

        [StringLength(50)]
        [Column("ref")]
        [Comment("關聯單號")]
        public string @ref { get; set; }

        [StringLength(20)]
        [Column("dochead")]
        [Comment("Document Header Text")]
        public string DocHead { get; set; }

        [Required]
        [StringLength(20)]
        [Column("doctyp")]
        [Comment("Document Type, 默認為KR")]
        public string DocTyp { get; set; } = "KR";

        [Required]
        [StringLength(20)]
        [Column("postkey")]
        [Comment("Posting key, vendor貸方默認為31，洽談借方默認為40，貸方默認為50")]
        public string PostKey { get; set; }

        [StringLength(20)]
        [Column("acctcode")]
        [Comment("Acct. code (GL Acct), 默認vendor為Z800003")]
        public string AcctCode { get; set; }

        [StringLength(20)]
        [Column("specgl")]
        [Comment("Special G/L Indicator")]
        public string SpecGl { get; set; }

        [Column("actamt1", TypeName = "decimal(18, 2)")]
        [Comment("Actual pay amount,Amount In Document Currency (include tax amount), 實際支付金額")]
        public decimal Actamt1 { get; set; }

        [Column("actamt2", TypeName = "decimal(18, 2)")]
        [Comment("Amount In Local Currency (include tax amount), 實際支付金額")]
        public decimal Actamt2 { get; set; }

        [StringLength(20)]
        [Column("payterm")]
        [Comment("Payment Term")]
        public string PayTerm { get; set; }

        [StringLength(20)]
        [Column("paytyp")]
        [Comment("Pay type,Payment Method, 默認為T")]
        public string PayTyp { get; set; } = "T";

        [Column("baslindate")]
        [Comment("Base line date, 入帳日期")]
        public DateTime? BasLinDate { get; set; }

        [StringLength(20)]
        [Column("txtcode")]
        [Comment("Tax code")]
        public string TxtCode { get; set; }

        [Column("taxamt1", TypeName = "decimal(18, 2)")]
        [Comment("Tax Base Amount")]
        public decimal? TaxAmt1 { get; set; }

        [Column("taxamt2", TypeName = "decimal(18, 2)")]
        [Comment("LC Tax Base Amount")]
        public decimal? TaxAmt2 { get; set; }

        [StringLength(20)]
        [Column("wtaxtyp")]
        [Comment("Withholding tax type")]
        public string WTaxTyp { get; set; }

        [StringLength(20)]
        [Column("wtaxcode")]
        [Comment("Withholding tax code")]
        public string WTaxCode { get; set; }

        [Column("wtaxamt1", TypeName = "decimal(18, 2)")]
        [Comment("Withholding tax base amount")]
        public decimal? WTaxAmt1 { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Comment("Withholding tax amount")]
        public decimal? wtaxamt2 { get; set; }

        [StringLength(20)]
        [Comment("Cost center, ZS+掛賬部門")]
        public string costcenter { get; set; }

        [StringLength(20)]
        [Comment("Order")]
        public string order { get; set; }
        [Required]
        [StringLength(500)]
        [Comment("Line Text, 摘要")]
        public string linetext { get; set; }
        [StringLength(50)]
        [Comment("Assignment number")]
        public string asinmnt { get; set; }
        [StringLength(20)]
        [Comment("Profit Center")]
        public string proficenter1 { get; set; }
        [StringLength(20)]
        [Comment("Partner Profit Center")]
        public string proficenter2 { get; set; }
        [StringLength(20)]
        [Comment("Customer Code (ie. Bill-to Party)")]
        public string custercode { get; set; }
        [StringLength(20)]
        public string plant { get; set; }
        [StringLength(20)]
        [Comment("Business Type")]
        public string busityp { get; set; }
        [StringLength(20)]
        [Comment("End customer")]
        public string ecuster { get; set; }
        [StringLength(20)]
        [Comment("Material Division")]
        public string mtrldiv { get; set; }
        [StringLength(20)]
        [Comment("Sales Division")]
        public string salsdiv { get; set; }
        [StringLength(20)]
        [Required]
        [Comment("Reference 1, 收款人工號")]
        public string ref1 { get; set; }
        [StringLength(50)]
        [Comment("Reference 2")]
        public string ref2 { get; set; }
        [StringLength(50)]
        public string ref3 { get; set; }
        [StringLength(10)]
        [Comment("Form code")]
        public string formcode { get; set; }
        [StringLength(20)]
        [Required]
        public string rno { get; set; }
        public int pstitem { get; set; }
        [StringLength(1)]
        [Comment("Status; Y: available, N: Not available")]
        public string stat { get; set; } = "Y";

        [StringLength(20)]
        [Comment("Excel Line Item No")]
        public string excelline { get; set; }
        [StringLength(20)]
        [Comment("Trading Partner (at header level)")]
        public string tradingpartner { get; set; }
        [StringLength(20)]
        [Comment("Accountant")]
        public string acctant { get; set; }
        [StringLength(50)]
        [Comment("Bank name")]
        public string bank { get; set; }
        [StringLength(50)]
        [Comment("UnifyCode")]
        public string unifycode { get; set; }
        [StringLength(50)]
        [Comment("certificate")]
        public string certificate { get; set; }
        public object Clone()
        {
            return this.MemberwiseClone();
        }
        public string docno { get; set; }
        [StringLength(500)]
        [Comment("SAP入帳對接回傳錯誤訊息")]
        public string sapmessage { get; set; }

        [StringLength(200)]
        [Comment("更改紀錄 ['OLD'/'NEW' '更改過欄位']")]
        public string historyUpdate { get; set; }
    }
}
