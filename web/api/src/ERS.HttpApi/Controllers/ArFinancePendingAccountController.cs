using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArFinancePendingAccount;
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
    /// 繳款待簽核入賬清單（Post Review）
    /// </summary>
    [Route("api/[controller]")]
    public class ArFinancePendingAccountController : BaseController
    {
        private readonly IArFinancePendingAccountDomainService _domainService;

        public ArFinancePendingAccountController(IArFinancePendingAccountDomainService domainService)
        {
            _domainService = domainService;
        }

        /// <summary>
        /// 待簽核入賬列表
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<List<ArFinancePendingAccountListDto>>> Query(
            [FromBody] Request<ArFinancePendingAccountQueryDto> request)
        {
            return await _domainService.QueryList(request, this.userId);
        }

        /// <summary>
        /// Post Review 待簽公司別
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
        public async Task<Result<List<ArFinancePendingAccountDetailDto>>> QueryDetail(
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
