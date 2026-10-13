using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities.Approval;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class ProxyRepository : EfCoreRepository<ERSDbContext, ApprovalProxy, Guid>, IProxyRepository
    {
        public ProxyRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<ApprovalProxy>> GetProxyListById(string emplid) => await (await GetDbSetAsync())
            .Where(i => (i.requesid == emplid || i.proxyid == emplid) && !i.isdeleted).Distinct().ToListAsync();

        public async Task<List<ApprovalProxy>> GetProxyListByIds(List<Guid?> ids, string userId)
        {
            return await (await GetDbSetAsync())
                .Where(w => ids.Contains(w.Id) && w.requesid == userId && !w.isdeleted)
                .ToListAsync();
        }

        public async Task<ApprovalProxy> GetProxyById(Guid? id)
        {
            return (await GetDbSetAsync()).Where(w => w.Id == id).FirstOrDefault(); ;
        }

        public async Task<List<string>> GetValidProxy(string userId)
        {
            var now = DateTime.Now;
            return (await GetDbSetAsync())
                .Where(w => w.requesid == userId && w.isproxy == true
                    && w.sdate <= now
                    && w.edate >= now)
                    .Select(h => h.proxyid)
                    .ToList();
        }

        public async Task<List<string>> GetProxy(string userId)
        {
            var now = DateTime.Now;
            return (await GetDbSetAsync())
                .Where(w => w.proxyid == userId && w.isproxy == true
                    && w.sdate <= now
                    && w.edate >= now)
                    .Select(h => h.requesid)
                    .ToList();
        }
    }
}
