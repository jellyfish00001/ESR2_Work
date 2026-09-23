using System;
using System.Collections.Generic;
namespace ERS.DTO.UberFare
{
    public class QueryUberTransactionalDto
    {
        public DateTime? startDate { get; set; }
        public DateTime? endDate { get; set; }
        public string rno { get; set; }
        public string cuser { get; set; }
        public string tripId { get; set; }
        public List<string> signStatus { get; set; } // 簽核狀態
        public List<string> company { get; set; }// 公司
        public List<string> program { get; set; }// 搭乘方案
    }
}