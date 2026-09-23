using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款類別（ar_sys_payment_type）
    /// </summary>
    [Table("ar_sys_payment_type")]
    [Index(nameof(payment_type_code), Name = "ar_sys_payment_type_idx_code")]
    public class ArSysPaymentType : SuperBaseEntity
    {
        [Required]
        [StringLength(10)]
        [Comment("繳款類別代碼")]
        public string payment_type_code { get; set; }

        [Required]
        [StringLength(300)]
        [Comment("繳款類別名稱-簡體中文")]
        public string payment_type_name_zhcn { get; set; }

        [Required]
        [StringLength(300)]
        [Comment("繳款類別名稱-繁體中文")]
        public string payment_type_name_zhtw { get; set; }

        [Required]
        [StringLength(300)]
        [Comment("繳款類別名稱-英語")]
        public string payment_type_name_en { get; set; }

        [StringLength(300)]
        [Comment("繳款類別名稱-越南語")]
        public string payment_type_name_vn { get; set; }

        [StringLength(300)]
        [Comment("繳款類別名稱-西班牙語")]
        public string payment_type_name_es { get; set; }

        [StringLength(300)]
        [Comment("繳款類別名稱-捷克語")]
        public string payment_type_name_cz { get; set; }

        [StringLength(300)]
        [Comment("繳款類別描述")]
        public string payment_type_description { get; set; }
    }
}
