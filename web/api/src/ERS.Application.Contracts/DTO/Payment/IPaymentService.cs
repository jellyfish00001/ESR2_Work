using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.DTO.Payment
{
    public interface IPaymentService
    {
        Task<Result<string>> GeneratePaylist(IFormCollection formCollection, string userId, string token);
        Task<Result<List<PaymentListDto>>> GetPagePayList(Request<PayParamsDto> request);
        Task<List<PaymentDetailDto>> GetPaylistDetails(string sysno, string bank);
        Task<Result<string>> DeletePaylist(List<string> sysno, string token);
        Task<Result<List<PaymentListDto>>> GetPageUnpaidList(Request<string> request, string userId);
        Task<Result<List<PaymentReportDto>>> HeadList(Request<QueryPaymentDto> request, string userId);
        Task<Byte[]> GetRemittanceExcel(RemittanceDto parameters);
        Task<Byte[]> GetPettyListExcel(UpdatePaymentDto request);
        Task<Result<string>> UpdatePaymentStatus(List<UpdatePaymentDto> parameters);
        Task<Result<List<CashPaymentHeadDto>>> GetPageTemporaryList(Request<string> request, string userId);
        Task<Result<string>> SubmitPaylist(List<string> sysno, string token);
        Task<Result<List<CashPaymentHeadDto>>> GetPageCurrentApproverPaymentList(Request<string> request, string userId);
        Task<Result<string>> Approve(SignParamsDto signParamsDto);
        Task<Result<string>> Reject(SignParamsDto signParamsDto);
        Task<Result<List<PaymentReportDto>>> DetailList(string headSysno);
        Task<bool> canReverse(string rno);

    }
}
