using ERS.Entities.Uber;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using System;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class UberEmpGroupRepository : EfCoreRepository<ERSDbContext, UberEmpGroup, Guid>, IUberEmpGroupRepository
    {
        public UberEmpGroupRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }
    }
}