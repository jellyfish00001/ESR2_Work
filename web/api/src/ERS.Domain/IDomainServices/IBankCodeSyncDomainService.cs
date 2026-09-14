using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    public interface IBankCodeSyncDomainService: IDomainService
    {
        Task DownloadBankCodeAndSync();
    }
}