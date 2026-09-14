using System;

namespace ERS.DTO.ApprovalFlow
{
    public class ApprovalFlowDto
    {
        public Guid Id { get; set; }
        /// <summary>
        /// 報銷單號
        /// </summary>
        public string rno { get; set; }
        /// <summary>
        /// 步驟順序
        /// </summary>
        public decimal step { get; set; }
        /// <summary>
        /// 步驟名稱
        /// </summary>
        public string stepname { get; set; }
        /// <summary>
        /// 實際簽核人工號
        /// </summary>
        public string approveremplid { get; set; }
        /// <summary>
        /// 實際簽核人姓名
        /// </summary>
        public string approvername { get; set; }
        /// <summary>
        /// 實際簽核人部門代碼
        /// </summary>
        public string approverdeptid { get; set; }
        /// <summary>
        /// 可簽核人工號
        /// </summary>
        public string aassignedemplid { get; set; }
        /// <summary>
        /// 可簽核人姓名
        /// </summary>
        public string assignedname { get; set; }
        /// <summary>
        /// 可簽核人部門代碼
        /// </summary>
        public string assigneddeptid { get; set; }
        /// <summary>
        /// 簽核狀態
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 下一步驟簽核流程ID
        /// </summary>
        public Guid nextflowid { get; set; }
        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }
        /// <summary>
        /// 簽核日期
        /// </summary>
        public DateTime? cdate { get; set; }
        /// <summary>
        /// 簽核意見
        /// </summary>
        public string comment { get; set; }
        /// <summary>
        /// 簽核日期
        /// </summary>
        public DateTime? approvedate { get; set; }
        public decimal count { get; set; }
        public decimal order { get; set; }
    }
}