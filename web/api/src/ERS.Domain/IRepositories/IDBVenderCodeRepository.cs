using System;
using System.Threading.Tasks;
using ERS.Entities.Bank;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IBDVenderCodeRepository : IRepository<BDVenderCode, Guid>
    {
        Task<string> GetVenderCode(string company, string bank);
    }
}