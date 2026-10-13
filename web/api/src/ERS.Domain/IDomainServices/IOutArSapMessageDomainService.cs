using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IOutArSapMessageDomainService : IDomainService
    {
        Task HandleArSapDataJob_DR();
        // Task ToSapLogMail();
        // Task ReminderPostedFailMail();
        // Task NotifyPostingFailMail();

    }
}
