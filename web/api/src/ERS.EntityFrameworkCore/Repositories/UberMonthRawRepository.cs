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
    public class UberMonthRawRepository : EfCoreRepository<ERSDbContext, UberMonthRaw, Guid>, IUberMonthRawRepository
    {
        public UberMonthRawRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<UberMonthRaw>> GetUberMonthQuery()
        {
            return await (await GetDbSetAsync()).ToListAsync();
        }

        public async Task<List<UberMonthRaw>> GetUberMonthByfileName(string fileName, string cuser, string company)
        {
            return await (await GetDbSetAsync()).Where(w => w.cuser == cuser && w.FileName == fileName && w.Company == company).ToListAsync();
        }

        public async Task<UberMonthRaw> GetUberMonthByfileNameTripID(string tripId ,string fileName)
        {
            return await (await GetDbSetAsync()).Where(w => w.FileName == fileName && w.TripId == tripId && w.isdeleted != false).FirstOrDefaultAsync();
        }

        public async Task<bool> checkFileName(string fileName, string cuser)
        {
            return await (await GetDbSetAsync())
                .AnyAsync(w => w.FileName.ToLower() == fileName.ToLower()
                            && w.cuser == cuser);
        }

        public async Task<bool> checkFileNameAndTripid(string fileName, string tripId)
        {
            return await (await GetDbSetAsync())
                .AnyAsync(w => w.FileName.ToLower() == fileName.ToLower()
                            && w.TripId == tripId);
        }
    }
}
