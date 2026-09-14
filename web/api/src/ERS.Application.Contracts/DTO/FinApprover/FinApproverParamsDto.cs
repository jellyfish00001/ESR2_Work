using System;
using System.Collections.Generic;
namespace ERS.DTO.FinApprover
{
    public class FinApproverParamsDto
    {
        public Guid? Id { get; set; }
        public List<string> companyList { get; set; }
        public string company_category { get; set; }
        public string plant { get; set; }
        public string approver_emplid { get; set; }
        public string step_name { get; set; }
        public string category { get; set; }
        public string signlevel { get; set; }
    }
}