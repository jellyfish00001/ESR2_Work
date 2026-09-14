using ERS.DTO;

namespace ERS.DTO.StringEncrypt
{
    /// <summary>
    /// 設定檔字串加密
    /// </summary>
    public interface IStringEncryptService
    {
        Result<string> Encrypt(StringEncryptDto request);
    }
}
