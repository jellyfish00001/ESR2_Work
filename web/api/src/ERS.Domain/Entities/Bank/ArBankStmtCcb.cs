using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities.Bank
{
    [Table("ar_bank_stmt_ccb")]
    [Index(nameof(rno))]
    [Index(nameof(status))]
    [Index(nameof(txnTime))]
    [Index(nameof(detailNo))]
    public class ArBankStmtCcb : BaseEntity
    {
        /// <summary>
        /// 交易時間
        /// </summary>
        [Column("txn_time")]
        [Comment("交易時間")]
        public DateTime? txnTime { get; set; }

        /// <summary>
        /// 借方發生額(支取)
        /// </summary>
        [Column("debit_amount", TypeName = "numeric(15,2)")]
        [Comment("借方發生額(支取)")]
        public decimal? debitAmount { get; set; }

        /// <summary>
        /// 貸方發生額(收入)
        /// </summary>
        [Column("credit_amount", TypeName = "numeric(15,2)")]
        [Comment("貸方發生額(收入)")]
        public decimal? creditAmount { get; set; }

        /// <summary>
        /// 餘額
        /// </summary>
        [Column("balance", TypeName = "numeric(15,2)")]
        [Comment("餘額")]
        public decimal? balance { get; set; }

        /// <summary>
        /// 幣種
        /// </summary>
        [StringLength(10)]
        [Column("currency")]
        [Comment("幣種")]
        public string currency { get; set; }

        /// <summary>
        /// 對方戶名
        /// </summary>
        [StringLength(100)]
        [Column("counter_name")]
        [Comment("對方戶名")]
        public string counterName { get; set; }

        /// <summary>
        /// 對方帳號
        /// </summary>
        [StringLength(30)]
        [Column("counter_account")]
        [Comment("對方帳號")]
        public string counterAccount { get; set; }

        /// <summary>
        /// 對方開戶機構
        /// </summary>
        [StringLength(100)]
        [Column("counter_bank")]
        [Comment("對方開戶機構")]
        public string counterBank { get; set; }

        /// <summary>
        /// 記賬日期
        /// </summary>
        [Column("post_date")]
        [Comment("記賬日期")]
        public DateTime? postDate { get; set; }

        /// <summary>
        /// 摘要
        /// </summary>
        [StringLength(100)]
        [Column("summary")]
        [Comment("摘要")]
        public string summary { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        [StringLength(200)]
        [Column("remark")]
        [Comment("備註")]
        public string remark { get; set; }

        /// <summary>
        /// 明細編號-交易流水號
        /// </summary>
        [Required]
        [StringLength(50)]
        [Column("detail_no")]
        [Comment("明細編號-交易流水號")]
        public string detailNo { get; set; }

        /// <summary>
        /// 企業流水號
        /// </summary>
        [StringLength(50)]
        [Column("corp_seq_no")]
        [Comment("企業流水號")]
        public string corpSeqNo { get; set; }

        /// <summary>
        /// 憑證種類
        /// </summary>
        [StringLength(20)]
        [Column("voucher_type")]
        [Comment("憑證種類")]
        public string voucherType { get; set; }

        /// <summary>
        /// 憑證號
        /// </summary>
        [StringLength(30)]
        [Column("voucher_no")]
        [Comment("憑證號")]
        public string voucherNo { get; set; }

        /// <summary>
        /// 交易介質編號
        /// </summary>
        [StringLength(30)]
        [Column("medium_no")]
        [Comment("交易介質編號")]
        public string mediumNo { get; set; }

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
    }
}
