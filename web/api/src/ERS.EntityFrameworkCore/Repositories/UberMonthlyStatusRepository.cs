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
    public class UberMonthlyStatusDetailRepository : EfCoreRepository<ERSDbContext, UberMonthlyStatusDetail, Guid>, IUberMonthlyStatusDetailRepository
    {
        public UberMonthlyStatusDetailRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<UberMonthlyStatusDetail>> GetUberMonthlyDetailByFileRno(string fileRno)
        {
            return await (await GetDbSetAsync()).Where(w => w.fileRno == fileRno && w.isdeleted == false).ToListAsync();
        }

        public async Task<List<UberMonthlyStatusDetail>> GetUberMonthlyDetailByRno(string rno)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno && w.isdeleted == false).ToListAsync();
        }

        public async Task<UberMonthlyStatusDetail> GetUberMonthlyDetailByTrypId(string tripId, string company, decimal? amount)
        {
            return await (await GetDbSetAsync()).Where(w => 
                w.DayTripId == tripId && 
                w.company == company && 
                w.Day_TransactionAmountInHomeCurrency == amount &&
                w.cuser != ERSConsts.Job_Name_MonthyJob
            ).FirstOrDefaultAsync();
        }

        /// <summary>
        /// 過濾單據狀態
        /// </summary>
        /// <param name="fileRno"></param>
        /// <param name="signStatus"></param>
        /// <param name="islist"></param>
        /// <returns></returns>
        public async Task<List<UberMonthlyStatusDetail>> GetUberMonthlyDetailFilterUnrecognized(string fileRno, bool islist)
        {
            return await (await GetDbSetAsync()).Where(w => 
                w.fileRno == fileRno && 
                w.isdeleted == false &&
                w.islist != islist
            ).ToListAsync();
        }
    }
}
