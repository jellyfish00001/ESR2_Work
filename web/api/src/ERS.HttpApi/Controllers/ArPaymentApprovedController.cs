using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArPayment;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPOI.XSSF.UserModel;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    /// <summary>
    /// 繳款已簽核查詢
    /// </summary>
    [Route("api/[controller]")]
    public class ArPaymentApprovedController : BaseController
    {
        private readonly IArPaymentApprovedDomainService _arPaymentApprovedDomainService;

        public ArPaymentApprovedController(IArPaymentApprovedDomainService arPaymentApprovedDomainService)
        {
            _arPaymentApprovedDomainService = arPaymentApprovedDomainService;
        }

        /// <summary>
        /// 已簽核列表
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<List<ArPaymentApprovedListDto>>> Query(
            [FromBody] Request<ArPaymentApprovedQueryDto> request)
        {
            return await _arPaymentApprovedDomainService.QueryApprovedList(request, this.userId);
        }

        /// <summary>
        /// 有權限公司別
        /// </summary>
        [HttpGet("companies")]
        public async Task<Result<List<string>>> GetCompanies()
        {
            return await _arPaymentApprovedDomainService.GetAuthorizedCompanies(this.userId);
        }

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        [HttpGet("types")]
        public async Task<Result<List<ArPaymentPendingOptionDto>>> GetTypes()
        {
            return await _arPaymentApprovedDomainService.GetPaymentTypes();
        }

        /// <summary>
        /// 下載已簽核列表 Excel
        /// </summary>
        [HttpPost("download")]
        public async Task<FileResult> Download([FromBody] Request<ArPaymentApprovedQueryDto> request)
        {
            XSSFWorkbook workbook =
                await _arPaymentApprovedDomainService.DownloadApprovedList(request, this.userId);
            string fileName = $"ArPaymentApproved_{System.DateTime.Now:yyyy-MM-dd}.xlsx";
            return ExcelFile(workbook, fileName);
        }
    }
}
