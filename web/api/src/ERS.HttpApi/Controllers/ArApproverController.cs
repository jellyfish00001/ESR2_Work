using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Attribute;
using ERS.DTO;
using ERS.DTO.ArApprover;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class ArApproverController : BaseController
    {
        private readonly IArApproverService _arApproverService;

        public ArApproverController(IArApproverService arApproverService)
        {
            _arApproverService = arApproverService;
        }

        [HttpPost("query")]
        //[Permission("ers.ArApprover.View")]
        public async Task<Result<List<ArApproverDto>>> GetPageArApprover([FromBody] Request<ArApproverParamDto> request)
        {
            return await _arApproverService.GetPageArApprover(request);
        }

        [HttpPost("add")]
        //[Permission("ers.ArApprover.Add")]
        public async Task<Result<string>> AddArApprover([FromBody] ArApproverParamDto request)
        {
            return await _arApproverService.AddArApprover(request, this.userId);
        }

        [HttpPost("edit")]
        //[Permission("ers.ArApprover.Edit")]
        public async Task<Result<string>> EditArApprover([FromBody] ArApproverParamDto request)
        {
            return await _arApproverService.EditArApprover(request, this.userId);
        }

        [HttpPost("delete")]
        //[Permission("ers.ArApprover.Delete")]
        public async Task<Result<string>> DeleteArApprover([FromBody] List<string> request)
        {
            return await _arApproverService.DeleteArApprover(request);
        }
    }
}
