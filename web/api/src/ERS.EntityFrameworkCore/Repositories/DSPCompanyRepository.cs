using System;
using ERS.Entities.Company;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class DSPCompanyRepository : EfCoreRepository<ERSDbContext, Company, Guid>, IDSPCompanyRepository
    {
        public DSPCompanyRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
    }
}