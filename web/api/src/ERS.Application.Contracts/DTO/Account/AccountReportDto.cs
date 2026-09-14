using System;
using System.Collections.Generic;

namespace ERS.DTO.Account
{
    public class AccountReportDto
    {
        public string no { get; set; } // 编号
        public string sysno { get; set; } // 系统单号
        public string cuser { get; set; } // 上传人
        public decimal? amt { get; set; } // 金额
        public string bank { get; set; } // 银行
        public DateTime? payment { get; set; } // 付款日期
        public DateTime? postdate { get; set; } // 入账日期
        public DateTime? docdate { get; set; }

        public string company { get; set; } // 公司别
        public string identification { get; set; } // 身份标识
        public string docno { get; set; } // 单据号
        public string pemplid { get; set; } // 员工ID上传的收款人
        public string accountname { get; set; } // 账户名称
        public string rno { get; set; } // 请求编号
        public string reference { get; set; } // reference

        public string postingdate { get; set; } // 过账日期
        public string formType { get; set; } // 表单类型
        public string formCode { get; set; } // 表单类型
        public string voucherType { get; set; } // 凭证类型
        public string scenarioTypeName { get; set; } // 報銷情景
        public string paymethod { get; set; } // 支付方式
        public decimal actualAmount { get; set; } // 实际金额
        public string curr { get; set; } // 当前货币
        public string paycurrency { get; set; } // 支付货币
        public string entryAct { get; set; } // 入账会计会计
        public string entryAccount { get; set; } // 入账账户
        public string payeeId { get; set; } // 收款人ID
        public string payeename { get; set; } // 收款人姓名
        public string applicant { get; set; } // 申请人
        public string applicantName { get; set; } // 申请人姓名
        public DateTime? appliedDate { get; set; } // 申请日期

        public string paymentStatus { get; set; } // 付款状态
        public string status { get; set; } // 状态
        public string carryStatus { get; set; } // 入賬状态

        public string approverEmplid { get; set; } // 签核主管

        public string apid { get; set; } // apid

        public string reverseReason { get; set; }

        /// <summary>
        /// 對應 Ref 總金額
        /// </summary>
        public decimal? referenceTotleAmt { get; set; }

        /// <summary>
        /// 該 Ref 的明細排序
        /// </summary>
        public List<int> refSeqs { get; set; }
    }
}
