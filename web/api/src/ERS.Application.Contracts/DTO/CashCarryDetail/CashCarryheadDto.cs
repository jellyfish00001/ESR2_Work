namespace ERS.DTO.CashCarryDetail
{
    public class CashCarryHeadDto
    {
        // RNo
        public string Rno { get; set; }
        // Form Type
        public string formname { get; set; }
        // Reimbursement scene
        public string scenarioTypeName { get; set; }
        // Applicant ID
        public string cuser { get; set; }
        // Applicant Name
        public string cname { get; set; }
        // Payment list batch number
        public string SysNo { get; set; }
        // Reference
        public string Reference { get; set; }
        // Docno
        public string DocNo { get; set; }
        // Status
        public string PostStatus { get; set; }
        // Account entry
        public string Acctant { get; set; }
        // Sign Date
        public string? signtime { get; set; }
        // Company
        public string CompanyCode { get; set; }
        // Bank
        public string Bank { get; set; }
        // Actual Amount
        public decimal Actamt { get; set; }
        // Base Currency
        public string BaseCurr { get; set; }
        // Exchange Rate
        public decimal Rate { get; set; }

    }
}