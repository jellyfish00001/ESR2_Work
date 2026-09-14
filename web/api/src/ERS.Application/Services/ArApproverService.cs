using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArApprover;
using ERS.IDomainServices;
using Volo.Abp.Application.Services;

namespace ERS.Services
{
    public class ArApproverService : ApplicationService, IArApproverService
    {
        private readonly IArApproverDomainService _arApproverDomainService;

        public ArApproverService(IArApproverDomainService arApproverDomainService)
        {
            _arApproverDomainService = arApproverDomainService;
        }

        public async Task<Result<List<ArApproverDto>>> GetPageArApprover(Request<ArApproverParamDto> request)
        {
            return await _arApproverDomainService.GetPageArApprover(request);
        }

        public async Task<Result<string>> AddArApprover(ArApproverParamDto request, string userId)
        {
            return await _arApproverDomainService.AddArApprover(request, userId);
        }

        public async Task<Result<string>> EditArApprover(ArApproverParamDto request, string userId)
        {
            return await _arApproverDomainService.EditArApprover(request, userId);
        }

        public async Task<Result<string>> DeleteArApprover(ArApproverParamDto request)
        {
            return await _arApproverDomainService.DeleteArApprover(request);
        }
    }
}
