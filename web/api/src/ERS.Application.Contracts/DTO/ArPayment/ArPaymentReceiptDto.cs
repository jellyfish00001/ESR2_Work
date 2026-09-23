using System;

namespace ERS.DTO.ArPayment
{
    /// <summary>
    /// 繳款單收據 Dto
    /// </summary>
    public class ArPaymentReceiptDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 繳款單號
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 附件分類
        /// </summary>
        public string category { get; set; }

        /// <summary>
        /// 文件類型，如 pdf/jpg/png
        /// </summary>
        public string filetype { get; set; }

        /// <summary>
        /// 文件路徑
        /// </summary>
        public string path { get; set; }

        /// <summary>
        /// 原始文件名
        /// </summary>
        public string filename { get; set; }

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
