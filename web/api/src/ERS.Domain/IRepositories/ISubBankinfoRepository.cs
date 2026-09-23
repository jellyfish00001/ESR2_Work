using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using ERS.Entities;

namespace ERS.IRepositories
{
    public interface ISubBankinfoRepository : IRepository<SubBankinfo, Guid>
    {
        Task SyncBankinfo();
        Task TruncateSubBankinfo();
        Task<SubBankinfo> GetSubBankInfoByEmplid(string emplid);
    }
}