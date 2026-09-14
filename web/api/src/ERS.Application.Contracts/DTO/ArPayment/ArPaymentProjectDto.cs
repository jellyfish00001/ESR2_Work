using System;

namespace ERS.DTO.ArPayment
{
    /// <summary>
    /// 繳款單專案分攤 Dto
    /// </summary>
    public class ArPaymentProjectDto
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
        /// 明細行號
        /// </summary>
        public string line_no { get; set; }

        /// <summary>
        /// 專案代碼
        /// </summary>
        public string project_code { get; set; }

        /// <summary>
        /// 部門代碼
        /// </summary>
        public string deptid { get; set; }

        /// <summary>
        /// 分攤總金額
        /// </summary>
        public decimal amount { get; set; }

        /// <summary>
        /// 分攤稅金
        /// </summary>
        public decimal tax_amount { get; set; }

        /// <summary>
        /// 分攤淨額
        /// </summary>
        public decimal net_amount { get; set; }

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
