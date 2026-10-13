using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.Auditor;
using ERS.DTO.BDCompanyCategory;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model.MobileSign;
using Microsoft.Extensions.Configuration;
namespace ERS.DomainServices
{
    public class AuthDomainService : CommonDomainService, IAuthDomainService
    {
        private static readonly List<string> ArManageRoles = new List<string>
        {
            ERSConsts.UserRole.Admin.ToString(),
            ERSConsts.UserRole.AR_Finance.ToString(),
            ERSConsts.UserRole.AR_FinanceAdmin.ToString()
        };

        private IConfiguration _configuration;
        private IHttpClientFactory _HttpClient;
        private IAuthMenuRepository _authMenuRepository;
        private IAuthUserRoleRepository _authUserRoleRepository;
        private IAuthRoleMenuRepository _authRoleMenuRepository;
        private IAuthUserCompanyRepository _authUserCompanyRepository;
        private IAuthRoleApiRepository _authRoleApiRepository;
        private IAuthRoleRepository _authRoleRepository;
        private IAppConfigRepository _appConfigRepository;
        private IEmployeeInfoRepository _employeeInfoRepository;
        private IBDCompanySiteRepository _bDCompanySiteRepository;
        public IBDCompanyCategoryDomainService _iBDCompanyCategoryService;

        public AuthDomainService(
            IConfiguration configuration,
            IHttpClientFactory HttpClient,
            IAuthMenuRepository authMenuRepository,
            IAuthRoleMenuRepository authRoleMenuRepository,
            IAuthUserCompanyRepository authUserCompanyRepository,
            IAuthRoleApiRepository authRoleApiRepository,
            IAuthUserRoleRepository authUserRoleRepository,
            IAuthRoleRepository authRoleRepository,
            IAppConfigRepository appConfigRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IBDCompanySiteRepository bDCompanySiteRepository,
            IBDCompanyCategoryDomainService iBDCompanyCategoryService
        )
        {
            _configuration = configuration;
            _HttpClient = HttpClient;
            _authMenuRepository = authMenuRepository;
            _authUserRoleRepository = authUserRoleRepository;
            _authRoleMenuRepository = authRoleMenuRepository;
            _authUserCompanyRepository = authUserCompanyRepository;
            _authRoleApiRepository = authRoleApiRepository;
            _authRoleRepository = authRoleRepository;
            _appConfigRepository = appConfigRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _bDCompanySiteRepository = bDCompanySiteRepository;
            _iBDCompanyCategoryService = iBDCompanyCategoryService;
        }

        public Task<List<string>> GetCompanys(string userId)
        {
            List<string> roles = new List<string>()
            {
                ERSConsts.UserRole.Admin.ToString(),
                ERSConsts.UserRole.FinanceAdmin.ToString(),
                ERSConsts.UserRole.Finance.ToString(),
                ERSConsts.UserRole.AR_FinanceAdmin.ToString()
            };
            return _authUserRoleRepository.GetUserRoleCompanys(userId, roles);
        }

        /// <summary>
        /// 角色權限管理可維護公司（Admin / FinanceAdmin / AR_FinanceAdmin）
        /// </summary>
        public Task<List<string>> GetUserRoleManageableCompanys(string userId)
        {
            List<string> roles = new List<string>()
            {
                ERSConsts.UserRole.Admin.ToString(),
                ERSConsts.UserRole.FinanceAdmin.ToString(),
                ERSConsts.UserRole.AR_FinanceAdmin.ToString()
            };
            return _authUserRoleRepository.GetUserRoleCompanys(userId, roles);
        }

        /// <summary>
        /// 是否具繳款管理角色（Admin / AR_Finance / AR_FinanceAdmin）
        /// </summary>
        public async Task<bool> IsArManageRole(string userId)
        {
            return await IsAuthRole(userId, ArManageRoles);
        }

        public Task<List<string>> GetAllCompanys()
        {
            return _authUserCompanyRepository.GetAllCompanys();
        }

        public async Task<string> GetIDMToken()
        {
            string IDMToken = string.Empty;
            HttpClient httpClient = _HttpClient.CreateClient();
            //获取token
            var formData = new List<KeyValuePair<string, string>>
                {
                new KeyValuePair<string, string>("client_id", "ersww"),
                new KeyValuePair<string, string>("client_secret", _configuration.GetSection("IDM:client_secret").Value),
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("username","ers_to_autopa"),
                new KeyValuePair<string, string>("password", "ers_toautopa@202608!#"),
                };
            IDMTokenResponse response = await httpClient.PostHelperAsync<IDMTokenResponse>(_configuration.GetSection("IDM:GetIDMToken").Value, formData);
            if (!string.IsNullOrWhiteSpace(response?.access_token))
            {
                IDMToken = "Bearer " + response.access_token;
            }
            return IDMToken;
        }

