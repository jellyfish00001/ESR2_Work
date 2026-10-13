using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    public interface IInsapErsSaPostDomainService : IDomainService
    {

        Task HandleSapData_SA();
        Task HandleArSapDataJob_SA();

    }
}
