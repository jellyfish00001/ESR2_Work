using ERS.DTO;
using ERS.DTO.Auditor;
using ERS.DTO.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class AuthController : BaseController
    {
        private IAuthService _AuthService;

        public AuthController(IAuthService iAuthService)
        {
            _AuthService = iAuthService;
        }

        [HttpGet("menus")]
        public async Task<List<string>> QueryMenus()
        {
            return (await _AuthService.QueryMenus(this.userId));
        }

        [HttpGet("getIDMToken")]
        public Task<string> GetIDMToken()
        {
            return _AuthService.GetIDMToken();
        }

        [HttpGet("company")]
        public Task<Result<string>> GetCompanyByUserid()
        {
            return _AuthService.GetCompanyByUserid(this.userId);
        }

        [HttpGet("companys")]
        public Task<List<string>> GetCompanys()
        {
            return _AuthService.GetCompanys(this.userId);
        }

        [HttpGet("allcompanys")]
        public Task<List<string>> GetAllCompanys()
        {
            return _AuthService.GetAllCompanys();
        }

        //判断用户是否有角色List中的一个
        [HttpPost("isAuthRole")]
        public Task<bool> IsAuthRole([FromBody] List<string> roleKeys)
        {
            return _AuthService.IsAuthRole(this.userId, roleKeys);
        }

        //判断用户是否有角色List中的一个
        [HttpPost("appConfig")]
        public Task<Result<string>> GetAppConfig(string key)
        {
            return  _AuthService.GetAppConfig(key);
        }

        // AuthUserCompany 全部資料
        [HttpPost("user/company")]
        public Task<Result<List<AuthUserCompanyDTO>>> GetUserCompanyAll([FromBody] Request<AuthUserCompanyDTO> request)
        {
            return _AuthService.GetUserCompanyAll(request,this.userId);
        }

        // AuthUserCompany 刪除資料
        [HttpPost("user/company/remove")]
        public Task<Result<string>> RemoveUserCompay([FromBody] AuthUserCompanyDTO request)
        {
            return _AuthService.RemoveUserCompay(request, this.userId);
        }

        // AuthUserCompany 新增資料
        [HttpPost("user/company/add")]
        public Task<Result<string>> AddUserCompay([FromBody] AuthUserCompanyDTO request)
        {
            return _AuthService.AddUserCompay(request, this.userId);
        }

        // AuthUserCompany 編輯資料
        [HttpPost("user/company/edit")]
        public Task<Result<string>> EditUserCompay([FromBody] AuthUserCompanyDTO request)
        {
            return _AuthService.EditUserCompay(request, this.userId);
        }

        [HttpPost("user/role/add")]
        public Task<Result<string>> AddUserRole([FromBody] AuthUserRoleDTO request)
        {
            return _AuthService.AddUserRole(request, this.userId);
        }

        // AuthUserRole 編輯資料
        [HttpPost("user/role/edit")]
        public Task<Result<string>> EditUserRole([FromBody] AuthUserRoleDTO request)
        {
            return _AuthService.UpdateUserRole(request, this.userId);
        }

        [HttpPost("user/role/remove")]
        public Task<Result<string>> RemoveUserCompay([FromBody] AuthUserRoleDTO request)
        {
            return _AuthService.RemoveUserRole(request.id.ToString(), this.userId);
        }

        [HttpPost("user/role")]
        public Task<Result<List<AuthUserRoleDTO>>> GetUserRoleData([FromBody] Request<AuthUserRoleDTO> model)
        {
            return _AuthService.GetUserRoleData(model, this.userId);
        }

        /// <summary>
        /// 角色權限管理彈窗可選公司：Admin / FinanceAdmin / AR_FinanceAdmin 對應公司
        /// </summary>
        [HttpGet("user/role/companys")]
        public Task<List<string>> GetUserRoleManageableCompanys()
        {
            return _AuthService.GetUserRoleManageableCompanys(this.userId);
        }

        /// <summary>
        /// 取得登入者可指派角色；有 company 時先驗證可管理該公司
        /// </summary>
        [HttpGet("roles")]
        public Task<List<string>> GetRoles([FromQuery] string company)
        {
            if (string.IsNullOrWhiteSpace(company))
            {
                return _AuthService.GetRoles(this.userId);
            }

            return _AuthService.GetRolesByCompany(this.userId, company);
        }
    }
}
