using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Volo.Abp.AspNetCore.Mvc;

namespace ERS.Controllers
{
    /// <summary>
    /// 登入時由 AzureADAuthenticationHandler 將代理人清單寫入多個 Claim（型別 proxyIdList、每筆一個工號）；
    /// 前端另可從 GetEmployeeInfo 的 proxylist 取得。
    /// </summary>
    [Authorize]
    [Route("api")]
    public class BaseController : AbpController
    {
        public const string ProxyIdListClaimType = "proxyIdList";

        /// <summary>
        /// Excel .xlsx MIME
        /// </summary>
        public const string ExcelMimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        /// <summary>
        /// 以 workbook 回傳 Excel 下載
        /// </summary>
        protected FileContentResult ExcelFile(IWorkbook workbook, string fileName)
        {
            return ExcelFile(NPOIHelper.ToBytes(workbook), fileName);
        }

        /// <summary>
        /// 以 byte[] 回傳 Excel 下載
        /// </summary>
        protected FileContentResult ExcelFile(byte[] data, string fileName)
        {
            return File(data ?? Array.Empty<byte>(), ExcelMimeType, fileName);
        }

        public IMemoryCache _memoryCache { get; set; }
        public string email
        {
            get => this.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
        }
        public string userId
        {
            get => this.HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
        }
        /// <summary>
        /// 當前登入使用者所代理的工號清單
        /// </summary>
        public List<string> proxyIdList
        {
            get => this.HttpContext.User.Claims.Where(c => c.Type == ProxyIdListClaimType).Select(c => c.Value).ToList();
        }
        /// <summary>
        /// 登入者 Id 與代理清單 Id 合併
        /// </summary>
        public List<string> ALLuserId
        {
            get
            {
                var list = new List<string>();
                var currentUserId = this.userId;
                if (!string.IsNullOrEmpty(currentUserId))
                {
                    list.Add(currentUserId);
                }
                list.AddRange(this.proxyIdList);
                return list;
            }
        }
        public string userName
        {
            get
            {
                return this.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "userName")?.Value;
            }
        }
        public string token
        {
            get
            {
                return this.HttpContext.Request.Headers["Authorization"];
            }
        }

        /// <summary>
        /// 获取前端请求头部里的时区
        /// </summary>
        public string timeZone
        {
            get
            {
                return this.HttpContext.Request.Headers["Timezone"];
            }
        }
    }
}
