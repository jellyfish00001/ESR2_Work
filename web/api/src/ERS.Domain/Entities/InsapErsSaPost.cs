using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("insap_ers_sa_post")]
    public class InsapErsSaPost : SuperBaseEntity
    {

        [Required]
        [StringLength(10)]
        [Comment("固定ERS")]
        public string zsource { get; set; }

        [Required]
        [StringLength(4)]
        [Comment("company_sap")]
        public string bukrs { get; set; }

        [Required]
        [StringLength(12)]
        [Comment("rno")]
        public string zzimpn { get; set; }

        [Required]
        [StringLength(2)]
        [Comment("zgroup默认1")]
        public decimal zgroup { get; set; }

        [StringLength(8)]
        [Comment("docdate：Document Date")]
        public string bldat { get; set; }

        [StringLength(8)]
        [Comment("postdate抛送时间")]
        public string budat { get; set; }

        [StringLength(2)]
        [Comment("doc Type")]
        public string blart { get; set; }

        [StringLength(5)]
        [Comment("basecurr货币")]
        public string waers { get; set; }

        [Column(TypeName = "decimal(9,5)")]
        [Comment("汇率")]
        public decimal? kursf { get; set; }

        [StringLength(16)]
        [Comment("Reference")]
        public string xblnr { get; set; }

        [StringLength(25)]
        [Comment("Document Header Text： Rno")]
        public string bktxt { get; set; }

        [Required]
        [Comment("Item No.")]
        public decimal buzei { get; set; }

        [StringLength(2)]
        [Comment("Posting Key")]
        public string bschl { get; set; }

        [StringLength(10)]
        [Comment("Account会计科目")]
        public string hkont { get; set; }

        [Column(TypeName = "decimal(23,2)")]
        [Comment("Document Amount")]
        public decimal? wrbtr { get; set; }

        [Column(TypeName = "decimal(23,2)")]
        [Comment("Local Amount")]
        public decimal? dmbtr { get; set; }

        [StringLength(10)]
        [Comment("Cost Center")]
        public string kostl { get; set; }

        [StringLength(10)]
        [Comment("Profit Center：proficenter1")]
        public string prctr { get; set; }

        [StringLength(18)]
        [Comment("Assignment")]
        public string zuonr { get; set; }

        [StringLength(2)]
        [Comment("Tax Code")]
        public string mwskz { get; set; }

        [StringLength(50)]
        [Comment("Item Text")]
        public string sgtxt { get; set; }

        [StringLength(12)]
        [Comment("Order Number")]
        public string aufnr { get; set; }

        [StringLength(10)]
        [Comment("Customer Code")]
        public string kunre { get; set; }

        [StringLength(4)]
        [Comment("Plant")]
        public string werks { get; set; }

        [StringLength(6)]
        [Comment("Bussiness Type")]
        public string ww010 { get; set; }

        [StringLength(12)]
        [Comment("参考1")]
        public string xref1 { get; set; }

        [StringLength(12)]
        [Comment("参考2")]
        public string xref2 { get; set; }

        [StringLength(20)]
        [Comment("参考3")]
        public string xref3 { get; set; }

        [StringLength(12)]
        [Comment("負責財務的工號")]
        public string zusrid { get; set; }

        [Required]
        [Comment("Detail的总数")]
        public decimal ztotal { get; set; }

        [StringLength(8)]
        [Comment("抛送日期")]
        public string zidat { get; set; }

        [StringLength(6)]
        [Comment("抛送时间")]
        public string zitim { get; set; }

        [StringLength(8)]
        [Comment("Return Date")]
        public string zrdat { get; set; }

        [StringLength(6)]
        [Comment("Return Time")]
        public string zrtim { get; set; }

        [StringLength(1)]
        [Comment("状态S/E")]
        public string zstat { get; set; }

        [StringLength(1)]
        public string zflag { get; set; }

        [StringLength(10)]
        [Comment("Document Number")]
        public string belnr { get; set; }

        [StringLength(220)]
        [Comment("消息")]
        public string zmesg { get; set; }

        [StringLength(1)]
        [Comment("该数据是否被处理过Y/N")]
        public string status { get; set; }

    }
}
