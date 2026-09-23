using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ERS.DTO;
using ERS.DTO.BDInvoiceRail;
using Microsoft.AspNetCore.Http;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class BDInvoiceRailController : BaseController
    {
        private IBDInvoiceRailService _BDInvoiceRailService;
        public BDInvoiceRailController(IBDInvoiceRailService BDInvoiceRailService)
        {
            _BDInvoiceRailService = BDInvoiceRailService;
        }
        /// <summary>
        /// 发票字轨維護（查詢）
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<List<BDInvoiceRailDto>>> GetPageTicketRails([FromBody] Request<QueryBDInvoiceRailDto> request)
        {
            return await _BDInvoiceRailService.GetPageBDInvoiceRails(request);
        }

        /// <summary>
        /// 发票字轨維護（刪除）
        /// </summary>
        [HttpDelete("delete")]
        public async Task<Result<string>> DeleteTicketRails([FromBody] List<Guid> Ids)
        {
            return await _BDInvoiceRailService.DeleteBDInvoiceRails(Ids);
        }
        /// <summary>
        /// 批量上传发票字轨
        /// </summary>
        [HttpPost("upload")]
        public async Task<Result<List<AddBDInvoiceRailDto>>> BatchUploadBDInvoiceRail(IFormFile excelFile)
        {
            return await _BDInvoiceRailService.BatchUploadBDInvoiceRail(excelFile, this.userId);
        }

        /// <summary>
        /// 檢查发票字轨
        /// </summary>
        [HttpGet("checkInvoiceRail")]
        public async Task<Result<BDInvoiceRailDto>> CheckInvoiceRail(string invType, string invoiceRail, decimal year, decimal month)
        {
            return await _BDInvoiceRailService.checkInvoiceRail(invType, invoiceRail, year, month);
        }
    }
}
