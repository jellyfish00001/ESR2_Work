using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 愛心捐贈碼（ar_sys_charity）
    /// </summary>
    [Table("ar_sys_charity")]
    [Index(nameof(charity_id), Name = "ar_sys_charity_idx_charity_id")]
    public class ArSysCharity : SuperBaseEntity
    {
        [Required]
        [StringLength(7)]
        [Comment("愛心捐贈碼ID")]
        public string charity_id { get; set; }

        [Comment("生效日期")]
        public DateTime? effdt { get; set; }

        [Required]
        [StringLength(1)]
        [Comment("狀態 A=有效 / I=無效")]
        public string status { get; set; }

        [Required]
        [StringLength(30)]
        [Comment("慈善機構名稱")]
        public string descr { get; set; }
    }
}
