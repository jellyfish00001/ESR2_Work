using System;

namespace ERS.DTO.ArSysBarcode
{
    /// <summary>
    /// 手機條碼主檔 Dto
    /// </summary>
    public class ArSysBarcodeDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 員工代號
        /// </summary>
        public string emplid { get; set; }

        /// <summary>
        /// 載具條碼／手機條碼
        /// </summary>
        public string barcode_id { get; set; }

        /// <summary>
        /// 捐贈標識 Y/N
        /// </summary>
        public string donate_indicator { get; set; }

        /// <summary>
        /// 愛心碼ID
        /// </summary>
        public string charity_id { get; set; }

        /// <summary>
        /// 愛心碼 Name
        /// </summary>
        public string charity_descr { get; set; }

        /// <summary>
        /// 打印標識 Y/N
        /// </summary>
        public string print_indicator { get; set; }

        /// <summary>
        /// 已申報標識 Y/N
        /// </summary>
        public string reported_flag { get; set; }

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
