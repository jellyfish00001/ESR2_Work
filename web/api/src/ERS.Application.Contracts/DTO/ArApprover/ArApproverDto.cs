using System;

namespace ERS.DTO.ArApprover
{
    /// <summary>
    /// 簽核人員維護 Dto
    /// </summary>
    public class ArApproverDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 廠區
        /// </summary>
        public string plant { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 簽核人工號
        /// </summary>
        public string approver_emplid { get; set; }

        /// <summary>
        /// 簽核人姓名
        /// </summary>
        public string approver_name { get; set; }

        /// <summary>
        /// 類別代碼
        /// </summary>
        public string category { get; set; }

        /// <summary>
        /// 簽核步驟名稱
        /// </summary>
        public string step_name { get; set; }

        /// <summary>
        /// 簽核層級
        /// </summary>
        public string signlevel { get; set; }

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
