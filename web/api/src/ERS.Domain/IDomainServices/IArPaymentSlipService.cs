using ERS.DTO;
using ERS.DTO.ArPayment;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款單開立應用服務
    /// </summary>
    public interface IArPaymentSlipService
    {
        Task<Result<ArPaymentSlipOptionsDto>> GetOptions(string userId);
        Task<Result<List<ArPaymentOptionDto>>> GetPaymentMethods(string company);
        Task<byte[]> PreviewReceipt(ArPaymentPriviewDto request);
        Task<Result<ArPaymentSlipDto>> GetByRno(string rno, string userId);
        Task<Result<string>> Save(ArPaymentSlipDto request, string userId);
        Task<Result<string>> Submit(ArPaymentSlipDto request, string userId);
        Task<Result<List<FubonQrPreviewItemDto>>> GetFubonQrPreview(decimal amount, string bank_account);
        Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes();
        Task<Result<string>> uploadStatus(string rno, string userid);
    }
}
