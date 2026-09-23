using System;

namespace ERS.DTO.BDExpenseSenario
{
    public class ExpenseSenarioExtraStepsDto
    {
        /// <summary>
        /// 費用代碼
        /// </summary>
        public string ExpCode { get; set; }

        /// <summary>
        /// 步驟名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 步驟位置
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// 簽核人員工號
        /// </summary>
        public string ApproverEmplid { get; set; }

        /// <summary>
        /// 簽核人員姓名
        /// </summary>
        public string ApproverName { get; set; }

        /// <summary>
        /// 簽核人員別名
        /// </summary>
        public string ApproverNameA { get; set; }

        /// <summary>
        /// bdexp table FK
        /// </summary>
        public Guid BdexpId { get; set; }

        /// <summary>
        /// 加簽順序(可相同並行)
        /// </summary>
        public decimal Order { get; set; }
    }
}
