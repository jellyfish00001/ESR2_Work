using ERS.Domain.IDomainServices;
using ERS.Domain.Shared.Common;
using ERS.DomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.CashFile;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SharpCifs.Smb;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;

namespace ERS.Domain.DomainServices
{
    public class CashFileDomainService : CommonDomainService, ICashFileDomainService
    {
        private IAppConfigRepository _appConfigRepository;
        private IMinioDomainService _MinioDomainService;
        private IMinioRepository _minioRepository;
        private IConfiguration _Configuration;
        private ICashHeadRepository _CashHeadRepository;
        private ICashFileRepository _cashFileRepository;
        private IObjectMapper _ObjectMapper;
        private IInvoiceRepository _invoiceRepository;
        private IMailtemplateRepository _mailtemplateRepository;
        private IMailLogRepository _MailLogRepository;
        private ICashCarryfolderRepository _cashCarryfolderRepository;
        private Common.EmailHelper _EmailHelper;

        public CashFileDomainService(
            IAppConfigRepository appConfigRepository,
            IMinioDomainService  minioDomainService,
            IMinioRepository minioRepository,
            IConfiguration configuration,
            ICashHeadRepository cashHeadRepository,
            ICashFileRepository cashFileRepository,
            IObjectMapper objectMapper,
            IInvoiceRepository invoiceRepository,
            IMailtemplateRepository imailtemplateRepository,
            IMailLogRepository mailLogRepository,
            ICashCarryfolderRepository cashCarryfolderRepository,
            Common.EmailHelper emailHelper
        )
        {
            _cashFileRepository = cashFileRepository;
            _appConfigRepository = appConfigRepository;
            _MinioDomainService = minioDomainService;
            _Configuration = configuration;
            _CashHeadRepository = cashHeadRepository;
            _ObjectMapper = objectMapper;
            _minioRepository = minioRepository;
            _invoiceRepository = invoiceRepository;
            _mailtemplateRepository = imailtemplateRepository;
            _EmailHelper = emailHelper;
            _MailLogRepository = mailLogRepository;
            _cashCarryfolderRepository = cashCarryfolderRepository;
        }

        public async Task<Result<List<CashFileDto>>> GetQuery(string rno)
        {
            Result<List<CashFileDto>> result = new();
            CashHead headquery = await _CashHeadRepository.GetByNo(rno);

            List<CashFile> filequery = (await _cashFileRepository.GetByNo(rno)).Where(f => f.ishead == "Y").ToList();
            List<CashFileDto> yfilesData = _ObjectMapper.Map<List<CashFile>, List<CashFileDto>>(filequery);
            string area = await _MinioDomainService.GetMinioArea(rno, headquery.company);

            // 以下邏輯按原樣複製
            foreach (var item in yfilesData)
            {
                item.url = !String.IsNullOrEmpty(item.path) ? await _minioRepository.PresignedGetObjectAsync(item.path, area) : "";
                if (item.status == "I")
                {
                    var invInfo = (await _invoiceRepository.GetByNo(rno)).FirstOrDefault(w => w.seq == item.seq && w.item == item.item);
                    item.invoiceno = invInfo?.invno;
                    item.invoiceid = invInfo?.invoiceid;
                }
            }

            result.data = yfilesData.OrderBy(i => i.item).ToList();
            return result;
        }

