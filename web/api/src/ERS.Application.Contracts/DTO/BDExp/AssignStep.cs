using System.Collections.Generic;
using ERS.Application.Contracts.DTO.EmployeeInfo;
namespace ERS.DTO
{
    public class AssignStep
    {
        public string name { get; set; }
        public string position { get; set; }
        /// <summary>
        /// 加簽順序(可相同並行)
        /// </summary>
        public decimal order { get; set; }
        public List<EmployeeInfoDto> approverList { get; set; }
    }
}
