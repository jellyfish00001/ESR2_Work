using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArPayment;

namespace ERS.IDomainServices
{
    public interface IArPaymentSlipDomainService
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
