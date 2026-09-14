using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("cash_carryhead")]
    [Index(nameof(CarryNo), Name = "carryno_idx")]
    public class CashCarryhead : BaseEntity, ICloneable
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        [Required]
        [StringLength(20)]
        [Column("carryno")]
        [Comment("入賬清單流水號")]
        public string CarryNo { get; set; }

        [Required]
        [Column("seq")]
        [Comment("入帳傳票號")]
        public int Seq { get; set; }

        [Column("postdate")]
        [Comment("入賬時間")]
        public DateTime? PostDate { get; set; }

        [Column("acctant")]
        [Comment("入賬會計")]
        [StringLength(20)]
        public string Acctant { get; set; }

        [Required]
        [Column("company_code")]
        [Comment("公司代碼")]
        [StringLength(20)]
        public string CompanyCode { get; set; }

        [Column("bank")]
        [Comment("銀行別")]
        [StringLength(50)]
        public string Bank { get; set; }

        [Required]
        [Column("stat")]
        [StringLength(1)]
        [Comment("Status; Y: available, N: Not available")]
        public string Stat { get; set; }

        [Column("reference")]
        [Comment("關聯號碼")]
        [StringLength(50)]
        public string Reference { get; set; }

        [Column("doctyp")]
        [Comment("文件類型")]
        [StringLength(20)]
        public string Doctyp { get; set; }

        [Required]
        [Column("docdate")]
        [Comment("憑證時間")]
        public DateTime? DocDate { get; set; }

        [Column("basecurr")]
        [Comment("本位幣別")]
        [StringLength(20)]
        public string BaseCurr { get; set; }

        [Column("rate", TypeName = "numeric(10, 5)")]
        [Comment("匯率")]
        public decimal? Rate { get; set; }

        [Column("rno")]
        [Comment("報銷單號")]
        [StringLength(20)]
        public string Rno { get; set; }

        [Column("company_sap")]
        [Comment("SAP公司代碼")]
        [StringLength(20)]
        public string CompanySap { get; set; }

        [Column("post_status")]
        [Comment("入賬狀態")]
        [StringLength(20)]
        public string PostStatus { get; set; }

        [Column("doc_no")]
        [Comment("傳票號碼")]
        [StringLength(20)]
        public string DocNo { get; set; }

        [StringLength(24)]
        [Comment("每送一次到SAP產生一個唯一的號碼")]
        public string zmesgid { get; set; }

        [StringLength(20)]
        [Column("sysno")]
        [Comment("付款流水号")]
        public string SysNo { get; set; }

        [Column("reverse_doc_no")]
        [Comment("回转时备份上一次的傳票號碼")]
        [StringLength(20)]
        public string ReverseDocNo { get; set; }
    }
}

