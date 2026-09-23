using ERS.DTO;
using ERS.DTO.Account;
using ERS.DTO.Approval;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.Report;
using ERS.Entities;
using ERS.Entities.Approval;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IDomainServices
{
    public interface IApprovalFlowDomainService
    {
        Task<Result<ApprovalFlowDto>> GetApprovalFlowById(Guid? id);
        Task<Result<List<ApprovalFlowDto>>> GetApprovalFlowByRno(string rno);
        Task<Result<string>> ApplyUberApprovalFlow(CashHead cashHead, List<CashDetail> cashDetails);
        Task<Result<string>> ApplyUberApprovalFlowSecond(CashHead cashHead, List<CashDetail> cashDetails,string userId);
        Task<Result<List<ApprovalFlowDto>>> ApplyApprovalFlow(CashHead cashHead, List<CashDetail> cashDetails,CashAmount cashAmount,bool isPreview=false);
        Task<Result<List<ApprovalFlowDto>>> SaveApprovalFlow(CashHead cashHead, List<ApprovalFlow> approvalFlows);
        Task<Result<List<ApprovalFlowDto>>> GetCurrentApprovalFlow(string rno, bool isMergeIdName = true);
        Task<Result<List<ApprovalFlowDto>>> GetCurrentApprovalFlowList(string rno, bool isShowInvited = true);
        Task<Result<string>> Approve(ProcessFlowDto request);
        Task<Result<string>> Reject(ProcessFlowDto request);
        Task<Result<string>> OperableTypeReject(ProcessFlowDto request);
        Task<Result<string>> Return(ProcessFlowDto request);
        Task<Result<string>> UberReturn(ProcessFlowDto request);
        Task<Result<string>> OperableTypeReturn(ProcessFlowDto request);
        Task<Result<string>> OperableTypeReview(ProcessFlowDto request);
        Task<Result<string>> Cancel(ProcessFlowDto request);
        Task<Result<List<ApprovalFlowDto>>> GetHistoryApprovalFlow(string rno);
        Task<Result<string>> WaytwoAddPostReview(string rno);
        Task<Result<string>> AddPostReviewer(CashHead cashHead, bool iswaytwo, bool bypassSite, string type,string step);
        Task<Result<string>> BatchApprovePost(EntrySignParamDto signParamsDto);
        Task<Result<string>> BatchRejectPost(EntrySignParamDto signParamsDto);
        Task<Result<List<ApprovalFlowDto>>> GetOverThreeDays();
        Task<Result<List<ApprovalFlowDto>>> UrgeSignature();
        Task UrgePaperApplicant();
        Task<Result<string>> RemindPaper(List<string> rnoList, string token);

        Task<Result<List<ToBeSignedDto>>> QuerySignedFormByUserId(Request<ToBeSignedDto> request, string userId, string timeZone);
        Task<bool> GetIsAccountant1Sign(string rno, string cuser);
        Task<bool> IsGeneralAffairsSign(string rno, string cuser);
        Task<bool> CheckIsSignMember(string rno, string user);
        Task<bool> CheckIsPaperSignMember(string rno, string user);
        Task<Result<string>> checkAreaAndHoliday(string rno);
        Task<Result<string>> AddApplicantCheckStep(string rno, string stepMsg);
        /// <summary>
        /// 移除加簽申請人步驟（與 AddApplicantCheckStep 對稱），並還原未來簽核的 step/order。
        /// </summary>
        Task<Result<string>> DeleteApplicantCheckStep(string rno);
        // Job
        Task<Result<string>> ProgramJobReject(ProcessFlowDto request);

        Task<Result<string>> ApplicantSupplementApprove(string rno, string userId, CashHead cashHead);

        Task<List<OrganizationHead>> GetDummyOrganizationHeadList(string deptid, string coHeadId, int levelFrom, int levelTo, bool coHeadRequired, bool crossRequired = true);

        Task<List<OrganizationHead>> GetDummyOrganizationHeadListAndCoo(string deptid, string coHeadId, int levelFrom, int levelTo, bool coHeadRequired, bool crossRequired = true);
        Task<Result<string>> ReturnFinance1(string rno, string reason, string userId);
        Task<Result<string>> AllReverseReject(string rno, string comment, string userId,string token);
        Task<Result<string>> PartReverseReturn(string rno, string comment, string userId);
        Task<bool> CheckFinanceByPass(string rno);

        Task<Result<string>> CanOperableType(string rno, string userId);
        Task<Result<List<string>>> GetPendingApprovalCompany(string userId,string type);
        Task<Result<List<string>>> GetSignedApprovalCompany(string userId);

        Task<List<OrganizationHead>> GetOrganizationHeadList(string deptid, int levelFrom, int levelTo, bool coHeadRequired, bool crossRequired = true);

        Task<List<OrganizationHead>> GetOrganizationHeadListAndCoo(string deptid, int levelFrom, int levelTo, bool coHeadRequired, bool crossRequired = true);
        //新增close状态
        Task CloseStatus();
        Task<XSSFWorkbook> DownloadSelfPendingList(Request<ToBeSignedDto> request, string timeZone, string userId);

    }
}