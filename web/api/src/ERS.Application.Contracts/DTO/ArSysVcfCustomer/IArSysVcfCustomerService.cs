using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;

namespace ERS.DTO.ArSysVcfCustomer
{
    /// <summary>
    /// 客戶代碼主檔應用服務
    /// </summary>
    public interface IArSysVcfCustomerService
    {
        Task<Result<List<ArSysVcfCustomerDto>>> GetPageArSysVcfCustomer(Request<ArSysVcfCustomerDto> request);
        Task<byte[]> GetArSysVcfCustomerExcel(Request<ArSysVcfCustomerDto> request);
    }
}
