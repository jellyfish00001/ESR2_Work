using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Application.Contracts.DTO.Application;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.Application.CashX;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Http;
using Volo.Abp.Application.Services;
namespace ERS.Services.Application
{
    public class CashXService : ApplicationService, ICashXService
    {
        private ICashXDomainService _CashXDomainService;
        private IApprovalDomainService _ApprovalDomainService;
        private IApplicationDomainService _ApplicationDomainService;
        public CashXService(
            ICashXDomainService CashXDomainService,
            IApprovalDomainService ApprovalDomainService,
            IApplicationDomainService ApplicationDomainService)
        {
            _CashXDomainService = CashXDomainService;
            _ApprovalDomainService = ApprovalDomainService;
            _ApplicationDomainService = ApplicationDomainService;
        }
        public Task<Result<string>> GenerateSummary(SummaryInfoDto summaryInfo)
        {
            return _CashXDomainService.GenerateSummary(summaryInfo);
        }
        public async Task<Result<int>> IsApplicant(string rno, string user, string token)
        {
            return await _ApprovalDomainService.IsApplicant(rno, user, token);
        }
        public Task<Result<List<ApplyInfoDto>>> GetApplyInfoFromExcel(IFormFile excelFile, List<XZCompanyDto> companyList)
        {
            return _CashXDomainService.GetApplyInfoFromExcel(excelFile, companyList);
        }
        public async Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token) => await _CashXDomainService.Submit(formCollection, user, token, "P");
        public async Task<Result<CashResult>> Keep(IFormCollection formCollection, string user, string token) => await _CashXDomainService.Submit(formCollection, user, token, "T");
        public async Task<Result<string>> CashApplyCopy(List<string> rnoList, string user, string token) => await _ApplicationDomainService.CashApplyCopy(rnoList, user, token);
        public async Task<Result<string>> UpdateDetailAmounts(IFormCollection formCollection, string user) => await _CashXDomainService.UpdateDetailAmounts(formCollection, user);
        public async Task<Result<string>> UpdateHeadFile(IFormCollection formCollection, string user) => await _CashXDomainService.UpdateHeadFile(formCollection, user);
        public async Task<Result<List<CashXTemplateListItemDto>>> GetCashXTemplateList(string userId) => await _CashXDomainService.GetCashXTemplateList(userId);
        public Task<Result<string>> DeleteCashXTemplate(string rno, string userId) => _CashXDomainService.DeleteCashXTemplate(rno, userId);
    }
}