        public async Task<Result<string>> Update(Request<UpdateFileRequestDto> request, string user)
        {
            var result = new Result<string>();
            var networkHelper = new NetworkHelper();

            if (request.data == null || request.data.selectedIds == null || !request.data.selectedIds.Any() || request.data.companyCode == null)
            {
                return ResultHelper.Error(result, L["NoData"]);
            }

            // 抓取基本設定
            FolderPathDto config = await GetFolderConfiguration(request.data.companyCode);
            if (config == null)
            {
                return ResultHelper.SystemError(result, L["NoData"]);
            }

            // 資料夾基本路徑 (baseFolder)
            string baseFolderPath = $"{config.baseFolder.TrimEnd('/')}/{request.data.companyCode}";

            var auth = new NtlmPasswordAuthentication("WHQ", config.ADaccount, config.ADpassword);

            // 儲存檔案邏輯
            foreach (var file in request.data.selectedIds)
            {
                CashFile cashFile = await _cashFileRepository.GetAsync((Guid)file.id);
                if (string.IsNullOrEmpty(file.url) || cashFile is null)
                {
                    return ResultHelper.Error(result, L["ReadInvoice-RecognizeError"]);
                }

                // 依據檔名分類
                string fileName = file.name.ToLower();
                if (string.IsNullOrEmpty(fileName))
                {
                    return ResultHelper.Error(result, L["ReadInvoice-RecognizeError"]);
                }

                // 匹配到對應的資料夾
                string targetSubFolder = config.mappings.FirstOrDefault(mapping =>
                    Regex.IsMatch(fileName, mapping.Key, RegexOptions.IgnoreCase)).Value;

                if (string.IsNullOrEmpty(targetSubFolder))
                {
                    return ResultHelper.Error(result, L["CheckFileName-WayTwo"]);
                }

                // 構造目標路徑
                string targetFolderPath = $"{baseFolderPath.TrimEnd('/')}/{targetSubFolder}";

                // 確保路徑格式正確
                if (!baseFolderPath.StartsWith("smb://"))
                {
                    // 確保以 smb:// 開頭，並且處理反斜線與特殊字符
                    targetFolderPath = $"smb://{baseFolderPath.TrimStart('\\').Replace("\\", "/")}/{targetSubFolder}";
                }

                // 確保中文路徑不被 URL 編碼
                targetFolderPath = Uri.UnescapeDataString(targetFolderPath); // 解碼路徑

                // 創建 SmbFile 目標對象
                var smbTargetFolder = new SmbFile($"{targetFolderPath}/", auth);

                // 檔案名稱轉換，將特定關鍵詞首字母大寫
                string[] keywords = { "input", "special", "kr", "fi", "krdr" };
                string processedFileName = ProcessFileName(fileName, keywords);

                try
                {
                    // 確保目標資料夾存在
                    if (!smbTargetFolder.Exists())
                    {
                        smbTargetFolder.Mkdirs();
                    }

                    // 下載並保存檔案至 SMB 共享資料夾
                    using (var httpClient = new HttpClient())
                    {
                        var fileContent = await httpClient.GetByteArrayAsync(file.url);

                        // 對 rno 和 user 補 0 到 8 位
                        string paddedApplicanEmplid = request.data.applicantEmplid.PadLeft(8, '0');
                        string paddedUser = user.PadLeft(8, '0');

                        // 組合檔案目標路徑
                        var fullSmbFilePath = new SmbFile($"{targetFolderPath}/{file.rno}_{paddedUser}_{paddedApplicanEmplid}_{processedFileName}", auth);

                        using (var fileStream = fullSmbFilePath.GetOutputStream())
                        {
                            fileStream.Write(fileContent, 0, fileContent.Length);
                        }

                        // 更新 CashFile 資訊
                        cashFile.mdate = DateTime.Now;
                        cashFile.muser = user;
                        cashFile.isDeanWay = true;
                        await _cashFileRepository.UpdateAsync(cashFile);
                    }
                }
                catch (Exception ex)
                {
                    await CashXwayTwoErrorEmail(file.rno, ex);
                    return ResultHelper.Error(result, L["SystemErrorIT"]);
                }
            }

            return ResultHelper.Success(result.data, "Files successfully downloaded and stored in SMB shared folder.");
        }

        public async Task<bool> isDeanWay(string rno)
        {
            List<CashFile> query = (await _cashFileRepository.WithDetailsAsync()).Where(b => b.rno == rno && b.isDeanWay == true).ToList();
            if (query.Count>0)
            {
                return true;
            }
            else {
                return false;
            }
        }

