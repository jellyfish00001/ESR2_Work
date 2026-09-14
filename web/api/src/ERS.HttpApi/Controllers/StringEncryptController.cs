#if DEBUG
using ERS.DTO;
using ERS.DTO.StringEncrypt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
    /// <summary>
    /// 設定檔字串加密（僅 DEBUG；產出密文寫入 appsettings）
    /// </summary>
    [AllowAnonymous]
    [Route("api/[controller]")]
    public class StringEncryptController : BaseController
    {
        private readonly IStringEncryptService _stringEncryptService;

        public StringEncryptController(IStringEncryptService stringEncryptService)
        {
            _stringEncryptService = stringEncryptService;
        }

        /// <summary>
        /// 將明文加密為密文
        /// </summary>
        [HttpPost("encrypt")]
        public Result<string> Encrypt([FromBody] StringEncryptDto request)
        {
            return _stringEncryptService.Encrypt(request);
        }
    }
}
#endif
