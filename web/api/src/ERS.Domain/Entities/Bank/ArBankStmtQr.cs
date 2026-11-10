using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities.Bank
{
    [Table("ar_bank_stmt_qr")]
    [Index(nameof(stmtDate))]
    [Index(nameof(rno))]
    [Index(nameof(status))]
    [Index(nameof(terminalId))]
    public class ArBankStmtQr : BaseEntity
    {
        /// <summary>
        /// 對賬單日期
        /// </summary>
        [Required]
        [Column("stmt_date")]
        [Comment("對賬單日期")]
        public DateTime? stmtDate { get; set; }

        /// <summary>
        /// 交易時間
        /// </summary>
        [Column("txn_time")]
        [Comment("交易時間")]
        public DateTime? txnTime { get; set; }

        /// <summary>
        /// 終端編號
        /// </summary>
        [StringLength(30)]
        [Column("terminal_id")]
        [Comment("終端編號")]
        public string terminalId { get; set; }

        /// <summary>
        /// 工行訂單號（個人支付編碼）
        /// </summary>
        [Required]
        [StringLength(50)]
        [Column("icbc_order_no")]
        [Comment("工行訂單號／個人支付編碼")]
        public string icbcOrderNo { get; set; }

        /// <summary>
        /// 第三方訂單號
        /// </summary>
        [StringLength(50)]
        [Column("third_party_order_no")]
        [Comment("第三方訂單號")]
        public string thirdPartyOrderNo { get; set; }

        /// <summary>
        /// 商戶訂單號
        /// </summary>
        [StringLength(50)]
        [Column("merchant_order_no")]
        [Comment("商戶訂單號")]
        public string merchantOrderNo { get; set; }

        /// <summary>
        /// 交易類型
        /// </summary>
        [StringLength(20)]
        [Column("txn_type")]
        [Comment("交易類型")]
        public string txnType { get; set; }

        /// <summary>
        /// 支付類型
        /// </summary>
        [StringLength(20)]
        [Column("pay_type")]
        [Comment("支付類型")]
        public string payType { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        [StringLength(30)]
        [Column("pay_method")]
        [Comment("支付方式")]
        public string payMethod { get; set; }

        /// <summary>
        /// 商戶附加訊息
        /// </summary>
        [StringLength(200)]
        [Column("merchant_extra")]
        [Comment("商戶附加訊息")]
        public string merchantExtra { get; set; }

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
        /// 卡號
        /// </summary>
        [StringLength(30)]
        [Column("card_no")]
        [Comment("卡號")]
        public string cardNo { get; set; }

        /// <summary>
        /// 商戶自定義數據包
        /// </summary>
        [StringLength(500)]
        [Column("merchant_custom_data")]
        [Comment("商戶自定義數據包")]
        public string merchantCustomData { get; set; }

        /// <summary>
        /// 訂單總金額
        /// </summary>
        [Column("total_amount", TypeName = "numeric(15,2)")]
        [Comment("訂單總金額")]
        public decimal? totalAmount { get; set; }

        /// <summary>
        /// 客戶實付金額
        /// </summary>
        [Column("paid_amount", TypeName = "numeric(15,2)")]
        [Comment("客戶實付金額")]
        public decimal? paidAmount { get; set; }

        /// <summary>
        /// 手續費金額
        /// </summary>
        [Column("fee_amount", TypeName = "numeric(15,2)")]
        [Comment("手續費金額")]
        public decimal? feeAmount { get; set; }

        /// <summary>
        /// 分期貼息手續費
        /// </summary>
        [Column("installment_fee", TypeName = "numeric(15,2)")]
        [Comment("分期貼息手續費")]
        public decimal? installmentFee { get; set; }

        /// <summary>
        /// 入賬金額
        /// </summary>
        [Column("credit_amount", TypeName = "numeric(15,2)")]
        [Comment("入賬金額")]
        public decimal? creditAmount { get; set; }

        /// <summary>
        /// 紅利收入
        /// </summary>
        [Column("bonus_income", TypeName = "numeric(15,2)")]
        [Comment("紅利收入")]
        public decimal? bonusIncome { get; set; }

        /// <summary>
        /// 紅利支出
        /// </summary>
        [Column("bonus_expense", TypeName = "numeric(15,2)")]
        [Comment("紅利支出")]
        public decimal? bonusExpense { get; set; }

        /// <summary>
        /// 代金券或立減優惠金額
        /// </summary>
        [Column("coupon_amount", TypeName = "numeric(15,2)")]
        [Comment("代金券或立減優惠金額")]
        public decimal? couponAmount { get; set; }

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
