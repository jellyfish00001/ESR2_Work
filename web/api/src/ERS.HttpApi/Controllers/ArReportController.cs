using ERS.DTO;
using ERS.DTO.ArFinancePendingAccount;
using ERS.DTO.ArPayment;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    /// <summary>
    /// 報表查詢
    /// </summary>
    [Route("api/[controller]")]
    public class ArReportController : BaseController
    {
        private readonly IArReportDomainService _arReportDomainService;

        public ArReportController(IArReportDomainService arReportDomainService)
        {
            _arReportDomainService = arReportDomainService;
        }

        /// <summary>
        /// 待簽核入賬列表 Reverse (查詢)
        /// </summary>
        [HttpPost("financePending/query/reverse")]
        public async Task<Result<List<ArFinancePendingAccountListDto>>> ReverseQuery(
            [FromBody] Request<ArFinancePendingAccountQueryDto> request)
        {
            return await _arReportDomainService.QueryList(request, this.userId, ERSConsts.FinanceSignType.ReverseReview.ToValue());
        }

        /// <summary>
        /// 待簽核入賬列表 (查詢)
        /// </summary>
        [HttpPost("financePending/query/postreview")]
        public async Task<Result<List<ArFinancePendingAccountListDto>>> PostReviewQuery(
            [FromBody] Request<ArFinancePendingAccountQueryDto> request)
        {
            return await _arReportDomainService.QueryList(request, this.userId, ERSConsts.FinanceSignType.PostReview.ToValue());
        }

        /// <summary>
        /// 待簽核入賬列表 (批次同意)
        /// </summary>
        [HttpPost("financePending/approve")]
        public async Task<Result<string>> Approve(
            [FromBody] List<string> rnoList, [FromQuery] string approveRemark = null)
        {
            return await _arReportDomainService.Approve(rnoList, approveRemark, this.userId);
        }

        /// <summary>
        /// 待簽核入賬列表 (批次駁回)
        /// </summary>
        [HttpPost("financePending/reject")]
        public async Task<Result<string>> Reject(
            [FromBody] List<string> rnoList, [FromQuery] string approveRemark = null)
        {
            return await _arReportDomainService.Reject(rnoList, approveRemark, this.userId);
        }

        /// <summary>
        /// 待簽核 Reverse 列表 (批次同意)
        /// </summary>
        [HttpPost("financePending/reverse/approve")]
        public async Task<Result<string>> ReverseApprove(
            [FromBody] List<string> rnoList, [FromQuery] string approveRemark = null)
        {
            return await _arReportDomainService.ReverseApprove(rnoList, approveRemark, this.userId);
        }

        /// <summary>
        /// 待簽核 Reverse 列表 (批次駁回)
        /// </summary>
        [HttpPost("financePending/reverse/reject")]
        public async Task<Result<string>> ReverseReject(
            [FromBody] List<string> rnoList, [FromQuery] string approveRemark = null)
        {
            return await _arReportDomainService.ReverseReject(rnoList, approveRemark, this.userId);
        }

        /// <summary>
        /// 入賬明細
        /// </summary>
        [HttpGet("arCashCarrydetail")]
        public async Task<Result<List<ArFinancePendingAccountDetailDto>>> QueryDetail([FromQuery] string carryHeadId)
        {
            return await _arReportDomainService.QueryDetail(carryHeadId);
        }
    }
}
