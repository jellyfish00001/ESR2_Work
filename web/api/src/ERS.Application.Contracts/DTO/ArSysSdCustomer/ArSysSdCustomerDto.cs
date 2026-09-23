using System;

namespace ERS.DTO.ArSysSdCustomer
{
    /// <summary>
    /// 客戶主檔 Dto
    /// </summary>
    public class ArSysSdCustomerDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 客戶代碼
        /// </summary>
        public string customer_code { get; set; }

        /// <summary>
        /// 客戶名稱
        /// </summary>
        public string customer_name { get; set; }

        /// <summary>
        /// account group
        /// </summary>
        public string account_group { get; set; }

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
