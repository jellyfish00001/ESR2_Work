using System;

namespace ERS.DTO.Application
{
    public class CashUberDetailDto
    {
        public string FormCode { get; set; }

        /// <summary>
        /// 報銷單號
        /// </summary>
        public string Rno { get; set; }

        public string Item { get; set; }

        /// <summary>
        /// 搭乘日期
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 終點
        /// </summary>
        public string Destination { get; set; }

        /// <summary>
        /// 起點
        /// </summary>
        public string Origin { get; set; }

        /// <summary>
        /// 狀態
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 金額
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// 搭乘事由（優先 billNoAndSummary）
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 明細備註
        /// </summary>
        public string Remarks { get; set; }

        public string ExpCode { get; set; }

        /// <summary>
        /// 搭乘人工號
        /// </summary>
        public string Emplid { get; set; }

        /// <summary>
        /// 搭乘人姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 掛帳部門
        /// </summary>
        public string DeptId { get; set; }
    }
}