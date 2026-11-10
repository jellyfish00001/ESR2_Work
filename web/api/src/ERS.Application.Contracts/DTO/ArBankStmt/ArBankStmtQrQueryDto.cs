using System;
using System.ComponentModel.DataAnnotations;

namespace ERS.DTO.ArBankStmt
{
    public class ArBankStmtQrQueryDto
    {
        public Guid id { get; set; }
        [Required]
        public DateTime? stmtDate { get; set; }
        public DateTime? txnTime { get; set; }
        public string terminalId { get; set; }
        [Required]
        public string icbcOrderNo { get; set; }
        public string thirdPartyOrderNo { get; set; }
        public string merchantOrderNo { get; set; }
        public string txnType { get; set; }
        public string payType { get; set; }
        public string payMethod { get; set; }
        public string merchantExtra { get; set; }
        public string payerBank { get; set; }
        public string currency { get; set; }
        public string dcFlag { get; set; }
        public string cardNo { get; set; }
        public string merchantCustomData { get; set; }
        public decimal? totalAmount { get; set; }
        public decimal? paidAmount { get; set; }
        public decimal? feeAmount { get; set; }
        public decimal? installmentFee { get; set; }
        public decimal? creditAmount { get; set; }
        public decimal? bonusIncome { get; set; }
        public decimal? bonusExpense { get; set; }
        public decimal? couponAmount { get; set; }
        public string rno { get; set; }
        public string status { get; set; }
        public string company { get; set; }
        public bool isdeleted { get; set; }
    }
}
