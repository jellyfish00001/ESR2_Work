using Analysis_Document.Models.DataFormat;
using Microsoft.AspNetCore.Mvc;

namespace Analysis_Document.Services
{
    public interface IDataFormatService
    {
        Task<IActionResult> GetDataFormatList(DataFormattingBase dataFormattingBase);
        Task<IActionResult> SaveDataFormat(DataFormattingBase dataFormattingBase);
        Task<IActionResult> UpdateDataFormat(DataFormattingBase dataFormattingBase);
        Task<IActionResult> DeleteDataFormat(long id,string user);
        Task<IActionResult> GetRuleList();
     /*   Task<IActionResult> CreateRule(RuleBase ruleBase);
        Task<IActionResult> UpdateRule(RuleBase ruleBase);
        Task<IActionResult> DeleteRule(long id);*/
    }
}