using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("bd_busline")]
    public class BDBusLine : BaseEntity
    {
        [StringLength(36)]
        [Comment("路線id")]
        [Column("buslineid")]
        public string? BuslineId { get; set; }

        [StringLength(1)]
        [Comment("目的類型-上班:N;下班:F;加班:O;公文傳遞:D;接駁:R")]
        [Column("type")]
        public string? type { get; set; }

        [StringLength(10)]
        [Comment("路線代號")]
        [Column("lineid")]
        public string? LineId { get; set; }

        [StringLength(20)]
        [Comment("路線名稱")]
        [Column("linename")]
        public string? LineName { get; set; }

        [StringLength(50)]
        [Comment("排序")]
        [Column("orderseq")]
        public string? OrderSeq { get; set; }

        [Comment("路線鏈接")]
        [Column("routelink")]
        public string? RouteLink { get; set; }

        [Comment("是否被刪除")]
        [Column("deleted")]
        public string? Deleted { get; set; }        
    }
}