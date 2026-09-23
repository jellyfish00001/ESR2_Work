using ERS.DTO.Application;
using ERS.DTO.Approval;
using ERS.DTO.Report;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.DTO.ApprovalFlow
{
    public interface IApprovalFlowService
    {
        Task<Result<ApprovalFlowDto>> GetApprovalFlowById(Guid? id);
        Task<Result<List<ApprovalFlowDto>>> GetApprovalFlowByRno(string rno);
        Task<Result<List<ApprovalFlowDto>>> ApplyApprovalFlow(CashHeadDto cashHead, List<CashDetailDto> cashDetails,CashAmountDto cashAmountDto);
        Task<Result<List<ApprovalFlowDto>>> GetCurrentApprovalFlow(string rno);
        Task<Result<List<ApprovalFlowDto>>> GetCurrentApprovalFlowList(string rno);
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

        Task<Result<string>> AddPostReviewer(CashHeadDto cashHead, bool iswaytwo, bool bypassSite,string type, string step);
        Task<Result<List<ApprovalFlowDto>>> GetOverThreeDays();
        Task<Result<List<ApprovalFlowDto>>> UrgeSignature();

        Task<Result<List<ToBeSignedDto>>> QuerySignedFormByUserId(Request<ToBeSignedDto> request, string userId, string timeZone);
        Task<bool> IsAccountant1Sign(string rno, string cuser);
        Task<bool> IsGeneralAffairsSign(string rno, string cuser);
        Task<bool> CheckIsSignMember(string rno, string userId);
        Task<bool> CheckIsPaperSignMember(string rno, string userId);
        Task<Result<string>> checkAreaAndHoliday( string rno);
        Task<Result<string>> ApplicantSupplementApprove(string rno, string userId,CashHeadDto cashHeadDto);

        Task<List<OrganizationHead>> getDummyOrganizationHeadList(string deptid, int? levelFrom, int? levelTo, bool? coHeadRequired);
        Task<Result<string>> ReturnFinance1(string rno, string reason, string userId);
        Task<Result<string>> AllReverseReject(string rno, string comment, string userId, string token);
        Task<Result<string>> PartReverseReturn(string rno, string comment, string userId);
        Task<Result<List<ApprovalFlowDto>>> ApplyApprovalFlowPreview(Microsoft.AspNetCore.Http.IFormCollection formCollection,string userId);
        Task<Result<string>> CanOperableType(string rno, string userId);
        Task<Result<List<string>>> GetPendingApprovalCompany(string userId, string type);
        Task<Result<List<string>>> GetSignedApprovalCompany(string userId);

        Task<List<OrganizationHead>> GetOrganizationHeadList(string deptid, int levelFrom, int levelTo, bool coHeadRequired);

        Task<Result<string>> RemindPaper(List<string> rnoList, string token);
        Task<XSSFWorkbook> DownloadSelfPendingList(Request<ToBeSignedDto> request, string userId, string timeZone);

    }
}