using ERS.DTO;
using ERS.DTO.AppConfig;
using ERS.IRepositories;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
namespace ERS.Services.Auth
{
    public class AppConfigNewService : ApplicationService, IAppConfigNewService
    {

        private IAppConfigRepository _appConfigRepository;
        public AppConfigNewService(
            IAppConfigRepository appConfigRepository
        )
        {
            _appConfigRepository = appConfigRepository;
        }

        // 公司使用英里
        public async Task<bool> GetValueBycompany(string key, string company)
        {
            // 獲取 companyList 設定值，並從中取得 Value
            var companyList = await _appConfigRepository.GetValue(key);
            string value = companyList?.value;

            if (!string.IsNullOrEmpty(value))
            {
                // 使用逗號分割字串，轉換為資料集
                var valuesArray = value.Split(',');

                // 判斷 company 是否存在於分割後的陣列中
                if (valuesArray.Contains(company))
                {
                    return true; // 匹配成功
                }
            }

            // 如果 value 為空或者未找到匹配結果，返回 false
            return false;
        }

        public async Task<Result<string>> GetValueBykey(string key)
        {
            var appconfigData = await _appConfigRepository.GetValue(key);
            if (appconfigData is null)
            {
                return ResultHelper.Error(new Result<string>(), "noData");
            }

            return ResultHelper.Success(appconfigData.value, "Success");
        }

        public async Task<Result<string>> getVCFCodeMaintainGroup(string company)
        {
            Result<string> result = new Result<string>();
            var data = (await _appConfigRepository.getVCFCodeMaintainGroup("maintain_group", company));
            var data2 = (await _appConfigRepository.getVCFCodeMaintainGroup("maintain_templateFile", company));
            result.data = data;
            result.message = data2;
            return result;

        }

        public async Task<Result<string>> GetNoNeedCheckBankCompany()
        {
            Result<string> result = new Result<string>();
            var data =  (await _appConfigRepository.GetNoNeedCheckBankCompany());
            result.data = data;
            result.status = 1;
            return result;

        }
    }
}