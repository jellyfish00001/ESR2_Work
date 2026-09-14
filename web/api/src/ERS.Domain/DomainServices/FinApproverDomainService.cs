﻿using ERS.DTO;
using ERS.DTO.DataDictionary;
using ERS.DTO.FinApprover;
using ERS.DTO.Finreview;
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
    /// <summary>
    /// 財務簽核人員維護（BD02）
    /// </summary>
    public class FinApproverDomainService : CommonDomainService, IFinApproverDomainService
    {
        private IFinreviewRepository _FinreviewRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IObjectMapper _ObjectMapper;
        private IEmpOrgRepository _EmpOrgRepository;
        private IDataDictionaryDomainService _DataDictionaryDomainService;
        public FinApproverDomainService(
            IFinreviewRepository FinreviewRepository,
            IEmployeeInfoRepository EmployeeInfoRepository,
            IObjectMapper ObjectMapper,
            IEmpOrgRepository EmpOrgRepository,
            IDataDictionaryDomainService DataDictionaryDomainService
        )
        {
            _FinreviewRepository = FinreviewRepository;
            _EmployeeInfoRepository = EmployeeInfoRepository;
            _ObjectMapper = ObjectMapper;
            _EmpOrgRepository = EmpOrgRepository;
            _DataDictionaryDomainService = DataDictionaryDomainService;
        }
        public async Task<Result<List<FinApproverDto>>> QueryPageFinApprover(Request<FinApproverParamsDto> request)
        {
            Result<List<FinApproverDto>> result = new Result<List<FinApproverDto>>();

            //先按filter挑出符合條件的Finreview
            List<FinancialApprover> finreview = (await _FinreviewRepository.WithDetailsAsync())
                        .Where(w => request.data.companyList.Contains(w.company))
                        .WhereIf(request.data.category != "-1", w => w.category == request.data.category)
                        .WhereIf(request.data.step_name != "-1", w => w.step_name == request.data.step_name)
                        .ToList();

            //最後再將finreview的rv1, rv2資料從Employee抓出來
            var finalQuery = (from f in finreview
                              select new FinApproverDto
                              {
                                  Id = f.Id,
                                  category = f.category,
                                  company = f.company,
                                  plant = f.plant,
                                  approver_emplid = string.IsNullOrEmpty(f.approver_emplid) ? "" : f.approver_emplid + " / " + f.ApproverName,
                                  step_name = f.step_name,
                                  signlevel = f.signlevel,
                                  muser = f.muser,
                                  mdate = f.mdate,
                              }).ToList();
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            result.total = finalQuery.Count;
            result.data = finalQuery.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return result;
        }
        public async Task<Result<string>> AddFinApprover(AddFinApproverDto request, string userId)
        {
            Result<string> result = new Result<string>();
            if (request.company.IsNullOrEmpty())
            {
                result.message = L["AddFail"] + "：" + L["CompanyNotEmpty"];
                result.status = 2;
                return result;
            }
            /*if (string.IsNullOrEmpty(request.company_code))
            {
                result.message = L["AddFail"] + "：" + L["CompanyCodeNotEmpty"];
                result.status = 2;
                return result;
            }*/
            if (!string.IsNullOrEmpty(request.approver_emplid))
            {
                bool empIsExist = (await _EmployeeInfoRepository.EmpIsExist(request.approver_emplid));
                if (empIsExist == false)
                {
                    result.message = L["AddFail"] + "：" + L["EmplidNotExist"];
                    result.status = 2;
                    return result;
                }
            }

            //做重复校验
            if (await IsExistFinApprover(request))
            {
                result.message = L["AddFail"] + "：" + L["FinApproverExist"];
                result.status = 2;
                return result;
            }
            FinancialApprover newFinreview = _ObjectMapper.Map<AddFinApproverDto, FinancialApprover>(request);
            EmployeeInfo employeeInfo= await _EmployeeInfoRepository.QueryByEmplid(newFinreview.approver_emplid);
            newFinreview.ApproverName= employeeInfo != null ? employeeInfo.name : string.Empty;
            newFinreview.cdate = System.DateTime.Now;
            newFinreview.cuser = userId;
            newFinreview.mdate = System.DateTime.Now;
            newFinreview.muser = userId;

            if (string.IsNullOrEmpty(request.plant))
            {
                if (request.category != "0")
                {
                    newFinreview.plant = "ALL";
                }
                else
                {
                    result.message = L["AddFail"] + "：" + L["PlantNotEmpty"];
                    result.status = 2;
                    return result;
                }
            }
            await _FinreviewRepository.InsertAsync(newFinreview);
            result.message = L["AddSuccess"];
            return result;
        }
        public async Task<bool> IsExistFinApprover(AddFinApproverDto input)
        {
            var result = false;
            var query = (await _FinreviewRepository.WithDetailsAsync())
            .Where(
                w => w.company == input.company &&
                     w.plant == input.plant &&
                     w.category == input.category &&
                     w.step_name == input.step_name &&
                     w.signlevel == input.signlevel
            )
            .WhereIf(!string.IsNullOrEmpty(input.approver_emplid), w => w.approver_emplid == input.approver_emplid)

            .FirstOrDefault();
            if (query != null)
            {
                result = true;
            }
            return result;
        }
        public async Task<Result<string>> EditFinApprover(FinApproverDto request, string userId)
        {
            Result<string> result = new Result<string>();
            FinancialApprover finreview = (await _FinreviewRepository.GetFinreviewById(request.Id));
            if (finreview != null)
            {
                finreview.company = request.company;
                finreview.plant = request.plant;

                if (!string.IsNullOrEmpty(request.approver_emplid))
                {
                    bool empIsExist = (await _EmployeeInfoRepository.EmpIsExist(request.approver_emplid));
                    if (empIsExist == false)
                    {
                        result.message = L["SaveFailMsg"] + "：" + L["EmplidNotExist"];
                        result.status = 2;
                        return result;
                    }
                }
                EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(request.approver_emplid);
                finreview.ApproverName = employeeInfo != null ? employeeInfo.name : string.Empty;
                finreview.approver_emplid = request.approver_emplid;
                finreview.category = request.category;
                finreview.step_name = request.step_name;
                finreview.signlevel = request.signlevel;
                finreview.muser = userId;
                finreview.mdate = System.DateTime.Now;
                result.message = L["SaveSuccessMsg"];
                await _FinreviewRepository.UpdateAsync(finreview);
            }
            else
            {
                result.message = L["SaveFailMsg"] + "：" + L["FinreviewNotFound"];
            }
            return result;
        }
        public async Task<Result<string>> DeleteFinApprover(List<Guid?> ids)
        {
            Result<string> result = new Result<string>();
            List<FinancialApprover> finreview = (await _FinreviewRepository.GetFinreviewsByIds(ids));
            if (finreview.Count <= 0)
            {
                result.message = L["DeleteFail"] + "：" + L["FinApproverNotFound"];
                result.status = 2;
                return result;
            }
            foreach (var item in finreview)
            {
                if (item == null)
                {
                    result.message = L["DeleteFail"] + "：" + L["FinApproverNotFound"];
                    result.status = 2;
                    return result;
                }
            }
            await _FinreviewRepository.DeleteManyAsync(finreview);
            result.message = L["DeleteSuccess"];
            return result;
        }

        // 获取财务审批人
        public async Task<Result<List<FinApproverDto>>> GetFinApprover(string company, string category, string dept, string type)
        {
            try
            {
                Result<List<FinApproverDto>> result = new Result<List<FinApproverDto>>();
                string deptPlant = (await _EmpOrgRepository.WithDetailsAsync())
                               .Where(o => o.deptid == dept)
                               .Select(o => o.plant_id_a)
                               .FirstOrDefault();

                var plantFilter = string.IsNullOrWhiteSpace(deptPlant)
                                ? "ALL"
                                : deptPlant;
                List<FinancialApprover> finreview = new List<FinancialApprover>();
                if (type == ERSConsts.FinanceSignType.Finance1.ToValue())
                {
                    finreview = (await _FinreviewRepository.WithDetailsAsync())
                            .Where(w => w.company == company && w.category == category
                            && w.plant.Trim().ToLower() == plantFilter.ToLower() && !string.IsNullOrWhiteSpace(w.approver_emplid)
                            && (w.step_name == ERSConsts.FinanceSignType.Finance1.ToValue() || w.step_name == ERSConsts.FinanceSignType.Finance2.ToValue()))
                           .ToList();
                    if (finreview == null || finreview.Count == 0)
                    {
                        finreview = (await _FinreviewRepository.WithDetailsAsync())
                          .Where(w => w.company == company && w.category == category
                          && w.plant.Trim().ToLower() == "all" && !string.IsNullOrWhiteSpace(w.approver_emplid)
                          && (w.step_name == ERSConsts.FinanceSignType.Finance1.ToValue() || w.step_name == ERSConsts.FinanceSignType.Finance2.ToValue()))
                         .ToList();
                    }
                }
                else if (type == ERSConsts.FinanceSignType.PostReview.ToValue())
                {
                    finreview = (await _FinreviewRepository.WithDetailsAsync())
                           .Where(w => w.company == company && w.category == category
                           && w.plant.Trim().ToLower() == plantFilter.ToLower() && !string.IsNullOrWhiteSpace(w.approver_emplid)
                           && w.step_name == ERSConsts.FinanceSignType.PostReview.ToValue())
                          .ToList();
                    if (finreview == null || finreview.Count == 0)
                    {
                        finreview = (await _FinreviewRepository.WithDetailsAsync())
                          .Where(w => w.company == company && w.category == category
                          && w.plant.Trim().ToLower() == "all" && !string.IsNullOrWhiteSpace(w.approver_emplid)
                           && w.step_name == ERSConsts.FinanceSignType.PostReview.ToValue())
                         .ToList();
                    }
                }
                else if (type == ERSConsts.FinanceSignType.PaymentReview.ToValue())
                {
                    finreview = (await _FinreviewRepository.WithDetailsAsync())
                           .Where(w => w.company == company && w.category == category
                           && w.plant.Trim().ToLower() == plantFilter.ToLower() && !string.IsNullOrWhiteSpace(w.approver_emplid)
                           && w.step_name == ERSConsts.FinanceSignType.PaymentReview.ToValue())
                          .ToList();
                    if (finreview == null || finreview.Count == 0)
                    {
                        finreview = (await _FinreviewRepository.WithDetailsAsync())
                          .Where(w => w.company == company && w.category == category
                          && w.plant.Trim().ToLower() == "all" && !string.IsNullOrWhiteSpace(w.approver_emplid)
                           && w.step_name == ERSConsts.FinanceSignType.PaymentReview.ToValue())
                         .ToList();
                    }
                }
                if (finreview == null || finreview.Count == 0)
                {
                    return new Result<List<FinApproverDto>> { message = L["FinReviewNotFound"], status = 2 };
                }
                List<FinApproverDto> finApproverDtos = _ObjectMapper.Map<List<FinancialApprover>, List<FinApproverDto>>(finreview);

                result.data = finApproverDtos;
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw;
            }
        }

        public async Task<Result<List<FinApproverDto>>> GetPostReviewApprover(string company, string category, string dept, string type)
        {
            try
            {
                Result<List<FinApproverDto>> result = new Result<List<FinApproverDto>>();
                FinancialApprover tmp1 = null;

                var deptPlant = await _EmpOrgRepository.GetPlantByDeptid(dept);
                if (string.IsNullOrWhiteSpace(deptPlant))
                {
                    deptPlant = "ALL";
                }
                var Reviews = await _FinreviewRepository.GetFinanceApprover(company, deptPlant, category, type);
                if (Reviews.Any())
                {
                    tmp1 = Reviews.FirstOrDefault();
                }
                else
                {
                    var allReviews = await _FinreviewRepository.GetFinanceApprover(company, "ALL", category, type);
                    tmp1 = allReviews.FirstOrDefault();
                }
                if (tmp1 != null)
                {
                    var mappedResult = _ObjectMapper.Map<FinancialApprover, FinApproverDto>(tmp1);
                    result.data = new List<FinApproverDto> { mappedResult };
                }
                else
                {
                    result.data = new List<FinApproverDto>();
                }

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 转单：获取签核全部会计
        /// </summary>
        public async Task<Result<IList<FinSignerDto>>> GetFinance(string user, string company)
        {
            Result<IList<FinSignerDto>> result = new();
            result.status = 2;
            List<string> stepnames = new List<string>
            {
                 ERSConsts.FinanceSignType.Finance1.ToValue(),
                 ERSConsts.FinanceSignType.Finance2.ToValue()
             };
            IList<FinancialApprover> finreviews = await _FinreviewRepository.ReadOnlyByCompany(company, stepnames);

            var finsignerDtos = new List<FinSignerDto>();

            foreach (var group in finreviews)
            {
                var dto = new FinSignerDto
                {
                    Id = Guid.NewGuid(),
                    plant = group.plant,
                    company = group.company,
                    category = group.category
                };

                Result<List<QueryDataDictionaryDto>> financeCategeryList = await _DataDictionaryDomainService.GetDictionaryByCategory(ERSConsts.DataDictionaryEnum.FinanceApproverCategory.ToValue(), null);
                var dictionaryData = financeCategeryList?.data ?? new List<QueryDataDictionaryDto>();

                var matchingCategory = dictionaryData.FirstOrDefault(o => o.Value != null && o.Value == group.category);

                dto.category = matchingCategory != null ? System.Globalization.CultureInfo.CurrentCulture.Name switch
                {
                    "zh-TW" => matchingCategory.NameZhtw ?? group.category, // 中文繁体
                    "vn" => matchingCategory.NameVn ?? group.category,   // 越南语
                    "es-MX" => matchingCategory.NameEs ?? group.category,   // 西班牙语
                    "en" => matchingCategory.Name ?? group.category,   // 英语
                    "cz" => matchingCategory.NameCz ?? group.category,   // 捷克语
                    "zh-CN" => matchingCategory.NameZhcn ?? group.category,   // 捷克语
                    _ => matchingCategory.NameZhcn ?? group.category,        // 默认语言（例如英文）
                } : group.category; // 如果没有找到匹配字典项，设为空字符串
                // 查找会计1和会计2的记录
                if (group.step_name == ERSConsts.FinanceSignType.Finance1.ToValue())
                {
                    dto.ref1 = group.approver_emplid ?? string.Empty;
                }

                if (group.step_name == ERSConsts.FinanceSignType.Finance2.ToValue())
                {
                    dto.ref2 = group.approver_emplid ?? string.Empty;
                }

                finsignerDtos.Add(dto);
            }

            result.data = finsignerDtos;
            result.status = 1;
            return result;
        }

        //当前登录人工号，判断这个人是不是会计。 finreview存在这个人返回TRUE
        public async Task<Result<bool>> IsAccountantOrNot(string user)
        {
            Result<bool> result = new Result<bool>();
            FinancialApprover finData = (await _FinreviewRepository.WithDetailsAsync()).Where(i => i.approver_emplid == user && (i.step_name == ERSConsts.FinanceSignType.Finance1.ToValue() || i.step_name == ERSConsts.FinanceSignType.Finance2.ToValue())).FirstOrDefault();
            if (finData != null)
            {
                result.data = true;
            }
            else
            {
                result.data = false;
            }
            return result;
        }
    }
}
