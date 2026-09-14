using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO.Payment;
namespace ERS.DTO.Print
{
    public interface IPrintService
    {
        Task<Result<List<PrintDto>>> GetQueryPagePrint(Request<PrintQueryDto> request, string timeZone);
        Task<Result<string>> GetPrintAsync(List<string> rnolist, string token);

        Result<string> StoreFormDetails(List<string> rnolist, string token, string userId);
        Task<Result<string>> GetPettyListPrintHtml(UpdatePaymentDto request);
    }
}
