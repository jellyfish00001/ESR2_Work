using ERS.DTO;
using ERS.DTO.Account;
using ERS.DTO.CashCarryDetail;
using ERS.DTO.Payment;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IAccountDomainService : IDomainService
    {
        Task<Result<List<string>>> QueryBanks(string company);
        Task<Result<List<BankCodeNameDto>>> QueryBanksWithCode(string company);
        Task<Result<List<QueryPostingDto>>> QueryPageAccountReceipts(Request<QueryFormParamDto> parameters);
        Task<Result<string>> GenerateAccountList(QueryFormDto queryFormDto, string userId);
        Task<Result<string>> UpdateAccountList(QueryFormDto queryFormDto, string userId);
        Task<Result<List<GenerateFormDto>>> QueryPageAccountList(Request<GenerateFormParamDto> parameters);
        Task<Result<string>> BatchDeleteAccountlist(List<string> carryno);
        Task<byte[]> DownloadAccountList(Request<QueryPaymentDto> request, string userId, string allPage);
        Task<Result<string>> SaveAccountInfo(string rno, string userId);
        Task<Result<ExcelDto<CarryDetailDto>>> GetCarryDetailExcelData(string carryno);
        Task<Result<AccountHeadReportDataDto>> HeadReport(Request<QueryPaymentDto> request, string userId, string timeZone);
        Task<Result<List<AccountDetailDto>>> DetailReport(AccountQueryDto request);
        Task<byte[]> ExportDetailReport(AccountQueryDto request);

        // ?J??W?????
        Task<Result<List<CashCarryDto>>> HeadReportAll(Request<QueryPaymentDto> request, string userId);
        Task<Result<string>> UpdateCashCarryStatus(Request<CashCarryStatusDto> request, string userId);

    }
}