﻿using ERS.DTO;
using ERS.DTO.BDCompanyCategory;
using ERS.Entities;
using ERS.Entities.Company;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Mvc.Filters;
using NPOI.OpenXmlFormats.Dml;
using SharpCifs.Util.Sharpen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text.Json;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;
using static ERS.DTO.BDCompanyCategory.BDCompanyCategorySiteDto;

namespace ERS.DomainServices
{
    public class BDCompanyCategoryDomainService : CommonDomainService, IBDCompanyCategoryDomainService
    {
        private sealed class LocationControlRule
        {
            public string CompanyCategory { get; set; }
            public List<string> Locations { get; set; }
        }

        public IBDCompanyCategoryRepository _bDCompanyCategoryRepository;
        public IBDCompanySiteRepository _bDCompanySiteRepository;
        private IObjectMapper _objectMapper;
        private IEmployeeInfoRepository _employeeInfoRepository;
        private IAuthUserCompanyRepository _authUserCompanyRepository;
        private IAppConfigRepository _appConfigRepository;
        private IDSPCompanyRepository _dSPCompanyRepository;
        private IVCFCodeRepository _vCFCodeRepository;
        private IBDVenderDomainService _bDVenderDomainService;
        private IBDVenderRepository _iBDVenderRepository;
        private IAuthUserRoleRepository _authuserRoleRepository;
        private IArApprovalFlowRepository _arApprovalFlowRepository;

        public BDCompanyCategoryDomainService(
            IBDCompanyCategoryRepository bDCompanyCategoryRepository,
            IBDCompanySiteRepository bDCompanySiteRepository,
            IObjectMapper objectMapper,
            IEmployeeInfoRepository employeeInfoRepository,
            IAuthUserCompanyRepository authUserCompanyRepository,
            IAppConfigRepository appConfigRepository,
            IDSPCompanyRepository dSPCompanyRepository,
            IVCFCodeRepository vCFCodeRepository,
            IBDVenderDomainService bDVenderDomainService,
            IBDVenderRepository bDVenderRepository,
            IArApprovalFlowRepository arApprovalFlowRepository,
            IAuthUserRoleRepository authUserRoleRepository)
        {
            _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
            _bDCompanySiteRepository = bDCompanySiteRepository;
            _objectMapper = objectMapper;
            _employeeInfoRepository = employeeInfoRepository;
            _authUserCompanyRepository = authUserCompanyRepository;
            _appConfigRepository = appConfigRepository;
            _dSPCompanyRepository = dSPCompanyRepository;
            _vCFCodeRepository = vCFCodeRepository;
            _bDVenderDomainService = bDVenderDomainService;
            _iBDVenderRepository = bDVenderRepository;
            _authuserRoleRepository = authUserRoleRepository;
            _arApprovalFlowRepository = arApprovalFlowRepository;
        }

        public async Task<Result<List<BDCompanyCategoryParamDto>>> Search(Request<BDCompanyCategoryParamDto> request)
        {
            Result<List<BDCompanyCategoryParamDto>> result = new Result<List<BDCompanyCategoryParamDto>>()
            {
                data = new List<BDCompanyCategoryParamDto>()
            };
            if (request == null || request.data == null || request.data.CompanyList.Count == 0)
            {
                result.status = 1;
                return result;
            }
            List<BDCompanyCategory> ls = (await _bDCompanyCategoryRepository.WithDetailsAsync())
                .WhereIf(request.data.CompanyList.Count > 0, e => request.data.CompanyList.Contains(e.CompanyCategory))
                .WhereIf(!string.IsNullOrEmpty(request.data.Area), e => e.Area == request.data.Area)
                .OrderBy(e => e.CompanyCategory)
                .ToList();

            List<BDCompanySite> companySites = (await _bDCompanySiteRepository.WithDetailsAsync()).ToList();

            List<BDCompanyCategoryParamDto> res = _objectMapper.Map<IList<BDCompanyCategory>, IList<BDCompanyCategoryParamDto>>(ls).ToList();

            foreach (BDCompanyCategoryParamDto model in res)
            {
                List<BDCompanySite> mapCompanySites = companySites.Where(cs => cs.CompanyCategory == model.CompanyCategory).ToList();
                model.CompanySite = _objectMapper.Map<IList<BDCompanySite>, IList<BDCompanySiteParamDto>>(mapCompanySites).ToList();
            }
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            int count = res.Count;

            result.data = res.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.total = count;
            return result;
        }

