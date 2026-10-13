using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ApprovalProxy;
using ERS.DTO.Proxy;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Services;
namespace ERS.Services.Proxy
{
    public class ProxyService : ApplicationService, IProxyService
    {
        private IProxyDomainService _ProxyDomainService;
        public ProxyService(IProxyDomainService ProxyDomainService)
        {
            _ProxyDomainService = ProxyDomainService;
        }
        public async Task<Result<List<ProxyDto>>> GetProxyList(string userId)
        {
            return await _ProxyDomainService.GetProxyList(userId);
        }
        public async Task<Result<string>> DeleteProxy(List<Guid?> ids, string userId)
        {
            return await _ProxyDomainService.DeleteProxy(ids, userId);
        }

        public async Task<Result<string>> AddProxy([FromBody] AddProxyDto request, string userId)
        {
            return await _ProxyDomainService.AddProxy(request, userId);
        }

        public async Task<Result<List<ProxyPeopleDto>>> GetProxyPeopleList(string information)
        {
            return await _ProxyDomainService.GetProxyPeopleList(information);
        }
        public async Task<Result<string>> EditIsProxy(EditIsProxyDto request, string userId)
        {
            return await _ProxyDomainService.EditIsProxy(request, userId);
        }
    }
}