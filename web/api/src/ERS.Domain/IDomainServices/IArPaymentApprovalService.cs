using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArApprovalFlow;
using ERS.DTO.ArPayment;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款簽核應用服務
    /// </summary>
    public interface IArPaymentApprovalService
    {
        /// <summary>
        /// 產生第一階段簽核（body＝開立頁 ArPaymentHeadDto）
        /// </summary>
        //Task<Result<List<ArApprovalFlowDto>>> GenerateStage1(ArPaymentHeadDto request, string userId);

        /// <summary>
        /// 產生第二階段簽核
        /// </summary>
        Task<Result<List<ArApprovalFlowDto>>> GenerateStage2(string rno, string userId);

        /// <summary>
        /// 同意
        /// </summary>
        Task<Result<string>> Approve(ArApprovalFlowDto request, string userId);

        /// <summary>
        /// 駁回
        /// </summary>
        Task<Result<string>> Reject(ArApprovalFlowDto request, string userId);

        /// <summary>
        /// 返回申請人
        /// </summary>
        Task<Result<string>> Return(ArApprovalFlowDto request, string userId);

        /// <summary>
        /// 承辦二次補繳
        /// </summary>
        Task<Result<string>> Makeup(ArApprovalFlowDto request, string userId);

        /// <summary>
        /// 查詢流程
        /// </summary>
        Task<Result<List<ArApprovalFlowDto>>> GetFlowList(string rno);

        /// <summary>
        /// 【暫存手測・串接後刪】seed head（見 Controller stub TODO）
        /// </summary>
        Task<Result<ArPaymentHeadDto>> SeedHead(
            ArPaymentHeadDto request,
            string personInCharge,
            string finance1Pic,
            string finance2Pic,
            string userId);

        /// <summary>
        /// 【暫存手測・串接後刪】更新 check_status（見 Controller stub TODO）
        /// </summary>
        Task<Result<string>> UpdateCheckStatus(string rno, string checkStatus, string userId);
    }
}