        public async Task<Result<string>> Create(BDCompanyCategoryParamDto model, string userId)
        {
            Result<string> result = new Result<string>();
            if (string.IsNullOrEmpty(model.CompanyCategory))
            {
                result.message = L["SaveFailMsg"] + "：" + L["CompanyCategoryNotEmpty"];
                result.status = 2;
                return result;
            }
            List<BDCompanyCategory> ls = (await _bDCompanyCategoryRepository.WithDetailsAsync()).Where(x => x.CompanyCategory == model.CompanyCategory).ToList();//await _supplierRepository.FindAsync(x => x.unifiedNo == model.unifiedNo || x.supplierNo == model.supplierNo);
            if (ls.Count == 0)
            {
                BDCompanyCategory en = new BDCompanyCategory();
                en.CompanyCategory = model.CompanyCategory;
                en.CompanyDesc = model.CompanyDesc;
                en.CompanySap = model.CompanySap;
                en.Stwit = model.Stwit;
                en.Status = model.Status;
                en.IncomeTaxRate = model.IncomeTaxRate;
                en.TimeZone = model.TimeZone;
                en.BaseCurrency = model.BaseCurrency;
                en.Vatrate = model.Vatrate;
                en.Area = model.Area;
                en.IdentificationNo = model.IdentificationNo;
                en.company = model.CompanyCategory;
                en.mdate = System.DateTime.Now;
                en.muser = userId;
                en.cuser = userId;
                en.cdate = System.DateTime.Now;

                List<BDCompanySite> companySites = _objectMapper.Map<IList<BDCompanySiteParamDto>, IList<BDCompanySite>>(model.CompanySite).ToList();
                await _bDCompanySiteRepository.InsertManyAsync(companySites);
                await _bDCompanyCategoryRepository.InsertAsync(en);
                result.status = 1;
                result.message = L["SaveSuccessMsg"];
            }
            else
            {
                result.message = L["SaveFailMsg"] + "：" + L["The company already exists."];
                result.status = 2;
            }
            return result;
        }

        public async Task<Result<string>> Update(BDCompanyCategoryParamDto model, string userId)
        {
            Result<string> result = new Result<string>();
            bool isDuplicate = false;
            List<BDCompanyCategory> ls = (await _bDCompanyCategoryRepository.WithDetailsAsync()).Where(x => x.CompanyCategory == model.CompanyCategory).ToList();
            foreach (BDCompanyCategory company in ls)
            {
                if (!company.Id.ToString().Equals(model.Id))
                {
                    isDuplicate = true;
                    break;
                }
            }

            if (!isDuplicate)
            {
                BDCompanyCategory oldData = await _bDCompanyCategoryRepository.FindAsync(x => model.Id.Equals(x.Id.ToString()));
                if (oldData != null)
                {
                    oldData.CompanyCategory = model.CompanyCategory;
                    oldData.CompanyDesc = model.CompanyDesc;
                    oldData.CompanySap = model.CompanySap;
                    oldData.Stwit = model.Stwit;
                    oldData.Status = model.Status;
                    oldData.IncomeTaxRate = model.IncomeTaxRate;
                    oldData.TimeZone = model.TimeZone;
                    oldData.BaseCurrency = model.BaseCurrency;
                    oldData.Vatrate = model.Vatrate;
                    oldData.Area = model.Area;
                    oldData.IdentificationNo = model.IdentificationNo;
                    oldData.mdate = System.DateTime.Now;
                    oldData.muser = userId;

                    List<BDCompanySite> oldCompanySites = (await _bDCompanySiteRepository.WithDetailsAsync()).Where(x => x.CompanyCategory == model.CompanyCategory).ToList();
                    List<BDCompanySite> newCompanySites = _objectMapper.Map<IList<BDCompanySiteParamDto>, IList<BDCompanySite>>(model.CompanySite).ToList();
                    if (oldCompanySites.Count > 0)
                    {
                        await _bDCompanySiteRepository.DeleteManyAsync(oldCompanySites);
                    }
                    await _bDCompanySiteRepository.InsertManyAsync(newCompanySites);
                    await _bDCompanyCategoryRepository.UpdateAsync(oldData);
                    result.status = 1;
                    result.message = L["SaveSuccessMsg"];
                }
                else
                {
                    result.message = L["SaveFailMsg"] + "：" + L["CompanyNotExist"];
                    result.status = 2;

                }
            }
            else
            {
                result.message = L["SaveFailMsg"] + "：" + L["The company already exists."];
                result.status = 2;
            }

            return result;
        }

