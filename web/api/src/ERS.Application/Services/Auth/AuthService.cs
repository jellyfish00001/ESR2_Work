﻿using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.Auditor;
using ERS.DTO.Auth;
using ERS.DTO.BDCompanyCategory;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Volo.Abp.Application.Services;
namespace ERS.Services.Auth
{
    public class AuthService : ApplicationService, IAuthService
    {
        private IAuthMenuRepository _authMenuRepository;
        private IAuthUserRoleRepository _authUserRoleRepository;
        private IAuthRoleMenuRepository _authRoleMenuRepository;
        private IAuthUserCompanyRepository _authUserCompanyRepository;
        private IAuthRoleApiRepository _authRoleApiRepository;
        private IAppConfigRepository _appConfigRepository;
        private IEmployeeInfoRepository _employeeInfoRepository;
        private IBDCompanySiteRepository _bDCompanySiteRepository;
        public IBDCompanyCategoryDomainService _iBDCompanyCategoryService;
        private IAuthUserCompanyDomainService _authUserCompanyDomainService;
        private IAuthDomainService _authDomainService;
        private IAuthRoleRepository _authRoleRepository;
        public AuthService(
            IAuthMenuRepository authMenuRepository,
            IAuthRoleMenuRepository authRoleMenuRepository,
            IAuthUserCompanyRepository authUserCompanyRepository,
            IAuthRoleApiRepository authRoleApiRepository,
            IAuthUserRoleRepository authUserRoleRepository,
            IAppConfigRepository appConfigRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IBDCompanySiteRepository bDCompanySiteRepository,
            IBDCompanyCategoryDomainService iBDCompanyCategoryService,
            IAuthUserCompanyDomainService AuthUserCompanyDomainService,
            IAuthDomainService authDomainService,
            IAuthRoleRepository authRoleRepository
        )
        {
            _authMenuRepository = authMenuRepository;
            _authUserRoleRepository = authUserRoleRepository;
            _authRoleMenuRepository = authRoleMenuRepository;
            _authUserCompanyRepository = authUserCompanyRepository;
            _authRoleApiRepository = authRoleApiRepository;
            _appConfigRepository = appConfigRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _bDCompanySiteRepository = bDCompanySiteRepository;
            _iBDCompanyCategoryService = iBDCompanyCategoryService;
            _authUserCompanyDomainService = AuthUserCompanyDomainService;
            _authDomainService = authDomainService;
            _authRoleRepository = authRoleRepository;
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
        /// 角色權限管理可維護公司（Admin / FinanceAdmin / AR_FinanceAdmin，不含 Finance）
        /// </summary>
        public Task<List<string>> GetUserRoleManageableCompanys(string userId)
        {
            return _authDomainService.GetUserRoleManageableCompanys(userId);
        }

        public Task<List<string>> GetAllCompanys()
        {
            return _authUserCompanyRepository.GetAllCompanys();
        }

        public Task<string> GetIDMToken()
        {
            return _authDomainService.GetIDMToken();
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

        public async Task<Result<List<AuthUserCompanyDTO>>> GetUserCompanyAll(Request<AuthUserCompanyDTO> request, string userid)
        {
            return await _authUserCompanyDomainService.GetUserCompanyAll(request, userid);
        }

        public async Task<Result<string>> RemoveUserCompay(AuthUserCompanyDTO request, string userid)
        {
            return await _authUserCompanyDomainService.RemoveUserCompay(request, userid);
        }

        public async Task<Result<string>> AddUserCompay(AuthUserCompanyDTO request, string userid)
        {
            return await _authUserCompanyDomainService.AddUserCompay(request, userid);
        }

        public async Task<Result<string>> EditUserCompay(AuthUserCompanyDTO request, string userid)
        {
            return await _authUserCompanyDomainService.EditUserCompay(request, userid);
        }

        public async Task<Result<string>> AddUserRole(AuthUserRoleDTO request, string userId)
        {
            return await _authDomainService.AddUserRole(request, userId);
        }

        public async Task<Result<string>> UpdateUserRole(AuthUserRoleDTO request, string userId)
        {
            return await _authDomainService.UpdateUserRole(request, userId);
        }

        public async Task<Result<string>> RemoveUserRole(string id, string userId)
        {
            return await _authDomainService.RemoveUserRole(id, userId);
        }

        public async Task<Result<List<AuthUserRoleDTO>>> GetUserRoleData(Request<AuthUserRoleDTO> model, string userId)
        {
            return await _authDomainService.GetUserRoleData(model, userId);
        }

        public Task<List<string>> GetRoles(string userId)
        {
            return _authDomainService.GetAssignableRoleKeys(userId);
        }

        /// <summary>
        /// 依公司別取得可指派角色清單
        /// </summary>
        public Task<List<string>> GetRolesByCompany(string userId, string company)
        {
            return _authDomainService.GetAssignableRolesByCompany(userId, company);
        }
    }
}
