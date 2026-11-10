using System;
using System.ComponentModel.DataAnnotations;

namespace ERS.DTO.ArBankStmt
{
    public class ArBankStmtIcbcQueryDto
    {
        public Guid id { get; set; }
        public string voucherNo { get; set; }
        public string ourAccount { get; set; }
        public string counterAccount { get; set; }
        [Required]
        public DateTime? txnTime { get; set; }
        public string dcFlag { get; set; }
        public decimal? debitAmount { get; set; }
        public decimal? creditAmount { get; set; }
        public string counterBankNo { get; set; }
        public string summary { get; set; }
        public string currency { get; set; }
        public string purpose { get; set; }
        public string counterName { get; set; }
        [Required]
        public decimal? balance { get; set; }
        public string extraInfo { get; set; }
        public string rno { get; set; }
        public string status { get; set; }
        public string company { get; set; }
        public bool isdeleted { get; set; }
    }
}
