using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysVcfCustomer;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 客戶代碼主檔領域服務
    /// </summary>
    public interface IArSysVcfCustomerDomainService : IDomainService
    {
        Task<Result<List<ArSysVcfCustomerDto>>> QueryPageArSysVcfCustomer(Request<ArSysVcfCustomerDto> request, bool nopage);
        Task<byte[]> GetArSysVcfCustomerExcel(Request<ArSysVcfCustomerDto> request);
    }
}
