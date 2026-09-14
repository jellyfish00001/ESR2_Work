namespace ERS.DTO.ArSysBarcode
{
    /// <summary>
    /// 手機條碼主檔儲存
    /// </summary>
    public class ArSysBarcodeSaveDto
    {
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
        /// 打印標識 Y/N
        /// </summary>
        public string print_indicator { get; set; }
    }
}
