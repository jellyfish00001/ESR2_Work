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
    /// 繳款已申請查詢
    /// </summary>
    [Route("api/[controller]")]
    public class ArPaymentSubmittedController : BaseController
    {
        private readonly IArPaymentSubmittedDomainService _arPaymentSubmittedDomainService;

        /// <summary>
        /// 建構繳款已申請查詢 Controller
        /// </summary>
        public ArPaymentSubmittedController(IArPaymentSubmittedDomainService arPaymentSubmittedDomainService)
        {
            _arPaymentSubmittedDomainService = arPaymentSubmittedDomainService;
        }

        /// <summary>
        /// 已申請列表
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<List<ArPaymentSubmittedListDto>>> Query(
            [FromBody] Request<ArPaymentSubmittedQueryDto> request)
        {
            return await _arPaymentSubmittedDomainService.QuerySubmittedList(request, this.userId);
        }

        /// <summary>
        /// 有權限公司別
        /// </summary>
        [HttpGet("companies")]
        public async Task<Result<List<string>>> GetCompanies()
        {
            return await _arPaymentSubmittedDomainService.GetAuthorizedCompanies(this.userId);
        }

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        [HttpGet("types")]
        public async Task<Result<List<ArPaymentPendingOptionDto>>> GetTypes()
        {
            return await _arPaymentSubmittedDomainService.GetPaymentTypes();
        }

        /// <summary>
        /// 下載已申請列表 Excel
        /// </summary>
        [HttpPost("download")]
        public async Task<FileResult> Download([FromBody] Request<ArPaymentSubmittedQueryDto> request)
        {
            XSSFWorkbook workbook =
                await _arPaymentSubmittedDomainService.DownloadSubmittedList(request, this.userId);
            string fileName = $"ArPaymentSubmitted_{System.DateTime.Now:yyyy-MM-dd}.xlsx";
            return ExcelFile(workbook, fileName);
        }

        /// <summary>
        /// 取消繳款單（temporary／pending_approval）
        /// </summary>
        [HttpPost("cancel")]
        public async Task<Result<string>> Cancel([FromQuery] string rno)
        {
            return await _arPaymentSubmittedDomainService.Cancel(rno, this.userId);
        }
    }
}
