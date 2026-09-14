using ERS.DTO;
using ERS.DTO.BDVender;
using ERS.IDomainServices;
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
    public class BDVenderController : BaseController
    {
        public IBDVenderDomainService _supplierSercive;

        public BDVenderController(IBDVenderDomainService supplierSercive)
        {
            _supplierSercive = supplierSercive;
        }

        [HttpPost("view")]
        public async Task<IActionResult> GetSupplierInfoByKeys([FromBody] Request<BDVenderParamDto> model)
        {
            Result<List<BDVenderParamDto>> result = await _supplierSercive.Search(model);
            return Ok(result);
        }

        [HttpPost("edit")]
        public async Task<Result<string>> EditSupplierInfo([FromBody] BDVenderParamDto request)
        {
            return await _supplierSercive.UpdateSupplierInfo(request, this.userId);
        }

        [HttpPost("add")]
        public async Task<Result<string>> AddSupplierInfo([FromBody] BDVenderParamDto request)
        {
            return await _supplierSercive.Create(request, this.userId);
        }

        [HttpDelete("delete")]
        public async Task<Result<string>> DeleteSupplierInfo([FromBody] List<string> ids)
        {
            return await _supplierSercive.DeleteSupplier(ids);
        }

        [HttpPost("update-pass-invalid")]
        public async Task<Result<string>> UpdatePassInvalidBatch([FromBody] List<BDVenderParamDto> request)
        {
            return await _supplierSercive.UpdatePassInvalidBatch(request, this.userId);
        }

        [HttpPost("download")]
        public async Task<IActionResult> DownloadInfoByKeys([FromBody] Request<BDVenderParamDto> model)
        {
            Result<List<BDVenderParamDto>> result = await _supplierSercive.Download(model);
            return Ok(result);
        }

        [HttpGet("list")]
        public async Task<Result<List<BDVenderParamDto>>> GetAllVendors() => await _supplierSercive.GetAllVendors();

        [HttpGet("{vendorNo}")]
        public async Task<Result<BDVenderParamDto>> QuerVendorDetail([FromRoute] string vendorNo) => await _supplierSercive.QuerVendorDetail(vendorNo);

    }
}
