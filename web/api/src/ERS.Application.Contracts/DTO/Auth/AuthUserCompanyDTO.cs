using System;
using System.Collections.Generic;
namespace ERS.DTO.Auditor
{
    public class AuthUserCompanyDTO
    {
        public Guid? id { get; set; }
        public string userkey { get; set; }
        public string module { get; set; }
        public string company { get; set; }
        public List<string> modules { get; set; }// ¹«Ë¾
    }
}