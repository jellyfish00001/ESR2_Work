using ERS.DTO;
using ERS.DTO.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Application.Contracts.DTO.Application;
using Microsoft.AspNetCore.Http;
using ERS.DTO.Report;
using NPOI.XSSF.UserModel;
using System;

namespace ERS.Controllers
{
    /// <summary>
    /// 预支延期
    /// </summary>
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class Cash3AController : BaseController
    {
        private ICash3AService _Cash3AService;
        public Cash3AController(ICash3AService Cash3AService)
        {
            _Cash3AService = Cash3AService;
        }
        /// <summary>
        /// 暂存
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost("keep")]
        public async Task<Result<CashResult>> Keep(IFormCollection formCollection) => await _Cash3AService.Keep(formCollection, this.userId, this.token);

        /// <summary>
        /// 提交
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost("submit")]
        public async Task<Result<CashResult>> submit(IFormCollection formCollection) => await _Cash3AService.Submit(formCollection, this.userId, this.token);

        /// <summary>
        /// 个人未冲账预支
        /// </summary>
        /// <returns></returns>
        [HttpPost("DeferredQuery")]
        public async Task<Result<List<DeferredDto>>> DeferredQueryBySelf() => await _Cash3AService.DeferredQuery(this.userId,null,null);//此API暂无调用
        /// <summary>
        /// 个人未冲账预支
        /// </summary>
        /// <returns></returns>
        [HttpPost("DeferredQuery/{user}/{company}/{category?}")]
        public async Task<Result<List<DeferredDto>>> DeferredQueryByUser(string user, string company,string category=null) => await _Cash3AService.DeferredQuery(user, company,category);


        [HttpPost("AdvancePaymentList")]
        public async Task<Result<List<DeferredDto>>> GetAdvancePaymentList([FromBody]Request<ReportQueryDto> request) => await _Cash3AService.GetAdvancePaymentList(request, this.timeZone);

        

        [HttpGet("GetAdvanceRemindCompanyInfo")]
        public async Task<Result<string>> GetAdvanceRemindCompanyInfo() => await _Cash3AService.GetAdvanceRemindCompanyInfo();

        [HttpPost("DownloadAdvanceRemindCompanyInfo")]
        public async Task<FileResult> DownloadReport([FromBody] Request<ReportQueryDto> request)
        {
            XSSFWorkbook workbook = await _Cash3AService.DownloadAdvanceRemindCompanyInfo(request, this.timeZone);
            string sFileName = $"ReportDetails_{TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.Local).ToString("yyyy-MM-dd")}";
            return ExcelFile(workbook, sFileName + ".xlsx");
        }
    }
}