        public async Task<Result<string>> Delete(List<string> ids)
        {
            Result<string> result = new Result<string>();
            List<BDCompanyCategory> toRemove = new List<BDCompanyCategory>();
            List<BDCompanySite> toRemoveSite = new List<BDCompanySite>();
            foreach (string id in ids)
            {
                BDCompanyCategory en = await _bDCompanyCategoryRepository.FindAsync(x => x.Id.ToString() == id);
                if (en != null)
                {
                    toRemove.Add(en);
                    BDCompanySite bDCompanySite = await _bDCompanySiteRepository.FindAsync(x => x.CompanyCategory == en.CompanyCategory);
                    if (bDCompanySite != null)
                    {
                        toRemoveSite.Add(bDCompanySite);
                    }
                }
            }
            if (toRemove.Count > 0)
                await _bDCompanyCategoryRepository.DeleteManyAsync(toRemove);
            if (toRemoveSite.Count > 0)
                await _bDCompanySiteRepository.DeleteManyAsync(toRemoveSite);

            result.status = 1;
            return result;
        }

        /// <summary>
        /// 根据userId找到其对应的company&site，再找出相应的Category公司别列表
        /// </summary>
        public async Task<Result<List<BDCompanyCategoryParamDto>>> GetCategoryListByUserId(string userId)
        {
            // 確認是否有 UserID
            if (string.IsNullOrEmpty(userId))
            {
                return new Result<List<BDCompanyCategoryParamDto>>()
                {
                    status = 2,
                    message = "The parameter cannot be null.",
                };
            }

            try
            {
                // 初始化結果公司別清單
                List<BDCompanyCategoryParamDto> companyResponse = new List<BDCompanyCategoryParamDto>();

                // 取得使用者隸屬公司別
                var userCompanies = await _authUserCompanyRepository.GetUserCompanys(userId, "Application");

                // 取得使用者公司資料
                var employyInfo = await _employeeInfoRepository.QueryByEmplid(userId);

                List<LocationControlRule> locationControlRules = new();
                var locationControlConfig = await _appConfigRepository.GetValue("LocationControl");
                if (!string.IsNullOrWhiteSpace(locationControlConfig?.value))
                {
                    try
                    {
                        var parsedRules = JsonSerializer.Deserialize<List<LocationControlRule>>(locationControlConfig.value);
                        if (parsedRules != null && parsedRules.Count > 0
                            && parsedRules.All(rule => !string.IsNullOrWhiteSpace(rule?.CompanyCategory) && rule.Locations != null))
                        {
                            locationControlRules = parsedRules;
                        }
                    }
                    catch
                    {
                        locationControlRules = new();
                    }
                }

                // 取得公司 site 資料，篩選符合使用者所屬的 site 公司類別
                List<BDCompanySite> companySites = new List<BDCompanySite>();
                if (employyInfo != null)
                {
                    companySites = (await _bDCompanySiteRepository.WithDetailsAsync())
                        .Where(w => w.Company == employyInfo.company && w.Site == employyInfo.site)
                    .ToList()
                    .Where(site =>
                    {
                        if (locationControlRules.Count == 0)
                        {
                            return true;
                        }

                        var rule = locationControlRules.FirstOrDefault(item =>
                            string.Equals(item.CompanyCategory, site.CompanyCategory, StringComparison.OrdinalIgnoreCase));
                        return rule == null || rule.Locations.Contains(employyInfo.location, StringComparer.OrdinalIgnoreCase);
                    })
                        .ToList();
                }

                // 根據主要類別查詢子類別
                var subCategories = await GetMatchingCompanyCodesAsync(companySites);

                // 合併公司資料，去重
                var combinedCompanies = userCompanies.ToList();
                if (subCategories != null && subCategories.Any())
                {
                    combinedCompanies.AddRange(subCategories);
                }
                combinedCompanies.AddRange(companySites.Select(s => s.CompanyCategory));
                combinedCompanies = combinedCompanies.Distinct().ToList();

                // 篩選公司別細項內容
                var companyCategories = (await _bDCompanyCategoryRepository.WithDetailsAsync())
                    .Where(w => combinedCompanies.Contains(w.company))
                    .ToList();

                var companyAllsite = await _bDCompanySiteRepository.WithDetailsAsync();

                // 將篩選的公司細項映射到 DTO（缺 site 對應時仍回傳公司別，避免整批失敗）
                companyResponse = companyCategories.Select(company =>
                {
                    var companySiteMap = companySites.FirstOrDefault(s => s.CompanyCategory == company.CompanyCategory);

                    var mappedDto = _objectMapper.Map<BDCompanyCategory, BDCompanyCategoryParamDto>(company);
                    if (companySiteMap != null)
                    {
                        mappedDto.Site = companySiteMap.Site;
                        mappedDto.CompanyCode = companySiteMap.Company;
                        mappedDto.Primary = companySiteMap.Primary;
                    }
                    else
                    {
                        var companySitMapDefault = companyAllsite.Where(w => w.CompanyCategory == company.CompanyCategory).FirstOrDefault();
                        if (companySitMapDefault != null)
                        {
                            mappedDto.Site = companySitMapDefault.Site;
                            mappedDto.CompanyCode = companySitMapDefault.Company;
                        }
                    }

                    return mappedDto;
                })
                .OrderByDescending(dto => dto.Primary)
                .ToList();

                return new Result<List<BDCompanyCategoryParamDto>>()
                {
                    status = 1,
                    data = companyResponse,
                    total = companyResponse.Count
                };
            }
            catch (Exception ex)
            {
                return new Result<List<BDCompanyCategoryParamDto>>()
                {
                    status = 2,
                    message = ex.Message
                };
            }
        }

