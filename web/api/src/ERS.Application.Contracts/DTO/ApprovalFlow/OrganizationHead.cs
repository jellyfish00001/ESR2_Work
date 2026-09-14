using System;

namespace ERS.DTO.ApprovalFlow
{
    public class OrganizationHead
    {
        public string Emplid { get; set; }
        public string Name { get; set; }
        public string NickName { get; set; }
        public string Deptid { get; set; }
        public string DeptName { get; set; }
        public int TreeLevelNum { get; set; }
        public string LevelName { get; set; }
        public string LevelCnName { get; set; }
        public Boolean IsCoHead { get; set; }
        public Boolean IsVirtual { get; set; }
    }
}
