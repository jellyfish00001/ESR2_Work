using ERS.DTO;
using ERS.DTO.ArSysBarcode;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.Controllers
{
    /// <summary>
    /// 手機條碼主檔 API
    /// </summary>
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class ArSysBarcodeController : BaseController
    {
        private readonly IArSysBarcodeService _ArSysBarcodeService;

        public ArSysBarcodeController(IArSysBarcodeService ArSysBarcodeService)
        {
            _ArSysBarcodeService = ArSysBarcodeService;
        }

        /// <summary>
        /// 查詢登入者手機條碼
        /// </summary>
        [HttpGet("mine")]
        public async Task<Result<ArSysBarcodeDto>> GetMine()
        {
            return await _ArSysBarcodeService.GetMine(this.userId);
        }

        /// <summary>
        /// 根據工號查詢手機條碼列表
        /// </summary>
        [HttpGet("getByEmplid")]
        public async Task<Result<List<ArSysBarcodeDto>>> GetByEmplid([FromQuery] string emplid)
        {
            return await _ArSysBarcodeService.GetByEmplid(emplid);
        }

        /// <summary>
        /// 愛心碼下拉
        /// </summary>
        [HttpGet("charities")]
        public async Task<Result<List<ArSysCharityOptionDto>>> GetCharities()
        {
            return await _ArSysBarcodeService.GetCharities();
        }

        /// <summary>
        /// 儲存登入者手機條碼
        /// </summary>
        [HttpPost("save")]
        public async Task<Result<string>> Save([FromBody] ArSysBarcodeSaveDto request)
        {
            return await _ArSysBarcodeService.Save(request, this.userId);
        }

        /// <summary>
        /// 大量上傳
        /// </summary>
        [HttpPost("upload")]
        public async Task<Result<string>> Upload(IFormFile excelFile)
        {
            return await _ArSysBarcodeService.BatchUpload(excelFile, this.userId);
        }
    }
}
