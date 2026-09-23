using System.Collections.Generic;
namespace ERS.DTO.ArSysAccount
{
    public class ArSysAccountParamDto
    {
        public string acctcode { get; set; }
        public string acctname { get; set; }
        public int seq { get; set; }
        public string stat { get; set; }
        public List<string> companyList { get; set; }
        public string company { get; set; }
    }
}
