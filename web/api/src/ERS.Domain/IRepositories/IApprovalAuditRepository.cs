using ERS.Entities.Approval;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IApprovalAuditRepository : IRepository<ApprovalAudit, Guid>
    {
        Task<string> GetAudit(string emplid, string company, string formcode);
        Task<ApprovalAudit> GetAuditById(Guid? Id);
        Task<List<ApprovalAudit>> GetAuditsByIds(List<Guid?> Ids);
    }
}