        /// <summary>
        /// 只抓取 Admin 角色的公司类别列表，给管理员维护公司类别使用
        /// </summary>
        public async Task<Result<List<BDCompanyCategoryParamDto>>> GetCategoryListAdminByUserId(string userId)
        {
            // 初始化結果公司別清單
            List<BDCompanyCategoryParamDto> companyResponse = new List<BDCompanyCategoryParamDto>();

            // 確認是否有 UserID
            if (string.IsNullOrEmpty(userId))
            {
                return ResultHelper.Error(new Result<List<BDCompanyCategoryParamDto>>(), "The parameter cannot be null.");
            }


            // 使用者角色權限
            var userRole = await _authuserRoleRepository.GetUserRoleAdmin(userId);

            if (userRole != null && userRole.Count > 0)
            {
                companyResponse = userRole
                    .Select(x => new BDCompanyCategoryParamDto
                    {
                        Company = x.company
                    })
                    .ToList();
            }

            return ResultHelper.Success(companyResponse);
        }

        /// <summary>
        /// 获取所有纬创公司类别设定
        /// </summary>
        public async Task<Result<List<BDCompanyCategoryParamDto>>> GetAllCompanyCategoryList()
        {
            List<BDCompanyCategory> ls = (await _bDCompanyCategoryRepository.WithDetailsAsync()).
                                 OrderBy(e => e.CompanyDesc)
                                 .ToList();
            List<BDCompanyCategoryParamDto> res = _objectMapper.Map<IList<BDCompanyCategory>, IList<BDCompanyCategoryParamDto>>(ls).ToList();
            Result<List<BDCompanyCategoryParamDto>> result = new Result<List<BDCompanyCategoryParamDto>>()
            {
                data = res,
                total = res.Count
            };
            return result;
        }
        /// <summary>
        /// 获取公司包含地區設定清單
        /// </summary>
        public async Task<Result<List<BDCompanySiteParamDto>>> GetCompanySiteList(string CompanyCategory)
        {
            List<BDCompanySite> companySites = (await _bDCompanySiteRepository.WithDetailsAsync())
                                                .Where(x => x.CompanyCategory == CompanyCategory)
                                                .Distinct()
                                                .ToList();
            List<BDCompanySiteParamDto> res = _objectMapper.Map<IList<BDCompanySite>, IList<BDCompanySiteParamDto>>(companySites).ToList();
            Result<List<BDCompanySiteParamDto>> result = new Result<List<BDCompanySiteParamDto>>()
            {
                data = res,
                total = res.Count
            };
            return result;
        }
        /// <summary>
        /// 公司代碼取公司
        /// </summary>
        public async Task<Result<Company>> GetCompanyByCompanyCode(string CompanyCode, string Language)
        {
            // 決定語言
            string language_cd = Language switch
            {
                "en" => "ENG",
                "cs" => "ESP",
                "vi" => "VIE",
                "zh_CN" => "ZHS",
                "zh_TW" => "ZHT",
                _ => "ENG"
            };
            // 用公司Code和語言取公司資料
            Company company = (await _dSPCompanyRepository.WithDetailsAsync()).OrderByDescending(x=>x.EffDt)
                                .FirstOrDefault(x => x.company == CompanyCode && x.LanguageCd == language_cd);
            Result<Company> result = new Result<Company>() { data = company };
            return result;
        }
        /// <summary>
        /// 取付費對象清單
        /// </summary>
        public async Task<Result<List<VCFCode>>> GetVCFCompany(string vendorCode, string accountGroup)
        {
            List<VCFCode> vcfCodeList = (await _vCFCodeRepository.WithDetailsAsync())
                .Where(x =>
                (x.AccountNumber.ToLower().Contains(vendorCode.ToLower()) || x.Name1.ToLower().Contains(vendorCode.ToLower()))
                && x.AccountGroup == accountGroup
                )
                .ToList();

            // 取供應商清單
           List<string> accountNumberList = vcfCodeList.Select(x => x.AccountNumber.Trim().ToUpper()).ToList();

            List<BDVender> venderList = (await _iBDVenderRepository.WithDetailsAsync()).Where(x =>
                    x.VenderCode.ToLower().Contains(vendorCode.ToLower()) || x.VenderName.ToLower().Contains(vendorCode.ToLower())
                   )
                     .OrderBy(e => e.VenderName)
                     .ToList();
            foreach (var item in venderList)
            {
                if (accountNumberList.Contains(item.VenderCode.Trim().ToUpper()))
                {
                    continue;
                }
                    vcfCodeList.Add(new VCFCode()
                {
                    AccountNumber = item.VenderCode,
                    Name1 = item.VenderName
                });
            }
            vcfCodeList = vcfCodeList.Take(100).ToList();
            Result<List<VCFCode>> result = new Result<List<VCFCode>>() { data = vcfCodeList };
            return result;
        }
        /// <summary>
        /// 获取公司所有区域
        /// </summary>
        public async Task<Result<List<string>>> GetAllAreaList()
        {
            var categories = await _bDCompanyCategoryRepository.WithDetailsAsync();
            var areaList = categories
                .Where(e => !string.IsNullOrWhiteSpace(e.Area))
                .Select(e => e.Area)
                .Distinct()
                .OrderBy(a => a)
                .ToList();

            return new Result<List<string>>
            {
                data = areaList,
                total = areaList.Count,
            };
        }

