using System;
using System.ComponentModel.DataAnnotations;
namespace ERS.DTO.Application
{
    public class CashHeadDto
    {
        public string formcode { get; set; }
        /// <summary>
        /// 報銷單號
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 申請人姓名
        /// </summary>
        [Required]
        public string cname { get; set; }

        /// <summary>
        /// 申請人部門代碼
        /// </summary>
        [Required]
        public string deptid { get; set; }

        /// <summary>
        /// 申請人分機
        /// </summary>
        public string ext { get; set; }

        /// <summary>
        /// 公司別
        /// </summary>
        [Required]
        public string company { get; set; }

        /// <summary>
        /// Project code
        /// </summary>
        public string projectcode { get; set; }
        public string costdeptid { get; set; }
        public string currency { get; set; }
        public decimal? amount { get; set; }
        /// <summary>
        /// 工號
        /// </summary>
        [Required]
        public string payeeId { get; set; }
        /// <summary>
        /// 收款人
        /// </summary>
        [Required]
        public string payeename { get; set; }
        public string payeeaccount { get; set; }
        public string welfare { get; set; }
        public string bank { get; set; }
        public DateTime? payment { get; set; }
        /// <summary>
        /// 費用簽核項目
        /// </summary>
        public string dtype { get; set; }
        public decimal? l2l3seq { get; set; }
        public string companysap { get; set; }
        public string stat { get; set; }
        public string originalcurrency { get; set; }
        /// <summary>
        /// //宴客前是否已事先取得權責主管核准? Y/N
        /// </summary>
        public string whetherapprove { get; set; }
        public string approvereason { get; set; }//请说明原因
        public string expensetype { get; set; }
        public string vendor { get; set; }
        public DateTime? paymentdate { get; set; }
        public string expensetypedesc { get; set; }

        /// <summary>
        /// 廠商名稱
        /// </summary>
        public string vendordesc { get; set; }
        public string unifycode { get; set; }
        public string iscloudinvoice { get; set; }
        public string istemp { get; set; }
        public string istemplate { get; set; }
        // 预支延期申请单号
        public string overduerno { get; set; }
        // 逾期天数
        public int overdueday { get; set; }
        // 逾期次数
        public int overduesum { get; set; }
        // 逾期原因
        public string overduereason { get; set; }
        public DateTime? cdate { get; set; }
        /// <summary>
        /// 申請人工號
        /// </summary>
        public string cuser { get; set; }

        public decimal requestAmount { get; set; }

        public decimal deductionAmount { get; set; }

        public decimal actualamount { get; set; }

        public string apid { get; set; }

        public string status { get; set; }
        /// <summary>
        /// 報銷情景
        /// </summary>
        public Guid? scene { get; set; }
        /// <summary>
        /// 出差单号
        /// </summary>
        public string businessTripNo { get; set; }
        /// <summary>
        /// 付款方式
        /// </summary>
        public string paymentway { get; set; }
        /// <summary>
        /// 付款名稱(支票, 匯款, 現金 )
        /// </summary>
        public string paymentname { get; set; }
        /// <summary>
        /// 预支金状态
        /// </summary>
        public string advancestatus { get; set; }
        public string stepname { get; set; }
        /// <summary>
        /// 公司别对应的区域，给前端判断签核中修改cash amount时用
        /// </summary>
        public string area { get; set; }

        public string Client { get; set; }
        public string strCdate { get; set; }

        /// <summary>
        /// Uber 申請原因
        /// </summary>

        public string applicationReason { get; set; }

        /// <summary>
        /// Uber 交通車路線 Id
        /// </summary>
        public string buslineid { get; set; }

        /// <summary>
        /// Uber 同車人數
        /// </summary>
        public decimal? passengers { get; set; }

        /// <summary>
        /// 方案
        /// </summary>
        public string? Program { get; set; }

        public string? needPaper { get; set; }

        /// <summary>
        /// 模板名稱
        /// </summary>
        public string? template_name { get; set; }

    }
    public class Query
    {
        public string rno { get; set; }
    }
}

