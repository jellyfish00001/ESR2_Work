using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArFinancePendingReverse;
using ERS.DTO.ArPayment;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    /// <summary>
    /// 繳款待簽核 Reverse 清單（Reverse Review）
    /// </summary>
    [Route("api/[controller]")]
    public class ArFinancePendingReverseController : BaseController
    {
        private readonly IArFinancePendingReverseDomainService _domainService;

        public ArFinancePendingReverseController(IArFinancePendingReverseDomainService domainService)
        {
            _domainService = domainService;
        }

        /// <summary>
        /// 待簽核 Reverse 列表
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<List<ArFinancePendingReverseListDto>>> Query(
            [FromBody] Request<ArFinancePendingReverseQueryDto> request)
        {
            return await _domainService.QueryList(request, this.userId);
        }

        /// <summary>
        /// Reverse Review 待簽公司別
        /// </summary>
        [HttpGet("companies")]
        public async Task<Result<List<string>>> GetCompanies()
        {
            return await _domainService.GetCompanies(this.userId);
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
        public async Task<Result<List<ArFinancePendingReverseDetailDto>>> QueryDetail(
            [FromQuery] string rno, [FromQuery] string carryNo)
        {
            return await _domainService.QueryDetail(rno, carryNo, this.userId);
        }

        /// <summary>
        /// 批次同意
        /// </summary>
        [HttpPost("approve")]
        public async Task<Result<string>> Approve(
            [FromBody] List<string> rnoList, [FromQuery] string approveRemark = null)
        {
            return await _domainService.Approve(rnoList, approveRemark, this.userId);
        }

        /// <summary>
        /// 批次駁回
        /// </summary>
        [HttpPost("reject")]
        public async Task<Result<string>> Reject(
            [FromBody] List<string> rnoList, [FromQuery] string approveRemark = null)
        {
            return await _domainService.Reject(rnoList, approveRemark, this.userId);
        }
    }
}
