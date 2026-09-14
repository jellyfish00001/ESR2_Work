using System.Collections.Generic;
namespace ERS.DTO.Payment
{
    public class SignParamsDto
    {
        public List<string> sysno { get; set; }
        public string approveRemark { get; set; }
        public string userId { get; set; }
    }
}