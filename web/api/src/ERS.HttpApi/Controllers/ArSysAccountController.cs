using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Attribute;
using ERS.DTO;
using ERS.DTO.ArSysAccount;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class ArSysAccountController : BaseController
    {
        private IArSysAccountService _ArSysAccountService;

        public ArSysAccountController(IArSysAccountService ArSysAccountService)
        {
            _ArSysAccountService = ArSysAccountService;
        }

        /// <summary>
        /// AR系統科目分頁查詢
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<List<QueryArSysAccountDto>>> GetPageArSysAccount([FromBody] Request<ArSysAccountParamDto> request)
        {
            return await _ArSysAccountService.GetPageArSysAccount(request);
        }

        /// <summary>
        /// AR系統科目新增
        /// </summary>
        [HttpPost()]
        //[Permission("ers.ArSysAccount.Add")]
        public async Task<Result<string>> AddArSysAccount([FromBody] ArSysAccountParamDto request)
        {
            return await _ArSysAccountService.AddArSysAccount(request, this.userId);
        }

        /// <summary>
        /// AR系統科目編輯
        /// </summary>
        [HttpPost("edit")]
        //[Permission("ers.ArSysAccount.Edit")]
        public async Task<Result<string>> EditArSysAccount([FromBody] ArSysAccountParamDto request)
        {
            return await _ArSysAccountService.EditArSysAccount(request, this.userId);
        }

        /// <summary>
        /// AR系統科目刪除
        /// </summary>
        [HttpDelete()]
        //[Permission("ers.ArSysAccount.Delete")]
        public async Task<Result<string>> DeleteArSysAccount([FromBody] ArSysAccountParamDto request)
        {
            return await _ArSysAccountService.DeleteArSysAccount(request);
        }

        /// <summary>
        /// 下載AR系統科目
        /// </summary>
        [HttpPost("download")]
        //[Permission("ers.ArSysAccount.Download")]
        public async Task<FileResult> DownloadArSysAccount([FromBody] Request<ArSysAccountParamDto> request)
        {
            byte[] data = await _ArSysAccountService.GetArSysAccountExcel(request);
            return ExcelFile(data, "AR-SysAccount.xlsx");
        }

        /// <summary>
        /// AR系統科目Excel導入數據
        /// </summary>
        [HttpPost("exportdata")]
        //[Permission("ers.ArSysAccount.Download")]
        public async Task<Result<ExcelDto<QueryArSysAccountDto>>> GetArSysAccountExcelData([FromBody] Request<ArSysAccountParamDto> request)
        {
            return await _ArSysAccountService.GetArSysAccountExcelData(request);
        }
    }
}
