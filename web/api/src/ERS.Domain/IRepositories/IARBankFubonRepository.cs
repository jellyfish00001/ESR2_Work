using ERS.Entities.Bank;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IARBankFubonRepository : IRepository<ArBankFubon, Guid>
    {
        Task<List<string>> GetTodayLineContents();

        Task<List<string>> GetByAccountList(List<string> accountList);
        Task<List<ArBankFubon>> GetByBankAccount(string bankAccount);
    }
}