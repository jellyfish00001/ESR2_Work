using System;
namespace ERS.DTO.FinApprover
{
    public class FinApproverDto
    {
        public Guid? Id { get; set; }//Id
        public string plant { get; set; }//廠別
        public string company { get; set; }//公司別
        public string approver_emplid { get; set; }//會計
        public string category { get; set; } //分類
        public string step_name { get; set; }//步驟名稱
        public DateTime? mdate { get; set; }//更新時間
        public DateTime? cdate { get; set; }//創建時間
        public string cuser { get; set; }//創建人
        public string muser { get; set; }//更新人
        public string signlevel { get; set; }//簽核層級

    }
}