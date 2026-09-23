using ERS.DTO;
using ERS.DTO.StringEncrypt;
using Volo.Abp.Application.Services;
using Volo.Abp.Security.Encryption;

namespace ERS.Services
{
    /// <summary>
    /// 設定檔字串加密
    /// </summary>
    public class StringEncryptService : ApplicationService, IStringEncryptService
    {
        private readonly IStringEncryptionService _stringEncryptionService;

        public StringEncryptService(IStringEncryptionService stringEncryptionService)
        {
            _stringEncryptionService = stringEncryptionService;
        }

        /// <summary>
        /// 將明文加密為可寫入 appsettings 的密文
        /// </summary>
        public Result<string> Encrypt(StringEncryptDto request)
        {
            Result<string> result = new Result<string>();
            if (request == null || string.IsNullOrWhiteSpace(request.plainText))
            {
                return ResultHelper.Error(result, "plainText is required");
            }

            string cipherText = _stringEncryptionService.Encrypt(request.plainText.Trim());
            return ResultHelper.Success(cipherText, "Success");
        }
    }
}
