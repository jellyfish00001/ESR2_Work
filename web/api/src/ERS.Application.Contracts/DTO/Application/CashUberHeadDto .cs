using Org.BouncyCastle.Bcpg;
using System;
namespace ERS.DTO.Application
{
    public class CashUberHeadDto
    {
        public string Emplid { get; set; }
        public string Rno { get; set; }
        public string FormCode { get; set; }
        public string Name { get; set; }
        public string ProjectCode { get; set; }
        public string BusinessTripNo { get; set; } // 出差單號
        public string Program { get; set; } // 方案
        public string company { get; set; }
        public DateTime? cdate { get; set; }
        public string cuser { get; set; }
        public string applicationReason { get; set; } // 申請原因
        public string buslineid { get; set; } // 交通車路線
        public decimal? passengers { get; set; } // passengers
        public string remarks { get; set; } // 備註
        public string deptid { get; set; } // 分攤部門
    }

    public class DeptInfo
    {
        public string deptId { get; set; }
    }
}
