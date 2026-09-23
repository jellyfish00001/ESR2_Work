using ERS.DTO.Auditor;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.DTO.Auth
{
    public interface IAuthService
    {
        Task<List<string>> QueryMenus(string userId);

        Task<string> GetIDMToken();

        Task<bool> IsUserAuthorized(string userId, string apikey);

        Task<List<string>> GetCompanys(string userId);

        /// <summary>
        /// 角色權限管理可維護公司（Admin / FinanceAdmin / AR_FinanceAdmin）
        /// </summary>
        Task<List<string>> GetUserRoleManageableCompanys(string userId);

        Task<List<string>> GetAllCompanys();

        Task<bool> IsAuthRole(string userId, List<string> roleKeys);
        Task<Result<string>> GetAppConfig(string key);
        Task<Result<string>> GetCompanyByUserid(string userid);
        Task<Result<List<AuthUserCompanyDTO>>> GetUserCompanyAll(Request<AuthUserCompanyDTO> request , string userid);
        Task<Result<string>> RemoveUserCompay(AuthUserCompanyDTO request,string userid);
        Task<Result<string>> AddUserCompay(AuthUserCompanyDTO request, string userid);
        Task<Result<string>> EditUserCompay(AuthUserCompanyDTO request, string userid);
        Task<Result<string>> AddUserRole(AuthUserRoleDTO request, string userId);
        Task<Result<string>> UpdateUserRole(AuthUserRoleDTO request, string userId);
        Task<Result<string>> RemoveUserRole(string id, string userId);
        Task<Result<List<AuthUserRoleDTO>>> GetUserRoleData(Request<AuthUserRoleDTO> model, string userid);
        Task<List<string>> GetRoles(string userId);

        /// <summary>
        /// 依公司別取得可指派角色清單
        /// </summary>
        Task<List<string>> GetRolesByCompany(string userId, string company);
    }
}