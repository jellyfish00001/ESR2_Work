using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ERS.DTO.BDInvoiceType
{
    public interface IBDInvoiceTypeService
    {
        Task<Result<List<BDInvoiceTypeDto>>> GetPageInvTypes(Request<QueryBDInvTypeDto> request);
        Task<Result<string>> AddInvTypes(AddBDInvTypeDto request, string userId);
        Task<Result<string>> EditInvTypes(EditBDInvTypeDto request, string userId);
        Task<Result<string>> DeleteInvTypes(List<Guid> Ids);
        Task<Result<List<InvoiceTypeDto>>> GetInvTypesByUserArea(string area);
        Task<Result<List<InvoiceTypeDto>>> GetAllInvTypes(string area);
        Task<Result<List<InvoiceTypeDto>>> GetAllInvTypesByCompany(List<string> copmany);
        Task<Result<InvoiceTypeDto>> GetInvTypeByCode(string invTypeCode);
    }
}