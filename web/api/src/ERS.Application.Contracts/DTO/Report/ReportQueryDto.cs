using System;
using System.Collections.Generic;
namespace ERS.DTO.Report
{
    public class ReportQueryDto
    {
        public DateTime? startdate { get; set; }// 开始日期
        public DateTime? enddate { get; set; }// 结束日期
        public string rno { get; set; }// 申请单号
        public string scenarioTypeName { get; set; }// 報銷情景（欄位篩選，逗號分隔）
        public string cemplid { get; set; }// 申请人
        public string payeeid { get; set; }// 受款人
        public List<string> status { get; set; }// 表单状态
        public List<string> category { get; set; } // 凭证类别
        public List<string> formcode { get; set; }// 单据类型
        public List<string> company { get; set; }// 公司
        public string senarioname { get; set; }// 报销情景
        public List<string> paper { get; set; } // 是否需繳交紙本
        public List<string> isbypass { get; set; } // 是否bypass

    }
}
