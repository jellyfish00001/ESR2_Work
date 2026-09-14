using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 繳款方式（ar_sys_payment_method）
    /// </summary>
    [Table("ar_sys_payment_method")]
    [Index(nameof(company), nameof(method_code), Name = "ar_sys_payment_method_idx_uk")]
    public class ArSysPaymentMethod : BaseEntity
    {
        [Required]
        [StringLength(10)]
        [Comment("繳款方式代碼，如 CASH/REMIT/QR")]
        public string method_code { get; set; }

        [Required]
        [StringLength(100)]
        [Comment("繳款方式名稱，如 現金/銀行匯款/二維碼支付")]
        public string method_name { get; set; }
    }
}
