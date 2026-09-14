using Analysis_Document.Models;
using Microsoft.AspNetCore.Mvc;

namespace azure_ocr_api.src.Analysis_Document.Services
{
    public interface IDIAnalysisService
    {
        Task<IActionResult> GetFileAnalysisContent(InvoiceRequestInfo invoiceRequestInfo, IFormFile file, string userId);
        Task<IActionResult> CheckModelIdExists(ModelInfo modelInfo, string userId);
        Task<IActionResult> AnalysisFile(InvoiceRequestInfo invoiceRequestInfo, IFormFile file, string userId);
        Task<IActionResult> AnalysisFileDirect(InvoiceRequestInfo invoiceRequestInfo, IFormFile file, string userId);
        Task<IActionResult> GetModelInfo(ModelInfo modelInfo);
        Task<IActionResult> GetComposeModelID();
        Task<IActionResult> GetModelID(string composeModelId);
        Task<IActionResult> GetTableColumn(string table_name);
        Task<IActionResult> GetTableData(string table_name, DateTime start_time, DateTime end_time);
        Task<IActionResult> GetAllModelFields();
    }
}