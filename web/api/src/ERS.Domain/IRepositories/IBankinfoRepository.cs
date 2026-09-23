using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using ERS.Entities;
using ERS.DTO.Employee;

namespace ERS.IRepositories
{
    public interface IBankinfoRepository : IRepository<Bankinfo, Guid>
    {
        Task<BankInfoDto> GetBankByEmpId(string userId);
    }
}