using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ApprovalProxy;
using ERS.DTO.Proxy;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IProxyDomainService : IDomainService
    {
        Task<Result<List<ProxyDto>>> GetProxyList(string userId);
        Task<Result<string>> DeleteProxy(List<Guid?> ids, string userId);
        Task<Result<string>> AddProxy(AddProxyDto request, string userId);
        Task<Result<List<ProxyPeopleDto>>> GetProxyPeopleList(string information);
        Task<Result<string>> EditIsProxy(EditIsProxyDto request, string userId);
        Task<List<string>> GetProxyEmplids(string userId);
    }
}