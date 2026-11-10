using System;
using System.ComponentModel.DataAnnotations;

namespace ERS.DTO.ArBankStmt
{
    public class ArBankStmtUnifiedQueryDto
    {
        public Guid id { get; set; }
        [Required]
        public DateTime? txnTime { get; set; }
        public string ourAccount { get; set; }
        public string counterAccount { get; set; }
        public string payerName { get; set; }
        public string payType { get; set; }
        public string payerBank { get; set; }
        public string dcFlag { get; set; }
        [Required]
        public decimal? amount { get; set; }
        public string summary { get; set; }
        public string remark { get; set; }
        public string currency { get; set; }
        public string rno { get; set; }
        public string status { get; set; }
        public string company { get; set; }
        public bool isdeleted { get; set; }
    }
}
