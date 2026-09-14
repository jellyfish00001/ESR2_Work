using ERS.DTO;
using ERS.DTO.TransportationCorp;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    public class TransportationCorpController : BaseController
    {
        private readonly ITransportationCorpDomainService _transCorpDomainService;

        public TransportationCorpController(ITransportationCorpDomainService transportationCorpDomainService)
        {
            _transCorpDomainService = transportationCorpDomainService;
        }

        [HttpPost("view")]
        public async Task<Result<List<TransportationCorpDto>>> Search([FromBody] Request<TransportationCorpDto> model)
        {
            return await _transCorpDomainService.Search(model.data.unifiedNo, model.data.name, model.pageIndex, model.pageSize);
        }

        [HttpGet("list")]
        public async Task<Result<List<TransportationCorpDto>>> GetAllData(string invType) => await _transCorpDomainService.GetAllData(invType);
    }
}
