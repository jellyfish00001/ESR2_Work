using ERS.Application.Contracts.DTO.Application;
using ERS.DTO;
using ERS.Entities;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
namespace ERS.IDomainServices
{
    public interface ICash6DomainService
    {
        Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token, string status = "P");
        CashHead TransformAndSetData(IFormCollection formCollection, string user);
    }
}