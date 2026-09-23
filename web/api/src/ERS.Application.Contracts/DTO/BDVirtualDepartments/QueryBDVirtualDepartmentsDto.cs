using System;
using System.Collections.Generic;

namespace ERS.DTO.BDVirtualDepartments
{
    public class QueryBDVirtualDepartmentsDto
    {
        public Guid? Id { get; set; }
        public string company { get; set; }
        public string deptid { get; set; } //部門代碼
        public List<string> companycode { get; set; }
    }
}