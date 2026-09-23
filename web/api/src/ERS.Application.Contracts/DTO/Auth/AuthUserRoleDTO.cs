using System;
namespace ERS.DTO.Auditor
{
    public class AuthUserRoleDTO
    {
        public Guid? id { get; set; }
        public string userkey { get; set; }
        public string rolekey { get; set; }
        public string company { get; set; }
    }
}