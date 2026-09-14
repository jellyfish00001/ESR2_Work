using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class ExpenseSenarioExtraStepsRepository : EfCoreRepository<ERSDbContext, ExpenseSenarioExtraSteps, Guid>, IExpenseSenarioExtraStepsRepository
    {
        public ExpenseSenarioExtraStepsRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<ExpenseSenarioExtraSteps>> GetExpenseSenarioExtraStepsByBdexpId(Guid bdexp_id)
        {

            return (await GetDbSetAsync()).Where(b => b.bdexp_id == bdexp_id).ToList();
        }

    }
}
