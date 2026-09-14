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
    public class BDInvoiceFolderLegacyRepository : EfCoreRepository<ERSDbContext, BDInvoiceFolderLegacy, Guid>, IBDInvoiceFolderLegacyRepository
    {
        public BDInvoiceFolderLegacyRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
        
    }
}