
using SharpCifs.Dcerpc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ERS.Entities
{
    [Table("ar_bank_fubon")]
    public class ARBankFubon : BaseEntity
    {
        [Required]
        [StringLength(256)]
        [Column("file_name")]
        public string FileName { get; set; }

        [Required]
        [Column("txn_time")]
        public DateTime TxnTime { get; set; }

        [Required]
        [StringLength(20)]
        [Column("bank_account")]
        public string BankAccount { get; set; }

        [Required]
        [Column("amount")]
        public decimal Amount { get; set; }

        [StringLength(20)]
        [Column("ar_payment_detail")]
        public Uuid? ArPaymentDetail { get; set; }
    }
}