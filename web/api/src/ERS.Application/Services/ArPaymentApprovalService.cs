using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArApprovalFlow;
using ERS.DTO.ArPayment;
using ERS.IDomainServices;
using Volo.Abp.Application.Services;

namespace ERS.Services
{
    /// <summary>
    /// 繳款簽核應用服務
    /// </summary>
    public class ArPaymentApprovalService : ApplicationService, IArPaymentApprovalService
    {
        private readonly IArPaymentApprovalDomainService _ArPaymentApprovalDomainService;

        public ArPaymentApprovalService(IArPaymentApprovalDomainService ArPaymentApprovalDomainService)
        {
            _ArPaymentApprovalDomainService = ArPaymentApprovalDomainService;
        }

        /// <summary>
        /// 產生第一階段簽核（body＝開立頁 ArPaymentHeadDto）
        /// </summary>
        //public async Task<Result<List<ArApprovalFlowDto>>> GenerateStage1(ArPaymentHeadDto request, string userId)
        //{
        //    return await _ArPaymentApprovalDomainService.GenerateStage1(request, userId);
        //}

        /// <summary>
        /// 產生第二階段簽核
        /// </summary>
        public async Task<Result<List<ArApprovalFlowDto>>> GenerateStage2(string rno, string userId)
        {
            return await _ArPaymentApprovalDomainService.GenerateStage2(rno, userId);
        }

        /// <summary>
        /// 同意
        /// </summary>
        public async Task<Result<string>> Approve(ArApprovalFlowDto request, string userId)
        {
            return await _ArPaymentApprovalDomainService.Approve(request, userId);
        }

        /// <summary>
        /// 駁回
        /// </summary>
        public async Task<Result<string>> Reject(ArApprovalFlowDto request, string userId)
        {
            return await _ArPaymentApprovalDomainService.Reject(request, userId);
        }

        /// <summary>
        /// 返回申請人
        /// </summary>
        public async Task<Result<string>> Return(ArApprovalFlowDto request, string userId)
        {
            return await _ArPaymentApprovalDomainService.Return(request, userId);
        }

        /// <summary>
        /// 承辦二次補繳
        /// </summary>
        public async Task<Result<string>> Makeup(ArApprovalFlowDto request, string userId)
        {
            return await _ArPaymentApprovalDomainService.Makeup(request, userId);
        }

        /// <summary>
        /// 查詢流程
        /// </summary>
        public async Task<Result<List<ArApprovalFlowDto>>> GetFlowList(string rno)
        {
            return await _ArPaymentApprovalDomainService.GetFlowList(rno);
        }

        /// <summary>
        /// 【暫存手測・串接後刪】seed head
        /// </summary>
        public async Task<Result<ArPaymentHeadDto>> SeedHead(
            ArPaymentHeadDto request,
            string personInCharge,
            string finance1Pic,
            string finance2Pic,
            string userId)
        {
            return await _ArPaymentApprovalDomainService.SeedHead(
                request, personInCharge, finance1Pic, finance2Pic, userId);
        }

        /// <summary>
        /// 【暫存手測・串接後刪】更新 check_status
        /// </summary>
        public async Task<Result<string>> UpdateCheckStatus(string rno, string checkStatus, string userId)
        {
            return await _ArPaymentApprovalDomainService.UpdateCheckStatus(rno, checkStatus, userId);
        }
    }
}
