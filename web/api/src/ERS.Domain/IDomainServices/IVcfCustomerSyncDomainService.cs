using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 客戶主檔 DSP 訂閱同步
    /// </summary>
    public interface IVcfCustomerSyncDomainService : IDomainService
    {
        Task DownloadAndSync();
    }
}
