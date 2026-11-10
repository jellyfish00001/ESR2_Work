using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArSysPaymentItem;
using ERS.DTO.ArSysPaymentType;
using Microsoft.AspNetCore.Http;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款項目主檔應用服務
    /// </summary>
    public interface IArSysPaymentItemService
    {
        Task<Result<List<ArSysPaymentItemDto>>> GetPageArSysPaymentItem(Request<ArSysPaymentItemDto> request);
        Task<Result<List<ArSysPaymentTypeDto>>> GetPaymentTypes(string company, string keyword);
        Task<Result<List<string>>> GetPaymentSubjects(string company, string paymentTypeCode, string keyword);
        Task<Result<List<ArSysPaymentItemDto>>> GetCostCenters(string company, string keyword);
        Task<Result<List<ArSysPaymentItemDto>>> GetProfitCenters(string company, string keyword);
        Task<Result<List<ArSysPaymentItemDto>>> GetAccountCodes(string company, string keyword);
        Task<Result<List<ArSysPaymentItemDto>>> GetCustomers(string company, string keyword);
        Task<Result<List<PaymentSubjectModuleOptionDto>>> GetPaymentSubjectModules();
        Task<Result<string>> AddArSysPaymentItem(ArSysPaymentItemDto request, string userId);
        Task<Result<string>> EditArSysPaymentItem(ArSysPaymentItemDto request, string userId);
        Task<Result<string>> UploadArSysPaymentItemSop(Guid id, IFormFile sopFile, string userId);
        Task<Result<string>> GetArSysPaymentItemSopUrl(Guid id);
        Task<Result<string>> DeleteArSysPaymentItem(ArSysPaymentItemDto request);
        Task<byte[]> GetArSysPaymentItemExcel(Request<ArSysPaymentItemDto> request);
        Task<Result<string>> BatchUploadArSysPaymentItem(IFormFile excelFile, string userId);
    }
}
