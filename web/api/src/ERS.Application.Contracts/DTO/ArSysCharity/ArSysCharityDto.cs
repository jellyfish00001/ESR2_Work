using System;

namespace ERS.DTO.ArSysCharity
{
    /// <summary>
    /// 愛心捐贈碼 Dto
    /// </summary>
    public class ArSysCharityDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 愛心捐贈碼ID
        /// </summary>
        public string charity_id { get; set; }

        /// <summary>
        /// 生效日期
        /// </summary>
        public DateTime? effdt { get; set; }

        /// <summary>
        /// 狀態 A=有效 / I=無效
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 慈善機構名稱
        /// </summary>
        public string descr { get; set; }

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
