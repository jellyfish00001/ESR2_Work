using System;
namespace ERS.DTO.Approval
{
    public class ToBeSignedDto
    {
        public string rno { get; set; }
        public string company { get; set; }
        public string formcode { get; set; }
        public string formname { get; set; }
        public string scenarioTypeName { get; set; }
        public string currency { get; set; }
        public decimal? actamt { get; set; }
        public string cuser { get; set; }
        public DateTime? mdate { get; set; }
        public DateTime? cdate { get; set; }
        public string cname { get; set; }
        public decimal? step { get; set; }
        public string formcategory { get; set; }
        public string stepname { get; set; }
        public string apid { get; set; }
        public string strCdate { get; set; }
        public string vendor { get; set; }
        public string requirespaperattachment { get; set; }
        public int pendingDays { get; set; }
        public DateTime? startdate { get; set; }// ?�l���
        public DateTime? enddate { get; set; }// ?����
        public string cemplid { get; set; }// ��?�H
        public string applicantDeptId { get; set; }//申请者部门

    }
}
