using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysAccount;
using Microsoft.AspNetCore.Http;

namespace ERS.IDomainServices
{
    public interface IArSysAccountDomainService
    {
        Task<Result<List<QueryArSysAccountDto>>> QueryPageArSysAccount(Request<ArSysAccountParamDto> request, bool nopage);
        Task<Result<string>> AddArSysAccount(ArSysAccountParamDto request, string userId);
        Task<Result<string>> EditArSysAccount(ArSysAccountParamDto request, string userId);
        Task<Result<string>> DeleteArSysAccount(ArSysAccountParamDto request);
        Task<byte[]> GetArSysAccountExcel(Request<ArSysAccountParamDto> request);
        Task<Result<ExcelDto<QueryArSysAccountDto>>> GetArSysAccountExcelData(Request<ArSysAccountParamDto> request);
    }
}
