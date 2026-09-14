using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.Invoice;
using ERS.Entities;
using ExpenseApplication.Model.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Domain.Services;
namespace ERS.Domain.IDomainServices
{
    public interface IInvoiceDomainService : IDomainService
    {
        Task<Invoice> queryInvoice(string invcode, string invno);
        Task<Result<bool>> checkInvoicePaid(CashHead head, string token);
        Task<Result<PaInvoice>> querPAInvoice(string invcode, string invno, string Token = "");
        //生成报销单更改发票池请款状态
        Task<Result<List<InvoiceDto>>> ReadInvoiceInfoByFile(IFormCollection formCollection, string invoiceArea, string user, string token);
        Task<Result<List<Result<string>>>> UploadInvoices(IFormCollection formCollection, string userId);
        Task<Result<byte[]>> GetInvFileFromUrl(ReadInvFileDto request);
        Task<Result<bool>> UrlCheck(ReadInvFileDto request);
        Task<Result<string>> ShareInvoice(ShareInvoiceDto request);
        Task<HttpResponseMessage> GetInvFileFromUrlResponse(Request<ReadInvFileDto> request);
        Task<Result<byte[]>> GenerateInvListExcel(string rno);
        Task<Result<string>> UpdateInvoiceToUnrequested(List<UpdatePayStatDto> invList, string token);
        Task<Result<string>> UpdateInvoiceToUnrequested(string rno, string token);
        Task<Result<List<InvoiceDto>>> QueryInvoiceByNo(string invno, string invcode, string invoiceArea, string token);
        Task<Result<string>> UpdateInvStatToRequested(ERSApplyDto eRSApplyDto, string token);
        Task<Result<string>> AddInvoices(IFormCollection formCollection, string userId, string timeZone, string token);
        Task<ERS.DTO.Result<List<InvoiceDto>>> RecognizeInvoice([FromForm] IFormCollection formCollection, string userId, string token);
        Task<Result<InvoiceDto>> getOcrResult(string ocrid);
        Task<Result<string>> getOcrId(string invoiceid);
        Task<Result<string>> UpdateInvoice(InvoiceDto invoiceDto);
        Task<Result<string>> GetInvoiceNumber(string userId, string year, string month);

        Task<Result<string>> ValidateInvoice(InvoiceDto item, string token, string userId);
        Task<ERS.DTO.Result<string>> BatchRecognizeInvoice(string filePath, string invoiceArea, string userId, string token);
        Task<ERS.DTO.Result<List<InvoiceDto>>> BatchProcessOCR([FromForm] IFormCollection formCollection, string userId, string token);
        Task<ERS.DTO.Result<List<InvoiceDto>>> BatchAddInvoice([FromForm] IFormCollection formCollection, string userId, string timeZone, string token);
    }
}