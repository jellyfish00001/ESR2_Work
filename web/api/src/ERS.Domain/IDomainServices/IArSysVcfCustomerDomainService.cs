using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysSdCustomer;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 客戶代碼主檔領域服務
    /// </summary>
    public interface IArSysVcfCustomerDomainService : IDomainService
    {
        Task<Result<List<ArSysSdCustomerDto>>> QueryPageArSysVcfCustomer(Request<ArSysSdCustomerDto> request, bool nopage);
        Task<byte[]> GetArSysVcfCustomerExcel(Request<ArSysSdCustomerDto> request);
        Task<Result<List<string>>> GetCompanyCodes();
    }
}
