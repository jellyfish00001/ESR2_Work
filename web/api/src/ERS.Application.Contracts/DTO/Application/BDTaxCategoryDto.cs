using System;
using System.ComponentModel.DataAnnotations;

namespace ERS.DTO.Application
{
    /// <summary>
    /// 稅金類型主檔 DTO
    /// </summary>
    public class BDTaxCategoryDto
    {
        /// <summary>
        /// id
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// 公司代碼
        /// </summary>
        [StringLength(10)]
        public string company_sap { get; set; }

        /// <summary>
        /// 稅金代碼
        /// </summary>
        [StringLength(20)]
        public string tax_code { get; set; }

        /// <summary>
        /// 稅金類型
        /// </summary>
        [StringLength(10)]
        public string tax_category { get; set; }

        /// <summary>
        /// 稅金類型描述
        /// </summary>
        [StringLength(200)]
        public string description { get; set; }

        /// <summary>
        /// 公司別
        /// </summary>
        [StringLength(10)]
        public string company { get; set; }

        /// <summary>
        /// 是否刪除
        /// </summary>
        public bool isdeleted { get; set; }

        /// <summary>
        /// 修改日期
        /// </summary>
        public DateTime? mdate { get; set; }

        /// <summary>
        /// 建立日期
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        [StringLength(20)]
        public string muser { get; set; }

        /// <summary>
        /// 建立人
        /// </summary>
        [StringLength(20)]
        public string cuser { get; set; }
    }
}
