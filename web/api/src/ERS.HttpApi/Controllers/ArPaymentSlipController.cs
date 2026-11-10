using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.ArApprovalFlow;
using ERS.DTO.ArPayment;
using ERS.IDomainServices;
using ERS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class ArPaymentSlipController : BaseController
    {
        private readonly IArPaymentSlipService _service;

        public ArPaymentSlipController(IArPaymentSlipService service)
        {
            _service = service;
        }

        [HttpGet("options")]
        public async Task<Result<ArPaymentSlipOptionsDto>> GetOptions()
        {
            return await _service.GetOptions(userId);
        }

        [HttpGet("methods")]
        public async Task<Result<List<ArPaymentOptionDto>>> GetPaymentMethods(string company)
        {
            return await _service.GetPaymentMethods(company);
        }

        [HttpPost("receipt/preview")]
        public async Task<IActionResult> PreviewReceipt([FromBody] ArPaymentPriviewDto request)
        {
            var image = await _service.PreviewReceipt(request);
            return File(image, "image/png", "receipt-preview.png");
        }

        [HttpPost("query")]
        public async Task<Result<ArPaymentSlipDto>> GetByRno([FromBody] Query data)
        {
            return await _service.GetByRno(data.rno, userId);
        }

        [HttpPost("save")]
        public async Task<Result<string>> Save([FromForm] ArPaymentSlipDto request)
        {
            return await _service.Save(request, userId);
        }

        [HttpPost("submit")]
        public async Task<Result<string>> Submit([FromForm] ArPaymentSlipDto request)
        {
            return await _service.Submit(request, userId);
        }

        /// <summary>
        /// 開立頁富邦 QR 預覽；虛擬帳號由簽核寫入，此 API 不產號
        /// </summary>
        [HttpGet("fubon/qr-preview")]
        public async Task<Result<List<FubonQrPreviewItemDto>>> GetFubonQrPreview(
            [FromQuery] decimal amount,
            [FromQuery] string bank_account)
        {
            return await _service.GetFubonQrPreview(amount, bank_account);
        }

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        [HttpGet("types")]
        public async Task<Result<List<ArPaymentPendingOptionDto>>> GetTypes()
        {
            return await _service.GetPaymentTypes();
        }

        /// <summary>
        /// 繳款狀態修正為已繳款
        /// </summary>
        [HttpGet("checkStatusPaid")]
        public async Task<Result<string>> uploadStatus([FromQuery] string rno)
        {
            return await _service.uploadStatus(rno,this.userId);
        }
    }
}
