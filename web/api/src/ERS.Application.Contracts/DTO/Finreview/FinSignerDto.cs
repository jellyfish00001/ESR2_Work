using System;

namespace ERS.DTO.Finreview
{
    public class FinSignerDto
    {
        public Guid Id { get; set; }
        public string plant { get; set; } //廠別       
        public string company { get; set; } //公司別
        public string category { get; set; } //單據類別，0：報銷預支；1：薪資請款；2：廠商與總務報銷
        public string ref1 { get; set; } //步驟名稱
        public string ref2 { get; set; } //簽核人工號
        public string ref3 { get; set; } //簽核人工號

    }
}

