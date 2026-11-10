using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysAccount;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款帳號主檔應用服務
    /// </summary>
    public interface IArSysAccountService
    {
        Task<Result<List<QueryArSysAccountDto>>> GetPageArSysAccount(Request<ArSysAccountParamDto> request);
        Task<Result<string>> AddArSysAccount(ArSysAccountParamDto request, string userId);
        Task<Result<string>> EditArSysAccount(ArSysAccountParamDto request, string userId);
        Task<Result<string>> DeleteArSysAccount(ArSysAccountParamDto request);
        Task<byte[]> GetArSysAccountExcel(Request<ArSysAccountParamDto> request);
        Task<Result<ExcelDto<QueryArSysAccountDto>>> GetArSysAccountExcelData(Request<ArSysAccountParamDto> request);
    }
}
