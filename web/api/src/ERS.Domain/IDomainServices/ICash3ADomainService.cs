using ERS.Application.Contracts.DTO.Application;
using ERS.DTO;
using ERS.DTO.Report;
using ERS.Entities;
using Microsoft.AspNetCore.Http;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface ICash3ADomainService : IDomainService
    {
        //查询未冲账数据
        Task<Result<List<DeferredDto>>> DeferredQuery(string user, string company, string category);
        Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token, string status = "P");
        Task<Result<string>> GetAdvanceRemindCompanyInfo();
        Task<Result<List<DeferredDto>>> GetAdvancePaymentList(Request<ReportQueryDto> request, string timeZone);
        Task<XSSFWorkbook> DownloadAdvancePaymentList(Request<ReportQueryDto> request, string timeZone);
        CashHead TransformAndSetData(IFormCollection formCollection, string user);
    }
}
