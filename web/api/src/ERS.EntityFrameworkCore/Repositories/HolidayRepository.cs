using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class HolidayRepository : EfCoreRepository<ERSDbContext, Holiday, Guid>, IHolidayRepository
    {
        public HolidayRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<Holiday>> GetHolidaysByCompany(string company) =>
            await (await GetDbSetAsync()).Where(i => i.HolidaySchedule == company).ToListAsync();

        public async Task<List<Holiday>> CheckIsHoliday(string company,DateTime? rdate) =>
            await (await GetDbSetAsync()).Where(i => i.HolidaySchedule == company && i.HolidayDate.HasValue && i.HolidayDate.Value.Date == rdate.Value.Date).ToListAsync();

        public async Task<bool> CheckIsHolidayByCompany(string company, DateTime? rdate)
        {
            if (rdate == null) return false;

            var dbSet = await GetDbSetAsync();
            return await dbSet.AnyAsync(i =>
                i.HolidaySchedule == company &&
                i.HolidayDate.HasValue &&
                i.HolidayDate.Value.Date == rdate.Value.Date);
        }
    }
}
