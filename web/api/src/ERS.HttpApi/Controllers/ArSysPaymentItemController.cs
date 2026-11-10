using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysPaymentItem;
using ERS.DTO.ArSysPaymentType;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    /// <summary>
    /// 繳款事項維護
    /// </summary>
    [Route("api/[controller]")]
    public class ArSysPaymentItemController : BaseController
    {
        private IArSysPaymentItemService _ArSysPaymentItemService;

        public ArSysPaymentItemController(IArSysPaymentItemService ArSysPaymentItemService)
        {
            _ArSysPaymentItemService = ArSysPaymentItemService;
        }

        /// <summary>
        /// 繳款事項分頁查詢
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<List<ArSysPaymentItemDto>>> GetPageArSysPaymentItem([FromBody] Request<ArSysPaymentItemDto> request)
        {
            return await _ArSysPaymentItemService.GetPageArSysPaymentItem(request);
        }

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        [HttpGet("types")]
        public async Task<Result<List<ArSysPaymentTypeDto>>> GetPaymentTypes([FromQuery] string company, [FromQuery] string keyword)
        {
            return await _ArSysPaymentItemService.GetPaymentTypes(company, keyword);
        }

        /// <summary>
        /// 繳款事項下拉
        /// </summary>
        [HttpGet("subjects")]
        public async Task<Result<List<string>>> GetPaymentSubjects(
            [FromQuery] string company, [FromQuery] string paymentTypeCode, [FromQuery] string keyword)
        {
            return await _ArSysPaymentItemService.GetPaymentSubjects(company, paymentTypeCode, keyword);
        }

        /// <summary>
        /// 成本中心下拉
        /// </summary>
        [HttpGet("costcenters")]
        public async Task<Result<List<ArSysPaymentItemDto>>> GetCostCenters([FromQuery] string company, [FromQuery] string keyword)
        {
            return await _ArSysPaymentItemService.GetCostCenters(company, keyword);
        }

        /// <summary>
        /// 利潤中心下拉
        /// </summary>
        [HttpGet("profitcenters")]
        public async Task<Result<List<ArSysPaymentItemDto>>> GetProfitCenters([FromQuery] string company, [FromQuery] string keyword)
        {
            return await _ArSysPaymentItemService.GetProfitCenters(company, keyword);
        }

        /// <summary>
        /// 會計科目下拉
        /// </summary>
        [HttpGet("accounts")]
        public async Task<Result<List<ArSysPaymentItemDto>>> GetAccountCodes([FromQuery] string company, [FromQuery] string keyword)
        {
            return await _ArSysPaymentItemService.GetAccountCodes(company, keyword);
        }

        /// <summary>
        /// 客戶代碼下拉
        /// </summary>
        [HttpGet("customers")]
        public async Task<Result<List<ArSysPaymentItemDto>>> GetCustomers([FromQuery] string company, [FromQuery] string keyword)
        {
            return await _ArSysPaymentItemService.GetCustomers(company, keyword);
        }

        /// <summary>
        /// 維護事項客製模組下拉
        /// </summary>
        [HttpGet("subject-modules")]
        public async Task<Result<List<PaymentSubjectModuleOptionDto>>> GetPaymentSubjectModules()
        {
            return await _ArSysPaymentItemService.GetPaymentSubjectModules();
        }

        /// <summary>
        /// 繳款事項新增
        /// </summary>
        [HttpPost]
        public async Task<Result<string>> AddArSysPaymentItem([FromBody] ArSysPaymentItemDto request)
        {
            return await _ArSysPaymentItemService.AddArSysPaymentItem(request, this.userId);
        }

        /// <summary>
        /// 繳款事項編輯
        /// </summary>
        [HttpPost("edit")]
        public async Task<Result<string>> EditArSysPaymentItem([FromBody] ArSysPaymentItemDto request)
        {
            return await _ArSysPaymentItemService.EditArSysPaymentItem(request, this.userId);
        }

        /// <summary>
        /// 上傳繳款事項 SOP
        /// </summary>
        [HttpPost("upload-sop")]
        public async Task<Result<string>> UploadArSysPaymentItemSop([FromForm] Guid Id, IFormFile sopFile)
        {
            return await _ArSysPaymentItemService.UploadArSysPaymentItemSop(Id, sopFile, this.userId);
        }

        /// <summary>
        /// 取得繳款事項 SOP 檔案連結
        /// </summary>
        [HttpGet("sop-url")]
        public async Task<Result<string>> GetArSysPaymentItemSopUrl([FromQuery] Guid id)
        {
            return await _ArSysPaymentItemService.GetArSysPaymentItemSopUrl(id);
        }

        /// <summary>
        /// 繳款事項刪除
        /// </summary>
        [HttpDelete]
        public async Task<Result<string>> DeleteArSysPaymentItem([FromBody] ArSysPaymentItemDto request)
        {
            return await _ArSysPaymentItemService.DeleteArSysPaymentItem(request);
        }

        /// <summary>
        /// 下載繳款事項
        /// </summary>
        [HttpPost("download")]
        public async Task<FileResult> DownloadArSysPaymentItem([FromBody] Request<ArSysPaymentItemDto> request)
        {
            byte[] data = await _ArSysPaymentItemService.GetArSysPaymentItemExcel(request);
            return ExcelFile(data, "ar-sys-payment-item.xlsx");
        }

        /// <summary>
        /// 大量上傳繳款事項
        /// </summary>
        [HttpPost("upload")]
        public async Task<Result<string>> BatchUploadArSysPaymentItem(IFormFile excelFile)
        {
            return await _ArSysPaymentItemService.BatchUploadArSysPaymentItem(excelFile, this.userId);
        }
    }
}
