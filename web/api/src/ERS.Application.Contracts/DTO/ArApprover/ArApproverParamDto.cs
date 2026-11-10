using System;
using System.Collections.Generic;

namespace ERS.DTO.ArApprover
{
    public class ArApproverParamDto
    {
        public Guid? Id { get; set; }
        public string company { get; set; }
        public string plant { get; set; }
        public string approver_emplid { get; set; }
        public string approver_name { get; set; }
        public string category { get; set; }
        public string step_name { get; set; }
        public string signlevel { get; set; }
        public List<string> companyList { get; set; }

        public List<string> stepnameList { get; set; }

        public List<string> signlevelList { get; set; }
    }
}
