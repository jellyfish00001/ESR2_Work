using System;

namespace ERS.DTO.Payment
{
    /// <summary>
    /// 零用金付款清單（列印用）資料列
    /// </summary>
    public class PettyListPrintRowDto
    {
        public string seq { get; set; }
        public string deptid { get; set; }
        public string payeeid { get; set; }
        public string scname { get; set; }
        public string bank { get; set; }
        public decimal amt { get; set; }
        public string usage { get; set; }
        public string docno { get; set; }
        public DateTime? postdate { get; set; }
        public string contnt { get; set; }
        public string identification { get; set; }
        public DateTime? payment { get; set; }
        public string company { get; set; }
        public string ename { get; set; }
        public string approveName { get; set; }
    }
}

