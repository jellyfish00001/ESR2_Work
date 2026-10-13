using System;

namespace ERS.DTO.ArApprovalFlow
{
    /// <summary>
    /// 繳款簽核流程主檔 Dto
    /// </summary>
    public class ArApprovalFlowDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 單號
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 簽核步驟
        /// </summary>
        public decimal step { get; set; }

        /// <summary>
        /// 步驟名稱
        /// </summary>
        public string stepname { get; set; }

        /// <summary>
        /// 指派人帳號
        /// </summary>
        public string aassignedemplid { get; set; }

        /// <summary>
        /// 指派人姓名
        /// </summary>
        public string assignedname { get; set; }

        /// <summary>
        /// 指派部門
        /// </summary>
        public string assigneddeptid { get; set; }

        /// <summary>
        /// 簽核狀態
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 下一流程ID
        /// </summary>
        public Guid nextflowid { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 修改時間
        /// </summary>
        public DateTime? mdate { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 建立人
        /// </summary>
        public string cuser { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string muser { get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        public string comment { get; set; }

        /// <summary>
        /// 簽核人帳號
        /// </summary>
        public string approveremplid { get; set; }

        /// <summary>
        /// 簽核人部門
        /// </summary>
        public string approverdeptid { get; set; }

        /// <summary>
        /// 簽核人姓名
        /// </summary>
        public string approvername { get; set; }

        /// <summary>
        /// 簽核時間
        /// </summary>
        public DateTime? approvedate { get; set; }

        /// <summary>
        /// 計數
        /// </summary>
        public decimal count { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public decimal order { get; set; }

        /// <summary>
        /// 邀簽人工號（同意時可帶）
        /// </summary>
        public string inviteEmplid { get; set; }

        /// <summary>
        /// 邀簽方式（-1 之前／1 之後）
        /// </summary>
        public int? inviteMethod { get; set; }
    }
}
