using System.Collections.Generic;
namespace ERS.DTO.Account
{
    public class EntrySignParamDto
    {
        public List<string> rnoList { get; set; }
        public string approveRemark { get; set; }
        public string userId { get; set; }
        public string signType { get; set; }

    }
}
