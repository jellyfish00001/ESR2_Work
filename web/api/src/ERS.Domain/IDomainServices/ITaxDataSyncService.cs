using ERS.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface ITaxDataSyncService : IDomainService
    {
        Task DownloadTaxDataAndSync();
        Task<List<CorporateRegistration>> Search(string unifyNo, string name, int pageIdx, int pageSize);
        Task TruncateTable();
    }
}