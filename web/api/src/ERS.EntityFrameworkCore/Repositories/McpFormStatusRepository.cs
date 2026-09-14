using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class McpFormStatusRepository : EfCoreRepository<ERSDbContext, McpFormStatus, Guid>, IMcpFormStatusRepository
    {
        public McpFormStatusRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<McpFormStatus>> GetMcpFormStatusesByMessageIdsAsync(List<string> messageIds)
        {
            return await (await GetDbSetAsync()).Where(w => messageIds.Contains(w.messageid)).OrderBy(w => w.messageid).AsNoTracking().ToListAsync();
        }

        public async Task<string> GetMinMessageId()
        {
            return (await (await GetDbSetAsync()).Where(w => w.status!="XX" && w.status != "PA" && w.status != "WPA")
                .OrderBy(w => w.messageid).AsNoTracking().FirstOrDefaultAsync())?.messageid;
        }
    }
}
