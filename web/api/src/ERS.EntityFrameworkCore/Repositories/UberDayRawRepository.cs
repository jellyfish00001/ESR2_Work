using ERS.Entities.Uber;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using System;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class UberDayRawRepository : EfCoreRepository<ERSDbContext, UberDayRaw, Guid>, IUberDayRawRepository
    {
        public UberDayRawRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }
    }
}
