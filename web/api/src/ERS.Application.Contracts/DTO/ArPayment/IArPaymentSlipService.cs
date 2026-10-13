using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;

namespace ERS.DTO.ArPayment
{
    public interface IArPaymentSlipService
    {
        Task<Result<ArPaymentSlipOptionsDto>> GetOptions(string userId);
        Task<Result<List<ArPaymentOptionDto>>> GetPaymentMethods(string company);
        Task<byte[]> PreviewReceipt(ArPaymentSlipDto request);
        Task<Result<ArPaymentSlipDto>> GetByRno(string rno);
        Task<Result<string>> Save(ArPaymentSlipDto request, string userId);
        Task<Result<string>> Submit(ArPaymentSlipDto request, string userId);
        Task<Result<List<FubonQrPreviewItemDto>>> GetFubonQrPreview(decimal amount, string bank_account);
        Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes();
    }
}
