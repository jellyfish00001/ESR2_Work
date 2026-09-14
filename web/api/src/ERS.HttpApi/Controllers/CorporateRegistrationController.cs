using ERS.DTO;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERS.Entities;
using ERS.DTO.CorporateRegistration;

namespace ERS.Controllers
{

    [AllowAnonymous]
    [Route("api/[controller]")]
    public class CorporateRegistrationController : BaseController
    {
        private ICorporateRegistrationDomainService _corporateRegistrationDomainService;

        public CorporateRegistrationController(ICorporateRegistrationDomainService corporateRegistrationDomainService)
        {
            _corporateRegistrationDomainService = corporateRegistrationDomainService;
        }

        [HttpPost("view")]
        public async Task<Result<List<CorporateRegistration>>> Search([FromBody] Request<CorporateRegistrationParamDto> model) => await _corporateRegistrationDomainService.Search(model.data.unifyNo, model.data.name, model.pageIndex, model.pageSize);

        //用統編檢查是否使用統一發票
        [HttpGet("check")]
        public async Task<Result<bool>> CheckUseInvoice(string sellerTaxNo) => await _corporateRegistrationDomainService.CheckUseInvoice(sellerTaxNo);

    }
}