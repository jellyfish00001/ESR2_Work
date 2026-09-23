using System;
using System.Collections.Generic;

namespace ERS.DTO.CashFile
{
    public class UpdateFileRequestDto
    {
        public List<cashFileDto> selectedIds { get; set; }

        public string companyCode { get; set; }

        // 申請人工號
        public string applicantEmplid { get; set; }

        public class cashFileDto
        {
            public Guid? id { get; set; }
            public string rno { get; set; }
            public string name { get; set; }
            public string url { get; set; }
        }
    }
}