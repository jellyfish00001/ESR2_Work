using ERS.Application.Contracts.DTO.Application;
using ERS.DTO;
using ERS.DTO.Application.CashX;
using ERS.Entities;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface ICashXDomainService : IDomainService
    {
        Task<Result<string>> GenerateSummary(SummaryInfoDto summaryInfo);
        Task<Result<List<ApplyInfoDto>>> GetApplyInfoFromExcel(IFormFile excelFile, List<XZCompanyDto> companyList);
        Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token, string status = "P");
        Task<Result<string>> UpdateDetailAmounts(IFormCollection formCollection, string user);
        Task<Result<string>> UpdateHeadFile(IFormCollection formCollection, string user);
        Task<List<CashHead>> TransformAndSetData(IFormCollection formCollection, string user, string status);
        Task<Result<List<CashXTemplateListItemDto>>> GetCashXTemplateList(string userId);
        Task<Result<string>> DeleteCashXTemplate(string rno, string userId);
    }
}