        public async Task<Result<string>> SupplementFile(IFormFile file, string rno, string user)
        {
            var result = new Result<string>();
            var networkHelper = new NetworkHelper();
            try
            {
                //如果单据已经有文件，直接上传到一样的路径下面
                //如果单据没有有文件，新增路径
                string savepath = "";
                // 原代码：b.isdeleted == "Y"
                // 修正后：b.isdeleted == true
                CashFile query = (await _cashFileRepository.WithDetailsAsync()).Where(b => b.rno == rno && b.ishead == "Y" && (b.path != null || b.path != "")).FirstOrDefault();
                if (query != null) {
                    savepath=query.path;
                } 
                    await SaveFile( file, rno, savepath);

                result.status = 1;
                result.message = "Files successfully downloaded and stored in SMB shared folder.";
            }
            catch (Exception ex)
            {
                result.status = 3;
                result.message = $"Error occurred: {ex.Message}";
            }

            return result;
        }

        public async Task<Result<string>> UploadFile(IFormCollection formCollection, string rno, string user)
        {
            var result = new Result<string>();
            try
            {
                // Step 1: 查询数据库中的数据，获取当前 rno 的文件列表
                var query = await _cashFileRepository.GetFileByRnoByStatus(rno, "Y", "F");

                // 获取数据库中的第一条记录的 Path，如果不存在记录则赋空字符串
                var sapath = query.FirstOrDefault()?.path ?? string.Empty;

                // Step 2: 获取前端上传的 UID 列表
                var uidList = formCollection["uids"].ToList(); // 前端附加的 UID 列表，字符串 UID

                // Step 3: 當前單據 CashFile ID 
                var existingIds = query.Select(q => q.Id).ToList(); // 数据库中的 ID 列表（GUID 类型）

                // 前端的 UID 字符串转换为 GUID
                var newGuidIds = uidList
                    .Select(uid => Guid.TryParse(uid, out var parsedGuid) ? parsedGuid : (Guid?)null) // 转换为 GUID
                    .Where(guid => guid != null) // 过滤掉转换失败的值
                    .Select(guid => guid.Value) // 去掉 null
                    .ToList();

                // 计算新增、删除和保留
                var newFiles = newGuidIds.Except(existingIds).ToList();        // 前端有但数据库没有，新增
                var deletedFiles = existingIds.Except(newGuidIds).ToList();   // 数据库有但前端没有，删除
                var retainedFiles = newGuidIds.Intersect(existingIds).ToList(); // 两者都有，保留

                // Step 4: 处理“新增”文件
                foreach (var newFileId in newFiles)
                {
                    // 获取对应 UID 的文件名（formCollection 支持 key-value 对应）
                    var matchedKey = $"file-{newFileId}";
                    var file = formCollection.Files[matchedKey]; // 根据 UID 提取对应的文件

                    if (file != null && file.Length > 0)
                    {
                        string fileName = file.FileName;
                        using (var stream = file.OpenReadStream())
                        {
                            // 保存文件逻辑
                            await SaveFile(file, rno, sapath);
                        }
                    }
                }

                // Step 5: 处理“删除”文件
                if (deletedFiles.Any())
                {
                    var deletedRecords = query.Where(q => deletedFiles.Contains(q.Id)).ToList();
                    if (deletedRecords.Any())
                    {
                        await _cashFileRepository.DeleteManyAsync(deletedRecords);
                    }
                }

                // Step 6: 返回处理结果
                return ResultHelper.Success( result.data, "Files successfully compared and changes applied.");
            }
            catch (Exception ex)
            {
                return ResultHelper.Error(result, ex.Message);
            }
        }

