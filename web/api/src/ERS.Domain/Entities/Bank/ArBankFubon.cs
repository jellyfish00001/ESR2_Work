using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities.Bank
{
    /// <summary>
    /// 富邦 FTP 明細（ar_bank_fubon）
    /// </summary>
    [Table("ar_bank_fubon")]
    [Index(nameof(bank_account))]
    [Index(nameof(txn_time))]
    public class ArBankFubon : SuperBaseEntity
    {
        [Required]
        [StringLength(256)]
        [Comment("字串內容")]
        public string line_content { get; set; }

        [Required]
        [Comment("交易時間")]
        public DateTime txn_time { get; set; }

        [Required]
        [StringLength(20)]
        [Comment("虛擬帳號")]
        public string bank_account { get; set; }

        [Required]
        [Column(TypeName = "numeric(13, 2)")]
        [Comment("入賬金額")]
        public decimal amount { get; set; }

        [Comment("對應 detail，比對成功後才會壓上，初始為 null")]
        public Guid? ar_payment_detail { get; set; }
    }
}
