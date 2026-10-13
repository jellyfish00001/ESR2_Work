using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using NPOI.HPSF;
using System;
using System.IO;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ERS.DomainServices
{
    public class MinioDomainService : IMinioDomainService
    {
        private const string DefaultPathSegment = "other";
        private const string DefaultFileName = "file";

        private IMinioRepository _MinioRepository;

        private IBDCompanyCategoryDomainService _IBDCompanyCategoryDomainService;

        private IBDCompanyCategoryRepository _bDCompanyCategoryRepository;
        public MinioDomainService(IMinioRepository MinioRepository, IBDCompanyCategoryDomainService iBDCompanyCategoryDomainService, IBDCompanyCategoryRepository bDCompanyCategoryRepository)
        {
            _MinioRepository = MinioRepository;
            _IBDCompanyCategoryDomainService = iBDCompanyCategoryDomainService;
            _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
        }

        public async Task<string> PutObjectAsync(string rno, string filename, Stream data, string contentType, string area, string company)
        {
            var timestamped = BuildTimestampedFileName(filename);
            string objectName = BuildApplicationAttachmentPath(company, rno, timestamped);
            await _MinioRepository.PutObjectAsync(objectName, data, contentType, area);
            return objectName;
        }

        public async Task<string> PutArObjectAsync(string rno, string filename, Stream data, string contentType, string area, string company,string carpeta)
        {
            var timestamped = BuildTimestampedFileName(filename);
            string objectName = BuildArApplicationAttachmentPath(company, rno, timestamped, carpeta);
            await _MinioRepository.PutObjectAsync(objectName, data, contentType, area);
            return objectName;
        }

        public async Task<string> PutInvoiceAsync(string invno, string filename, Stream data, string contentType, string area)
        {
            var timestamped = BuildTimestampedFileName(filename);
            string objectName = BuildInvoicePath(invno, timestamped);
            await _MinioRepository.PutObjectAsync(objectName, data, contentType, area);
            return objectName;
        }

        public async Task<string> PutOcrAsync(string modelId, string filename, Stream data, string contentType, string area)
        {
            var timestamped = BuildTimestampedFileName(filename);
            string objectName = BuildOcrPath(modelId, timestamped);
            await _MinioRepository.PutObjectAsync(objectName, data, contentType, area);
            return objectName;
        }

        public async Task<string> PutHelpAsync(string filename, Stream data, string contentType, string area)
        {
            var safeFilename = CleanFileName(filename);
            string objectName = BuildHelpPath(safeFilename);
            await _MinioRepository.PutObjectAsync(objectName, data, contentType, area);
            return objectName;
        }

        /// <summary>
        /// 上傳繳款事項 SOP 至 MinIO
        /// </summary>
        public async Task<string> PutPaymentSopAsync(string company, string userId, string filename, Stream data, string contentType, string area)
        {
            var timestamped = BuildTimestampedFileName(filename);
            string objectName = BuildPaymentSopPath(company, userId, timestamped);
            await _MinioRepository.PutObjectAsync(objectName, data, contentType, area);
            return objectName;
        }

        /// <summary>
        /// 刪除 MinIO 物件
        /// </summary>
        public async Task RemoveObjectAsync(string objectName, string area)
        {
            if (string.IsNullOrWhiteSpace(objectName))
            {
                return;
            }
            await _MinioRepository.RemoveObjectAsync(objectName, area);
        }

        public async Task<string> CopyInvoiceAsync(string rno, string srcObjectName, string invno, string area, string company)
        {
            string objectName = BuildApplicationInvoicePath(company, rno, invno, CleanFileName(srcObjectName));
            await _MinioRepository.CopyObjectAsync(srcObjectName, objectName, area);
            return objectName;
        }

        public async Task<string> CopyRnoFileAsync(string rno, string srcObjectName, string area, string company)
        {
            string objectName = BuildApplicationAttachmentPath(company, rno, CleanFileName(srcObjectName));
            await _MinioRepository.CopyObjectAsync(srcObjectName, objectName, area);
            return objectName;
        }

        public async Task<string> GetMinioArea(string userId, string company = null)
        {
            string area = ""; //默认区域
            if (company != null)
            {
                //根据公司名称获取所属的区域
                area = await _bDCompanyCategoryRepository.QueryAreaByCompany(company);
            }
            else
            {
                //根据登入者获取所属的区域
                var companyCategoryListResult = await _IBDCompanyCategoryDomainService.GetCategoryListByUserId(userId);
                if (companyCategoryListResult.data != null)
                {
                    area = companyCategoryListResult.data[0].Area;
                }
            }

            return area;
        }

        public async Task<string> UberPutObjectAsync(string company, string billType, string filename, Stream data, string contentType, string area)
        {
            var safeFilename = CleanFileName(filename);
            var timestamped = $"{DateTime.Now:yyyyMMddHHmmssfff}_{safeFilename}";
            string objectName = BuildUberPath(company, billType, timestamped);
            await _MinioRepository.PutObjectAsync(objectName, data, contentType, area);
            return objectName;
        }

        private static string BuildTimestampedFileName(string filename)
        {
            var safeFilename = CleanFileName(filename);
            var guidPart = Guid.NewGuid().ToString("N").Substring(0, 8);
            return $"{DateTime.Now:yyyyMMddHHmmssfff}_{guidPart}_{safeFilename}";
        }

        private static string BuildInvoicePath(string invoiceNo, string filename)
        {
            string invoiceSegment = string.IsNullOrWhiteSpace(invoiceNo) ? DefaultPathSegment : CleanSegment(invoiceNo);
            return $"{DateTime.Now:yyyyMM}/invoice/{invoiceSegment}/{filename}";
        }

        private static string BuildOcrPath(string modelId, string filename)
        {
            string modelSegment = string.IsNullOrWhiteSpace(modelId) ? DefaultPathSegment : CleanSegment(modelId);
            return $"{DateTime.Now:yyyyMM}/ocr/{modelSegment}/{filename}";
        }

        private static string BuildHelpPath(string filename)
        {
            return $"help/{filename}";
        }

        private static string BuildPaymentSopPath(string company, string userId, string filename)
        {
            return $"{DateTime.Now:yyyyMM}/help/{CleanSegment(company)}/payment_sop/{CleanSegment(userId)}/{filename}";
        }

        private static string BuildApplicationInvoicePath(string company, string rno, string invoiceNo, string filename)
        {
            string invoiceSegment = string.IsNullOrWhiteSpace(invoiceNo) ? DefaultPathSegment : CleanSegment(invoiceNo);
            return $"{DateTime.Now:yyyyMM}/application/{CleanSegment(company)}/{CleanSegment(rno)}/invoice/{invoiceSegment}/{filename}";
        }

        private static string BuildApplicationAttachmentPath(string company, string rno, string filename)
        {
            return $"{DateTime.Now:yyyyMM}/application/{CleanSegment(company)}/{CleanSegment(rno)}/attachment/{filename}";
        }

        private static string BuildUberPath(string company, string billType, string filename)
        {
            string typeSegment = string.Equals(billType, "day", StringComparison.OrdinalIgnoreCase) ? "day" : "month";
            return $"{DateTime.Now:yyyyMM}/uber/{CleanSegment(company)}/{typeSegment}/{filename}";
        }

        private static string BuildArApplicationAttachmentPath(string company, string rno, string filename,string carpeta)
        {
            return $"{DateTime.Now:yyyyMM}/ar_application/{CleanSegment(company)}/{CleanSegment(rno)}/{carpeta}/{filename}";
        }

        private static string CleanSegment(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DefaultPathSegment;
            }

            var cleaned = ReplaceSpecialCharacters(value);
            return string.IsNullOrWhiteSpace(cleaned) ? DefaultPathSegment : cleaned;
        }

        private static string CleanFileName(string filename)
        {
            var safeFilename = Path.GetFileName(filename?.Replace('\\', '/'));
            var cleaned = ReplaceSpecialCharacters(safeFilename);
            return string.IsNullOrWhiteSpace(cleaned) ? DefaultFileName : cleaned;
        }

        private static string ReplaceSpecialCharacters(string value)
        {
            return Regex.Replace(value?.Trim() ?? string.Empty, @"[^\p{L}\p{N}._-]+", "_");
        }
    }
}
