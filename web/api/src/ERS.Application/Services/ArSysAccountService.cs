using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysAccount;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Http;
using Volo.Abp.Application.Services;

namespace ERS.Services
{
    public class ArSysAccountService : ApplicationService, IArSysAccountService
    {
        private IArSysAccountDomainService _ArSysAccountDomainService;
        
        public ArSysAccountService(IArSysAccountDomainService ArSysAccountDomainService)
        {
            _ArSysAccountDomainService = ArSysAccountDomainService;
        }

        public async Task<Result<List<QueryArSysAccountDto>>> GetPageArSysAccount(Request<ArSysAccountParamDto> request)
        {
            return await _ArSysAccountDomainService.QueryPageArSysAccount(request,false);
        }

        public async Task<Result<string>> AddArSysAccount(ArSysAccountParamDto request, string userId)
        {
            return await _ArSysAccountDomainService.AddArSysAccount(request, userId);
        }

        public async Task<Result<string>> EditArSysAccount(ArSysAccountParamDto request, string userId)
        {
            return await _ArSysAccountDomainService.EditArSysAccount(request, userId);
        }

        public async Task<Result<string>> DeleteArSysAccount(ArSysAccountParamDto request)
        {
            return await _ArSysAccountDomainService.DeleteArSysAccount(request);
        }

        public async Task<byte[]> GetArSysAccountExcel(Request<ArSysAccountParamDto> request)
        {
            return await _ArSysAccountDomainService.GetArSysAccountExcel(request);
        }

        public async Task<Result<ExcelDto<QueryArSysAccountDto>>> GetArSysAccountExcelData(Request<ArSysAccountParamDto> request)
        {
            return await _ArSysAccountDomainService.GetArSysAccountExcelData(request);
        }
    }
}
