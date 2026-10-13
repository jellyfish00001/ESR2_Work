
using Abp.Domain.Services;
using ERS.DTO;
using ERS.DTO.Auditor;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IDomainServices
{
    public interface IAuthDomainService : IDomainService
    {
        Task<List<string>> QueryMenus(string userId);

        Task<string> GetIDMToken();

        Task<bool> IsUserAuthorized(string userId, string apikey);

        Task<List<string>> GetCompanys(string userId);

        /// <summary>
        /// 角色權限管理可維護公司（Admin / FinanceAdmin / AR_FinanceAdmin）
        /// </summary>
        Task<List<string>> GetUserRoleManageableCompanys(string userId);

        /// <summary>
        /// 是否具繳款管理角色（Admin / AR_Finance / AR_FinanceAdmin）
        /// </summary>
        Task<bool> IsArManageRole(string userId);

        Task<List<string>> GetAllCompanys();

        Task<bool> IsAuthRole(string userId, List<string> roleKeys);
        Task<Result<string>> GetAppConfig(string key);
        Task<Result<string>> GetCompanyByUserid(string userid);
        /// <summary>
        /// 取 user rolekey
        /// </summary>
        Task<List<string>> GetAssignableRoleKeys(string userId);

        /// <summary>
        /// 依選定公司下登入者所持角色，取得可指派 rolekey 清單
        /// </summary>
        Task<List<string>> GetAssignableRolesByCompany(string userId, string company);

        Task<Result<string>> AddUserRole(AuthUserRoleDTO modal, string userId);
        Task<Result<string>> UpdateUserRole(AuthUserRoleDTO modal, string userId);
        Task<Result<string>> RemoveUserRole(string id, string userId);
        Task<Result<List<AuthUserRoleDTO>>> GetUserRoleData(Request<AuthUserRoleDTO> model, string userId);
    }
}