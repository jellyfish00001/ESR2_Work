using ERS.DTO;
using ERS.DTO.FinApprover;
using ERS.DTO.Finreview;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.IDomainServices
{
    public interface IFinApproverDomainService
    {
        Task<Result<List<FinApproverDto>>> QueryPageFinApprover(Request<FinApproverParamsDto> request);
        Task<Result<string>> AddFinApprover(AddFinApproverDto request, string userId);
        Task<Result<string>> EditFinApprover(FinApproverDto request, string userId);
        Task<Result<string>> DeleteFinApprover(List<Guid?> ids);
        Task<bool> IsExistFinApprover(AddFinApproverDto input);
        Task<Result<List<FinApproverDto>>> GetFinApprover(string company, string category, string dept, string type);
        Task<Result<List<FinApproverDto>>> GetPostReviewApprover(string company, string category, string dept, string type);

        Task<Result<IList<FinSignerDto>>> GetFinance(string user, string company);
        Task<Result<bool>> IsAccountantOrNot(string user);

    }
}
