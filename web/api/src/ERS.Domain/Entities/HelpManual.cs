using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("help_manual")]
    public class HelpManual : BaseEntity
    {
        [StringLength(200)]
        public override string company { get; set; }
        [StringLength(200)]
        public string name { get; set; }
        [StringLength(200)]
        public string path { get; set; }
        [StringLength(500)]
        public string url { get; set; }
        [StringLength(10)]
        [Comment("帮助文档类型")]
        public string module { get; set; }
    }
}
