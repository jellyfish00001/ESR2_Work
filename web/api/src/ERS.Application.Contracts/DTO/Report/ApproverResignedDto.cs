using System;
using System.Collections.Generic;

namespace ERS.DTO.Report
{
    public class ApproverResignedDto
    {
        public string id { get; set; } // 簽核流程  ID
        public string rno { get; set; } // 單據號碼
        public string stepname { get; set; } // 簽核步驟名稱
        public string status { get; set; } // 簽核狀態
        public string emplid { get; set; } // 簽核人員工號
        public string name { get; set; } // 簽核人員姓名
        public DateTime? termination_dt { get; set; } // 離職時間

        public string company { get; set; } // 公司
    }

    public class ApproverResignedRequestDto
    {
        public List<string> company { get; set; } // 公司清單
        public string approverResigend { get; set; } // 離職人員
    }

    public class ChangeAassignedRequestDto
    {
        public List<checkFormResult> changeList { get; set; } // 需修改名單
        public string aassignedEmpild { get; set; } // 更新簽核人
    }

    public class checkFormResult
    { 
        public string emplid { get; set; }

        public string id { get; set; }
    }
}