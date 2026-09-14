using System;

namespace ERS.DTO.ArSysPaymentApprovalStep
{
    /// <summary>
    /// 繳款事項簽核流程 Dto
    /// </summary>
    public class ArSysPaymentApprovalStepDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 關聯繳款事項
        /// </summary>
        public Guid payment_subject_id { get; set; }

        /// <summary>
        /// 簽核步驟序號
        /// </summary>
        public string step { get; set; }

        /// <summary>
        /// 簽核步驟名稱
        /// </summary>
        public string step_name { get; set; }

        /// <summary>
        /// 簽核人工號
        /// </summary>
        public string approver_emplid { get; set; }

        /// <summary>
        /// 簽核人姓名
        /// </summary>
        public string approver_name { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 建立人
        /// </summary>
        public string cuser { get; set; }

        /// <summary>
        /// 修改時間
        /// </summary>
        public DateTime? mdate { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string muser { get; set; }
    }
}
