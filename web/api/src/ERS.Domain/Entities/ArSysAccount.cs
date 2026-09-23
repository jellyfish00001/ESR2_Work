using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("ar_sys_account")]
    [Index(nameof(acctcode), Name = "ar_acctcode_idx")]
    public class ArSysAccount : BaseEntity
    {
        [Required]
        [StringLength(50)]
        [Comment("會計科目代碼")]
        public string acctcode { get; set; }

        [Required]
        [StringLength(50)]
        [Comment("會計科目名稱")]
        public string acctname { get; set; }

        [Required]
        [Comment("排序")]
        public int seq { get; set; }

        [StringLength(1)]
        [Comment("狀態")]
        public string stat { get; set; }

        [Required]
        [StringLength(20)]
        [Comment("公司別")]
        public string company { get; set; }
    }
}
