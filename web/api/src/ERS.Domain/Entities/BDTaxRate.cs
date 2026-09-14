using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("bd_taxrate")]
    public class BDTaxRate : BaseEntity
    {
        /// <summary>
        /// 税率
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? taxrate { get; set; }
        /// <summary>
        /// sap代码
        /// </summary>
        public string sapcode { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 稅率類別
        /// </summary>
        [Comment("普票N / 專票F 使用稅別差異")]
        public string taxtype { get; set; }
    }
}