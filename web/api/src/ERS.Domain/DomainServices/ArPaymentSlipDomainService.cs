using ERS.DTO;
using ERS.DTO.ArApprovalFlow;
using ERS.DTO.ArPayment;
using ERS.DTO.BDCompanyCategory;
using ERS.DTO.Fubon;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Minio.DataModel;
using Newtonsoft.Json;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf.IO;
using PDFtoImage;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class ArPaymentSlipDomainService : CommonDomainService, IArPaymentSlipDomainService
    {
        private readonly IArPaymentHeadRepository _headRepository;
        private readonly IArPaymentDetailRepository _detailRepository;
        private readonly IArPaymentFileRepository _fileRepository;
        private readonly IArSysPaymentMethodRepository _methodRepository;
        private readonly IArSysPaymentTypeRepository _typeRepository;
        private readonly IArSysPaymentItemRepository _itemRepository;
        private readonly IBDCompanyCategoryDomainService _companyCategoryService;
        private readonly IMinioDomainService _minioDomainService;
        private readonly IMinioRepository _minioRepository;
        private readonly IConfiguration _configuration;
        private readonly IAutoNoRepository _autoNoRepository;
        private readonly IObjectMapper _objectMapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IArPaymentApprovalDomainService _paymentApprovalDomainService;
        private readonly IArPaymentProjectRepository _arPaymentProjectRepository;
        private readonly IArBankStmtDomainService _bankStmtDomainService;
        private readonly IFubonDomainService _fubonDomainService;

        public ArPaymentSlipDomainService(
            IArPaymentHeadRepository headRepository,
            IArPaymentDetailRepository detailRepository,
            IArPaymentFileRepository fileRepository,
            IArSysPaymentMethodRepository methodRepository,
            IArSysPaymentTypeRepository typeRepository,
            IArSysPaymentItemRepository itemRepository,
            IBDCompanyCategoryDomainService companyCategoryService,
            IMinioDomainService minioDomainService,
            IMinioRepository minioRepository,
            IConfiguration configuration,
            IAutoNoRepository autoNoRepository,
            IObjectMapper objectMapper,
            IArPaymentApprovalDomainService paymentApprovalDomainService,
            IArPaymentProjectRepository arPaymentProjectRepository,
            IArBankStmtDomainService bankStmtDomainService,
            IFubonDomainService fubonDomainService,
            IHttpContextAccessor httpContextAccessor)
        {
            _headRepository = headRepository;
            _detailRepository = detailRepository;
            _fileRepository = fileRepository;
            _methodRepository = methodRepository;
            _typeRepository = typeRepository;
            _itemRepository = itemRepository;
            _companyCategoryService = companyCategoryService;
            _minioDomainService = minioDomainService;
            _minioRepository = minioRepository;
            _configuration = configuration;
            _autoNoRepository = autoNoRepository;
            _objectMapper = objectMapper;
            _paymentApprovalDomainService = paymentApprovalDomainService;
            _bankStmtDomainService = bankStmtDomainService;
            _fubonDomainService = fubonDomainService;
            _httpContextAccessor = httpContextAccessor;
            _arPaymentProjectRepository = arPaymentProjectRepository;
        }

        public async Task<Result<ArPaymentSlipOptionsDto>> GetOptions(string userId)
        {
            var result = new Result<ArPaymentSlipOptionsDto> { data = new ArPaymentSlipOptionsDto() };
            try
            {
                // 確認是否有 userId
                if (string.IsNullOrWhiteSpace(userId))
                    return ResultHelper.Error(result, "User ID is required.");

                // 確認是否有隸屬 company ，同請款公司別清單
                var companyResult = await _companyCategoryService.GetCategoryListByUserId(userId);
                if (companyResult.status != 1)
                    return ResultHelper.Error(result, companyResult.message);

                // 紀錄最後回傳 company
                var companyList = companyResult.data ?? new List<BDCompanyCategoryParamDto>();

                // 只需要 company 作為前端 list
                var companies = (companyResult.data ?? new List<BDCompanyCategoryParamDto>())
                    .Select(x => x.CompanyCategory)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();

                // 如果獲取不到 company 直接 return
                if (companies.Count == 0)
                    return ResultHelper.Success(result.data);

                // 依據 company 查詢 繳款識別代碼
                var items = await _itemRepository.GetEnabledByCompaniesAsync(companies);

                // 過濾出 payment_type_code 用來查找多語言
                var paymentTypeCodes = items
                    .Select(x => x.payment_type_code)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToList();

                // 過濾出 company 比較 companies
                var itemCompanies = items
                    .Select(x => x.company)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToHashSet();

                // 繳款識別代碼 多語言
                var types = await _typeRepository.GetActiveByCodesAsync(paymentTypeCodes);
                result.data.paymentOptions = items.Select(item =>
                {
                    var type = types.FirstOrDefault(x => x.payment_type_code == item.payment_type_code);
                    return new ArPaymentOptionDto
                    {
                        code = item.payment_subject,
                        name = item.payment_subject,
                        company = item.company,
                        paymentTypeCode = item.payment_type_code,
                        paymentTypeNameZhcn = type?.payment_type_name_zhcn,
                        paymentTypeNameZhtw = type?.payment_type_name_zhtw,
                        paymentTypeNameEn = type?.payment_type_name_en,
                        paymentTypeNameEs = type?.payment_type_name_es,
                        module = item.payment_subject_module,
                        customerCode = item.customer_code,
                        costCenter = item.cost_center
                    };
                }).ToList();

                result.data.companies = companyList
                    .Where(x => itemCompanies.Contains(x.CompanyCategory))
                    .ToList();

                return ResultHelper.Success(result.data);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 繳款方式
        /// </summary>
        /// <param name="company"></param>
        /// <returns></returns>
        public async Task<Result<List<ArPaymentOptionDto>>> GetPaymentMethods(string company)
        {
            var result = new Result<List<ArPaymentOptionDto>> { data = new List<ArPaymentOptionDto>() };
            try
            {
                if (string.IsNullOrWhiteSpace(company))
                    return ResultHelper.Error(result, "User company are required.");

                var methods = await _methodRepository.GetActiveByCompanyAsync(company);
                result.data = methods.Select(method => new ArPaymentOptionDto
                {
                    code = method.method_code,
                    name = method.method_name
                }).ToList();
                return ResultHelper.Success(result.data);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 圖片預覽
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public Task<byte[]> PreviewReceipt(ArPaymentSlipDto request)
        {
            if (request?.head == null || string.IsNullOrWhiteSpace(request.head.company))
                throw new ArgumentException("Receipt preview requires a company.");

            var receiptNo = string.IsNullOrWhiteSpace(request.head.rno)
                ? "PREVIEW"
                : request.head.rno;

            var applyDate = request.head.cdate.HasValue
                ? request.head.cdate.Value.ToString("yyyy-MM-dd")
                : DateTime.Now.ToString("yyyy-MM-dd");

            var applicantName = request.head.applicant_name ?? string.Empty;
            var paymentMatter = request.head.payment_subject ?? string.Empty;

            decimal amount = request.details?.Sum(x => x.amount ?? 0m) ?? 0m;

            // 調用統一的 PDF 生成方法
            var pdfBytes = GenerateReceiptPdf(
                request.head.company,
                receiptNo,
                applyDate,
                applicantName,
                paymentMatter,
                amount);

            // 轉換 PDF 為 PNG 返回預覽
            using var image = Conversion.ToImage(pdfBytes);

            using var imageData = image.Encode(
                SkiaSharp.SKEncodedImageFormat.Png,
                100);

            return Task.FromResult(imageData.ToArray());
        }
        public async Task<Result<ArPaymentSlipDto>> GetByRno(string rno)
        {
            var result = new Result<ArPaymentSlipDto> { data = new ArPaymentSlipDto() };
            try
            {
                if (string.IsNullOrWhiteSpace(rno)) return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);

                return ResultHelper.Success(await BuildResponse(rno));
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public Task<Result<string>> Save(ArPaymentSlipDto request, string userId) => Persist(request, userId, false);
        public Task<Result<string>> Submit(ArPaymentSlipDto request, string userId) => Persist(request, userId, true);

        /// <summary>
        /// 繳款單暫存／送出主流程；先落庫再 Stage1，避免 rno 為空導致簽核失敗
        /// </summary>
        private async Task<Result<string>> Persist(ArPaymentSlipDto request, string userId, bool submit)
        {
            var result = new Result<string> { data = string.Empty };
            try
            {
                // 處理 FormData 中的 JSON 字符串反序列化
                // 當前端通過 FormData 發送時，details 和 files 需要手動反序列化
                await DeserializeFormDataAsync(request);

                // 判斷是否有基本資料
                if (request?.head == null) return ResultHelper.Error(result, L["NoData"]);
                if (request.details == null || request.details.Count == 0) return ResultHelper.Error(result, L["NoData"]);
                if (string.IsNullOrWhiteSpace(request.head.company)) return ResultHelper.Error(result, L["CompanyEmpty"]);

                var now = DateTime.Now;
                var newrno = string.Empty;
                var isNew = string.IsNullOrWhiteSpace(request.head.rno);

                if (!isNew)
                {
                    var existingHead = await _headRepository.GetByRnoAsync(request.head.rno.Trim());
                    if (existingHead == null)
                    {
                        return ResultHelper.Error(result, L["ArPaymentSlip-NotFound"]);
                    }

                    // 規格：僅 temporary／returned 可再編輯，避免簽核中單被覆寫
                    if (!IsEditableStatus(existingHead.status))
                    {
                        return ResultHelper.Error(result, L["ArPaymentSlip-NotEditable"]);
                    }
                }

                // request map 
                ArPaymentHead arpaymentHead = _objectMapper.Map<ArPaymentHeadDto, ArPaymentHead>(request.head);
                List<ArPaymentDetail> arpaymentDetail = _objectMapper.Map<List<ArPaymentDetailDto>, List<ArPaymentDetail>>(request.details);
                List<ArPaymentFile> arpaymentFile = _objectMapper.Map<List<ArPaymentFileDto>, List<ArPaymentFile>>(request.files ?? new List<ArPaymentFileDto>());

                // 判斷是否為新單據
                if (isNew)
                {
                    newrno = await _autoNoRepository.CreateArRno();
                    arpaymentHead.rno = newrno;
                }
                else
                {
                    newrno = arpaymentHead.rno;
                    // 刪除舊資料
                    await DeleteExistingData(arpaymentHead.rno);
                }

                // 設定 Head
                arpaymentHead.formcode = ERSConsts.FormCode.AR_1.ToString();
                arpaymentHead.status = submit ? 
                    ERSConsts.FormStatus.PendingApproval.ToValue() : 
                    ERSConsts.FormStatus.Temporary.ToValue();
                arpaymentHead.cdate = now;
                arpaymentHead.cuser = userId;

                // 設定 Detail
                foreach (var det in arpaymentDetail)
                {
                    det.rno = newrno;
                    det.cdate = now;
                    det.cuser = userId;

                    // 開立收據
                    if (det.issue_receipt == "Y")
                    {
                        try
                        {
                            // 生成收據PDF
                            var receiptPdfBytes = GenerateReceiptPdf(
                                arpaymentHead.company,
                                arpaymentHead.rno,
                                arpaymentHead.cdate.Value.ToString("yyyy-MM-dd"),
                                arpaymentHead.applicant_name,
                                arpaymentHead.payment_subject,
                                (decimal)det.amount);

                            await SaveReceiptPdfAsync(receiptPdfBytes, "receipt", arpaymentHead.rno, arpaymentHead.company, userId);
                        }
                        catch (Exception ex)
                        {
                            // 記錄錯誤但不中斷流程
                            System.Diagnostics.Debug.WriteLine($"Failed to generate receipt for detail: {ex.Message}");
                        }

                    }
                }

                // 設定並保存 File - 關聯 uploadedFiles[i] 與 files[i]
                for (int i = 0; i < arpaymentFile.Count; i++)
                {
                    var fileRecord = arpaymentFile[i];
                    fileRecord.rno = newrno;
                    fileRecord.cdate = now;
                    fileRecord.cuser = userId;

                    // 如果有對應的二進制文件，保存到 Minio
                    if (i < (request.uploadedFiles?.Length ?? 0) && request.uploadedFiles[i] != null)
                    {
                        fileRecord.path = await SaveFile(request.uploadedFiles[i], newrno, request.head.company, userId);
                    }
                }

                // 清除前端可能帶來的舊ID，確保Insert時不會產生主鍵衝突
                if (arpaymentDetail != null && arpaymentDetail.Count > 0)
                {
                    foreach (var detail in arpaymentDetail)
                    {
                        detail.SetId(Guid.Empty);
                    }
                }

                if (arpaymentFile != null && arpaymentFile.Count > 0)
                {
                    foreach (var file in arpaymentFile)
                    {
                        file.SetId(Guid.Empty);
                    }
                }

                // 先 Insert 再送 Stage1：GenerateStage1 需已存在的 head.rno（初版在 Insert 前呼叫常失敗）
                await _headRepository.InsertAsync(arpaymentHead);
                await _detailRepository.InsertManyAsync(arpaymentDetail);
                await _fileRepository.InsertManyAsync(arpaymentFile, true);

                if (submit)
                {
                    ArPaymentHeadDto headDto = _objectMapper.Map<ArPaymentHead, ArPaymentHeadDto>(arpaymentHead);
                    headDto.rno = newrno;

                    Result<List<ArApprovalFlowDto>> stage1Result =
                        await _paymentApprovalDomainService.GenerateStage1(headDto, userId);
                    // Stage1 失敗時不回成功，避免前端以為已進簽核
                    if (stage1Result.status != 1)
                    {
                        return ResultHelper.Error(result, stage1Result.message);
                    }

                    // Paid：送出時將 rno 回寫對帳單，stmt_id 由前端選已繳款單據帶入
                    if (IsPaidCheckStatus(arpaymentHead.check_status))
                    {
                        foreach (ArPaymentDetail detail in arpaymentDetail)
                        {
                            if (!detail.stmt_id.HasValue || detail.stmt_id.Value == Guid.Empty)
                            {
                                continue;
                            }

                            Result<string> bindResult = await _bankStmtDomainService.BindPaymentSlipRnoAsync(
                                detail.stmt_id.Value,
                                newrno);
                            if (bindResult.status != 1)
                            {
                                return ResultHelper.Error(result, bindResult.message);
                            }
                        }
                    }
                }

                // 成功後直接回傳新的 rno 
                return ResultHelper.Success(result.data, result.message = newrno);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 從 FormData 中反序列化 JSON 字符串為 DTO 對象
        /// 當前端通過 FormData 發送時，details 和 files 作為 JSON 字符串，需要手動反序列化
        /// </summary>
        private async Task DeserializeFormDataAsync(ArPaymentSlipDto request)
        {
            if (request == null) return;

            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.Request == null) return;

            try
            {
                var form = await httpContext.Request.ReadFormAsync();
                // 反序列化 head
                if (form.TryGetValue("head", out var headValue))
                {
                    var headJson = headValue.ToString();
                    if (!string.IsNullOrEmpty(headJson))
                    {
                        try
                        {
                            request.head = JsonConvert.DeserializeObject<ArPaymentHeadDto>(headJson)
                                ?? new ArPaymentHeadDto();
                        }
                        catch { /* 反序列化失敗則使用原有值 */ }
                    }
                }

                // 反序列化 details
                if (form.TryGetValue("details", out var detailsValue))
                {
                    var detailsJson = detailsValue.ToString();
                    if (!string.IsNullOrEmpty(detailsJson))
                    {
                        try
                        {
                            request.details = JsonConvert.DeserializeObject<List<ArPaymentDetailDto>>(detailsJson) 
                                ?? new List<ArPaymentDetailDto>();
                        }
                        catch { /* 反序列化失敗則使用原有值 */ }
                    }
                }

                // 反序列化 files
                if (form.TryGetValue("files", out var filesValue))
                {
                    var filesJson = filesValue.ToString();
                    if (!string.IsNullOrEmpty(filesJson))
                    {
                        try
                        {
                            request.files = JsonConvert.DeserializeObject<List<ArPaymentFileDto>>(filesJson) 
                                ?? new List<ArPaymentFileDto>();
                        }
                        catch { /* 反序列化失敗則使用原有值 */ }
                    }
                }

                // 收集上傳的二進制文件
                var uploadedFiles = form.Files.Where(f => f.Name == "uploadedFiles").ToList();
                if (uploadedFiles.Count > 0)
                {
                    request.uploadedFiles = uploadedFiles.ToArray();
                }
            }
            catch { /* Content-Type 不符合預期，但不影響整體邏輯，因為 ASP.NET Core 已經綁定了模型 */ }
        }

        /// <summary>
        /// 開立頁 QR 預覽；虛擬帳號由簽核產號寫入 detail，此處只顯示不產號
        /// </summary>
        public Task<Result<List<FubonQrPreviewItemDto>>> GetFubonQrPreview(decimal amount, string bank_account)
        {
            Result<List<FubonQrPreviewItemDto>> result = new Result<List<FubonQrPreviewItemDto>>
            {
                data = new List<FubonQrPreviewItemDto>()
            };

            // 簽核前 bank_account 可能為空，前端已隱藏入口
            if (string.IsNullOrWhiteSpace(bank_account))
            {
                return Task.FromResult(ResultHelper.Error(result, "bank_account is required"));
            }

            if (amount <= 0)
            {
                return Task.FromResult(ResultHelper.Error(result, "amount must be greater than zero"));
            }

            IReadOnlyList<FubonVirtualAccountItemDto> items =
                _fubonDomainService.BuildTwqrpItems(amount, bank_account);

            foreach (FubonVirtualAccountItemDto item in items)
            {
                byte[] png = _fubonDomainService.GenerateQrCodePng(item.TwqrpPayload);
                result.data.Add(new FubonQrPreviewItemDto
                {
                    bankAccount = item.BankAccount,
                    twqrpPayload = item.TwqrpPayload,
                    qrPngBase64 = Convert.ToBase64String(png)
                });
            }

            return Task.FromResult(ResultHelper.Success(result.data));
        }

        /// <summary>
        /// 開立頁可編輯狀態守門，對齊 UI／規格 temporary／returned／rejected／canceled
        /// </summary>
        private static bool IsEditableStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return false;
            }

            string temporary = ERSConsts.FormStatus.Temporary.ToValue();
            string returned = ERSConsts.FormStatus.Returned.ToValue();
            string rejected = ERSConsts.FormStatus.Rejected.ToValue();
            string canceled = ERSConsts.FormStatus.Canceled.ToValue();
            return string.Equals(status, temporary, StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, returned, StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, rejected, StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, canceled, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// head.check_status=Paid 時才回寫對帳單 rno
        /// </summary>
        private static bool IsPaidCheckStatus(string checkStatus)
        {
            return string.Equals(
                checkStatus,
                ERSConsts.ArPaymentCheckStatus.Paid.ToValue(),
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 刪除舊的 Head、Detail、File 記錄
        /// </summary>
        private async Task DeleteExistingData(string rno)
        {
            var oldhead = await _headRepository.GetByRnoAsync(rno);
            if (oldhead != null)
            {
                var oldDetail = await _detailRepository.GetByRnoAsync(rno);
                var oldFile = await _fileRepository.GetByRnoAsync(rno);

                await _headRepository.DeleteAsync(oldhead, true);
                if (oldDetail != null && oldDetail.Any())
                    await _detailRepository.DeleteManyAsync(oldDetail, true);
                if (oldFile != null && oldFile.Any())
                    await _fileRepository.DeleteManyAsync(oldFile, true);
            }
        }

        /// <summary>
        /// 保存單個文件到 Minio
        /// </summary>
        /// <param name="file">上傳的文件</param>
        /// <param name="rno">繳款單號</param>
        /// <param name="company">公司別</param>
        /// <param name="userId">使用者 ID（用於取得 Minio Area）</param>
        /// <returns>保存的文件路徑</returns>
        private async Task<string> SaveFile(IFormFile file, string rno, string company, string userId)
        {
            if (file == null || file.Length == 0)
                return string.Empty;

            try
            {
                string area = await _minioDomainService.GetMinioArea(userId);
                string contentType = file.ContentType;
                
                // Unit Test 環境下使用預設 Type
                if (!string.IsNullOrEmpty(_configuration.GetSection("UnitTest")?.Value))
                    contentType = "image/jpeg";

                string fileName = file.FileName;
                
                using (var stream = file.OpenReadStream())
                {
                    // 調用 Minio 保存文件，返回保存路徑
                    var savedPath = await _minioDomainService.PutArObjectAsync(rno, fileName, stream, contentType, area, company, "attachment");
                    return savedPath;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save file {file.FileName} to Minio: {ex.Message}", ex);
            }
        }

        private async Task<ArPaymentSlipDto> BuildResponse(string rno)
        {
            var head = await _headRepository.GetByRnoAsync(rno);

            if (head == null)
            {
                return new ArPaymentSlipDto();
            }

            string area = await _minioDomainService.GetMinioArea(head.cuser, head.company);
            var details = await _detailRepository.GetByRnoAsync(rno);
            var files = await _fileRepository.GetByRnoAsync(rno);
            var projects = await _arPaymentProjectRepository.GetProjectsByRnoAsync(rno);

            ArPaymentSlipDto data = new ArPaymentSlipDto
            {
                head = _objectMapper.Map<ArPaymentHead, ArPaymentHeadDto>(head),
                details = _objectMapper.Map<List<ArPaymentDetail>, List<ArPaymentDetailDto>>(details),
                files = _objectMapper.Map<List<ArPaymentFile>, List<ArPaymentFileDto>>(files),
                projects = _objectMapper.Map<List<ArPaymentProject>, List<ArPaymentProjectDto>>(projects),
            };

            if (data.files.Count > 0)
            {
                // 抓取完整的 Minio 路徑檔案
                foreach (var fd in data.files)
                {
                    fd.url = !String.IsNullOrEmpty(fd.path) ? 
                        await _minioRepository.PresignedGetObjectAsync(fd.path, area) : "";
                }
            }

            return data;
        }

        /// <summary>
        /// 保存收據PDF到Minio
        /// </summary>
        private async Task<string> SaveReceiptPdfAsync(byte[] pdfBytes, string fileName, string rno, string company, string userId)
        {
            if (pdfBytes == null || pdfBytes.Length == 0)
                return string.Empty;

            try
            {
                string area = await _minioDomainService.GetMinioArea(userId);
                const string contentType = "application/pdf";

                using (var stream = new MemoryStream(pdfBytes))
                {
                    // 調用 Minio 保存PDF文件，返回保存路徑
                    var savedPath = await _minioDomainService.PutArObjectAsync(rno, fileName, stream, contentType, area, company, "receipt");
                    return savedPath;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save receipt PDF {fileName} to Minio: {ex.Message}", ex);
            }
        }


        /// <summary>
        /// 金額轉換成大寫
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        private static string ToUpperAmount(decimal amount)
        {
            string[] digit = { "零", "壹", "贰", "叁", "肆", "伍", "陆", "柒", "捌", "玖" };
            string[] unit = { "", "拾", "佰", "仟" };
            string[] section = { "", "万", "亿", "兆" };

            if (amount == 0)
                return "零元整";

            long integerPart = (long)Math.Floor(amount);
            int decimalPart = (int)((amount - integerPart) * 100);

            string result = "";
            int sectionPos = 0;

            while (integerPart > 0)
            {
                int part = (int)(integerPart % 10000);

                if (part != 0)
                {
                    string sectionStr = "";
                    int unitPos = 0;
                    bool zero = true;

                    while (part > 0)
                    {
                        int num = part % 10;

                        if (num == 0)
                        {
                            if (!zero)
                            {
                                sectionStr = digit[0] + sectionStr;
                            }
                            zero = true;
                        }
                        else
                        {
                            sectionStr = digit[num] + unit[unitPos] + sectionStr;
                            zero = false;
                        }

                        unitPos++;
                        part /= 10;
                    }

                    result = sectionStr + section[sectionPos] + result;
                }

                sectionPos++;
                integerPart /= 10000;
            }

            while (result.Contains("零零"))
                result = result.Replace("零零", "零");

            result = result.TrimEnd('零');

            result += "元";

            if (decimalPart == 0)
            {
                result += "整";
            }
            else
            {
                int jiao = decimalPart / 10;
                int fen = decimalPart % 10;

                if (jiao > 0)
                    result += digit[jiao] + "角";

                if (fen > 0)
                    result += digit[fen] + "分";
            }

            return result;
        }

        /// <summary>
        /// 生成收據PDF (返回PDF byte[] - 共用方法)
        /// 被PreviewReceipt和GenerateReceiptPdfBytes調用
        /// </summary>
        private byte[] GenerateReceiptPdf(
            string company,
            string receiptNo,
            string applyDate,
            string applicantName,
            string paymentMatter,
            decimal amount)
        {
            if (string.IsNullOrWhiteSpace(company))
                throw new ArgumentException("Company is required for receipt generation.");

            var isWzs = company.StartsWith("WZS", StringComparison.OrdinalIgnoreCase);
            var templateName = isWzs
                ? "WZS-Electronic-Receipt-Template.pdf"
                : "WTZS-Electronic-Receipt-Template.pdf";

            var layout = GetLayout(isWzs);

            var templatePath = Path.Combine(
                AppContext.BaseDirectory,
                "Files",
                "ReceiptTemplates",
                templateName);

            if (!File.Exists(templatePath))
                throw new FileNotFoundException(
                    "Receipt PDF template was not found.",
                    templatePath);

            byte[] pdfBytes;

            using (var templateStream = File.OpenRead(templatePath))
            using (var document = PdfReader.Open(templateStream, PdfDocumentOpenMode.Modify))
            using (var graphics = XGraphics.FromPdfPage(document.Pages[0]))
            {
                var font = new XFont("Arial", 8, XFontStyle.Regular);
                var boldFont = new XFont("Arial", 8, XFontStyle.Bold);
                var brush = XBrushes.Black;

                // 單據編號
                graphics.DrawString(receiptNo, font, brush, layout.ReceiptNo);
                // 申請日期
                graphics.DrawString(applyDate, font, brush, layout.ApplyDate);
                // 今收到 (name)
                graphics.DrawString(applicantName, font, brush, layout.ApplicantName);
                // 交來 (繳款事由)
                graphics.DrawString(paymentMatter, font, brush, layout.PaymentMatter);
                // 人民幣 (大寫)
                graphics.DrawString(ToUpperAmount(amount), font, brush, layout.UpperAmount);
                // 金額
                graphics.DrawString(amount.ToString("N2"), boldFont, brush, layout.Amount);

                using var output = new MemoryStream();

                document.Save(output, false);

                pdfBytes = output.ToArray();
            }

            return pdfBytes;
        }

        /// <summary>
        /// 根據公司別分別有不同模板，座標也不同
        /// </summary>
        /// <param name="isWzs"></param>
        /// <returns></returns>
        private static ReceiptLayout GetLayout(bool isWzs)
        {
            if (isWzs)
            {
                return new ReceiptLayout
                {
                    ReceiptNo = new XPoint(392, 120),
                    ApplyDate = new XPoint(392, 131),
                    ApplicantName = new XPoint(180, 172),
                    PaymentMatter = new XPoint(180, 195),
                    UpperAmount = new XPoint(205, 218),
                    Amount = new XPoint(365, 218)
                };
            }

            return new ReceiptLayout
            {
                ReceiptNo = new XPoint(470, 142),
                ApplyDate = new XPoint(470, 156),
                ApplicantName = new XPoint(195, 215),
                PaymentMatter = new XPoint(195, 243),
                UpperAmount = new XPoint(220, 270),
                Amount = new XPoint(430, 270)
            };
        }

        /// <summary>
        /// 紀錄座標物件
        /// </summary>
        private class ReceiptLayout
        {
            public XPoint ReceiptNo { get; set; }
            public XPoint ApplyDate { get; set; }
            public XPoint ApplicantName { get; set; }
            public XPoint PaymentMatter { get; set; }
            public XPoint UpperAmount { get; set; }
            public XPoint Amount { get; set; }
        }

    }
}
