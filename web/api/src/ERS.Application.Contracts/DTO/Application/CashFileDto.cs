using System;
using System.ComponentModel.DataAnnotations;
using ERS.DTO;
namespace ERS.DTO.Application
{
    public class CashFileDto
    {
        /// <summary>
        /// 單號
        /// </summary>
        /// <value></value>
        [StringLength(20)]
        public string rno { get; set; }
        [Required]
        public int seq { get; set; }
        [Required]
        public int item { get; set; }
        [StringLength(50)]
        public string category { get; set; }
        /// <summary>
        /// 檔案類型
        /// </summary>
        /// <value></value>
        [StringLength(20)]
        public string filetype { get; set; }
        /// <summary>
        /// 檔案路徑
        /// </summary>
        /// <value></value>
        [StringLength(200)]
        public string path { get; set; }
        /// <summary>
        /// 檔案名稱
        /// </summary>
        /// <value></value>
        [StringLength(200)]
        public string filename { get; set; }
        [StringLength(20)]
        public string formcode { get; set; }
        [StringLength(200)]
        public string tofn { get; set; }
        // F:附件  其他为发票
        [StringLength(1)]
        public string status { get; set; }
        [StringLength(1)]
        [Required]
        public string ishead { get; set; }
        public string key { get; set; }
        public string url { get; set; }
        /// <summary>
        /// 票夹发票id
        /// </summary>
        public Guid? invoiceid { get; set; }
        /// <summary>
        /// 發票號碼
        /// </summary>
        public string invoiceno { get; set; }
        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 核決部門（薪資請款拆分條件）
        /// </summary>
        [StringLength(20)]
        public string deptid { get; set; }
        public DateTime? cdate { get; set; }
        /// <summary>
        /// 薪資請款需款日期
        /// </summary>
        [IgnoreTimeZoneConvert]
        public DateTime? rdate { get; set; }

        /// <summary>
        /// ID
        /// </summary>
        public Guid? id { get; set; }

        /// <summary>
        /// 薪資請款附件是否拋 Way 2
        /// </summary>
        public bool isDeanWay { get; set; }

        /// <summary>
        /// 廠商報銷是否依照附件產出入帳明細
        /// </summary>
        public bool isForAccounting { get; set; }
    }
}
