using ERS.DTO;
using ERS.DTO.Auditor;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;
namespace ERS.DomainServices
{
    public class AuthUserCompanyDomainService : CommonDomainService, IAuthUserCompanyDomainService
    {
        private IAuthUserCompanyRepository _authUserCompanyRepository;
        private IObjectMapper _objectMapper;
        private IAppConfigRepository _appConfigRepository;
        private IBDCompanyCategoryDomainService _BDCompanyCategoryDomainService;
        private IAuthUserRoleRepository _authUserRoleRepository;

        public AuthUserCompanyDomainService(
            IAuthUserCompanyRepository AuthUserCompanyRepository,
            IObjectMapper ObjectMapper,
            IAppConfigRepository AppConfigRepository,
            IBDCompanyCategoryDomainService BDCompanyCategoryDomainService,
            IAuthUserRoleRepository authUserRoleRepository
            )
        {
            _objectMapper = ObjectMapper;
            _authUserCompanyRepository = AuthUserCompanyRepository;
            _appConfigRepository = AppConfigRepository;
            _BDCompanyCategoryDomainService = BDCompanyCategoryDomainService;
            _authUserRoleRepository = authUserRoleRepository;
        }
        public async Task<Result<List<AuthUserCompanyDTO>>> GetUserCompanyAll(Request<AuthUserCompanyDTO> request, string userid)
        {
            var result = new Result<List<AuthUserCompanyDTO>>();
            // 可維護公司權限範圍與角色權限頁一致：Admin / FinanceAdmin / AR_FinanceAdmin
            List<string> roles = new List<string>()
            {
                ERSConsts.UserRole.Admin.ToString(),
                ERSConsts.UserRole.FinanceAdmin.ToString(),
                ERSConsts.UserRole.AR_FinanceAdmin.ToString()
            };
            List<string> Companys = await _authUserRoleRepository.GetUserRoleCompanys(userid, roles);
            if (Companys.Count==0)
            {
                return ResultHelper.Error(result, "noData");
            }


            var userCompanys = (await _authUserCompanyRepository.WithDetailsAsync())
                .WhereIf(!string.IsNullOrEmpty(request.data.company), x => x.company == request.data.company)
                .WhereIf(!string.IsNullOrEmpty(request.data.userkey), x => x.userkey == request.data.userkey)
                .WhereIf(!request.data.modules.IsNullOrEmpty(), x => request.data.modules.Contains(x.module))
                .Where(x => Companys.Contains(x.company));

            // 檢查是否有資料
            if (userCompanys == null || !userCompanys.Any())
            {
                return ResultHelper.Success(new List<AuthUserCompanyDTO>(), "Success");
            }

            var userCompanyData = userCompanys
                .Select(d => new AuthUserCompanyDTO
                {
                    id = d.Id,
                    userkey = d.userkey,
                    module = d.module,
                    company = d.company
                })
                .ToList();

            var pageIndex = request.pageIndex > 0 ? request.pageIndex : 1;
            var pageSize = request.pageSize > 0 ? request.pageSize : 10;

            var pagedData = userCompanyData
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return ResultHelper.Success(pagedData, "Success", userCompanyData.Count());
        }

        public async Task<Result<string>> RemoveUserCompay(AuthUserCompanyDTO request, string userid)
        {
            var result = new Result<string>();

            var userCompanydata = await _authUserCompanyRepository.GetUserCompanyById(request.userkey, (Guid)request.id);

            // 檢查是否有資料
            if (userCompanydata == null)
            {
                return ResultHelper.Error(result, "noData");
            }

            try
            {
                // 刪除資料
                await _authUserCompanyRepository.DeleteAsync(userCompanydata);
                return ResultHelper.Success(result.data = "Success");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<string>> AddUserCompay(AuthUserCompanyDTO request, string userid)
        {
            var result = new Result<string>();

            // 查詢是否已有重複資訊
            var userCompanydata = (await _authUserCompanyRepository.GetUserCompanyListById(request.userkey))
                .Where(q => q.userkey == request.userkey && q.module == request.module && q.company == request.company).FirstOrDefault();

            // 已有相同資料
            if (userCompanydata != null)
            {
                return ResultHelper.Error(result, "isData");
            }

            AuthUserCompany authUserCompanyData = _objectMapper.Map<AuthUserCompanyDTO, AuthUserCompany>(request);
            authUserCompanyData.cuser = userid;
            authUserCompanyData.cdate = DateTime.Now;

            try
            {
                // 新增資料
                await _authUserCompanyRepository.InsertAsync(authUserCompanyData);
                return ResultHelper.Success(result.data = "Success");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<string>> EditUserCompay(AuthUserCompanyDTO request, string userid)
        {
            var result = new Result<string>();

            var userCompanydata = await _authUserCompanyRepository.GetUserCompanyById(request.userkey, (Guid)request.id);

            if (userCompanydata == null)
            {
                return ResultHelper.Error(result, "noData");
            }

            try
            {
                // 直接更新已存在的实体
                userCompanydata.company = request.company; // 从 DTO 映射属性
                userCompanydata.module = request.module;
                userCompanydata.muser = userid;
                userCompanydata.mdate = DateTime.Now;

                await _authUserCompanyRepository.UpdateAsync(userCompanydata);
                return ResultHelper.Success("Data update succeeded.");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }
    }
}
