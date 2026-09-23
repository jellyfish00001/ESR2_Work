using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款單附件（ar_payment_file）
    /// </summary>
    [Table("ar_payment_file")]
    [Index(nameof(rno), Name = "ar_payment_file_rno_idx")]
    public class ArPaymentFile : BaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [Required]
        [StringLength(20)]
        [Comment("繳款單號，FK → ar_payment_head.rno")]
        public string rno { get; set; }

        [Required]
        [Comment("附件順序號")]
        public int seq { get; set; }

        [Required]
        [Comment("項目行序號")]
        public int item { get; set; }

        [StringLength(50)]
        [Comment("附件分類")]
        public string category { get; set; }

        [StringLength(100)]
        [Comment("文件類型，如 pdf/jpg/png")]
        public string filetype { get; set; }

        [StringLength(200)]
        [Comment("文件路徑")]
        public string path { get; set; }

        [StringLength(200)]
        [Comment("原始文件名")]
        public string filename { get; set; }

        [StringLength(200)]
        [Comment("轉換後文件名／存儲文件名")]
        public string tofn { get; set; }

        [StringLength(1)]
        [Comment("狀態 A=有效 / I=無效")]
        public string status { get; set; }

        [Required]
        [StringLength(1)]
        [Comment("是否 Head 附件 Y/N")]
        public string ishead { get; set; }

        public void SetRno(string rno) => this.rno = rno;

        public void SetOriginalFileName(string name) => tofn = name;

        public void SetFileType(string fileType) => filetype = fileType;

        public void SetSavePath(string path) => this.path = path;
    }
}
