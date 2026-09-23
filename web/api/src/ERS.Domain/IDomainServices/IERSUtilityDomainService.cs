using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    public interface IERSUtilityDomainService : IDomainService
    {
        Task SendMessageToTeams(string title, string message, bool isError = false);
    }
}