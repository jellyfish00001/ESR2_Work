using ERS.DTO;
using ERS.DTO.ArApprovalFlow;
using ERS.DTO.ArPayment;
using ERS.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款簽核引擎（Stage1／Stage2／同意／駁回／返回）
    /// </summary>
    public interface IArPaymentApprovalDomainService
    {
        /// <summary>
        /// 產生第一階段簽核流程（帶入開立頁 head，對齊 ApplyApprovalFlow(CashHead)）
        /// </summary>
        Task<Result<List<ArApprovalFlowDto>>> GenerateStage1(ArPaymentHead request, string userId);

        /// <summary>
        /// 產生第二階段簽核流程（Job／狀態變更後呼叫）
        /// </summary>
        Task<Result<List<ArApprovalFlowDto>>> GenerateStage2(string rno, string userId);

        /// <summary>
        /// 同意當前關卡
        /// </summary>
        Task<Result<string>> Approve(ArApprovalFlowDto request, string userId);

        /// <summary>
        /// 駁回（作廢單據與未完成關卡）
        /// </summary>
        Task<Result<string>> Reject(ArApprovalFlowDto request, string userId);

        /// <summary>
        /// 返回申請人（單據可再編輯；不作 ApplicantSupplement 加簽）
        /// </summary>
        Task<Result<string>> Return(ArApprovalFlowDto request, string userId);

        /// <summary>
        /// 查詢單據簽核流程
        /// </summary>
        Task<Result<List<ArApprovalFlowDto>>> GetFlowList(string rno);

        /// <summary>
        /// 【暫存手測・串接後刪】建立最小繳款單 head（見 Controller stub TODO）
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
