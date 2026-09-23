using System.Collections.Generic;

namespace ERS.DTO.Account
{
    public class AccountQueryDto
    {
        public int pageIndex { get; set; }
        public int pageSize { get; set; }
        public List<string> RnoList { get; set; }
        public string carryHeadStatus { get; set; }

    }
}
