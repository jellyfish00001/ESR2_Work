using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysSdCustomer;
using ERS.DTO.ArSysVcfCustomer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    /// <summary>
    /// 客戶代碼主檔
    /// </summary>
    [Route("api/[controller]")]
    public class ArSysVcfCustomerController : BaseController
    {
        private readonly IArSysVcfCustomerService _arSysVcfCustomerService;

        public ArSysVcfCustomerController(IArSysVcfCustomerService arSysVcfCustomerService)
        {
            _arSysVcfCustomerService = arSysVcfCustomerService;
        }

        /// <summary>
        /// 客戶代碼主檔分頁查詢
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<List<ArSysSdCustomerDto>>> GetPageArSysVcfCustomer(
            [FromBody] Request<ArSysSdCustomerDto> request)
        {
            return await _arSysVcfCustomerService.GetPageArSysVcfCustomer(request);
        }

        /// <summary>
        /// 下載客戶代碼主檔（依查詢條件全量）
        /// </summary>
        [HttpPost("download")]
        public async Task<FileResult> DownloadArSysVcfCustomer([FromBody] Request<ArSysSdCustomerDto> request)
        {
            byte[] data = await _arSysVcfCustomerService.GetArSysVcfCustomerExcel(request);
            // 實際下載檔名由前端 download 屬性覆寫；此處作 Content-Disposition 後備
            string fileName = L["ArSysVcfCustomer-Title"] + ".xlsx";
            return ExcelFile(data, fileName);
        }

        /// <summary>
        /// 公司別下拉（客戶主檔 company_code 取唯一）
        /// </summary>
        [HttpGet("companies")]
        public async Task<Result<List<string>>> GetCompanyCodes()
        {
            return await _arSysVcfCustomerService.GetCompanyCodes();
        }
    }
}
