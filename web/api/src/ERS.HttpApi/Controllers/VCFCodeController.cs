using ERS.DTO.VcfCode;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class VCFCodeController : BaseController
    {
        private IVCFCodeService _vcfCodeService;

        public VCFCodeController(IVCFCodeService VcfCodeService)
        {
            _vcfCodeService = VcfCodeService;
        }

        /// <summary>
        /// 判断从vcfcode抓取的公司別是否有vcfcode
        /// </summary>
        [HttpPost("VcfCodeIsExit")]

        public Task<bool> VcfCodeIsExit(string company, string payeeId)
        {
            return _vcfCodeService.VcfCodeIsExit( company, payeeId);
        }
    }
}

