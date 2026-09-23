
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("announcement")]
    [Index(nameof(Subject), Name = "announcement_idx_subject")]
    public class Announcement : BaseEntity
    {
        [Required]
        [StringLength(100)]
        [Comment("类型")]
        [Column("type")]
        public string Type { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("主题")]
        [Column("subject")]
        public string Subject { get; set; }

        [Required]
        [Comment("链接")]
        [Column("link")]
        public string Link { get; set; }
    }
}
