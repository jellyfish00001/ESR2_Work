using ERS.DTO;
using ERS.DTO.Auditor;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IAuthUserCompanyDomainService : IDomainService
    {
        Task<Result<List<AuthUserCompanyDTO>>> GetUserCompanyAll(Request<AuthUserCompanyDTO> request,string userid);
        Task<Result<string>> RemoveUserCompay(AuthUserCompanyDTO request, string userid);
        Task<Result<string>> AddUserCompay(AuthUserCompanyDTO request, string userid);
        Task<Result<string>> EditUserCompay(AuthUserCompanyDTO request, string userid);
    }
}