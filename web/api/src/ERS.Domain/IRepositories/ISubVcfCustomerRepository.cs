using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    /// <summary>
    /// 客戶主檔訂閱暫存
    /// </summary>
    public interface ISubVcfCustomerRepository : IRepository<SubVcfCustomer, Guid>
    {
        Task<DateTime?> GetMaxLastUpdateAsync();
        Task UpsertByCustomerCodeAsync(List<SubVcfCustomer> rows);
        Task TruncateSubVcfCustomer();
        Task SyncToMain();
    }
}
