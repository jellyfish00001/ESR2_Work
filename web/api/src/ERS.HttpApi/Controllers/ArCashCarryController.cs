using ERS.DTO;
using ERS.DTO.ArCashCarryDetail;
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
    /// <summary>
    /// 繳款入賬明細（檢視、重產、會計編輯、Finance1 檢核）
    /// </summary>
    [Route("api/[controller]")]
    public class ArCashCarryController : BaseController
    {
        private readonly IArCashCarryDomainService _arCashCarryDomainService;

        public ArCashCarryController(IArCashCarryDomainService arCashCarryDomainService)
        {
            _arCashCarryDomainService = arCashCarryDomainService;
        }

        /// <summary>
        /// 取回單張繳款單的入賬主檔、明細與目前使用者的操作權限
        /// </summary>
        [HttpGet("detail")]
        public async Task<Result<ArCashCarryViewDto>> GetDetail([FromQuery] string rno)
        {
            return await _arCashCarryDomainService.GetViewAsync(rno, this.userId);
        }

        /// <summary>
        /// 重產入賬明細（限具繳款管理角色的 Finance1 待簽人）
        /// </summary>
        [HttpPost("regenerate")]
        public async Task<Result<List<ArCashCarryheadDto>>> Regenerate([FromQuery] string rno)
        {
            return await _arCashCarryDomainService.RegenerateAsync(rno, this.userId);
        }

        /// <summary>
        /// 會計編輯入賬明細白名單欄位
        /// </summary>
        [HttpPost("update-detail")]
        public async Task<Result<string>> UpdateDetail(
            [FromQuery] string rno, [FromBody] List<ArCashCarrydetailEditDto> edits)
        {
            return await _arCashCarryDomainService.UpdateDetailsAsync(rno, edits, this.userId);
        }

        /// <summary>
        /// Finance1 同意前檢核
        /// </summary>
        [HttpPost("validate")]
        public async Task<Result<List<string>>> Validate([FromQuery] string rno)
        {
            return await _arCashCarryDomainService.ValidateForFinance1Async(rno);
        }
    }
}
