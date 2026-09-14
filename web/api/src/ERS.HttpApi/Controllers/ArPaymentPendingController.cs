using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArPayment;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    /// <summary>
    /// 繳款待簽核
    /// </summary>
    [Route("api/[controller]")]
    public class ArPaymentPendingController : BaseController
    {
        private readonly IArPaymentPendingDomainService _arPaymentPendingDomainService;

        public ArPaymentPendingController(IArPaymentPendingDomainService arPaymentPendingDomainService)
        {
            _arPaymentPendingDomainService = arPaymentPendingDomainService;
        }

        /// <summary>
        /// 待簽核列表
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<List<ArPaymentPendingListDto>>> Query([FromBody] Request<ArPaymentPendingQueryDto> request)
        {
            return await _arPaymentPendingDomainService.QueryPendingList(request, this.userId);
        }

        /// <summary>
        /// 公司別下拉
        /// </summary>
        [HttpGet("companies")]
        public async Task<Result<List<string>>> GetCompanies()
        {
            return await _arPaymentPendingDomainService.GetPendingCompanies(this.userId);
        }

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        [HttpGet("types")]
        public async Task<Result<List<ArPaymentPendingOptionDto>>> GetTypes()
        {
            return await _arPaymentPendingDomainService.GetPaymentTypes();
        }

        /// <summary>
        /// 下載分攤 Excel
        /// </summary>
        [HttpPost("allocate/download")]
        public async Task<FileResult> DownloadAllocate([FromBody] ArPaymentAllocateDownloadDto request)
        {
            byte[] data = await _arPaymentPendingDomainService.DownloadAllocateExcel(request, this.userId);
            return File(data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ar-payment-allocate.xlsx");
        }

        /// <summary>
        /// 上傳分攤 Excel
        /// </summary>
        [HttpPost("allocate/upload")]
        public async Task<Result<string>> UploadAllocate(IFormFile excelFile)
        {
            return await _arPaymentPendingDomainService.UploadAllocateExcel(excelFile, this.userId);
        }
    }
}
