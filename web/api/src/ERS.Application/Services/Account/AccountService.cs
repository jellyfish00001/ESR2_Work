using ERS.DTO;
using ERS.DTO.Account;
using ERS.DTO.CashCarryDetail;
using ERS.DTO.Payment;
using ERS.IDomainServices;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
namespace ERS.Services.Account
{
    public class AccountService : ApplicationService, IAccountService
    {
        private IAccountDomainService _AccountDomainService;
        private IApprovalFlowDomainService _approvalFlowDomainService;
        public AccountService(IAccountDomainService AccountDomainService,
            IApprovalFlowDomainService approvalFlowDomainService)
        {
            _AccountDomainService = AccountDomainService;
            _approvalFlowDomainService = approvalFlowDomainService;
        }
        public async Task<Result<List<string>>> GetQueryBanks(string company)
        {
            return await _AccountDomainService.QueryBanks(company);
        }
        public async Task<Result<List<string>>> GetBanksBySite(string company)
        {
            var result = await _AccountDomainService.QueryBanks(company);
            result.data.Add("Cash");//固定添加一个CASH
            return result;
        }
        public async Task<Result<List<BankCodeNameDto>>> GetBanksWithCode(string company)
        {
            return await _AccountDomainService.QueryBanksWithCode(company);
        }
        public async Task<Result<List<QueryPostingDto>>> GetPageAccountReceipts(Request<QueryFormParamDto> parameters)
        {
            return await _AccountDomainService.QueryPageAccountReceipts(parameters);
        }
        public async Task<Result<string>> GenerateAccountList(QueryFormDto queryFormDto, string userId)
        {
            return await _AccountDomainService.GenerateAccountList(queryFormDto, userId);
        }
        public async Task<Result<string>> UpdateAccountList(QueryFormDto queryFormDto, string userId)
        {
            return await _AccountDomainService.UpdateAccountList(queryFormDto, userId);
        }
        public async Task<Result<List<GenerateFormDto>>> GetPageAccountList(Request<GenerateFormParamDto> parameters)
        {
            return await _AccountDomainService.QueryPageAccountList(parameters);
        }
        public async Task<Result<string>> BatchDeleteAccountlist(List<string> carryno)
        {
            return await _AccountDomainService.BatchDeleteAccountlist(carryno);
        }
        public async Task<byte[]> DownloadAccountList(Request<QueryPaymentDto> request, string userId, string allPage)
        {
            return await _AccountDomainService.DownloadAccountList(request, userId, allPage);
        }
        public async Task<Result<ExcelDto<CarryDetailDto>>> GetCarryDetailExcelData(string carryno)
        {
            return await _AccountDomainService.GetCarryDetailExcelData(carryno);
        }
        public async Task<Result<string>> SaveAccountInfo(string rno, string userId)
        {
            return await _AccountDomainService.SaveAccountInfo(rno, userId);
        }
        public async Task<Result<AccountHeadReportDataDto>> HeadReport(Request<QueryPaymentDto> request, string userId, string timeZone)
        {
            return await _AccountDomainService.HeadReport(request,userId,timeZone);
        }

        public async Task<Result<List<AccountDetailDto>>> DetailReport(AccountQueryDto request)
        {
            return await _AccountDomainService.DetailReport(request);
        }
        public async Task<byte[]> ExportDetailReport(AccountQueryDto request)
        {
            return await _AccountDomainService.ExportDetailReport(request);
        }
        /// <summary>
        /// 同意
        /// </summary>
        public async Task<Result<string>> Approve(EntrySignParamDto parm)
        {
            return await _approvalFlowDomainService.BatchApprovePost(parm);
        }
        public async Task<Result<string>> Reject(EntrySignParamDto parm)
        {
            return await _approvalFlowDomainService.BatchRejectPost(parm);
        }

        public async Task<Result<List<CashCarryDto>>> HeadReportAll(Request<QueryPaymentDto> request, string userId)
        {
            return await _AccountDomainService.HeadReportAll(request, userId);
        }

        public async Task<Result<string>> UpdateCashCarryStatus(Request<CashCarryStatusDto> request, string userId)
        {
            return await _AccountDomainService.UpdateCashCarryStatus(request,userId);
        }

    }
}