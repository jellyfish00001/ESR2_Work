using ERS.Application.Contracts.DTO.PJcode;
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
    public class PmcsPjcodeRepository : EfCoreRepository<ERSDbContext, PmcsPjCode, Guid>, IPmcsPjcodeRepository
    {
        public PmcsPjcodeRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<PmcsPjCode>> QueryPjcode(string code, string company)
        {
            return await (await GetDbSetAsync()).Where(b =>b.lifecycle== "Validated" && ((b.code.ToUpper().Contains(code.ToUpper().Trim()) || b.description.ToUpper().Contains(code.ToUpper().Trim())))).AsNoTracking().Take(10).ToListAsync();
        }

        public async Task<PjcodeDto> QueryPjcodeForDto(string code)
        {
            return await (await GetDbSetAsync()).Where(b => b.lifecycle == "Validated" && b.code == code).Select(b => new PjcodeDto
            {
                code = b.code,
                description = b.description,
            }).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<bool> CheckPjcode(string code)
        {
            return await (await GetDbSetAsync())
                .AsNoTracking()
                .AnyAsync(b =>
                    b.lifecycle == "Validated" && b.code == code
                );
        }
    }

}
