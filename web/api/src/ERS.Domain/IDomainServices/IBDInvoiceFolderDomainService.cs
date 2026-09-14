using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.BDInvoiceFolder;
namespace ERS.IDomainServices
{
    public interface IBDInvoiceFolderDomainService
    {
        Task<Result<List<BDInvoiceFolderDto>>> GetPageInvInfo(Request<QueryBDInvoiceFolderDto> request, string userId);
        Task<Result<List<string>>> GetInvPayTypes();
        Task<Result<string>> EditInvInfo(InvoiceDto request, string userId, string timeZone, string token);
        Task<Result<string>> UpdateInvInfo(List<InvoiceDto> invoices, string userId, string timeZone);
        Task<Result<string>> DeleteInvInfo(Guid id, string userId);
        Task<Result<List<UnpaidInvInfoDto>>> GetUnpaidInvInfo(string userId, string company);
        Task<Result<string>> GetPreviewURL(string userId, string filePath);
        Task<(bool, List<string> AbnormalMsgs)> CheckAllInvoiceIsAbnormal(
            List<Guid?> ids,
            string cuser,
            string rno,
            Dictionary<Guid, (int RowNo, string InvoiceNo)> invoiceContextById = null);
        Task<Result<string>> updateAffordParty(Guid? invId, string? affordParty, string? userId);
    }
}