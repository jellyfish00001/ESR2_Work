using ERS.DTO.CashCarryDetail;
using ERS.DTO.Payment;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.DTO.Account
{
    public interface IAccountService
    {
        Task<Result<List<string>>> GetQueryBanks(string company);
        Task<Result<List<QueryPostingDto>>> GetPageAccountReceipts(Request<QueryFormParamDto> parameters);
        Task<Result<string>> GenerateAccountList(QueryFormDto queryFormDto, string userId);
        Task<Result<string>> UpdateAccountList(QueryFormDto queryFormDto, string userId);
        Task<Result<List<GenerateFormDto>>> GetPageAccountList(Request<GenerateFormParamDto> parameters);
        Task<Result<string>> BatchDeleteAccountlist(List<string> carryno);
        Task<byte[]> DownloadAccountList(Request<QueryPaymentDto> request, string userId, string allPage);
        Task<Result<ExcelDto<CarryDetailDto>>> GetCarryDetailExcelData(string carryno);
        Task<Result<string>> SaveAccountInfo(string rno, string userId);
        Task<Result<List<string>>> GetBanksBySite(string company);
        Task<Result<List<BankCodeNameDto>>> GetBanksWithCode(string company);
        Task<Result<AccountHeadReportDataDto>> HeadReport(Request<QueryPaymentDto> request, string userId, string timeZone);
        Task<Result<List<AccountDetailDto>>> DetailReport(AccountQueryDto request);
        Task<byte[]> ExportDetailReport(AccountQueryDto request);
        Task<Result<string>> Approve(EntrySignParamDto parm);
        Task<Result<string>> Reject(EntrySignParamDto parm);
        Task<Result<List<CashCarryDto>>> HeadReportAll(Request<QueryPaymentDto> request, string userId);
        Task<Result<string>> UpdateCashCarryStatus(Request<CashCarryStatusDto> request, string userId);
    }
}