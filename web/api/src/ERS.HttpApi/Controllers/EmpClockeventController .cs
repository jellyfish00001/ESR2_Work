using ERS.DTO;
using ERS.DTO.EmpClockevent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class EmpClockeventController : BaseController
    {
        private IEmpClockeventService _empClockeventServicee;

        public EmpClockeventController(IEmpClockeventService EmpClockeventService)
        {
            _empClockeventServicee = EmpClockeventService;
        }

        [HttpGet("GetEmplidClock")]

        public async Task<Result<EmpClockeventDto>> GetEmplidClock(string emplid, string baselineDate)
        {
            return await _empClockeventServicee.GetEmplidClock(emplid, baselineDate);
        }

        [HttpGet("GetEmplidClockList")]

        public async Task<Result<List<EmpClockeventDto>>> GetEmplidClockList(string emplid, string baselineDate)
        {
            return await _empClockeventServicee.GetEmplidClockList(emplid, baselineDate);
        }
    }
}