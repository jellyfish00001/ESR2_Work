using ERS.DTO;
using ERS.DTO.AppConfig;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using ERS.DTO.Print;
using Newtonsoft.Json;
using PuppeteerSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ERS.DomainServices
{
    public class SendFileToWiShareDomainService : CommonDomainService, ISendFileToWiShareDomainService
    {
        private ICashHeadRepository _cashHeadRepository;
        private ICashFileRepository _cashFileRepository;
        private IPrintDomainService _printDomainService;
        private IMinioDomainService _minioDomainService;
        private IMinioRepository _minioRepository;
        private IInvoiceRepository _invoiceRepository;
        private IAppConfigNewService _appConfigNewServic;
        private IPrintService _printService;

        public SendFileToWiShareDomainService(
            ICashHeadRepository cashHeadRepository,
            ICashFileRepository cashFileRepository,
            IPrintDomainService printDomainService,
            IInvoiceRepository invoiceRepository,
            IMinioDomainService minioDomainService,
            IMinioRepository minioRepository,
            IAppConfigNewService appConfigNewServic,
            IPrintService printService
        )
        {
            _cashHeadRepository = cashHeadRepository;
            _cashFileRepository = cashFileRepository;
            _printDomainService = printDomainService;
            _minioDomainService = minioDomainService;
            _invoiceRepository = invoiceRepository;
            _minioRepository = minioRepository;
            _appConfigNewServic = appConfigNewServic;
            _printService = printService;
        }

        [Volo.Abp.Uow.UnitOfWork]
        public async Task<Result<string>> FromSavePdfToMinioAsync()
        {
            // 透過 Appconfig 取的公司別
            var companyList = await AppconfigByKey("CanSendFileToWiShare");

            // 抓取 CashHead 資料
            List<CashHead> cashHeadList = (await _cashHeadRepository.GetCashHeadsApproved(ERSConsts.FormStatus.Closed.ToValue()))
                .Where(w => companyList.Contains(w.company) && w.Archivestatus == null).ToList();

            if (cashHeadList == null || cashHeadList.Count == 0)
            {
                return new Result<string>
                {
                    status = 1,
                    message = L["No approved CashHead found"]
                };
            }

            List<string> errorMessages = new List<string>();

            foreach (var cashHeadData in cashHeadList)
            {
                try
                {
                    var rnoList = new List<string> { cashHeadData.rno };

                    var resultHTML = await _printService.GetPrintAsync(rnoList,string.Empty);
                    if (string.IsNullOrEmpty(resultHTML?.data)) continue;

                    byte[] pngBytes = await ConvertHtmlToPng(resultHTML.data);
                    await SaveGeneratedPngToMinio(pngBytes, cashHeadData);
                    await UpdateArchivestatusAsync(cashHeadData, "N");
                }
                catch (Exception ex)
                {
                    string error = $"Error processing CashHead (rno: {cashHeadData.rno}): {ex.Message}";
                    errorMessages.Add(error);
                }
            }

            if (errorMessages.Count > 0)
            {
                return new Result<string>
                {
                    status = 2,
                    message = L["Some errors occurred during processing"],
                    data = string.Join("\n", errorMessages)
                };
            }

            return new Result<string>
            {
                status = 1,
                message = L["Save PDF to Minio success"]
            };
        }

        [Volo.Abp.Uow.UnitOfWork]
        public async Task<Result<string>> SendFileToWiShare(EnvironmentSettings envSetting)
        {

            // 透過 Appconfig 取的公司別
            var companyList = await AppconfigByKey("CanSendFileToWiShare");

            // 1. 從資料庫獲取狀態為 "N" 且需要歸檔的 CashHead 列表
            List<CashHead> cashHeadList = await _cashHeadRepository.GetCashHeadsArchivestatus("N", companyList);

            if (cashHeadList.Count == 0)
            {
                return new Result<string>
                {
                    status = 0,
                    message = "No pending archive documents found"
                };
            }

            foreach (var cashHead in cashHeadList)
            {
                try
                {
                    // minio 存取區域
                    string area = await _minioDomainService.GetMinioArea(cashHead.cuser);

                    // 2. 初始化 WiShare 請求對象
                    var wiShareRequest = new WiShareRequestDto
                    {
                        companyCode = cashHead.company,
                        refid = cashHead.rno,
                        data = new List<FileData>()
                    };

                    int seq = 1;

                    // 3. 查詢 FORM 的文件並添加到請求
                    var formFiles = await _cashFileRepository.FindByRnoAndIsDeletedAsync(cashHead.rno + "-FORM");
                    foreach (var formFile in formFiles)
                    {
                        // 生成文件 URL（有效期 7 天）
                        var fileUrl =  !String.IsNullOrEmpty(formFile.path) ? await _minioRepository.PresignedGetObjectAsync(formFile.path, area) : "";
                        wiShareRequest.data.Add(new FileData
                        {
                            fileType = "FORM",
                            fileName = formFile.filename,
                            fileUrl = fileUrl,
                            seq = seq++
                        });
                    }

                    // 4. 查詢發票文件（INVOICE），處理重名並添加到請求
                    var invoiceList = await _invoiceRepository.ReadDetailsByNo(cashHead.rno);

                    // 儲存已處理過的文件名以避免重複
                    var fileNameList = new List<string>();

                    foreach (var invoice in invoiceList)
                    {
                        var invoiceFile = (await _cashFileRepository.FindByRnoAndIsDeletedAsync(cashHead.rno))
                            .Where(w => w.item == invoice.item && w.seq == invoice.seq).FirstOrDefault();

                        if (invoiceFile != null)
                        {
                            var fileUrl = !String.IsNullOrEmpty(invoiceFile.path) ? await _minioRepository.PresignedGetObjectAsync(invoiceFile.path, area) : "";
                            var filename = GenerateUniqueFileName(invoiceFile.filename, fileNameList);

                            if (string.IsNullOrEmpty(fileUrl)) { continue; }

                            wiShareRequest.data.Add(new FileData
                                {
                                    fileType = "INVOICE",
                                    fileName = invoiceFile.filename,
                                    fileUrl = fileUrl,
                                    seq = seq++,
                                    invoiceNo = invoice.invno,
                                    invoiceDate = invoice.invdate?.ToString("yyyy-MM-dd")
                            });
                            
                        }
                    }

                    // 5. 查詢其他附件文件並添加到請求 (附件)
                    var attachmentFiles = await _cashFileRepository.FindByRnoAndIsDeletedAsync(cashHead.rno);
                    foreach (var attachment in attachmentFiles)
                    {
                        var fileUrl = !String.IsNullOrEmpty(attachment.path) ? await _minioRepository.PresignedGetObjectAsync(attachment.path, area) : "";

                        if (string.IsNullOrEmpty(fileUrl)) { continue; }

                        wiShareRequest.data.Add(new FileData
                        {
                            fileType = "FILE",
                            fileName = attachment.filename,
                            fileUrl = fileUrl,
                            seq = seq++
                        });
                    }

                    // 6. 獲取 Token（通過 IDM 系統）
                    var idmTokenResponse = await ERS.Common.IDMHelper.GetIDMTokenAsync(envSetting.IDM);

                    if (idmTokenResponse != null && !string.IsNullOrEmpty(idmTokenResponse.AccessToken))
                    {
                        // 7. 發送請求到 WiShare
                        var headers = new Dictionary<string, string>
                        {
                            { "Authorization", "Bearer " + idmTokenResponse.AccessToken }
                        };

                        var response = await PostWiShareAsync(envSetting.WiShare, wiShareRequest, headers);

                        // 8. 根據 WiShare 回應更新資料庫
                        if (response?.status == 1)
                        {
                            cashHead.Archivestatus = "Y";
                            cashHead.mdate = DateTime.Now;
                            await _cashHeadRepository.UpdateAsync(cashHead);
                        }
                        else
                        {
                            Console.WriteLine("WiShare request failed: " + response?.message);
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error processing CashHead {cashHead.rno}: {e.Message}");
                }
            }

            return new Result<string>
            {
                status = 1,
                message = "All archive requests sent successfully"
            };
        }

        public async Task<WiShareResponseDto> PostWiShareAsync(string url, WiShareRequestDto data, Dictionary<string, string> headers)
        {
            // 配置 HttpClientHandler 忽略 SSL 驗證
            HttpClientHandler handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            using (HttpClient httpClient = new HttpClient(handler))
            {
                // 设置 headers
                foreach (var header in headers)
                {
                    httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
                }

                // 序列化请求数据
                var jsonContent = JsonConvert.SerializeObject(data);
                var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // 发送 POST 请求
                HttpResponseMessage response = await httpClient.PostAsync(url, httpContent);

                // 检查结果并解析响应数据
                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<WiShareResponseDto>(responseContent);
                }

                // 如果失败则抛出异常
                throw new HttpRequestException($"POST 请求失败，状态码：{response.StatusCode}");
            }
        }

        // PNG 存入到 Minio & Cash_File
        [Volo.Abp.Uow.UnitOfWork]
        private async Task SaveGeneratedPngToMinio(byte[] pngBytes, CashHead cashHeadData)
        {
            // 若 PNG 字節數據為空，直接返回
            if (pngBytes == null)
            {
                return;
            }

            // 構造相關文件信息
            string fileName = $"{cashHeadData.rno}.png"; // 文件名
            string type = "image/png"; // MIME 類型
            string area = await _minioDomainService.GetMinioArea(cashHeadData.cuser); // 儲存區域

            // 使用 using declaration 簡化 MemoryStream 的使用
            using var stream = new MemoryStream(pngBytes);
            string objectName = await _minioDomainService.PutObjectAsync(cashHeadData.rno, fileName, stream, type, area, cashHeadData.company);

            if (!string.IsNullOrEmpty(objectName))
            {
                // 檢查是否已存在相同的 rno
                CashFile existingCashFile = (await _cashFileRepository.FindByRnoAndIsDeletedAsync(cashHeadData.rno + "-FORM")).FirstOrDefault();

                if (existingCashFile != null)
                {
                    // 如果存在，則執行更新
                    existingCashFile.path = objectName;
                    existingCashFile.mdate = DateTime.Now;
                    existingCashFile.muser = "system";

                    await _cashFileRepository.UpdateAsync(existingCashFile);
                }
                else
                {
                    // 如果不存在，則執行新增
                    CashFile newCashFile = new CashFile
                    {
                        rno = cashHeadData.rno + "-FORM",
                        seq = 1,
                        item = 1,
                        category = "FORM",
                        filetype = type,
                        path = objectName,
                        filename = fileName,
                        formcode = cashHeadData.formcode,
                        tofn = fileName,
                        status = "F",
                        ishead = "N",
                        company = cashHeadData.company,
                        cdate = DateTime.Now,
                        cuser = "system",
                    };

                    await _cashFileRepository.InsertAsync(newCashFile);
                }
            }
        }

        // 更新 Archivestatus
        [Volo.Abp.Uow.UnitOfWork]
        private async Task UpdateArchivestatusAsync(CashHead cashHeadData, string status)
        {
            cashHeadData.Archivestatus = status;
            cashHeadData.mdate = DateTime.Now;
            await _cashHeadRepository.UpdateAsync(cashHeadData);
        }

        private async Task<byte[]> ConvertHtmlToPng(string htmlContent)
        {
            try
            {
                await new BrowserFetcher().DownloadAsync(BrowserFetcher.DefaultChromiumRevision);

                using var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true });
                using var page = await browser.NewPageAsync();

                await page.SetContentAsync(htmlContent);
                await page.SetViewportAsync(new ViewPortOptions { Width = 800, Height = 600 });

                return await page.ScreenshotDataAsync(new ScreenshotOptions
                {
                    FullPage = true,
                    Type = ScreenshotType.Png
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to generate PNG: {ex.Message}");
                return null;
            }
        }

        private string GenerateUniqueFileName(string originalFileName, List<string> existingFileNames)
        {
            // 獲取文件擴展名（如果存在）
            var fileExtension = Path.GetExtension(originalFileName); // 返回如 ".txt"
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName); // 返回不含擴展名的部分
            var uniqueFileName = originalFileName; // 預設為原始文件名
            var index = 1;

            // 循環，直到生成唯一的文件名
            while (existingFileNames.Contains(uniqueFileName))
            {
                uniqueFileName = $"{fileNameWithoutExtension}({index}){fileExtension}";
                index++;
            }

            return uniqueFileName;
        }

        private async Task<List<string>> AppconfigByKey(string key)
        {
            // 從服務中抓取資料
            var companyListh = await _appConfigNewServic.GetValueBykey(key);

            // 確保 companyListh.data 不為 null，並將其分割為 List<string>
            var companyList = companyListh?.data?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList() ?? new List<string>();

            return companyList;
        }
    }
}