        async Task SaveFile(IFormFile file, string rno,string savepath)
        {
            CashHead list = await _CashHeadRepository.GetByNo(rno);
            string area = await _MinioDomainService.GetMinioArea(list.cuser);
            Dictionary<string, int> fileCount = new Dictionary<string, int>();

            string path = savepath;
                string type = "";
                if (!string.IsNullOrEmpty(_Configuration.GetSection("UnitTest")?.Value))
                    type = "image/jpeg";
                else
                    type = file.ContentType;
                string fileName = file.FileName;
                using (var steam = file.OpenReadStream())
                {
                    if (fileCount.ContainsKey(fileName))
                    {
                        int count = fileCount[fileName];
                        fileCount[fileName] = count + 1;
                        fileName = $"{System.IO.Path.GetFileNameWithoutExtension(file.FileName)} ({count}){System.IO.Path.GetExtension(file.FileName)}";
                    }
                    else
                    {
                        fileCount.Add(fileName, 1);
                    }
                path = await _MinioDomainService.PutObjectAsync(list.rno, fileName, steam, type, area, list.company);
                }
            //保存上传的文件

            CashHead cashHead = await _CashHeadRepository.GetByNo(rno);
            CashFile cashFile = new CashFile();
            cashFile.rno = rno;
            cashFile.seq = 0;
            cashFile.item = 0;
            cashFile.filetype = type;
            cashFile.path = path;
            cashFile.filename = fileName;
            string TOFN = fileName.Substring(fileName.LastIndexOf("\\") + 1);
            cashFile.tofn = TOFN;
            cashFile.status = "F";
            cashFile.ishead = "Y";
            cashFile.company = cashHead.company;
            cashFile.formcode = cashHead.formcode;
            cashFile.cuser = cashHead.cuser;
            cashFile.cdate = System.DateTime.Now;
            await _cashFileRepository.InsertAsync(cashFile);

        }

        /// <summary>
        /// 從指定 URL 下載檔案
        /// </summary>
        /// <param name="fileUrl">檔案的URL路徑</param>
        /// <returns>返回檔案的 byte[] 位元組陣列</returns>
        public async Task<byte[]> DownloadFileAsync(string fileUrl)
        {
            // 檢查 URL 是否有效
            if (string.IsNullOrEmpty(fileUrl))
            {
                throw new ArgumentException("檔案URL不能為空", nameof(fileUrl));
            }

            try
            {
                using (var httpClient = new HttpClient())
                {
                    // 發送 GET 請求下載檔案
                    var fileContent = await httpClient.GetByteArrayAsync(fileUrl);
                    return fileContent; // 返回檔案位元組陣列
                }
            }
            catch (Exception ex)
            {
                // 處理例外狀況
                Console.WriteLine($"下載檔案時發生錯誤: {ex.Message}");
                throw; // 繼續拋出例外
            }
        }

        // TODO: 之所以不用 maileDomainService 會有循環依賴問題導致所以暫時在這新增獨立的發郵件方法，
        // 之後如果有機會重構的話可以考慮把這個方法移到 mailDomainService 裡面
        /// <summary>
        /// 薪資 Way2 異常邮件通知
        /// </summary>
        private async Task CashXwayTwoErrorEmail(string rno, Exception ex)
        {
            Mailtemplate template = null;

            //查询邮件模板，催签模板，
            template = await _mailtemplateRepository.GetTemplate("IT", (int)ERSConsts.MailTemplateType.WayTwoError, ERSConsts.MailTemplateModule.Ap);
            if (template == null) return;

            // 郵件通知內容
            string mailSubject = string.Format(template.subject, rno);
            string mailTemplate = template.mailmsg;
            string mailMsg = string.Format(mailTemplate, ex.Message);

            // 如果沒設定 IT 預設寄信位置
            var replaceEmployees = await _appConfigRepository.GetReplaceMailBySite("IT");
            if (replaceEmployees == null || replaceEmployees.Count == 0)
            {
                _EmailHelper.SendEmail(mailSubject, "ERS_Helpdesk.WHQ.Wistron@wistron.com", "", mailMsg);

            }

            // 依照 Appconfig 設定的 IT 替代寄信人員發送郵件
            var validEmails = replaceEmployees.Where(email => !string.IsNullOrEmpty(email));
            _EmailHelper.SendEmail(mailSubject, string.Join(";", validEmails) ?? "JeffHuang@wits.com", "", mailMsg);

            // mail Log
            MailLog mailLog = new MailLog();
            mailLog.cdate = new DateTime();
            mailLog.company = "IT";
            mailLog.rno = rno;
            mailLog.formcode = ERSConsts.FormCode.CASH_X.ToString();
            mailLog.status = "Y";
            mailLog.mail = mailSubject;
            mailLog.cuser = "IT";
            mailLog.remark = "Way2 ERROR LOG";
            mailLog.mailContent = mailMsg;
            mailLog.emplid = "system";
            mailLog.emailAddress = "IT";
            mailLog.isdeleted = false;
            await _MailLogRepository.InsertAsync(mailLog);
            Console.WriteLine("LogEmail successfully sent!");
        }

