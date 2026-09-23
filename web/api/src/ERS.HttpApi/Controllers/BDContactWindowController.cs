using ERS.DTO;
using ERS.DTO.BDContactWindow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class BDContactWindowController : BaseController
    {
        private IBDContactWindowService _BDContactWindowService;
        public BDContactWindowController(IBDContactWindowService BDContactWindowServic)
        {
            _BDContactWindowService = BDContactWindowServic;
        }

        /// <summary>
        /// IT 聯絡窗口清單
        /// </summary>
        [HttpPost("list")]
        public async Task<Result<List<ContactWindowDto>>> GetProxyList([FromBody] Request<ContactWindowDto> request)
        {
            return await _BDContactWindowService.GetContactWindowPeopleList(request);
        }
    }
}