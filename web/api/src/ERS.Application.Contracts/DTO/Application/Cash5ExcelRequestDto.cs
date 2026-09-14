using System;
using System.Collections.Generic;

namespace ERS.DTO.Application
{
    public class Cash5ExcelRequestDto
    {
        // Head
        public string ApplicantEmplid { get; set; }
        public string ApplicantName { get; set; }
        public string ApplicantDept { get; set; }
        public string ApplicantExt { get; set; }
        public string ProjectCode { get; set; }
        public string CompanyCode { get; set; }
        public string ReimbursemenType { get; set; }
        public decimal RequestAmount { get; set; }
        public string Vendor { get; set; }
        public DateTime? PaymentDate { get; set; }

        // Excel
        public List<Cash5ExcelDto> data { get; set; }
        public string? Id { get; set; }
    }
}