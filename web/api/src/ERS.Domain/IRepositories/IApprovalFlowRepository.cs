using ERS.Entities.Approval;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IApprovalFlowRepository : IRepository<ApprovalFlow, Guid>
    {
        Task<ApprovalFlow> GetApprovalFlowById(Guid? id);
        Task<List<ApprovalFlow>> GetApprovalFlowByRno(string rno);
        Task<ApprovalFlow> GetApprovalFlowByRnoStep(string rno);
        Task<ApprovalFlow> GetApprovalFlowByRnoStatus(string rno, string status);
        Task<bool> CallInsertToSAPProcedure(string rno, string approver, string reference, string docType);
        Task<bool> CallInsertToSAPProcedure_SA(string rno, string approver, string reference);
        Task<List<ApprovalFlow>> GetOverThreeDayNotSign(string status, List<string> rnoLis, DateTime overThreeDay);
        Task<List<ApprovalFlow>> GetPendingList(string status, List<string> rnoLis);
        Task<List<ApprovalFlow>> GetFinance1PendingList(List<string> rnoLis);
        Task<List<ApprovalFlow>> GetApprovalFlowByRnoAndStatus(string rno, string status);
        Task<List<ApprovalFlow>> GetApprovalFlowByEmlid(List<string> rnoList,string emplid);
        Task<List<ApprovalFlow>> GetRnoPendingList(string status, List<string> rnoLis);

        Task<List<ApprovalFlow>> GetApprovalFlowByRnoAndStepNameAndStatus(string rno, string stepname, string status);

        Task<List<ApprovalFlow>> GetApprovalFlowByRnoAndStatuses(string rno, List<string> statuses);

        Task<List<ApprovalFlow>> GetApprovalFlowByRnoAndStatusesList(List<string> rno, List<string> statuses);
        Task<List<ApprovalFlow>> GetApprovalFlowList();

        Task<bool> CheckCanEdit(string rno, List<string> status, List<string> stepname);

    }
}