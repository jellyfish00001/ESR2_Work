namespace ERS.Application.Contracts.DTO.EmployeeInfo
{
    public class EmployeeInfoDto
    {
        public string emplid { get; set; }  // 工號
        public string name { get; set; }    // 員工中文名
        public string nameA { get; set; }   // 員工英文名

        public string deptid { get; set; }

        public string company { get; set; }
    }
}