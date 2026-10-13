using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    public interface IMailNotifyDomainService : IDomainService
    {
        Task NotifyNewEmpBarcodeJob(string companySap);
        Task NotifyDeptAssistantBarcodeJob();
    }
}