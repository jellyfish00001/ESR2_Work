using System;
using System.Collections.Generic;

namespace ERS.DTO.BDAllowedDepartments
{
    public class QueryBDAllowedDepartmentsDto
    {
        public Guid? Id { get; set; }
        public string company { get; set; } //公司別
        public string deptid { get; set; } //部門代碼
        public string deptname { get; set; } //部門名稱
        public List<string> companycode { get; set; }
    }
}