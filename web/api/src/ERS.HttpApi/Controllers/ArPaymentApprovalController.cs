using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArApprovalFlow;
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
    /// 繳款簽核引擎（獨立於 ApprovalFlow）
    /// </summary>
    [Route("api/[controller]")]
    public class ArPaymentApprovalController : BaseController
    {
        private readonly IArPaymentApprovalService _arPaymentApprovalService;

        public ArPaymentApprovalController(IArPaymentApprovalService arPaymentApprovalService)
        {
            _arPaymentApprovalService = arPaymentApprovalService;
        }

        /// <summary>
        /// 產生第一階段簽核流程（body＝開立頁 head；勿只傳 rno 再查庫）
        /// </summary>
        //[HttpPost("stage1")]
        //public async Task<Result<List<ArApprovalFlowDto>>> Stage1([FromBody] ArPaymentHeadDto request)
        //{
        //    return await _arPaymentApprovalService.GenerateStage1(request, this.userId);
        //}

        /// <summary>
        /// 產生第二階段簽核流程（供未來 Job 呼叫）
        /// </summary>
        [HttpPost("stage2")]
        public async Task<Result<List<ArApprovalFlowDto>>> Stage2([FromQuery] string rno)
        {
            return await _arPaymentApprovalService.GenerateStage2(rno, this.userId);
        }

        /// <summary>
        /// 同意
        /// </summary>
        [HttpPost("approve")]
        public async Task<Result<string>> Approve([FromBody] ArApprovalFlowDto request)
        {
            return await _arPaymentApprovalService.Approve(request, this.userId);
        }

        /// <summary>
        /// 駁回
        /// </summary>
        [HttpPost("reject")]
        public async Task<Result<string>> Reject([FromBody] ArApprovalFlowDto request)
        {
            return await _arPaymentApprovalService.Reject(request, this.userId);
        }

        /// <summary>
        /// 返回申請人（可再編輯送出；非報銷加簽鏈）
        /// </summary>
        [HttpPost("return")]
        public async Task<Result<string>> Return([FromBody] ArApprovalFlowDto request)
        {
            return await _arPaymentApprovalService.Return(request, this.userId);
        }

        /// <summary>
        /// 承辦二次補繳（PIC2＋Shortfall）
        /// </summary>
        [HttpPost("makeup")]
        public async Task<Result<string>> Makeup([FromBody] ArApprovalFlowDto request)
        {
            return await _arPaymentApprovalService.Makeup(request, this.userId);
        }

        /// <summary>
        /// 查詢簽核流程
        /// </summary>
        [HttpGet("flows")]
        public async Task<Result<List<ArApprovalFlowDto>>> Flows([FromQuery] string rno)
        {
            return await _arPaymentApprovalService.GetFlowList(rno);
        }

#if DEBUG
        // =====================================================================
        // TODO(DELETE-AFTER-INTEGRATION)：繳款單開立串接 stage1、對賬 Job 串接 stage2／
        // check_status 更新後，刪除此區 stub API，並一併刪除：
        // - IArPaymentApprovalService.SeedHead／UpdateCheckStatus
        // - ArPaymentApprovalService 對應方法
        // - IArPaymentApprovalDomainService／ArPaymentApprovalDomainService
        //   SeedHead／UpdateCheckStatus／UpsertStubPaymentItem
        // 勿長期保留，避免測試 API 堆積
        // =====================================================================

        /// <summary>
        /// 【暫存手測・串接後刪】建立最小 head（body＝ArPaymentHeadDto；承辦／會計可選 query）
        /// </summary>
        [HttpPost("stub/seed-head")]
        public async Task<Result<ArPaymentHeadDto>> SeedHead(
            [FromBody] ArPaymentHeadDto request,
            [FromQuery] string person_in_charge = null,
            [FromQuery] string finance1_pic = null,
            [FromQuery] string finance2_pic = null)
        {
            return await _arPaymentApprovalService.SeedHead(
                request, person_in_charge, finance1_pic, finance2_pic, this.userId);
        }

        /// <summary>
        /// 【暫存手測・串接後刪】更新 check_status
        /// </summary>
        [HttpPut("stub/check-status")]
        public async Task<Result<string>> UpdateCheckStatus(
            [FromQuery] string rno,
            [FromQuery] string check_status)
        {
            return await _arPaymentApprovalService.UpdateCheckStatus(rno, check_status, this.userId);
        }
#endif
    }
}
