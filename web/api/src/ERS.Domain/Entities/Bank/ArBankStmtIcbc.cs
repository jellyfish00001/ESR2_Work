using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities.Bank
{
    [Table("ar_bank_stmt_icbc")]
    [Index(nameof(ourAccount))]
    [Index(nameof(rno))]
    [Index(nameof(status))]
    [Index(nameof(txnTime))]
    public class ArBankStmtIcbc : BaseEntity
    {
        /// <summary>
        /// 憑證號
        /// </summary>
        [StringLength(30)]
        [Column("voucher_no")]
        [Comment("憑證號")]
        public string voucherNo { get; set; }

        /// <summary>
        /// 本方帳號
        /// </summary>
        [Required]
        [StringLength(30)]
        [Column("our_account")]
        [Comment("本方帳號")]
        public string ourAccount { get; set; }

        /// <summary>
        /// 對方帳號
        /// </summary>
        [StringLength(30)]
        [Column("counter_account")]
        [Comment("對方帳號")]
        public string counterAccount { get; set; }

        /// <summary>
        /// 交易時間
        /// </summary>
        [Required]
        [Column("txn_time")]
        [Comment("交易時間")]
        public DateTime? txnTime { get; set; }

        /// <summary>
        /// 借貸標誌
        /// </summary>
        [StringLength(4)]
        [Column("dc_flag")]
        [Comment("借貸標誌")]
        public string dcFlag { get; set; }

        /// <summary>
        /// 借方發生額
        /// </summary>
        [Column("debit_amount", TypeName = "numeric(15,2)")]
        [Comment("借方發生額")]
        public decimal? debitAmount { get; set; }

        /// <summary>
        /// 貸方發生額
        /// </summary>
        [Column("credit_amount", TypeName = "numeric(15,2)")]
        [Comment("貸方發生額")]
        public decimal? creditAmount { get; set; }

        /// <summary>
        /// 對方行號
        /// </summary>
        [StringLength(20)]
        [Column("counter_bank_no")]
        [Comment("對方行號")]
        public string counterBankNo { get; set; }

        /// <summary>
        /// 摘要
        /// </summary>
        [StringLength(200)]
        [Column("summary")]
        [Comment("摘要")]
        public string summary { get; set; }

        /// <summary>
        /// 用途
        /// </summary>
        [StringLength(100)]
        [Column("purpose")]
        [Comment("用途")]
        public string purpose { get; set; }

        /// <summary>
        /// 對方單位名稱
        /// </summary>
        [StringLength(100)]
        [Column("counter_name")]
        [Comment("對方單位名稱")]
        public string counterName { get; set; }

        /// <summary>
        /// 餘額
        /// </summary>
        [Required]
        [Column("balance", TypeName = "numeric(15,2)")]
        [Comment("餘額")]
        public decimal? balance { get; set; }

        /// <summary>
        /// 個性化訊息
        /// </summary>
        [Column("extra_info", TypeName = "text")]
        [Comment("個性化訊息")]
        public string extraInfo { get; set; }

        /// <summary>
        /// 單號
        /// </summary>
        [StringLength(30)]
        [Column("rno")]
        [Comment("單號")]
        public string rno { get; set; }

        /// <summary>
        /// 狀態
        /// </summary>
        [Required]
        [StringLength(20)]
        [Column("status")]
        [Comment("狀態")]
        public string status { get; set; }

        /// <summary>
        /// 幣種
        /// </summary>
        [StringLength(10)]
        [Column("currency")]
        [Comment("幣種")]
        public string currency { get; set; }
    }
}
