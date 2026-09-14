using Analysis_Document.Controllers;
using Analysis_Document.Models;
using Analysis_Document.Utilities;
using azure_ocr_api.src.Analysis_Document.DTOs;
using azure_ocr_api.src.Analysis_Document.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/**
    * DocumentHandle class provides methods to handle document processing tasks such as extracting information from files
    * and retrieving results from the database. It interacts with the AppDbContext for database operations and uses
    * IMinioService for file storage and retrieval.
    *壓測DI解析使用，不對外提供服務
    */
namespace Analysis_Document.Services.Impl
{
    public class DocumentHandle : IDoucmentHandle
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DocumentHandle> _logger;
        private readonly IMinioService _minioService;

        public DocumentHandle(AppDbContext context, ILogger<DocumentHandle> logger, IMinioService minioService)
        {
            _context = context;
            _logger = logger;
            _minioService = minioService;
        }

        public async Task<OutFileInfo> GetOutFileInfo(InFileInfo inFileInfo, IFormFile file)
        {
            return await Task.Run(async () =>
            {
                OutFileInfo outFileInfo = new OutFileInfo();
                outFileInfo.fileType = inFileInfo.FileType;
                outFileInfo.fileName = inFileInfo.FileName;
                outFileInfo.customerTaxId = "123456789";
                outFileInfo.invoiceDate = "2021-01-01";
                outFileInfo.invoiceId = "123456";
                outFileInfo.invoiceTotal = 1000.00;
                outFileInfo.items = "item1, item2, item3";
                outFileInfo.subTotal = 900.00;
                outFileInfo.totalTax = 100.00;
                outFileInfo.vendorName = "Vendor";
                outFileInfo.vendorTaxId = "987654321";
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles", file.FileName);

                if (!Directory.Exists(Path.GetDirectoryName(filePath)))
                {
                    var directoryPath = Path.GetDirectoryName(filePath);
                    if (directoryPath != null)
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                }

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                return outFileInfo;
            });
        }

        public async Task<ActionResult<IEnumerable<ErsResult>>> GetErsResult()
        {
            var results = await _context.ErsResults.FromSqlRaw(@"
               SELECT 
                   rno, item, file_type, file_name, customer_tax_id, invoice_date, invoice_id, invoice_total, items, 
                   sub_total, total_tax, vendor_name, vendor_tax_id, customer_tax_id_compare_result, invoice_date_compare_result, 
                   invoice_id_compare_result, invoice_total_compare_result, sub_total_compare_result, total_tax_compare_result, 
                   vendor_tax_id_compare_result, total_sub_tax_compare_result, total_max_compare_result, 
                   minio_request_time, minio_response_time, ocr_request_time, ocr_response_time, compare_complete_time, savetime, ocr_content 
               FROM 
                   ers_result 
               WHERE 
                   1=1 
               LIMIT 5").ToListAsync();
            return new ActionResult<IEnumerable<ErsResult>>(results);
        }
        public async Task<string> GetFileBase(string minioPath)
        {
            try
            {
                if (string.IsNullOrEmpty(minioPath))
                {
                    return "minioPath is null";
                }
                var file = await _minioService.GetFileAsync(minioPath);
                return file;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }


}