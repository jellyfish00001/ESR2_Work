using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IBankCodeSyncService : IDomainService
    {
        Task DownloadBankCodeAndSync();
    }
}