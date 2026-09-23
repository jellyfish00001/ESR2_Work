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
    public class UberMonthlyStatusRepository : EfCoreRepository<ERSDbContext, UberMonthlyStatus, Guid>, IUberMonthlyStatusRepository
    {
        public UberMonthlyStatusRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<UberMonthlyStatus> GetUberMonthByRno(string fileRno)
        {
            return await (await GetDbSetAsync()).Where(w => w.fileRno == fileRno && w.isdeleted == false).FirstOrDefaultAsync();
        }

        public async Task<List<UberMonthlyStatus>> GetUberMonthQuery()
        {
            return await (await GetDbSetAsync()).Where(w => w.isdeleted == false).ToListAsync();
        }

        public async Task<List<UberMonthlyStatus>> GetUberMonthByPending()
        {
            return await (await GetDbSetAsync()).Where(w => w.status == ERSConsts.UberMonthlyStatus.Pending_Comparison.ToValue() && w.isdeleted == false).ToListAsync();
        }

        public async Task<bool> checkFileByCompany(string cuser, string company ,string monthly, string status)
        {
            return await (await GetDbSetAsync())
                .AnyAsync(w => w.cuser == cuser && w.company == company && w.monthly == monthly && w.status == status);
        }

        public async Task<UberMonthlyStatus> checkFileFTP(string company, string monthly)
        {
            return await (await GetDbSetAsync())
                .Where(w =>  w.company == company && w.monthly == monthly && w.cuser == ERSConsts.Job_Name_MonthyJob).FirstOrDefaultAsync();
        }

        public async Task<bool> checkFileRNo(string fileRno)
        {
            return await (await GetDbSetAsync()).AnyAsync(w => w.fileRno == fileRno);
        }
    }
}
