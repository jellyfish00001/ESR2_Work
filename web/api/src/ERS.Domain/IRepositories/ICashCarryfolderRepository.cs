using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface ICashCarryfolderRepository : IRepository<CashCarryfolder, Guid>
    {
        Task<List<CashCarryfolder>> QueryByCompany(string company);
    }
}