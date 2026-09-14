using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ApprovalProxy;
using ERS.DTO.Proxy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class ProxyController : BaseController
    {
        private IProxyService _ProxyService;
        public ProxyController(IProxyService ProxyService)
        {
            _ProxyService = ProxyService;
        }
        /// <summary>
        /// 查詢代理人清單
        /// </summary>
        [HttpGet("list")]
        //[Permission("ers.ProxyList.Get")]
        public async Task<Result<List<ProxyDto>>> GetProxyList()
        {
            return await _ProxyService.GetProxyList(this.userId);
        }

        /// <summary>
        /// 刪除代理人設定
        /// </summary>
        [HttpDelete("delete")]
        //[Permission("ers.Proxy.Delete")]
        public async Task<Result<string>> DeleteProxy([FromBody] List<Guid?> ids)
        {
            return await _ProxyService.DeleteProxy(ids, this.userId);
        }

        /// <summary>
        /// 添加報銷人員可代填寫的人員資料
        /// </summary>
        [HttpPost("add")]
        //[Permission("ers.Proxy.Add")]
        public async Task<Result<string>> AddProxy([FromBody] AddProxyDto request)
        {
            return await _ProxyService.AddProxy(request, this.userId);
        }

        /// <summary>
        /// 可代理人清單
        /// </summary>
        [HttpGet("peoplelist")]
        //[Permission("ers.ProxyPeopleList.Get")]
        public async Task<Result<List<ProxyPeopleDto>>> GetProxyPeopleList(string information)
        {
            return await _ProxyService.GetProxyPeopleList(information);
        }

        /// <summary>
        /// 更改代理啟用狀態
        /// </summary>
        [HttpPost("proxystatus")]
        //[Permission("ers.ProxyStatus.Edit")]
        public async Task<Result<string>> EditIsProxy([FromBody] EditIsProxyDto request)
        {
            return await _ProxyService.EditIsProxy(request, this.userId);
        }
    }
}
