using System.Collections.Generic;

namespace ERS.Application.Contracts.DTO.Employee
{
    public class EmployeeDto
    {
        public string emplid { get; set; } // 工号
        public string deptid { get; set; }//部门代码
        public string cname { get; set; } //员工名字
        public string ename { get; set; } //员工英文名字
        public string email { get; set; } //员工英文名字
        public string phone { get; set; }//分机
        public bool isaccount { get; set; }//是否含有银行账号
        public string company { get; set; }//公司代码 例如：130
        /// <summary>當前使用者所代理的被代理人工號清單（approval_proxy）</summary>
        public List<string> proxylist { get; set; }
        /// <summary>登入者 userId 與 proxylist 合併清單，方便前後端做「本人或代理人」判斷</summary>
        public List<string> alluserid { get; set; }


    }
}
