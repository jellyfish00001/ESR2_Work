using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArSysAccountRepository : IRepository<ArSysAccount, Guid>
    {
        Task<List<ArSysAccount>> GetAcctcodeByCompany(string company);
        Task<ArSysAccount> GetArSysAccount(string acctcode, string company);
    }
}
