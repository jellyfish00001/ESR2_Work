using System.Collections.Generic;

namespace ERS.DTO.BDExpenseSenario
{
    /// <summary>
    /// 報銷情景選項查詢篩選 DTO
    /// 透過 expensecode 去查詢
    /// </summary>
    public class BDSenariCodeDto
    {
        /// <summary>
        /// 公司別
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// expensecode
        /// </summary>
        public List<string> ExpenseCodeList { get; set; }

        /// <summary>
        /// 分类
        /// </summary>
        public string category { get; set; }

    }
}
