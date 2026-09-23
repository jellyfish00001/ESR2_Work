using System.Threading.Tasks;
namespace ERS.DTO.AppConfig;
public interface IAppConfigNewService
{
    Task<bool> GetValueBycompany(string key, string company);
    Task<Result<string>> GetValueBykey(string key);
    Task<Result<string>> GetNoNeedCheckBankCompany();
    Task<Result<string>> getVCFCodeMaintainGroup(string company);

}
