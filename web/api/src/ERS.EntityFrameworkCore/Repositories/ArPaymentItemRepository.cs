using ERS.Dapper;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Algorithm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class ArPaymentItemRepository : EfCoreRepository<ERSDbContext, ArSysPaymentItem, Guid>, IArPaymentItemRepository
    {
        private IDapperFactory _DapperFactory;
        public ArPaymentItemRepository(IDbContextProvider<ERSDbContext> dbContextProvider, IDapperFactory dapperFactory) : base(dbContextProvider)
        {
            _DapperFactory = dapperFactory;
        }

        public async Task<ArSysPaymentItem> FindPaymentItem(ArPaymentHead head)
        {
            return (await GetDbSetAsync()).Where(i =>
                    i.company == head.company
                    && i.payment_type_code == head.payment_type
                    && i.payment_subject == head.payment_subject).FirstOrDefault();
        }
    }
}