        /// <summary>
        /// 檔名依據關鍵詞轉換
        /// </summary>
        private static string ProcessFileName(string fileName, string[] keywords)
        {
            foreach (var keyword in keywords)
            {
                // 使用 StringComparison.OrdinalIgnoreCase 確保忽略大小寫比對
                int index = fileName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);

                while (index != -1) // 如果找到關鍵字
                {
                    // 確保完全匹配，例如避免 "fi" 匹配到 "file"
                    if (IsPartOfLargerWord(fileName, index, keyword))
                    {
                        // 如果是部分的更長單字，跳過此次匹配
                        index = fileName.IndexOf(keyword, index + keyword.Length, StringComparison.OrdinalIgnoreCase);
                        continue;
                    }

                    // 判斷是否為特殊關鍵字
                    string replacementKeyword;
                    if (keyword.Equals("kr", StringComparison.OrdinalIgnoreCase))
                    {
                        replacementKeyword = "KR"; // 特殊處理 KR
                    }
                    else if (keyword.Equals("fi", StringComparison.OrdinalIgnoreCase))
                    {
                        replacementKeyword = "FI"; // 特殊處理 FI
                    }
                    else if (keyword.Equals("krdr", StringComparison.OrdinalIgnoreCase))
                    {
                        replacementKeyword = "KRDR"; // 特殊處理 KRDR
                    }
                    else
                    {
                        // 對普通關鍵字執行首字母大寫 (TitleCase)
                        TextInfo textInfo = CultureInfo.InvariantCulture.TextInfo;
                        replacementKeyword = textInfo.ToTitleCase(keyword.ToLower());
                    }

                    // 拼接新字串：替換掉目標段落
                    fileName = fileName.Substring(0, index) // 關鍵字之前的部分
                              + replacementKeyword          // 替換成處理後的關鍵字
                              + fileName.Substring(index + keyword.Length); // 關鍵字之後的部分

                    // 繼續查找下一個相同關鍵字
                    index = fileName.IndexOf(keyword, index + replacementKeyword.Length, StringComparison.OrdinalIgnoreCase);
                }
            }

            return fileName;
        }

        // 確認關鍵字是否作為更長單字的一部分
        private static bool IsPartOfLargerWord(string fileName, int index, string keyword)
        {
            // 確認關鍵字前的字元是否為字母（範圍 'a' - 'z' 或 'A' - 'Z'）
            bool isPrecededByLetter = index > 0 && Char.IsLetter(fileName[index - 1]);

            // 確認關鍵字後的字元是否為字母（範圍 'a' - 'z' 或 'A' - 'Z'）
            bool isFollowedByLetter = index + keyword.Length < fileName.Length && Char.IsLetter(fileName[index + keyword.Length]);

            // 如果關鍵字前或後有字母，則為更長單字的一部分
            return isPrecededByLetter || isFollowedByLetter;
        }

        /// <summary> 抓取資料夾設定 </summary>
        private async Task<FolderPathDto> GetFolderConfiguration(string company)
        {
            // 從資料庫查詢 mappings 的資料
            try
            {
                var folderData = await _cashCarryfolderRepository.QueryByCompany(company);
                var folder = await _appConfigRepository.GetValue("WayTwo_Server");
                var ADaccount = await _appConfigRepository.GetValue("WHQ1819");

                // 根據資料庫的結果生成 mappings 字典
                var mappings = folderData.ToDictionary(
                    item => item.FileName,
                    item => item.Folder
                );

                // 返回 FolderPathDto 設定
                return new FolderPathDto
                {
                    ADaccount = ADaccount?.key,
                    ADpassword = ADaccount?.value,
                    baseFolder = folder?.value,
                    mappings = mappings
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching folder configuration: {ex.Message}");
                return null;
            }
        }
    }
}
