using ERS.DTO;
using ERS.DTO.CashFile;
using ERS.DTO.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]

    public class CashFileController : BaseController
    {
        private ICashFileService _cashFileService;
        public CashFileController(ICashFileService cashFileService)
        {
            _cashFileService = cashFileService;
        }

        [HttpGet("query")]
        public async Task<Result<List<CashFileDto>>> GetQuery(string rno)
        {
            return await _cashFileService.GetQuery(rno);
        }

        [HttpPost("FileUpdate")]
        public async Task<Result<string>> updateDeanWay([FromBody] Request<UpdateFileRequestDto> request)
        {
            return await _cashFileService.update(request, this.userId);
        }

        [HttpPost("SupplementFile")]
        public async Task<Result<string>> SupplementFile([FromForm] IFormFile file, [FromForm] string rno)
        {
            return await _cashFileService.SupplementFile(file,rno, this.userId);
        }

        [HttpPost("UploadCashFile")]
        public async Task<Result<string>> UploadFile([FromForm] IFormCollection formCollection, [FromForm] string rno)
        {
            return await _cashFileService.UploadFile(formCollection, rno, this.userId);
        }

        [HttpGet("isDeanWay")]
        public async Task<bool> isDeanWay([FromQuery] string rno)
        {
            return await _cashFileService.isDeanWay(rno);
        }
    }
}