        /// <summary>
        /// 获取登入者所属区域
        /// </summary>
        public async Task<Result<string>> GetCompanyCategoryArea(string userId)
        {
            string area = "";
            //根据登入者获取所属的区域
            var companyCategoryListResult = await GetCategoryListByUserId(userId);
            if (companyCategoryListResult.data != null)
            {
                area = companyCategoryListResult.data[0].Area;
            }
            return new Result<string>
            {
                data = area,
            };
        }
        /// <summary>
        /// 获取登入者权限下的区域
        /// </summary>
        public async Task<Result<List<string>>> GetPermissionAreaByUserId(string userId)
        {
            //根据登入者获取所属的区域
            var companyCategoryListResult = await GetCategoryListByUserId(userId);
            List<string> areaList = new List<string>();
            if (companyCategoryListResult.data != null)
            {
                areaList = companyCategoryListResult.data
                    .Where(e => !string.IsNullOrWhiteSpace(e.Area))
                    .Select(e => e.Area)
                    .Distinct()
                    .OrderBy(a => a)
                    .ToList();
            }
            return new Result<List<string>>
            {
                data = areaList,
                total = areaList.Count,
            };
        }

        /// <summary>
        /// 根据区域获取公司类别的本位币
        /// </summary>
        public async Task<Result<string>> GetCompanyCategoryCurrency(string area)
        {
            string currency = "";
            if (string.IsNullOrWhiteSpace(area))
            {
                return new Result<string>
                {
                    status = 2,
                    message = "The parameter cannot be null.",
                    data = currency
                };
            }
            var companyCategories = await _bDCompanyCategoryRepository.WithDetailsAsync();
            var firstCategory = companyCategories
                .Where(e => e.Area == area && !string.IsNullOrWhiteSpace(e.BaseCurrency))
                .OrderBy(e => e.CompanyDesc)
                .FirstOrDefault();
            if (firstCategory != null)
            {
                currency = firstCategory.BaseCurrency;
            }
            return new Result<string>
            {
                status = 1,
                data = currency
            };
        }
        public async Task<Result<List<BDCompanyCategoryParamDto>>> GetInfoByArea(string area)
        {
            Result<List<BDCompanyCategoryParamDto>> result = new Result<List<BDCompanyCategoryParamDto>>();
            List<BDCompanyCategory> data = (await _bDCompanyCategoryRepository.WithDetailsAsync()).Where(x => x.Area.Equals(area)).ToList();
            List<BDCompanyCategoryParamDto> companyDtos = _objectMapper.Map<List<BDCompanyCategory>, List<BDCompanyCategoryParamDto>>(data);
            result.data = companyDtos;
            result.status = 1;
            return result;
        }

