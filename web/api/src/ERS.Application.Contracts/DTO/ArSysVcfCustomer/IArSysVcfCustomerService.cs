using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysSdCustomer;

namespace ERS.DTO.ArSysVcfCustomer
{
    /// <summary>
    /// 客戶代碼主檔應用服務
    /// </summary>
    public interface IArSysVcfCustomerService
    {
        Task<Result<List<ArSysSdCustomerDto>>> GetPageArSysVcfCustomer(Request<ArSysSdCustomerDto> request);
        Task<byte[]> GetArSysVcfCustomerExcel(Request<ArSysSdCustomerDto> request);
        Task<Result<List<string>>> GetCompanyCodes();
    }
}
