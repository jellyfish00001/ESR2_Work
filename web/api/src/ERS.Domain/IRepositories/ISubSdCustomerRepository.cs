using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    /// <summary>
    /// 客戶主檔訂閱暫存
    /// </summary>
    public interface ISubSdCustomerRepository : IRepository<SubSdCustomer, string>
    {
        Task UpsertByKunnrAsync(List<SubSdCustomer> rows);
        Task TruncateSubSdCustomer();
        Task SyncToMain();
    }
}
