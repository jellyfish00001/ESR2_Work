using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.DTO.ArApprover
{
    public interface IArApproverService
    {
        Task<Result<List<ArApproverDto>>> GetPageArApprover(Request<ArApproverParamDto> request);
        Task<Result<string>> AddArApprover(ArApproverParamDto request, string userId);
        Task<Result<string>> EditArApprover(ArApproverParamDto request, string userId);
        Task<Result<string>> DeleteArApprover(ArApproverParamDto request);
    }
}
