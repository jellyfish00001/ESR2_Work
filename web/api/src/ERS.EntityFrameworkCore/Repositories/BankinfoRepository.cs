using System;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO.Employee;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class BankinfoRepository : EfCoreRepository<ERSDbContext, Bankinfo, Guid>, IBankinfoRepository
    {
        public BankinfoRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
        public async Task<BankInfoDto> GetBankByEmpId(string userId) => await (await GetDbSetAsync()).Where(i => i.emplid == userId).Select(i => new BankInfoDto { bank = i.bankDesc }).AsNoTracking().FirstOrDefaultAsync();
    }
}