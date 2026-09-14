using System.Collections.Generic;

namespace ERS.DTO.Account
{
    /// <summary>
    /// 待簽核入賬清單 Head 查詢 data 本體：分頁單據列 + 「報銷情景」篩選項
    /// </summary>
    public class AccountHeadReportDataDto
    {
        public List<AccountReportDto> Records { get; set; } = new List<AccountReportDto>();
        public List<string> ScenarioTypeOptions { get; set; } = new List<string>();
    }
}
