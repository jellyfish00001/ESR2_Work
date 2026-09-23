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
    public class BDContactWindowRepository : EfCoreRepository<ERSDbContext, BDContactWindow, Guid>, IBDContactWindowRepository
    {
        public BDContactWindowRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<BDContactWindow>> QueryByEmplidOrEngName(string keyword)
        {
            return await (await GetDbSetAsync()).Where(w => w.emplid.Contains(keyword) || w.name_a.ToLower().Contains(keyword.ToLower()) || w.name.ToLower().Contains(keyword)).AsNoTracking().Take(10).ToListAsync();
        }

        /// <summary>
        /// 根據公司取email字串清單
        /// </summary>
        public async Task<List<string>> QueryEmailByCompany(string company)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.rolekey== "IT" && w.company == company)
                .Select(s => s.email)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

