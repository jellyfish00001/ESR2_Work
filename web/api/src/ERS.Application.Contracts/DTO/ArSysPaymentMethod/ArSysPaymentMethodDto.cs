using System;

namespace ERS.DTO.ArSysPaymentMethod
{
    /// <summary>
    /// 繳款方式 Dto
    /// </summary>
    public class ArSysPaymentMethodDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 繳款方式代碼
        /// </summary>
        public string method_code { get; set; }

        /// <summary>
        /// 繳款方式名稱
        /// </summary>
        public string method_name { get; set; }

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
