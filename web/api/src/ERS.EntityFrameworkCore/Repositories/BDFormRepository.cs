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
    public class BDFormRepository : EfCoreRepository<ERSDbContext, BDForm, Guid>, IBDFormRepository
    {
        public BDFormRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }
        public async Task<string> GetNameByFormcode(string formcode) => await (await GetDbSetAsync()).Where(i => i.FormCode == formcode).Select(w => w.FormName).FirstOrDefaultAsync();
        public async Task<BDForm> GetEnNameByFormcode(string formcode) => await (await GetDbSetAsync()).Where(b => b.FormCode == formcode).AsNoTracking().FirstOrDefaultAsync();
        public async Task<List<BDForm>> GetByFormcodeList(List<string> formcodeList)
        {
            if (formcodeList == null || !formcodeList.Any())
            {
                return new List<BDForm>();
            }

            return await (await GetDbSetAsync())
                .Where(b => formcodeList.Contains(b.FormCode))
                .AsNoTracking()
                .ToListAsync();
        }
        
    }
}

