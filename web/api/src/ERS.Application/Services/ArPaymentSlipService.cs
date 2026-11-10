using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArPayment;
using ERS.IDomainServices;
using Volo.Abp.Application.Services;

namespace ERS.Services
{
    public class ArPaymentSlipService : ApplicationService, IArPaymentSlipService
    {
        private readonly IArPaymentSlipDomainService _domainService;

        public ArPaymentSlipService(IArPaymentSlipDomainService domainService)
        {
            _domainService = domainService;
        }

        public Task<Result<ArPaymentSlipOptionsDto>> GetOptions(string userId) => _domainService.GetOptions(userId);
        public Task<Result<List<ArPaymentOptionDto>>> GetPaymentMethods(string company) => _domainService.GetPaymentMethods(company);
        public Task<byte[]> PreviewReceipt(ArPaymentPriviewDto request) => _domainService.PreviewReceipt(request);
        public Task<Result<ArPaymentSlipDto>> GetByRno(string rno, string userId) => _domainService.GetByRno(rno, userId);
        public Task<Result<string>> Save(ArPaymentSlipDto request, string userId) => _domainService.Save(request, userId);
        public Task<Result<string>> Submit(ArPaymentSlipDto request, string userId) => _domainService.Submit(request, userId);
        public Task<Result<List<FubonQrPreviewItemDto>>> GetFubonQrPreview(decimal amount, string bank_account) => _domainService.GetFubonQrPreview(amount, bank_account);
        public Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes() => _domainService.GetPaymentTypes();
        public Task<Result<string>> uploadStatus(string rno, string userid) => _domainService.uploadStatus(rno, userid);
    }
}
