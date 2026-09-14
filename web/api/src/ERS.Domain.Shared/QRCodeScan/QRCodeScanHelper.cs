using ERS.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp;
using SkiaSharp;
using System.IO;

namespace ERS.QRCodeScan
{
    public class QRCodeScanHelper : IQRCodeScanHelper, IScopedDependency
    {
        private IHttpClientFactory _HttpClient;
        private IConfiguration _Configuretion;
        private readonly ILogger<QRCodeScanHelper> _logger;

        public QRCodeScanHelper(IHttpClientFactory HttpClient, IConfiguration Configuretion, ILogger<QRCodeScanHelper> logger)
        {
            _HttpClient = HttpClient;
            _Configuretion = Configuretion;
            _logger = logger;
        }

        /// <summary>
        /// 呼叫第三方ZXing套件进行QR cdoe扫描
        /// </summary>
        public async Task<Result<IList<string>>> LocalScan(IFormFile file)
        {
            Result<IList<string>> result = new Result<IList<string>>();
            
            if(file == null || file.Length == 0)
            {
                _logger.LogInformation("Local Scan result: 檔案不存在或為空");
                return null;
            }

            //將檔案轉成bytes
            using var tempStream = file.OpenReadStream();
            using var ms = new MemoryStream();
            await tempStream.CopyToAsync(ms);
            byte[] imageBytes = ms.ToArray();

            bool isPdf = file.ContentType.Equals("application/pdf");
            var bitmap = null as SKBitmap;

            if (isPdf)
            {
                using var image = PDFtoImage.Conversion.ToImage(imageBytes);
                var reader1 = new ZXing.SkiaSharp.BarcodeReader();
                var result1 = reader1.Decode(image);
                if (result1 != null)
                {
                    return new Result<IList<string>>
                    {
                        status = 1,
                        data = new List<string> { result1.Text }
                    };
                }
                else
                {
                    _logger.LogInformation("Local Scan result: PDF 內未偵測到 QR Code");
                    return null;
                }
            }
            else{
                using var stream = new MemoryStream(imageBytes);
                bitmap = SKBitmap.Decode(stream);
            }

            if (bitmap == null) {
                _logger.LogInformation("Local Scan result: 無法解析圖片");
                return null;
            }
    
            var source = new SKBitmapLuminanceSource(bitmap);
            var binarizer = new HybridBinarizer(source);
            var binaryBitmap = new BinaryBitmap(binarizer);
    
            var reader = new MultiFormatReader();
            var hints = new Dictionary<DecodeHintType, object>{
                { DecodeHintType.TRY_HARDER, true },
                { DecodeHintType.POSSIBLE_FORMATS, new List<BarcodeFormat> { BarcodeFormat.QR_CODE } }
            };            
    
            try{
                var zxResult = reader.decode(binaryBitmap, hints);
                if (zxResult == null)
                {
                     _logger.LogInformation("Local Scan result: 未偵測到 QR Code");
                     result=null;
                }
                else
                {
                    result.status = 1;
                    result.data = new List<string> { zxResult.Text };
                }
            }
            catch (Exception ex)
            {
                _logger.LogInformation("解碼錯誤:{msg}", ex.Message);
                result = null;
            }
            
            return result;
        }

        /// <summary>
        /// 呼叫原来的Smart ERS 独立的QR code 扫描API service
        /// </summary>
        public async Task<Result<IList<string>>> Get(IFormFile file)
        {
            string api = _Configuretion.GetSection("QRCodeScan").Value;
            try
            {
                HttpClient httpClient = _HttpClient.CreateClient();
                MultipartFormDataContent multipartFormData = new MultipartFormDataContent();
                multipartFormData.Add(new ByteArrayContent(FileHelper.StreamToBytes(file.OpenReadStream())), "file", file.FileName);
                Result<IList<string>> result = await httpClient.PostHelperAsync<Result<IList<string>>>(api, multipartFormData);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while scanning QR code.");

                return new Result<IList<string>>
                {
                    status = 2, // Indicate failure
                    message = $"{api} QRScan error occurred: {ex.Message}",
                    data = null
                };
            }
        }

        /// <summary>
        /// 呼叫原来的Smart ERS 独立的QR code 扫描API service
        /// </summary>
        public async Task<Result<IList<string>>> Get(byte[] file, string FileName)
        {
            string api = _Configuretion.GetSection("QRCodeScan").Value;
            try
            {
                HttpClient httpClient = _HttpClient.CreateClient();
                MultipartFormDataContent multipartFormData = new MultipartFormDataContent();
                multipartFormData.Add(new ByteArrayContent(file), "file", FileName);
                Result<IList<string>> result = await httpClient.PostHelperAsync<Result<IList<string>>>(api, multipartFormData);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while scanning QR code.");

                return new Result<IList<string>>
                {
                    status = 2, // Indicate failure
                    message = $"{api} QRScan error occurred: {ex.Message}",
                    data = null
                };
            }
        }
    }
}

