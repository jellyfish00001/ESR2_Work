using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArAccountReport;
using ERS.DTO.ArFinancePendingAccount;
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
    /// 繳款入賬清單明細報表
    /// </summary>
    [Route("api/[controller]")]
    public class ArAccountReportController : BaseController
    {
        private readonly IArAccountReportDomainService _domainService;

        public ArAccountReportController(IArAccountReportDomainService domainService)
        {
            _domainService = domainService;
        }

        /// <summary>
        /// 入賬清單列表
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<List<ArAccountReportListDto>>> Query(
            [FromBody] Request<ArAccountReportQueryDto> request)
        {
            return await _domainService.QueryList(request, this.userId);
        }

        /// <summary>
        /// 有權限公司別
        /// </summary>
        [HttpGet("companies")]
        public async Task<Result<List<string>>> GetCompanies()
        {
            return await _domainService.GetAuthorizedCompanies(this.userId);
        }

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        [HttpGet("types")]
        public async Task<Result<List<ArPaymentPendingOptionDto>>> GetTypes()
        {
            return await _domainService.GetPaymentTypes();
        }

        /// <summary>
        /// 入賬明細
        /// </summary>
        [HttpGet("detail")]
        public async Task<Result<List<ArFinancePendingAccountDetailDto>>> QueryDetail(
            [FromQuery] string rno, [FromQuery] string carryNo)
        {
            return await _domainService.QueryDetail(rno, carryNo, this.userId);
        }

        /// <summary>
        /// 下載入賬清單 Excel（allPage=Y 下載全部）
        /// </summary>
        [HttpPost("download")]
        public async Task<FileResult> Download(
            [FromBody] Request<ArAccountReportQueryDto> request, [FromQuery] string allPage)
        {
            XSSFWorkbook workbook = await _domainService.Download(request, this.userId, allPage);
            return ExcelFile(workbook, "AccountReport.xlsx");
        }

        /// <summary>
        /// 發起 Reverse
        /// </summary>
        [HttpPost("reverse")]
        public async Task<Result<string>> Reverse(
            [FromQuery] string carryNo, [FromBody] string reverseReason)
        {
            return await _domainService.Reverse(carryNo, reverseReason, this.userId);
        }

        /// <summary>
        /// 更新 Reverse 傳票號
        /// </summary>
        [HttpPost("update-docno")]
        public async Task<Result<string>> UpdateReverseDocNo(
            [FromQuery] string carryNo, [FromBody] string docNo)
        {
            return await _domainService.UpdateReverseDocNo(carryNo, docNo, this.userId);
        }
    }
}
