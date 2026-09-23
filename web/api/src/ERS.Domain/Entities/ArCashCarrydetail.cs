using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款入賬明細（ar_cash_carrydetail）
    /// </summary>
    [Table("ar_cash_carrydetail")]
    [Index(nameof(CarryNo), Name = "ar_cash_carrydetail_carryno_idx")]
    public class ArCashCarrydetail : BaseEntity, ICloneable
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        public object Clone()
        {
            return MemberwiseClone();
        }

        [Required]
        [StringLength(20)]
        [Column("carryno")]
        [Comment("入賬編號")]
        public string CarryNo { get; set; }

        [Required]
        [Column("cashcarryheadid")]
        [Comment("入賬頭ID")]
        public Guid CashCarryHeadId { get; set; }

        [Required]
        [Column("carritem")]
        [Comment("入賬項目")]
        public int CarryItem { get; set; }

        [Required]
        [Column("seq")]
        [Comment("序號")]
        public int Seq { get; set; }

        [Required]
        [Column("item")]
        [Comment("項目序號")]
        public int Item { get; set; }

        [Required]
        [StringLength(20)]
        [Column("rno")]
        [Comment("關聯繳款單號")]
        public string Rno { get; set; }

        [Column("docdate")]
        [Comment("憑證日期")]
        public DateTime? DocDate { get; set; }

        [Column("postdate")]
        [Comment("過賬日期")]
        public DateTime? PostDate { get; set; }

        [Required]
        [StringLength(20)]
        [Column("company_sap")]
        [Comment("SAP公司代碼")]
        public string CompanySap { get; set; }

        [Required]
        [StringLength(20)]
        [Column("basecurr")]
        [Comment("基準幣別")]
        public string BaseCurr { get; set; }

        [Required]
        [Column("rate", TypeName = "numeric(10, 5)")]
        [Comment("匯率")]
        public decimal Rate { get; set; }

        [StringLength(50)]
        [Column("ref")]
        [Comment("參考號")]
        public string Ref { get; set; }

        [Required]
        [StringLength(20)]
        [Column("ref1")]
        [Comment("參考1")]
        public string Ref1 { get; set; }

        [StringLength(50)]
        [Column("ref2")]
        [Comment("參考2")]
        public string Ref2 { get; set; }

        [StringLength(50)]
        [Column("ref3")]
        [Comment("參考3")]
        public string Ref3 { get; set; }

        [StringLength(20)]
        [Column("dochead")]
        [Comment("憑證抬頭")]
        public string DocHead { get; set; }

        [Required]
        [StringLength(20)]
        [Column("doctyp")]
        [Comment("憑證類型")]
        public string DocTyp { get; set; }

        [Required]
        [StringLength(20)]
        [Column("postkey")]
        [Comment("過賬碼")]
        public string PostKey { get; set; }

        [StringLength(20)]
        [Column("acctcode")]
        [Comment("會計科目代碼")]
        public string AcctCode { get; set; }

        [StringLength(20)]
        [Column("specgl")]
        [Comment("特別總賬標識")]
        public string SpecGl { get; set; }

        [Required]
        [Column("actamt1", TypeName = "numeric(18, 2)")]
        [Comment("本幣金額")]
        public decimal Actamt1 { get; set; }

        [Required]
        [Column("actamt2", TypeName = "numeric(18, 2)")]
        [Comment("外幣金額")]
        public decimal Actamt2 { get; set; }

        [Column("taxamt1", TypeName = "numeric(18, 2)")]
        [Comment("本幣稅額")]
        public decimal? TaxAmt1 { get; set; }

        [Column("taxamt2", TypeName = "numeric(18, 2)")]
        [Comment("外幣稅額")]
        public decimal? TaxAmt2 { get; set; }

        [StringLength(20)]
        [Column("wtaxtyp")]
        [Comment("預扣稅類型")]
        public string WTaxTyp { get; set; }

        [StringLength(20)]
        [Column("wtaxcode")]
        [Comment("預扣稅代碼")]
        public string WTaxCode { get; set; }

        [Column("wtaxamt1", TypeName = "numeric(18, 2)")]
        [Comment("本幣預扣稅額")]
        public decimal? WTaxAmt1 { get; set; }

        [Column("wtaxamt2", TypeName = "numeric(18, 2)")]
        [Comment("外幣預扣稅額")]
        public decimal? WTaxAmt2 { get; set; }

        [StringLength(20)]
        [Column("payterm")]
        [Comment("付款條件")]
        public string PayTerm { get; set; }

        [StringLength(20)]
        [Column("paytyp")]
        [Comment("付款方式")]
        public string PayTyp { get; set; }

        [Column("baslindate")]
        [Comment("基準日期")]
        public DateTime? BasLinDate { get; set; }

        [StringLength(20)]
        [Column("txtcode")]
        [Comment("文本代碼")]
        public string TxtCode { get; set; }

        [Required]
        [StringLength(500)]
        [Column("linetext")]
        [Comment("行文本")]
        public string LineText { get; set; }

        [StringLength(20)]
        [Column("costcenter")]
        [Comment("成本中心")]
        public string CostCenter { get; set; }

        [StringLength(20)]
        [Column("order")]
        [Comment("訂單號")]
        public string OrderNo { get; set; }

        [StringLength(20)]
        [Column("proficenter1")]
        [Comment("利潤中心1")]
        public string ProfiCenter1 { get; set; }

        [StringLength(20)]
        [Column("proficenter2")]
        [Comment("利潤中心2")]
        public string ProfiCenter2 { get; set; }

        [StringLength(20)]
        [Column("plant")]
        [Comment("工廠")]
        public string Plant { get; set; }

        [StringLength(20)]
        [Column("busityp")]
        [Comment("業務類型")]
        public string BusiTyp { get; set; }

        [StringLength(20)]
        [Column("mtrldiv")]
        [Comment("物料部門")]
        public string MtrlDiv { get; set; }

        [StringLength(20)]
        [Column("salsdiv")]
        [Comment("銷售部門")]
        public string SalsDiv { get; set; }

        [StringLength(20)]
        [Column("custercode")]
        [Comment("客戶代碼")]
        public string CusterCode { get; set; }

        [StringLength(20)]
        [Column("ecuster")]
        [Comment("終端客戶")]
        public string ECuster { get; set; }

        [StringLength(20)]
        [Column("tradingpartner")]
        [Comment("貿易夥伴")]
        public string TradingPartner { get; set; }

        [StringLength(50)]
        [Column("asinmnt")]
        [Comment("資產分配")]
        public string Asinmnt { get; set; }

        [StringLength(10)]
        [Column("formcode")]
        [Comment("表單代碼")]
        public string FormCode { get; set; }

        [Required]
        [Column("pstitem")]
        [Comment("過賬項目")]
        public int PstItem { get; set; }

        [StringLength(1)]
        [Column("stat")]
        [Comment("狀態")]
        public string Stat { get; set; }

        [StringLength(20)]
        [Column("excelline")]
        [Comment("Excel行號")]
        public string ExcelLine { get; set; }

        [StringLength(20)]
        [Column("acctant")]
        [Comment("會計人員")]
        public string Acctant { get; set; }

        [StringLength(50)]
        [Column("bank")]
        [Comment("銀行")]
        public string Bank { get; set; }

        [StringLength(50)]
        [Column("unifycode")]
        [Comment("統一編號")]
        public string UnifyCode { get; set; }

        [StringLength(50)]
        [Column("certificate")]
        [Comment("憑證號")]
        public string Certificate { get; set; }

        [Column("docno")]
        [Comment("憑證編號")]
        public string DocNo { get; set; }

        [StringLength(500)]
        [Column("sapmessage")]
        [Comment("SAP消息")]
        public string SapMessage { get; set; }

        [StringLength(200)]
        [Column("history_update")]
        [Comment("歷史更新")]
        public string HistoryUpdate { get; set; }
    }
}
