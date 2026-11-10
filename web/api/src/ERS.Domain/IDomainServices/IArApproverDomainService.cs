using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArApprover;

namespace ERS.IDomainServices
{
    public interface IArApproverDomainService
    {
        Task<Result<List<ArApproverDto>>> GetPageArApprover(Request<ArApproverParamDto> request);
        Task<Result<string>> AddArApprover(ArApproverParamDto request, string userId);
        Task<Result<string>> EditArApprover(ArApproverParamDto request, string userId);
        Task<Result<string>> DeleteArApprover(List<string> request);
        Task<Result<List<ArApproverDto>>> GetPostReviewApprover(string company, string category, string dept, string type);
    }
}
