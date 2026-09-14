using ERS.DTO;
using ERS.DTO.AppConfig;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class AppConfigController : BaseController
    {
        private IAppConfigNewService _appConfigNewService;

        public AppConfigController(IAppConfigNewService AppConfigNewService)
        {
            _appConfigNewService = AppConfigNewService;
        }

        /// <summary>
        /// Appconfig 特殊公司別判斷邏輯
        /// </summary>
        [HttpPost("checkcCmpanyValue")]

        public Task<bool> GetValueBycompany(string key, string company)
        {
            return _appConfigNewService.GetValueBycompany(key, company);
        }

        [HttpPost("GetValueByKey")]
        public Task<Result<string>> GetValueBykey(string key)
        {
            return _appConfigNewService.GetValueBykey(key);
        }

        [HttpGet("GetNoNeedCheckBankCompany")]
        public Task<Result<string>> GetNoNeedCheckBankCompany()
        {
            return _appConfigNewService.GetNoNeedCheckBankCompany();
        }

        [HttpGet("GetVCFCodeMaintainGroup")]
        public Task<Result<string>> getVCFCodeMaintainGroup(string company)
        {
            return _appConfigNewService.getVCFCodeMaintainGroup( company);
        }
    }
}