        public async Task<Result<decimal>> GetVatRateByCompanyCategoryAndArea(string category, string area)
        {
            Result<decimal> result = new Result<decimal>();
            if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(area))
            {
                result.status = 2;
                result.message = "The category or area cannot be null.";
                return result;
            }
            var companyCategories = await _bDCompanyCategoryRepository.WithDetailsAsync();
            var matchedCategory = companyCategories
                .FirstOrDefault(e => e.CompanyCategory == category && e.Area == area);
            if (matchedCategory != null)
            {
                result.data = (decimal)matchedCategory.Vatrate;
                result.status = 1;
            }
            else
            {
                result.status = 2;
                result.message = "No matching company category found for the specified area.";
            }
            return result;
        }

        public async Task<Result<string>> GetCompanySap(string company)
        {
            Result<string> result = new Result<string>();

            if (string.IsNullOrWhiteSpace(company))
            {
                return ResultHelper.Error(result);
            }

            return ResultHelper.Success(await _bDCompanyCategoryRepository.QueryCompanySap(company) ?? string.Empty);
        }

        public async Task<Result<string>> GetBaseCurry(string company)
        {
            Result<string> result = new Result<string>();

            if (string.IsNullOrWhiteSpace(company))
            {
                return ResultHelper.Error(result);
            }

            return ResultHelper.Success(await _bDCompanyCategoryRepository.QueryBaseCurrencyCompany(company) ?? string.Empty);
        }