        public async Task<bool> IsAuthRole(string userId, List<string> roleKeys)
        {
            List<string> roleList = await _authUserRoleRepository.GetUserRole(userId);
            // 如果 roleList 为 null，则返回 false
            if (roleList == null || roleKeys == null)
            {
                return false;
            }
            // 检查 roleList 和 roleKeys 是否有交集
            return roleList.Any(role => roleKeys.Contains(role));
        }

        public async Task<bool> IsUserAuthorized(string userId, string apikey)
        {
            List<string> apiList = new List<string>();
            List<string> roleList = await _authUserRoleRepository.GetUserRole(userId);
            if (roleList.Count > 0)
            {
                apiList = await _authRoleApiRepository.GetApis(roleList);
                if (apiList.Count > 0)
                {
                    return apiList.Contains(apikey);
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public async Task<List<string>> QueryMenus(string userId)
        {
            List<string> applicationCompanys = new List<string>();
            //获取可填单公司别
            Result<List<BDCompanyCategoryParamDto>> result = await _iBDCompanyCategoryService.GetCategoryListByUserId(userId);
            if (result != null && result.status == 1 && result.data != null)
            {
                applicationCompanys = result.data.Select(s => s.Company).Where(c => !string.IsNullOrEmpty(c)).Distinct().ToList();
            }
            // 公司別清單失敗或為空時，改以 auth_user_company(Application) 取公共菜單，避免個人中心公共項消失
            if (applicationCompanys.Count == 0)
            {
                applicationCompanys = await _authUserCompanyRepository.GetUserCompanys(userId, "Application");
            }
            // 获取公共菜单
            List<string> menuList = await _authMenuRepository.GetPublicMenusByCompany(applicationCompanys);

            //auth_user_role与auth_role_menu关联 ，公司别 角色一致，情况返回菜单ID
            var roleMenuList = (from ur in await _authUserRoleRepository.WithDetailsAsync()
                                join rm in await _authRoleMenuRepository.WithDetailsAsync()
                                on new { ur.company, ur.rolekey } equals new { rm.company, rm.rolekey }
                                where ur.userkey == userId // 可根据需要添加用户ID等条件
                                select rm.menukey).Distinct().ToList();



            // 合并菜单列表并去重
            List<string> combinedMenuList = menuList
                .Union(roleMenuList) // 合并两个列表并去重
                .ToList();

            return combinedMenuList;
        }

        public async Task<Result<string>> GetAppConfig(string key)
        {
            Result<string> result = new Result<string>();
            result.status = 2;
            AppConfig appConfig = await _appConfigRepository.GetValue(key);
            if (appConfig != null)
            {
                result.data = appConfig.value;
            }
            return result;
        }

        public async Task<Result<string>> GetCompanyByUserid(string userid)
        {
            Result<string> result = new Result<string>();
            result.status = 2;

            EmployeeInfo employeeInfo = await _employeeInfoRepository.QueryByEmplid(userid);
            var company = (await _bDCompanySiteRepository.WithDetailsAsync())
                .Where(w => w.Company == employeeInfo.company && w.Site == employeeInfo.site && w.Primary == true)
                .Select(w => w.CompanyCategory).FirstOrDefault();

            if (company != null)
            {
                result.data = company;
            }
            return result;
        }

        /// <summary>
        /// 僅可指派相同 module 的角色（依登入者全部公司角色彙總）
        /// Admin 可指派 ALL；AP 只能指派 AP；AR 只能指派 AR
        /// </summary>
        public async Task<List<string>> GetAssignableRoleKeys(string userId)
        {
            List<string> userRoleKeys = await _authUserRoleRepository.GetUserRole(userId);
            List<string> manageRoleKeys = FilterRoleManagePermissionKeys(userRoleKeys);
            if (manageRoleKeys.Count == 0)
            {
                return new List<string>();
            }

            return await ResolveAssignableRoleKeys(manageRoleKeys);
        }

        /// <summary>
        /// 依「選定公司」下登入者所持角色決定可指派角色清單。
        /// 該公司須有 Admin / FinanceAdmin / AR_FinanceAdmin 之一。
        /// </summary>
        public async Task<List<string>> GetAssignableRolesByCompany(string userId, string company)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(company))
            {
                return new List<string>();
            }

            List<string> userRolesAtCompany = (await _authUserRoleRepository.WithDetailsAsync())
                .Where(q => q.userkey == userId
                    && !string.IsNullOrEmpty(q.company)
                    && q.company.ToLower() == company.ToLower())
                .Select(q => q.rolekey)
                .Distinct()
                .ToList();

            if (!HasRoleManagePermission(userRolesAtCompany))
            {
                return new List<string>();
            }

            List<string> manageRoleKeys = FilterRoleManagePermissionKeys(userRolesAtCompany);
            return await ResolveAssignableRoleKeys(manageRoleKeys);
        }

        /// <summary>
        /// 是否具備角色指派管理權（Admin / FinanceAdmin / AR_FinanceAdmin）
        /// </summary>
        private static bool HasRoleManagePermission(IList<string> userRoleKeys)
        {
            return FilterRoleManagePermissionKeys(userRoleKeys).Count > 0;
        }

        /// <summary>
        /// 只保留具角色指派管理權的 rolekey（Admin / FinanceAdmin / AR_FinanceAdmin）
        /// </summary>
        private static List<string> FilterRoleManagePermissionKeys(IList<string> userRoleKeys)
        {
            if (userRoleKeys == null || userRoleKeys.Count == 0)
            {
                return new List<string>();
            }

            HashSet<string> manageRoleSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                ERSConsts.UserRole.Admin.ToString(),
                ERSConsts.UserRole.FinanceAdmin.ToString(),
                ERSConsts.UserRole.AR_FinanceAdmin.ToString()
            };

            return userRoleKeys
                .Where(r => !string.IsNullOrEmpty(r) && manageRoleSet.Contains(r))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// 依操作者 rolekey 計算可指派角色（會再查 auth_role 的 module）
        /// </summary>
        private async Task<List<string>> ResolveAssignableRoleKeys(List<string> userRoleKeys)
        {
            if (userRoleKeys == null || userRoleKeys.Count == 0)
            {
                return new List<string>();
            }

            List<string> modules = await _authRoleRepository.GetModulesByRoleKeys(userRoleKeys);
            if (modules == null || modules.Count == 0)
            {
                return new List<string>();
            }

            List<string> roleKeys;
            if (modules.Contains(ERSConsts.AuthRoleModule.ALL.ToString()))
            {
                roleKeys = await _authRoleRepository.GetRoles();
            }
            else
            {
                roleKeys = await _authRoleRepository.GetRolesByModules(modules);
            }

            string adminRoleKey = ERSConsts.UserRole.Admin.ToString();
            bool isAdmin = userRoleKeys.Contains(adminRoleKey);
            if (!isAdmin)
            {
                roleKeys = roleKeys.Where(r => r != adminRoleKey).ToList();
            }

            return roleKeys;
        }

        /// <summary>
        /// 依管理權 rolekey + auth_role 對照，算可見／可管 rolekey（不再打 DB）
        /// </summary>
        private static List<string> ResolveAssignableRoleKeysFromCatalog(
            IList<string> manageRoleKeys,
            IList<AuthRole> roleCatalog)
        {
            if (manageRoleKeys == null || manageRoleKeys.Count == 0
                || roleCatalog == null || roleCatalog.Count == 0)
            {
                return new List<string>();
            }

            HashSet<string> manageRoleSet = new HashSet<string>(manageRoleKeys, StringComparer.OrdinalIgnoreCase);
            List<string> modules = roleCatalog
                .Where(r => manageRoleSet.Contains(r.rolekey) && !string.IsNullOrEmpty(r.module))
                .Select(r => r.module)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (modules.Count == 0)
            {
                return new List<string>();
            }

            string allModule = ERSConsts.AuthRoleModule.ALL.ToString();
            List<string> roleKeys;
            if (modules.Any(m => string.Equals(m, allModule, StringComparison.OrdinalIgnoreCase)))
            {
                roleKeys = roleCatalog
                    .Select(r => r.rolekey)
                    .Where(r => !string.IsNullOrEmpty(r))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            else
            {
                HashSet<string> moduleSet = new HashSet<string>(modules, StringComparer.OrdinalIgnoreCase);
                roleKeys = roleCatalog
                    .Where(r => !string.IsNullOrEmpty(r.module) && moduleSet.Contains(r.module))
                    .Select(r => r.rolekey)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }

            string adminRoleKey = ERSConsts.UserRole.Admin.ToString();
            if (!manageRoleSet.Contains(adminRoleKey))
            {
                roleKeys = roleKeys
                    .Where(r => !string.Equals(r, adminRoleKey, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return roleKeys;
        }

        /// <summary>
        /// 列表可見範圍：依各公司管理權角色的 module 過濾（與可指派範圍一致）
        /// </summary>
        private async Task<List<AuthUserRole>> FilterVisibleUserRoles(
            string operatorUserId,
            List<string> manageableCompanys,
            List<AuthUserRole> candidates)
        {
            if (candidates == null || candidates.Count == 0
                || string.IsNullOrWhiteSpace(operatorUserId)
                || manageableCompanys == null || manageableCompanys.Count == 0)
            {
                return new List<AuthUserRole>();
            }

            HashSet<string> companySet = new HashSet<string>(
                manageableCompanys.Where(c => !string.IsNullOrWhiteSpace(c)),
                StringComparer.OrdinalIgnoreCase);

            var operatorRows = (await _authUserRoleRepository.WithDetailsAsync())
                .Where(q => q.userkey == operatorUserId
                    && !string.IsNullOrEmpty(q.company)
                    && !string.IsNullOrEmpty(q.rolekey)
                    && companySet.Contains(q.company))
                .Select(q => new { q.company, q.rolekey })
                .ToList();

            List<AuthRole> roleCatalog = (await _authRoleRepository.WithDetailsAsync())
                .Where(r => !string.IsNullOrEmpty(r.rolekey))
                .ToList();

            Dictionary<string, HashSet<string>> visibleRolesAtCompany =
                new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (var group in operatorRows.GroupBy(r => r.company, StringComparer.OrdinalIgnoreCase))
            {
                List<string> manageRoleKeys = FilterRoleManagePermissionKeys(
                    group.Select(g => g.rolekey).Distinct().ToList());
                if (manageRoleKeys.Count == 0)
                {
                    continue;
                }

                List<string> visibleRoles = ResolveAssignableRoleKeysFromCatalog(manageRoleKeys, roleCatalog);
                visibleRolesAtCompany[group.Key] = new HashSet<string>(
                    visibleRoles,
                    StringComparer.OrdinalIgnoreCase);
            }

            return candidates.Where(row =>
            {
                if (string.IsNullOrEmpty(row.company) || string.IsNullOrEmpty(row.rolekey))
                {
                    return false;
                }
                if (!visibleRolesAtCompany.TryGetValue(row.company, out HashSet<string> allowedRoles))
                {
                    return false;
                }
                return allowedRoles.Contains(row.rolekey);
            }).ToList();
        }

        /// <summary>
        /// 可指派指定 rolekey；以該公司 module 範圍檢核
        /// </summary>
        private async Task<Result<string>> ValidateRoleAssignmentPermission(
            string operatorUserId,
            string targetRoleKey,
            string company)
        {
            Result<string> result = new Result<string>();
            if (string.IsNullOrEmpty(targetRoleKey))
            {
                result.status = 2;
                result.message = "rolekey is required";
                return result;
            }

            if (string.IsNullOrWhiteSpace(company))
            {
                result.status = 2;
                result.message = "company is required";
                return result;
            }

            List<string> assignable = await GetAssignableRolesByCompany(operatorUserId, company);
            if (!assignable.Contains(targetRoleKey))
            {
                result.status = 2;
                result.message = "No permission to assign this role";
                return result;
            }

            result.status = 1;
            return result;
        }

        public async Task<Result<string>> AddUserRole(AuthUserRoleDTO modal, string userId)
        {
            Result<string> result = new Result<string>();
            Result<string> permission = await ValidateRoleAssignmentPermission(userId, modal?.rolekey, modal?.company);
            if (permission.status != 1)
            {
                return permission;
            }

            AuthUserRole userRole = (await _authUserRoleRepository.WithDetailsAsync()).Where(x => x.userkey.ToLower().Equals(modal.userkey.ToLower()) && x.rolekey.Equals(modal.rolekey) && x.company.Equals(modal.company)).FirstOrDefault();
            if (userRole != null)
            {
                //DataAlreadyexist
                result.message = L["DataAlreadyexist"];
                result.status = 2;
            }
            else
            {
                AuthUserRole toSave = new AuthUserRole
                {
                    company = modal.company,
                    userkey = modal.userkey,
                    rolekey = modal.rolekey
                };
                await _authUserRoleRepository.InsertAsync(toSave);
                result.status = 1;
            }
            return result;
        }

        public async Task<Result<string>> UpdateUserRole(AuthUserRoleDTO modal, string userId)
        {
            Result<string> result = new Result<string>();
            Result<string> permission = await ValidateRoleAssignmentPermission(userId, modal?.rolekey, modal?.company);
            if (permission.status != 1)
            {
                return permission;
            }

            AuthUserRole userRole = (await _authUserRoleRepository.WithDetailsAsync()).Where(x => !x.Id.Equals(modal.id) && x.userkey.ToLower().Equals(modal.userkey.ToLower()) && x.rolekey.Equals(modal.rolekey) && x.company.Equals(modal.company)).FirstOrDefault();
            if (userRole != null)
            {
                //DataAlreadyexist
                result.message = L["DataAlreadyexist"];
                result.status = 2;
            }
            else
            {
                AuthUserRole existData = (await _authUserRoleRepository.WithDetailsAsync()).Where(x => x.Id.Equals(modal.id)).FirstOrDefault();
                if (existData == null)
                {
                    return ResultHelper.Error(result, "noData");
                }

                // 編輯時一併檢核既有列（原公司 + 原角色）是否在可維護範圍
                Result<string> existingPermission = await ValidateRoleAssignmentPermission(
                    userId,
                    existData.rolekey,
                    existData.company);
                if (existingPermission.status != 1)
                {
                    return existingPermission;
                }

                existData.company = modal.company;
                existData.userkey = modal.userkey;
                existData.rolekey = modal.rolekey;
                await _authUserRoleRepository.UpdateAsync(existData);
                result.status = 1;
            }
            return result;
        }

        public async Task<Result<string>> RemoveUserRole(string id, string userId)
        {
            var result = new Result<string>();

            AuthUserRole existData = (await _authUserRoleRepository.WithDetailsAsync()).Where(x => x.Id.Equals(Guid.Parse(id))).FirstOrDefault();

            // 檢查是否有資料
            if (existData == null)
            {
                return ResultHelper.Error(result, "noData");
            }

            Result<string> permission = await ValidateRoleAssignmentPermission(
                userId,
                existData.rolekey,
                existData.company);
            if (permission.status != 1)
            {
                return permission;
            }

            try
            {
                // 刪除資料
                await _authUserRoleRepository.DeleteAsync(existData);
                return ResultHelper.Success(result.data = "Success");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<List<AuthUserRoleDTO>>> GetUserRoleData(Request<AuthUserRoleDTO> model, string userId)
        {
            List<string> userCompanys = await GetUserRoleManageableCompanys(userId);
            Result<List<AuthUserRoleDTO>> result = new Result<List<AuthUserRoleDTO>>()
            {
                data = new List<AuthUserRoleDTO>()
            };
            if (model == null || model.data == null)
            {
                result.status = 2;
                return result;
            }

            var userRoles = (await _authUserRoleRepository.WithDetailsAsync())
                .WhereIf(!string.IsNullOrEmpty(model.data.company), e => e.company.ToLower().Equals(model.data.company.ToLower()))
                .WhereIf(!string.IsNullOrEmpty(model.data.rolekey), e => e.rolekey.ToLower().Equals(model.data.rolekey.ToLower()))
                .WhereIf(!string.IsNullOrEmpty(model.data.userkey), e => e.userkey.ToLower().Equals(model.data.userkey.ToLower()))
                .Where(e => userCompanys.Contains(e.company))
                .OrderBy(e => e.userkey)
                .ToList();

            userRoles = await FilterVisibleUserRoles(userId, userCompanys, userRoles);

            var userRoleData = userRoles
                .Select(d => new AuthUserRoleDTO
                {
                    id = d.Id,
                    userkey = d.userkey,
                    rolekey = d.rolekey,
                    company = d.company
                })
                .ToList();

            int pageIndex = model.pageIndex;
            int pageSize = model.pageSize;
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            if (pageSize < 1)
            {
                pageSize = 10;
            }
            // 建 master 下拉可傳較大 pageSize，上限 9999
            if (pageSize > 9999)
            {
                pageSize = 9999;
            }
            int count = userRoleData.Count;

            result.data = userRoleData.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.total = count;
            result.status = 1;
            return result;

        }
    }
}
