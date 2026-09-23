using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class HolidayController : BaseController
    {
        private IHolidayDomainService _holidayDomainService;

        public HolidayController(IHolidayDomainService holidayDomainService)
        {
            _holidayDomainService = holidayDomainService;
        }

        [HttpPost("check")]
        public async Task<bool> checkHoliday([FromForm] string company, [FromForm] DateTime date) => await _holidayDomainService.CheckHolidayByCompany(company, date);
    }
}