        public async Task<Result<List<string>>> GetArCategoryListByUserId(string userid)
        {
            Result<List<string>> result = new Result<List<string>>();

            try
            {
                HashSet<string> companies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                Result<List<BDCompanyCategoryParamDto>> fillable = await GetCategoryListByUserId(userid);
                if (fillable?.data != null)
                {
                    foreach (BDCompanyCategoryParamDto item in fillable.data)
                    {
                        string code = !string.IsNullOrWhiteSpace(item.CompanyCategory)
                            ? item.CompanyCategory
                            : item.Company;
                        if (!string.IsNullOrWhiteSpace(code))
                        {
                            companies.Add(code.Trim());
                        }
                    }
                }

                // 角色權限
                var roleList = await _authuserRoleRepository.GetUserRole(userid);
                bool isManage = roleList?.Any(role => ManageRoles.Contains(role)) ?? false;

                if (isManage)
                {
                    List<string> roleCompanies =
                        await _authuserRoleRepository.GetUserRoleCompanys(userid, ManageRoles);
                    if (roleCompanies != null)
                    {
                        foreach (string code in roleCompanies)
                        {
                            if (!string.IsNullOrWhiteSpace(code))
                            {
                                companies.Add(code.Trim());
                            }
                        }
                    }
                }

                var companyList = (await _appConfigRepository.GetValue("ar_companys")).value
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                result.data = companies
                    .Where(x => companyList.Contains(x))
                    .OrderBy(x => x).ToList();

                return ResultHelper.Success(result.data, L["RequestSuccess"], companies.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<List<string>>> GetArApprovedCategoryListByUserId(string userId)
        {
            Result<List<string>> result = new Result<List<string>>();

            try
            {
                var approverEmplidCompany = await _arApprovalFlowRepository.GetCompanyListByEmplid(userId);

                HashSet<string> companies = new HashSet<string>(
                    approverEmplidCompany,
                    StringComparer.OrdinalIgnoreCase
                );

                // 角色權限
                var roleList = await _authuserRoleRepository.GetUserRole(userId);
                bool isManage = roleList?.Any(role => ManageRoles.Contains(role)) ?? false;

                if (isManage)
                {
                    List<string> roleCompanies =
                        await _authuserRoleRepository.GetUserRoleCompanys(userId, ManageRoles);
                    if (roleCompanies != null)
                    {
                        foreach (string code in roleCompanies)
                        {
                            if (!string.IsNullOrWhiteSpace(code))
                            {
                                companies.Add(code.Trim());
                            }
                        }
                    }
                }

                var companyList = (await _appConfigRepository.GetValue("ar_companys")).value
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                result.data = companies
                    .Where(x => companyList.Contains(x))
                    .OrderBy(x => x).ToList();

                return ResultHelper.Success(result.data, L["RequestSuccess"], companies.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<List<string>>> GetArSignCategoryListByUserId(string userId)
        {
            Result<List<string>> result = new Result<List<string>>();

            try
            {
                // 可簽核人並且簽核中的單據
                var assignedemplidCompany = await _arApprovalFlowRepository.GetCompanyListByEmplidAndStatus(userId, new List<string>{ERSConsts.FormStatus.PendingApproval.ToValue()});

                HashSet<string> companies = new HashSet<string>(
                    assignedemplidCompany,
                    StringComparer.OrdinalIgnoreCase
                );

                // 角色權限
                var roleList = await _authuserRoleRepository.GetUserRole(userId);
                bool isManage = roleList?.Any(role => ManageRoles.Contains(role)) ?? false;

                if (isManage)
                {
                    List<string> roleCompanies =
                        await _authuserRoleRepository.GetUserRoleCompanys(userId, ManageRoles);
                    if (roleCompanies != null)
                    {
                        foreach (string code in roleCompanies)
                        {
                            if (!string.IsNullOrWhiteSpace(code))
                            {
                                companies.Add(code.Trim());
                            }
                        }
                    }
                }

                var companyList = (await _appConfigRepository.GetValue("ar_companys")).value
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                result.data = companies
                    .Where(x => companyList.Contains(x))
                    .OrderBy(x => x).ToList();

                return ResultHelper.Success(result.data, L["RequestSuccess"], companies.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<List<BDCompanyCategoryParamDto>>> GetArCategoryListByUserIdForm(string userid)
        {
            Result<List<BDCompanyCategoryParamDto>> result = new Result<List<BDCompanyCategoryParamDto>>();

            try
            {
                Result<List<BDCompanyCategoryParamDto>> fillable = await GetCategoryListByUserId(userid);

                // 角色權限
                var roleList = await _authuserRoleRepository.GetUserRole(userid);
                bool isManage = roleList?.Any(role => ManageRoles.Contains(role)) ?? false;

                if (isManage)
                {
                    List<string> roleCompanies = await _authuserRoleRepository.GetUserRoleCompanys(userid, ManageRoles);

                    var bDCompanyCategoryParamDtos = await _bDCompanyCategoryRepository.QueryTimeZoneByCompanyList(roleCompanies);
                    List<BDCompanyCategoryParamDto> isManageCompanyList = _objectMapper.Map<IList<BDCompanyCategory>, IList<BDCompanyCategoryParamDto>>(bDCompanyCategoryParamDtos).ToList();


                    fillable.data.AddRange(isManageCompanyList);
                    fillable.data = fillable.data
                        .DistinctBy(x => x.CompanyCategory)
                        .ToList();
                }

                var companyList = (await _appConfigRepository.GetValue("ar_companys")).value
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                result.data = fillable.data.Where(x => companyList.Contains(x.CompanyCategory))
                    .OrderBy(x => x.CompanyCategory).ToList();

                return ResultHelper.Success(result.data, L["RequestSuccess"], fillable.data.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 子公司
        /// </summary>
        private async Task<List<string>> GetMatchingCompanyCodesAsync(List<BDCompanySite> companylist)
        {
            // CN 地區子公司對應
            var regionEnumMapping = new Dictionary<string, Type>
            {
                { "Chongqing", typeof(CompanyCode_TW_Chongqing) },
                { "Zhongshan", typeof(CompanyCode_CN_Zhongshan) },
                { "Chengdu", typeof(CompanyCode_CN_Chengdu) },
                { "Kunshan", typeof(CompanyCode_CN_Kunshan) }
            };

            // 查詢匹配公司別
            List<string> matchingCodes = new List<string>();
            foreach (var inputCode in companylist)
            {
                foreach (var kvp in regionEnumMapping)
                {
                    var enumType = kvp.Value;
                    var enumCodes = Enum.GetNames(enumType).ToList();

                    // 檢查此 inputCode 是否存在於枚舉中
                    if (enumCodes.Contains(inputCode.CompanyCategory))
                    {
                        matchingCodes.AddRange(enumCodes);
                        break;
                    }
                }
            }

            // 去除重複的公司代碼
            matchingCodes = matchingCodes.Distinct().ToList();

            // 如果没有找到匹配的枚举，则返回空的列表
            if (!matchingCodes.Any())
            {
                return new List<string>();
            }

            return matchingCodes;
        }

        private static readonly List<string> ManageRoles = new List<string>
        {
            ERSConsts.UserRole.Admin.ToString(),
            ERSConsts.UserRole.AR_Finance.ToString(),
            ERSConsts.UserRole.AR_FinanceAdmin.ToString()
        };
    }
}
