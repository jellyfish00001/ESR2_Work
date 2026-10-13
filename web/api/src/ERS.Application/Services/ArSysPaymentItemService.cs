using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysPaymentItem;
using ERS.DTO.ArSysPaymentType;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Http;
using Volo.Abp.Application.Services;

namespace ERS.Services
{
    /// <summary>
    /// 繳款事項應用服務
    /// </summary>
    public class ArSysPaymentItemService : ApplicationService, IArSysPaymentItemService
    {
        private IArSysPaymentItemDomainService _ArSysPaymentItemDomainService;

        public ArSysPaymentItemService(IArSysPaymentItemDomainService ArSysPaymentItemDomainService)
        {
            _ArSysPaymentItemDomainService = ArSysPaymentItemDomainService;
        }

        /// <summary>
        /// 繳款事項分頁查詢
        /// </summary>
        public async Task<Result<List<ArSysPaymentItemDto>>> GetPageArSysPaymentItem(Request<ArSysPaymentItemDto> request)
        {
            return await _ArSysPaymentItemDomainService.QueryPageArSysPaymentItem(request, false);
        }

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        public async Task<Result<List<ArSysPaymentTypeDto>>> GetPaymentTypes(string company, string keyword)
        {
            return await _ArSysPaymentItemDomainService.GetPaymentTypes(company, keyword);
        }

        /// <summary>
        /// 繳款事項下拉
        /// </summary>
        public async Task<Result<List<string>>> GetPaymentSubjects(string company, string paymentTypeCode, string keyword)
        {
            return await _ArSysPaymentItemDomainService.GetPaymentSubjects(company, paymentTypeCode, keyword);
        }

        /// <summary>
        /// 成本中心下拉
        /// </summary>
        public async Task<Result<List<ArSysPaymentItemDto>>> GetCostCenters(string company, string keyword)
        {
            return await _ArSysPaymentItemDomainService.GetCostCenters(company, keyword);
        }

        /// <summary>
        /// 利潤中心下拉
        /// </summary>
        public async Task<Result<List<ArSysPaymentItemDto>>> GetProfitCenters(string company, string keyword)
        {
            return await _ArSysPaymentItemDomainService.GetProfitCenters(company, keyword);
        }

        /// <summary>
        /// 會計科目下拉
        /// </summary>
        public async Task<Result<List<ArSysPaymentItemDto>>> GetAccountCodes(string company, string keyword)
        {
            return await _ArSysPaymentItemDomainService.GetAccountCodes(company, keyword);
        }

        /// <summary>
        /// 客戶代碼下拉
        /// </summary>
        public async Task<Result<List<ArSysPaymentItemDto>>> GetCustomers(string company, string keyword)
        {
            return await _ArSysPaymentItemDomainService.GetCustomers(company, keyword);
        }

        /// <summary>
        /// 維護事項客製模組下拉
        /// </summary>
        public async Task<Result<List<PaymentSubjectModuleOptionDto>>> GetPaymentSubjectModules()
        {
            return await _ArSysPaymentItemDomainService.GetPaymentSubjectModules();
        }

        /// <summary>
        /// 繳款事項新增
        /// </summary>
        public async Task<Result<string>> AddArSysPaymentItem(ArSysPaymentItemDto request, string userId)
        {
            return await _ArSysPaymentItemDomainService.AddArSysPaymentItem(request, userId);
        }

        /// <summary>
        /// 繳款事項編輯
        /// </summary>
        public async Task<Result<string>> EditArSysPaymentItem(ArSysPaymentItemDto request, string userId)
        {
            return await _ArSysPaymentItemDomainService.EditArSysPaymentItem(request, userId);
        }

        /// <summary>
        /// 上傳繳款事項 SOP
        /// </summary>
        public async Task<Result<string>> UploadArSysPaymentItemSop(Guid id, IFormFile sopFile, string userId)
        {
            return await _ArSysPaymentItemDomainService.UploadArSysPaymentItemSop(id, sopFile, userId);
        }

        /// <summary>
        /// 取得繳款事項 SOP 檔案連結
        /// </summary>
        public async Task<Result<string>> GetArSysPaymentItemSopUrl(Guid id)
        {
            return await _ArSysPaymentItemDomainService.GetArSysPaymentItemSopUrl(id);
        }

        /// <summary>
        /// 繳款事項刪除
        /// </summary>
        public async Task<Result<string>> DeleteArSysPaymentItem(ArSysPaymentItemDto request)
        {
            return await _ArSysPaymentItemDomainService.DeleteArSysPaymentItem(request);
        }

        /// <summary>
        /// 下載繳款事項 Excel
        /// </summary>
        public async Task<byte[]> GetArSysPaymentItemExcel(Request<ArSysPaymentItemDto> request)
        {
            return await _ArSysPaymentItemDomainService.GetArSysPaymentItemExcel(request);
        }

        /// <summary>
        /// 大量上傳繳款事項
        /// </summary>
        public async Task<Result<string>> BatchUploadArSysPaymentItem(IFormFile excelFile, string userId)
        {
            return await _ArSysPaymentItemDomainService.BatchUploadArSysPaymentItem(excelFile, userId);
        }
    }
}
