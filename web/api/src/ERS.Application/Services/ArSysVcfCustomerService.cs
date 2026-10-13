using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysSdCustomer;
using ERS.DTO.ArSysVcfCustomer;
using ERS.IDomainServices;
using Volo.Abp.Application.Services;

namespace ERS.Services
{
    /// <summary>
    /// 客戶代碼主檔應用服務
    /// </summary>
    public class ArSysVcfCustomerService : ApplicationService, IArSysVcfCustomerService
    {
        private readonly IArSysVcfCustomerDomainService _arSysVcfCustomerDomainService;

        public ArSysVcfCustomerService(IArSysVcfCustomerDomainService arSysVcfCustomerDomainService)
        {
            _arSysVcfCustomerDomainService = arSysVcfCustomerDomainService;
        }

        /// <summary>
        /// 客戶代碼主檔分頁查詢
        /// </summary>
        public async Task<Result<List<ArSysSdCustomerDto>>> GetPageArSysVcfCustomer(Request<ArSysSdCustomerDto> request)
        {
            return await _arSysVcfCustomerDomainService.QueryPageArSysVcfCustomer(request, false);
        }

        /// <summary>
        /// 下載客戶代碼主檔
        /// </summary>
        public async Task<byte[]> GetArSysVcfCustomerExcel(Request<ArSysSdCustomerDto> request)
        {
            return await _arSysVcfCustomerDomainService.GetArSysVcfCustomerExcel(request);
        }

        /// <summary>
        /// 公司別下拉選項
        /// </summary>
        public async Task<Result<List<string>>> GetCompanyCodes()
        {
            return await _arSysVcfCustomerDomainService.GetCompanyCodes();
        }
    }
}
