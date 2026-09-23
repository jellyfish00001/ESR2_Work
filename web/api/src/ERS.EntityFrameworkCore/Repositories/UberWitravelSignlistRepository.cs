using ERS.Entities.Uber;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class UberWitravelSignlistRepository : EfCoreRepository<ERSDbContext, UberWitravelSignlist, Guid>, IUberWitravelSignlistRepository
    {
        public UberWitravelSignlistRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<UberWitravelSignlist> GetWitravelById(string tripID)
        {
            return await (await GetDbSetAsync()).Where(w => w.TripId == tripID && !w.isdeleted).FirstOrDefaultAsync();
        }

        public async Task<UberWitravelSignlist> GetWitravelByNumber(string rno)
        {
            return await (await GetDbSetAsync()).Where(w => w.UberFormNumber == rno && !w.isdeleted).FirstOrDefaultAsync();
        }

        public async Task<List<UberWitravelSignlist>> GetWitravelByIds(List<string> tripIds)
        {
            return await (await GetDbSetAsync()).Where(w => tripIds.Contains(w.TripId) && !w.isdeleted).ToListAsync();
        }
    }
}
