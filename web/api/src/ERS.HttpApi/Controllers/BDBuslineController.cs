
using ERS.DTO;
using ERS.DTO.BDAccount;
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
    public class BDBuslineController : BaseController
    {
        private IBDBuslineService _BDBuslineService;

        public BDBuslineController(
             IBDBuslineService BDBuslineService
        )
        {
            _BDBuslineService = BDBuslineService;
        }

        [HttpGet("queryAll")]
        public async Task<Result<List<BDBuslineDto>>> QueryAllList()
        {
            return await _BDBuslineService.QueryAllList();
        }
    }
}