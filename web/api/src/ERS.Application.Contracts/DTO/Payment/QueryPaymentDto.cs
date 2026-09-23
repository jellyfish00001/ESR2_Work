using System;
using System.Collections.Generic;
namespace ERS.DTO.Payment
{
    public class QueryPaymentDto
    {

        public List<string> voucherType { get; set; }//凭证类型
        public DateTime? postingdate { get; set; }//入账日期
        public List<string> company { get; set; }//公司别
        public List<string> formcode { get; set; }//单据类型
        public List<string> expcode { get; set; }//费用类型
        public string scenarioTypeName { get; set; }//報銷情景，可用逗號分隔多筆
        public List<string> status { get; set; }//状态
        public List<string> carryStatus { get; set; }//状态
        public string identification { get; set; } //会计
        public string userId { get; set; }
        public string signAccount { get; set; }
        public List<string> bank { get; set; }//银行
        public DateTime? startdate { get; set; }// 开始日期
        public DateTime? enddate { get; set; }// 结束日期

        public string rno { get; set; }//单号
        public string sysNo { get; set; }//单号
        public string docno { get; set; }//传票号码
        public string payeeEmplid { get; set; }//传票号码
        public string paymentStatus { get; set; }//付款状态
        public string senarioname { get; set; }

        public string signType { get; set; } //签核类别post还是reverse

        public DateTime? signtimeStart { get; set; } // 会计签核时间
        public DateTime? signtimeEnd { get; set; }// 会计签核时间
        public string requirespaperattachment { get; set; }

        public string isbypass { get; set; } //

    }
}

