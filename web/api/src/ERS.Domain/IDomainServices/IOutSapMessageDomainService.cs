using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IOutSapMessageDomainService : IDomainService
    {
        Task HandleSapData();
        Task ToSapLogMail();
        Task ReminderPostedFailMail();
        Task NotifyPostingFailMail();

    }
}
