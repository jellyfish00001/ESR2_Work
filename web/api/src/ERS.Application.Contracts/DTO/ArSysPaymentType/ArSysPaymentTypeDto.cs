using System;

namespace ERS.DTO.ArSysPaymentType
{
    /// <summary>
    /// 繳款類別 Dto
    /// </summary>
    public class ArSysPaymentTypeDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 繳款類別代碼
        /// </summary>
        public string payment_type_code { get; set; }

        /// <summary>
        /// 繳款類別名稱-簡體中文
        /// </summary>
        public string payment_type_name_zhcn { get; set; }

        /// <summary>
        /// 繳款類別名稱-繁體中文
        /// </summary>
        public string payment_type_name_zhtw { get; set; }

        /// <summary>
        /// 繳款類別名稱-英語
        /// </summary>
        public string payment_type_name_en { get; set; }

        /// <summary>
        /// 繳款類別名稱-越南語
        /// </summary>
        public string payment_type_name_vn { get; set; }

        /// <summary>
        /// 繳款類別名稱-西班牙語
        /// </summary>
        public string payment_type_name_es { get; set; }

        /// <summary>
        /// 繳款類別名稱-捷克語
        /// </summary>
        public string payment_type_name_cz { get; set; }

        /// <summary>
        /// 依目前語系解析後的繳款類別名稱
        /// </summary>
        public string payment_type_name { get; set; }

        /// <summary>
        /// 繳款類別描述
        /// </summary>
        public string payment_type_description { get; set; }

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
