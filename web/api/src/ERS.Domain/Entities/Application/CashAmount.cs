using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("cash_amount")]
    [Index(nameof(rno), Name = "rno_idx")]
    public class CashAmount : BaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }
        [StringLength(20)]
        public string formcode { get; set; }
        [StringLength(20)]
        public string rno { get; set; }
        [StringLength(20)]
        [Comment("幣別")]
        public string currency { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        [Comment("請款總計")]
        public decimal amount { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        [Comment("稅損")]
        public decimal tax_loss { get; set; }
        [StringLength(1)]
        public string actpay { get; set; } = "N";
        [Column(TypeName = "decimal(18, 2)")]
        [Comment("實際總計")]
        public decimal actamt { get; set; }

        [StringLength(20)]
        [Comment("外幣幣別")]
        public string forex { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Comment("外幣申請金額總計")]
        public decimal forexamount { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Comment("外幣實際金額總計")]
        public decimal forexactamt { get; set; }

        public void SetAmount(CashAmount data)
        {
            this.company = data.company;
            this.currency = data.currency;
            this.amount = data.amount;
            this.actamt = data.actamt;
            this.forex = data.forex;
            this.forexamount = data.forexamount;
            this.forexactamt = data.forexactamt;
        }
        public void SetRno(string rno)
        {
            this.rno = rno;
            this.actpay = "N";
        }
        public void SetPayState(string status) => this.actpay = status;
        public void SetFormCode(string formcode) => this.formcode = formcode;
    }
}

