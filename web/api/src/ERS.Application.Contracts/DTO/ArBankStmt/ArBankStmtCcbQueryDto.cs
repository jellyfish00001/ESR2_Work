using System;
using System.ComponentModel.DataAnnotations;

namespace ERS.DTO.ArBankStmt
{
    public class ArBankStmtCcbQueryDto
    {
        public Guid id { get; set; }
        public DateTime? txnTime { get; set; }
        public decimal? debitAmount { get; set; }
        public decimal? creditAmount { get; set; }
        public decimal? balance { get; set; }
        public string counterName { get; set; }
        public string counterAccount { get; set; }
        public string counterBank { get; set; }
        public DateTime? postDate { get; set; }
        public string summary { get; set; }
        public string remark { get; set; }
        [Required]
        public string detailNo { get; set; }
        public string corpSeqNo { get; set; }
        public string voucherType { get; set; }
        public string voucherNo { get; set; }
        public string mediumNo { get; set; }
        public string currency { get; set; }
        public string rno { get; set; }
        public string status { get; set; }
        public string company { get; set; }
        public bool isdeleted { get; set; }
    }
}
