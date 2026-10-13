using System;

namespace ERS.DTO.SubSdCustomer
{
    /// <summary>
    /// 客戶主檔訂閱暫存 Dto
    /// </summary>
    public class SubSdCustomerDto
    {
        /// <summary>
        /// 客戶代碼
        /// </summary>
        public string KUNNR { get; set; }

        /// <summary>
        /// 客戶名稱
        /// </summary>
        public string NAME1 { get; set; }

        /// <summary>
        /// account group
        /// </summary>
        public string KTOKD { get; set; }

        /// <summary>
        /// 公司代碼
        /// </summary>
        public string BUKRS { get; set; }

        /// <summary>
        /// 客戶建立日
        /// </summary>
        public DateTime? ERDAT { get; set; }

        /// <summary>
        /// 凍結註記（X 為凍結）
        /// </summary>
        public string LOEVM { get; set; }

        /// <summary>
        /// 國別
        /// </summary>
        public string COUNTRY { get; set; }

        /// <summary>
        /// 增值稅登記號碼
        /// </summary>
        public string STCEG { get; set; }
    }
}
