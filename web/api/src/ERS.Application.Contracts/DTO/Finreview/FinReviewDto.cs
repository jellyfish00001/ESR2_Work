using System;
namespace ERS.DTO
{
    public class FinReviewDto
    {
        public Guid Id { get; set; }
        public string plant { get; set; } //廠別       
        public string company_category { get; set; } //公司別
        public string category { get; set; } //單據類別，0：報銷預支；1：薪資請款；2：廠商與總務報銷
        public string step_name { get; set; } //步驟名稱
        public string approver_emplid { get; set; } //簽核人工號
    }
}
