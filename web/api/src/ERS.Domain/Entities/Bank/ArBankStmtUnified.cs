using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities.Bank
{
    [Table("ar_bank_stmt_unified")]
    [Index(nameof(ourAccount))]
    [Index(nameof(rno))]
    [Index(nameof(status))]
    [Index(nameof(txnTime))]
    public class ArBankStmtUnified : BaseEntity
    {
        /// <summary>
        /// 交易時間
        /// </summary>
        [Required]
        [Column("txn_time")]
        [Comment("交易時間")]
        public DateTime? txnTime { get; set; }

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
        /// 繳款姓名/廠商
        /// </summary>
        [StringLength(100)]
        [Column("payer_name")]
        [Comment("繳款姓名/廠商")]
        public string payerName { get; set; }

        /// <summary>
        /// 支付類型
        /// </summary>
        [Required]
        [StringLength(20)]
        [Column("pay_type")]
        [Comment("支付類型")]
        public string payType { get; set; }

        /// <summary>
        /// 付款銀行
        /// </summary>
        [StringLength(50)]
        [Column("payer_bank")]
        [Comment("付款銀行")]
        public string payerBank { get; set; }

        /// <summary>
        /// 借貸記標誌
        /// </summary>
        [StringLength(4)]
        [Column("dc_flag")]
        [Comment("借貸記標誌")]
        public string dcFlag { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        [StringLength(10)]
        [Column("currency")]
        [Comment("幣別")]
        public string currency { get; set; }

        /// <summary>
        /// 入賬金額
        /// </summary>
        [Required]
        [Column("amount", TypeName = "numeric(15,2)")]
        [Comment("入賬金額")]
        public decimal? amount { get; set; }

        /// <summary>
        /// 摘要
        /// </summary>
        [StringLength(200)]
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
