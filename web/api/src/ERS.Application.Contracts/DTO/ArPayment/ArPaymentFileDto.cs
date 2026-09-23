using System;

namespace ERS.DTO.ArPayment
{
    /// <summary>
    /// 繳款單附件 Dto
    /// </summary>
    public class ArPaymentFileDto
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
        /// 附件順序號
        /// </summary>
        public int seq { get; set; }

        /// <summary>
        /// 項目行序號
        /// </summary>
        public int item { get; set; }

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
        /// 轉換後文件名／存儲文件名
        /// </summary>
        public string tofn { get; set; }

        /// <summary>
        /// 狀態 A=有效 / I=無效
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 是否 Head 附件 Y/N
        /// </summary>
        public string ishead { get; set; }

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

        /// <summary>
        /// 檔案 minio 完整路徑
        /// </summary>
        public string url { get; set; }
    }
}
