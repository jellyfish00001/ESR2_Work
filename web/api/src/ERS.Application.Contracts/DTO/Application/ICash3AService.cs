using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Application.Contracts.DTO.Application;
using ERS.DTO.Report;
using Microsoft.AspNetCore.Http;
using NPOI.XSSF.UserModel;

namespace ERS.DTO.Application
{
    public interface ICash3AService
    {
        Task<Result<List<DeferredDto>>> DeferredQuery(string user, string company,string category);
        Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token);
        Task<Result<CashResult>> Keep(IFormCollection formCollection, string user, string token);
        Task<Result<string>> GetAdvanceRemindCompanyInfo();

        Task<Result<List<DeferredDto>>> GetAdvancePaymentList(Request<ReportQueryDto> request, string timeZone);
        Task<XSSFWorkbook> DownloadAdvanceRemindCompanyInfo(Request<ReportQueryDto> request, string timeZone);
    }
}
