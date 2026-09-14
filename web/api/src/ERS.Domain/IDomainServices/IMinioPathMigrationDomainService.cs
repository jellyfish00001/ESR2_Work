using System.Threading.Tasks;
using ERS.DTO;

namespace ERS.IDomainServices
{
    public interface IMinioPathMigrationDomainService
    {
        Task<Result<string>> RepairLegacyFilePathsAsync();
    }
}