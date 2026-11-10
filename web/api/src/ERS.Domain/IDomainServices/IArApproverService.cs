using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArApprover;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款簽核人主檔應用服務
    /// </summary>
    public interface IArApproverService
    {
        Task<Result<List<ArApproverDto>>> GetPageArApprover(Request<ArApproverParamDto> request);
        Task<Result<string>> AddArApprover(ArApproverParamDto request, string userId);
        Task<Result<string>> EditArApprover(ArApproverParamDto request, string userId);
        Task<Result<string>> DeleteArApprover(List<string> request);
    }
}
