using System.Threading.Tasks;
using Volo.Abp.Domain.Services;
using ERS.DTO;

namespace ERS.IDomainServices
{
    public interface ISendFileToWiShareDomainService : IDomainService
    {
        Task<Result<string>> FromSavePdfToMinioAsync();

        Task<Result<string>> SendFileToWiShare(EnvironmentSettings envSetting);
    }
}