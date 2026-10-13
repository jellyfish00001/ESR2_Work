using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO.Proxy;
using Microsoft.AspNetCore.Mvc;

namespace ERS.DTO.ApprovalProxy
{
    public interface IProxyService
    {
        Task<Result<List<ProxyDto>>> GetProxyList(string userId);
        Task<Result<string>> DeleteProxy(List<Guid?> ids, string userId);
        Task<Result<string>> AddProxy([FromBody] AddProxyDto request, string userId);
        Task<Result<List<ProxyPeopleDto>>> GetProxyPeopleList(string information);
        Task<Result<string>> EditIsProxy(EditIsProxyDto request, string userId);
    }
}