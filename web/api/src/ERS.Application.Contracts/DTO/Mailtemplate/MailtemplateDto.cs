using System;

namespace ERS.DTO.Mailtemplate
{
    /// <summary>
    /// 郵件範本 Dto
    /// </summary>
    public class MailtemplateDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 郵件類型
        /// </summary>
        public int mailtype { get; set; }

        /// <summary>
        /// 主旨
        /// </summary>
        public string subject { get; set; }

        /// <summary>
        /// 郵件內容
        /// </summary>
        public string mailmsg { get; set; }

        /// <summary>
        /// 序號
        /// </summary>
        public int seq { get; set; }

        /// <summary>
        /// 應用識別
        /// </summary>
        public string apid { get; set; }

        /// <summary>
        /// Helpdesk
        /// </summary>
        public string helpdesk { get; set; }

        /// <summary>
        /// 語系
        /// </summary>
        public string language { get; set; }

        /// <summary>
        /// AP/AR 模組
        /// </summary>
        public string module { get; set; }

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
