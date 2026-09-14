using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO.BDInvoiceType;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ERS.DTO;
using ERS.Attribute;
namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class BDInvoiceTypeController : BaseController
    {
        private IBDInvoiceTypeService _BDInvoiceTypeService;
        public BDInvoiceTypeController(IBDInvoiceTypeService BDInvoiceTypeService)
        {
            _BDInvoiceTypeService = BDInvoiceTypeService;
        }
        /// <summary>
        /// 發票類型維護（查詢）
        /// </summary>
        [HttpPost("query")]
        [Permission("ers.BDInvoiceType.View")]
        public async Task<Result<List<BDInvoiceTypeDto>>> GetPageInvTypes([FromBody] Request<QueryBDInvTypeDto> request)
        {
            return await _BDInvoiceTypeService.GetPageInvTypes(request);
        }
        /// <summary>
        /// 發票類型維護（添加）
        /// </summary>
        [HttpPost("add")]
        [Permission("ers.BDInvoiceType.Add")]
        public async Task<Result<string>> AddInvTypes([FromBody] AddBDInvTypeDto request)
        {
            return await _BDInvoiceTypeService.AddInvTypes(request, this.userId);
        }
        /// <summary>
        /// 發票類型維護（修改）
        /// </summary>
        [HttpPost("")]
        [Permission("ers.BDInvoiceType.Edit")]
        public async Task<Result<string>> EditInvTypes([FromBody] EditBDInvTypeDto request)
        {
            return await _BDInvoiceTypeService.EditInvTypes(request, this.userId);
        }
        /// <summary>
        /// 發票類型維護（刪除）
        /// </summary>
        [HttpDelete("")]
        [Permission("ers.BDInvoiceType.Delete")]
        public async Task<Result<string>> DeleteInvTypes([FromBody] List<Guid> Ids)
        {
            return await _BDInvoiceTypeService.DeleteInvTypes(Ids);
        }
        /// <summary>
        /// 根據當前登錄人的公司別獲取發票類型
        /// </summary>
        [HttpGet("invtypes")]
        public async Task<Result<List<InvoiceTypeDto>>> GetInvTypeByUserId(string area) => await _BDInvoiceTypeService.GetInvTypesByUserArea(area);

        /// <summary>
        /// 獲取發票類型下拉選項清單
        /// </summary>
        [HttpGet("invtypes/list")]
        public async Task<Result<List<InvoiceTypeDto>>> GetAllInvTypes(string area) => await _BDInvoiceTypeService.GetAllInvTypes(area);

        /// <summary>
        /// 獲取發票類型下拉選項清單
        /// </summary>
        [HttpGet("invtypes/listByCompany")]
        public async Task<Result<List<InvoiceTypeDto>>> GetAllInvTypesByCompany(List<string> company) => await _BDInvoiceTypeService.GetAllInvTypesByCompany( company);
        [HttpGet("GetInvTypeByCode")]
        public async Task<Result<InvoiceTypeDto>> GetInvTypeByCode(string invTypeCode) => await _BDInvoiceTypeService.GetInvTypeByCode(invTypeCode);
    }
}
