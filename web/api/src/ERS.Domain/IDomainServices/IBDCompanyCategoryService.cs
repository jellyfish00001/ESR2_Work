using Abp.Domain.Services;
using ERS.DTO;
using ERS.DTO.BDCompanyCategory;
using ERS.Entities;
using ERS.Entities.Company;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IDomainServices
{
    public interface IBDCompanyCategoryDomainService : IDomainService
    {
        Task<Result<string>> Update(BDCompanyCategoryParamDto en, string userId);
        Task<Result<string>> Create(BDCompanyCategoryParamDto model, string userId);
        Task<Result<string>> Delete(List<string> ids);
        Task<Result<List<BDCompanyCategoryParamDto>>> Search(Request<BDCompanyCategoryParamDto> request);
        Task<Result<List<BDCompanyCategoryParamDto>>> GetCategoryListByUserId(string userId);
        Task<Result<List<BDCompanyCategoryParamDto>>> GetCategoryListAdminByUserId(string userId);
        Task<Result<List<BDCompanyCategoryParamDto>>> GetAllCompanyCategoryList();
        Task<Result<List<BDCompanySiteParamDto>>> GetCompanySiteList(string CompanyCategory);
        Task<Result<Company>> GetCompanyByCompanyCode(string CompanyCode, string Language = "en");
        Task<Result<List<VCFCode>>> GetVCFCompany(string vendorCode, string accountGroup);
        Task<Result<List<string>>> GetAllAreaList();
        Task<Result<string>> GetCompanyCategoryArea(string userId);
        Task<Result<List<string>>> GetPermissionAreaByUserId(string userId);

        Task<Result<string>> GetCompanyCategoryCurrency(string area);
        Task<Result<List<BDCompanyCategoryParamDto>>> GetInfoByArea(string area);

        Task<Result<decimal>> GetVatRateByCompanyCategoryAndArea(string category, string area);

        Task<Result<List<string>>> GetArCategoryListByUserId(string userId);

        Task<Result<List<string>>> GetArApprovedCategoryListByUserId(string userId);

        Task<Result<List<string>>> GetArSignCategoryListByUserId(string userId);

        Task<Result<string>> GetBaseCurry(string comapny);

        Task<Result<string>> GetCompanySap(string company);

        Task<Result<List<BDCompanyCategoryParamDto>>> GetArCategoryListByUserIdForm(string userid);
    }
}