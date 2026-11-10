using ERS.DTO;
using ERS.DTO.BDCompanyCategory;
using ERS.Entities;
using ERS.Entities.Company;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    public class BDCompanyCategoryController : BaseController
    {
        public IBDCompanyCategoryDomainService _iBDCompanyCategoryService;
        public BDCompanyCategoryController(IBDCompanyCategoryDomainService iBDCompanyCategoryService)
        {
            _iBDCompanyCategoryService = iBDCompanyCategoryService;
        }

        [HttpPost("view")]
        public async Task<Result<List<BDCompanyCategoryParamDto>>> GetCompanyInfoByKeys([FromBody] Request<BDCompanyCategoryParamDto> model) => await _iBDCompanyCategoryService.Search(model);

        [HttpPost("edit")]
        public async Task<Result<string>> EditCompanyInfo([FromBody] BDCompanyCategoryParamDto request)
        {
            return await _iBDCompanyCategoryService.Update(request, this.userId);
        }

        [HttpPost("add")]
        public async Task<Result<string>> AddCompanyInfo([FromBody] BDCompanyCategoryParamDto request)
        {
            return await _iBDCompanyCategoryService.Create(request, this.userId);
        }

        [HttpDelete("delete")]
        public async Task<Result<string>> DeleteCompanyInfo([FromBody] List<string> ids)
        {
            return await _iBDCompanyCategoryService.Delete(ids);
        }

        [HttpGet("GetCategoryListByUserId")]
        public async Task<Result<List<BDCompanyCategoryParamDto>>> GetCategoryListByUserId(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                userId = this.userId;
            }
            return await _iBDCompanyCategoryService.GetCategoryListByUserId(userId);
        }

        [HttpGet("GetCategoryListAdminByUserId")]
        public async Task<Result<List<BDCompanyCategoryParamDto>>> GetCategoryListAdminByUserId(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                userId = this.userId;
            }
            return await _iBDCompanyCategoryService.GetCategoryListAdminByUserId(userId);
        }

        [HttpGet("list")]
        public async Task<Result<List<BDCompanyCategoryParamDto>>> GetAllCompanyCategoryList() => await _iBDCompanyCategoryService.GetAllCompanyCategoryList();
        [HttpGet("siteList")]
        public async Task<Result<List<BDCompanySiteParamDto>>> GetCompanySiteList(string CompanyCategory) => await _iBDCompanyCategoryService.GetCompanySiteList(CompanyCategory);
        [HttpGet("companyName")]
        public async Task<Result<Company>> GetCompanyByCompanyCode(string CompanyCode, string Language = "en") => await _iBDCompanyCategoryService.GetCompanyByCompanyCode(CompanyCode, Language);
        [HttpGet("vcfList")]
        public async Task<Result<List<VCFCode>>> GetVCFCompany(string vendorCode, string accountGroup) => await _iBDCompanyCategoryService.GetVCFCompany(vendorCode, accountGroup);

        [HttpGet("areas")]
        public async Task<Result<List<string>>> GetAllAreaList() => await _iBDCompanyCategoryService.GetAllAreaList();

        [HttpGet("user-area")]
        public async Task<Result<string>> GetCompanyCategoryArea()
        {
            return await _iBDCompanyCategoryService.GetCompanyCategoryArea(this.userId);
        }
        [HttpGet("user-all-area")]
        public async Task<Result<List<string>>> GetPermissionAreaByUserId()
        {
            return await _iBDCompanyCategoryService.GetPermissionAreaByUserId(this.userId);
        }

        [HttpPost("findByArea/{area}")]
        public async Task<Result<List<BDCompanyCategoryParamDto>>> GetInfoByArea(string area) => await _iBDCompanyCategoryService.GetInfoByArea(area);

        [HttpGet("vatRate")]
        public async Task<Result<decimal>> GetVatRateByCompanyCategoryAndArea(string category, string area) => await _iBDCompanyCategoryService.GetVatRateByCompanyCategoryAndArea(category, area);

        /// <summary>
        /// 繳款單 公司別 (填單)
        /// </summary>
        /// <returns></returns>
        [HttpGet("ArCompanyList")]
        public async Task<Result<List<string>>> GetArCategoryListByUserId() => await _iBDCompanyCategoryService.GetArCategoryListByUserId(this.userId);

        /// <summary>
        /// 繳款單 公司別 (已簽核)
        /// </summary>
        /// <returns></returns>
        [HttpGet("ArApprovedCompanyList")]
        public async Task<Result<List<string>>> GetArApprovedCategoryListByUserId() => await _iBDCompanyCategoryService.GetArApprovedCategoryListByUserId(this.userId);

        /// <summary>
        /// 繳款單 公司別 (待簽核)
        /// </summary>
        /// <returns></returns>
        [HttpGet("ArSignCompanyList")]
        public async Task<Result<List<string>>> GetArSignCategoryListByUserId() => await _iBDCompanyCategoryService.GetArSignCategoryListByUserId(this.userId);

    }
}
