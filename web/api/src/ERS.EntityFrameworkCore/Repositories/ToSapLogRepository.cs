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
    public class ToSapLogRepository : EfCoreRepository<ERSDbContext,ToSapLog,Guid>,IToSapLogRepository
    {
        public ToSapLogRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider) { }

        public async Task<List<ToSapLog>> GetAllList(List<string> rnoList)
        {
            return await (await GetDbSetAsync())
                .Where(w => (w.logType != "updateSuccess") && rnoList.Contains(w.rno) && !w.isdeleted)
                .ToListAsync();
        }
    }
}
