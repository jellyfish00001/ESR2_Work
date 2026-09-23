using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款入賬主檔（ar_cash_carryhead）
    /// </summary>
    [Table("ar_cash_carryhead")]
    [Index(nameof(CarryNo), Name = "ar_cash_carryhead_carryno_idx", IsUnique = true)]
    public class ArCashCarryhead : BaseEntity, ICloneable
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

        [Column("postdate")]
        [Comment("入賬日期")]
        public DateTime? PostDate { get; set; }

        [Column("acctant")]
        [Comment("會計人員")]
        [StringLength(20)]
        public string Acctant { get; set; }

        [Required]
        [Column("company_code")]
        [Comment("公司代碼")]
        [StringLength(20)]
        public string CompanyCode { get; set; }

        [Column("bank")]
        [Comment("銀行")]
        [StringLength(50)]
        public string Bank { get; set; }

        [Required]
        [Column("stat")]
        [StringLength(1)]
        [Comment("狀態 Y=有效 / N=無效")]
        public string Stat { get; set; }

        [Column("basecurr")]
        [Comment("基準幣別")]
        [StringLength(20)]
        public string BaseCurr { get; set; }

        [Column("company_sap")]
        [Comment("SAP公司代碼")]
        [StringLength(20)]
        public string CompanySap { get; set; }

        [Column("docdate")]
        [Comment("憑證日期")]
        public DateTime? DocDate { get; set; }

        [Column("doctyp")]
        [Comment("憑證類型")]
        [StringLength(20)]
        public string Doctyp { get; set; }

        [Column("rate", TypeName = "numeric(10, 5)")]
        [Comment("匯率")]
        public decimal? Rate { get; set; }

        [Column("reference")]
        [Comment("參考號")]
        [StringLength(50)]
        public string Reference { get; set; }

        [Column("rno")]
        [Comment("關聯繳款單號")]
        [StringLength(20)]
        public string Rno { get; set; }

        [Column("doc_no")]
        [Comment("憑證編號")]
        [StringLength(20)]
        public string DocNo { get; set; }

        [Column("post_status")]
        [Comment("過賬狀態，參考 ERS 請款")]
        [StringLength(20)]
        public string PostStatus { get; set; }

        [Required]
        [Column("seq")]
        [Comment("序號")]
        public int Seq { get; set; }

        [StringLength(24)]
        [Column("zmesgid")]
        [Comment("SAP消息ID")]
        public string Zmesgid { get; set; }

        [Column("reverse_doc_no")]
        [Comment("沖銷憑證號")]
        [StringLength(20)]
        public string ReverseDocNo { get; set; }

        [StringLength(20)]
        [Column("sysno")]
        [Comment("系統編號")]
        public string SysNo { get; set; }
    }
}
