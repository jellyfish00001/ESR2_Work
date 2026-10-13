using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities.Approval;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IProxyRepository : IRepository<ApprovalProxy, Guid>
    {
        Task<List<ApprovalProxy>> GetProxyListById(string emplid);

        Task<ApprovalProxy> GetProxyById(Guid? id);

        Task<List<ApprovalProxy>> GetProxyListByIds(List<Guid?> ids, string userId);

        Task<List<string>> GetValidProxy(string userId);
        Task<List<string>> GetProxy(string userId);

    }
}
