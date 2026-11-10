using ERS.DTO;
using ERS.DTO.ArApprovalFlow;
using ERS.DTO.ArPayment;
using ERS.DTO.BDCompanyCategory;
using ERS.DTO.Fubon;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Minio.DataModel;
using Newtonsoft.Json;
using ERS.Pdf;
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
using NPOI.OpenXmlFormats.Dml;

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
        private readonly IBDCompanyCategoryRepository _companyCategoryRepository;
        private readonly IAuthDomainService _authDomainService;
        private readonly IArApprovalFlowRepository _approvalFlowRepository;
        private readonly IRepository<ArSysSdCustomer, Guid> _customerRepository;
        private readonly IRepository<ArSysCharity, Guid> _charityRepository;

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
            IHttpContextAccessor httpContextAccessor,
            IRepository<ArSysSdCustomer, Guid> customerRepository,
            IBDCompanyCategoryRepository companyCategoryRepository,
            IAuthDomainService authDomainService,
            IArApprovalFlowRepository approvalFlowRepository,
            IRepository<ArSysCharity, Guid> charityRepository)
        {
            _charityRepository = charityRepository;
            _customerRepository = customerRepository;
            _companyCategoryRepository = companyCategoryRepository;
            _authDomainService = authDomainService;
            _approvalFlowRepository = approvalFlowRepository;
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
                var companyResult = await _companyCategoryService.GetArCategoryListByUserIdForm(userId);
                if (companyResult.status != 1)
                    return ResultHelper.Error(result, companyResult.message);

                // 紀錄最後回傳 company
                var companyList = companyResult.data ?? new List<BDCompanyCategoryParamDto>();

                // 過濾出 CompanyCategory 去查詢 ArSysPaymentItem 
                var companies = (companyResult.data ?? new List<BDCompanyCategoryParamDto>())
                    .Select(x => x.CompanyCategory)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();

                // TW 銀行代碼／名稱：與簽核產號、QR 彈窗同一組設定
                result.data.fubon_bank_code = _fubonDomainService.BankCode;
                result.data.fubon_bank_name = _fubonDomainService.BankName;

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

                // 繳款識別代碼 多語言
                var types = await _typeRepository.GetActiveByCodesAsync(paymentTypeCodes);
                var paymentOptions = new List<ArPaymentOptionDto>();

                foreach (var item in items)
                {
                    var type = types.FirstOrDefault(x => x.payment_type_code == item.payment_type_code);
                    string area = await _minioDomainService.GetMinioArea(item.cuser, item.company);

                    var dto = new ArPaymentOptionDto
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
                        costCenter = item.cost_center,
                        sop_path_url = string.Empty,
                        tax_gl_account = item.tax_gl_account,
                        tax_rate = item.tax_rate,
                        comments = item.comments,
                    };

                    if (!string.IsNullOrEmpty(item.sop_path))
                    {
                        dto.sop_path_url = await _minioRepository.PresignedGetObjectAsync(item.sop_path, area);
                    }

                    paymentOptions.Add(dto);
                }

                // 繳款資料
                result.data.paymentOptions = paymentOptions;

                // 公司別
                result.data.companies = companyList;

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
        public Task<byte[]> PreviewReceipt(ArPaymentPriviewDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.company))
                throw new ArgumentException("Receipt preview requires a company.");

            var receiptNo = string.IsNullOrWhiteSpace(request.rno)
                ? "PREVIEW"
                : $"{request.rno}-{request.detailCount}";

            var applyDate = request.cdate.HasValue
                ? request.cdate.Value.ToString("yyyy-MM-dd")
                : DateTime.Now.ToString("yyyy-MM-dd");

            var applicantName = request.applicant_name ?? string.Empty;
            var paymentMatter = request.payment_subject ?? string.Empty;

            decimal amount = (decimal)request.amount;

            // 調用統一的 PDF 生成方法
            var pdfBytes = GenerateReceiptPdf(
                request.company,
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
        public async Task<Result<ArPaymentSlipDto>> GetByRno(string rno, string userId)
        {
            var result = new Result<ArPaymentSlipDto> { data = new ArPaymentSlipDto() };
            try
            {
                if (string.IsNullOrWhiteSpace(rno)) return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);

                if (!await CanViewAsync(rno.Trim(), userId))
                {
                    return ResultHelper.Error(result, L["ArPaymentSlip-NoViewPermission"]);
                }

                return ResultHelper.Success(await BuildResponse(rno));
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 檢視權限：繳款管理角色、申請人本人或任一輪簽核流程上的人員；查無單據時交由後續回應處理
        /// </summary>
        private async Task<bool> CanViewAsync(string rno, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            ArPaymentHead head = await _headRepository.GetByRnoAsync(rno);
            if (head == null)
            {
                return true;
            }

            if (string.Equals(head.cuser?.Trim(), userId.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (await _authDomainService.IsArManageRole(userId))
            {
                return true;
            }

            List<ArApprovalFlow> flows = await _approvalFlowRepository.GetByRno(rno);
            return flows.Any(f =>
                StringHelper.ContainsId(f.aassignedemplid, userId)
                || StringHelper.ContainsId(f.approveremplid, userId));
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

                string customerError = await ValidateCustomerCode(request.head);
                if (!string.IsNullOrEmpty(customerError)) return ResultHelper.Error(result, customerError);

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
                List<ArPaymentFile> receiptFile = new List<ArPaymentFile>();

                // 捐贈發票為 Y 時列印發票一律 N
                if (string.Equals(arpaymentHead.donate_invoice, "Y", StringComparison.OrdinalIgnoreCase))
                {
                    arpaymentHead.print_invoice = "N";
                }

                // 判斷是否為新單據
                if (isNew)
                {
                    newrno = await _autoNoRepository.CreateArRno();
                    arpaymentHead.rno = newrno;
                }
                else
                {
                    newrno = arpaymentHead.rno;
                }

                // 設定 Head
                arpaymentHead.formcode = ERSConsts.FormCode.AR_1.ToString();
                arpaymentHead.status = submit ? 
                    ERSConsts.FormStatus.PendingApproval.ToValue() : 
                    ERSConsts.FormStatus.Temporary.ToValue();
                arpaymentHead.cdate = now;
                arpaymentHead.cuser = userId;

                var bDCompanyCategory = await _companyCategoryRepository.QueryCompany(arpaymentHead.company);

                // 紀錄 detail 行數
                int index = 1;

                // 設定 Detail
                foreach (var det in arpaymentDetail)
                {
                    // 開立單據所需要檔案路徑
                    string filePath = string.Empty;

                    // 稅額 後端統一計算
                    decimal taxRate = bDCompanyCategory?.IncomeTaxRate ?? 0m;

                    var taxAmount = taxRate > 0
                        ? det.amount * taxRate / (1 + taxRate)
                        : 0m;

                    det.tax_amount =
                        bDCompanyCategory.Area == ERSConsts.InvoiceArea.TW.ToString()
                            ? Math.Round((decimal)taxAmount, 0, MidpointRounding.AwayFromZero)
                            : Math.Round((decimal)taxAmount, 2, MidpointRounding.AwayFromZero);

                    det.rno = newrno;
                    det.cdate = now;
                    det.cuser = userId;
                    det.check_status = ArPaymentCheckStatusHelper.MapDetailFromHead(arpaymentHead.check_status);

                    // 開立收據
                    if (det.issue_receipt == "Y" && submit)
                    {
                        try
                        {
                            // 生成收據PDF
                            var receiptPdfBytes = GenerateReceiptPdf(
                                arpaymentHead.company,
                                 $"{arpaymentHead.rno}-{index}",
                                arpaymentHead.cdate.Value.ToString("yyyy-MM-dd"),
                                arpaymentHead.applicant_name,
                                arpaymentHead.payment_subject,
                                (decimal)det.amount);

                            var receiptPath = await SaveReceiptPdfAsync(receiptPdfBytes, "receipt.pdf", arpaymentHead.rno, arpaymentHead.company, userId);

                            // 記錄收據
                            var receipt = new ArPaymentFile
                            {
                                rno = newrno,
                                seq = 1,
                                item = index,
                                category = "receipt",
                                filetype = "pdf",
                                path = receiptPath,
                                filename = "receipt.pdf",
                                tofn = "receipt.pdf",
                                status = "A",
                                ishead = "N",
                                cuser = userId,
                                cdate = now,
                                company = arpaymentHead.company
                            };

                            receiptFile.Add(receipt);
                        }
                        catch (Exception ex)
                        {
                            // 記錄錯誤但不中斷流程
                            System.Diagnostics.Debug.WriteLine($"Failed to generate receipt for detail: {ex.Message}");
                        }
                    }

                    index++;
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

                // 送單 (跑簽核流程)
                if (submit)
                {
                    Result<List<ArApprovalFlowDto>> stage1Result =
                        await _paymentApprovalDomainService.GenerateStage1(arpaymentHead, userId);
                    // Stage1 失敗時不回成功，避免前端以為已進簽核
                    if (stage1Result.status != 1)
                    {
                        // 簽核失敗
                        result.data = arpaymentHead.rno;
                        return ResultHelper.Error(result, stage1Result.message);
                    }

                    // Paid：送出時將 rno 回寫對帳單，stmt_id 由前端選已繳款單據帶入
                    if (IsPaidCheckStatus(arpaymentHead.check_status, arpaymentHead.payment_method))
                    {
                        foreach (ArPaymentDetail detail in arpaymentDetail)
                        {
                            if (!detail.stmt_id.HasValue || detail.stmt_id.Value == Guid.Empty)
                            {
                                continue;
                            }

                            Result<string> bindResult = await _bankStmtDomainService.BindPaymentSlipRnoAsync( detail.stmt_id.Value, newrno);
                            if (bindResult.status != 1)
                            {
                                return ResultHelper.Error(result, bindResult.message);
                            }
                        }
                    }

                    // 收據儲存到 Cash_File
                    if (receiptFile != null && receiptFile.Count > 0)
                    {
                        await _fileRepository.InsertManyAsync(receiptFile);
                    }
                }

                // 不是新的資料須刪除先前舊有資料
                if (!isNew)
                {
                    await DeleteExistingData(arpaymentHead.rno);
                }

                // 新單直接送出時 Stage1 已以同一實體落庫 head，再 Insert 會主鍵重複
                bool headSavedByStage1 = isNew && submit;
                if (!headSavedByStage1)
                {
                    await _headRepository.InsertAsync(arpaymentHead);
                }

                // 最後在新增資料
                await _detailRepository.InsertManyAsync(arpaymentDetail);
                await _fileRepository.InsertManyAsync(arpaymentFile, true);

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
        /// 繳款類別 (全部)
        /// </summary>
        public async Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes()
        {
            Result<List<ArPaymentPendingOptionDto>> result = new Result<List<ArPaymentPendingOptionDto>>();
            try
            {
                List<ArSysPaymentType> types = (await _typeRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(x => !x.isdeleted)
                    .OrderBy(x => x.payment_type_code)
                    .ToList();

                List<ArPaymentPendingOptionDto> options = types.Select(t => new ArPaymentPendingOptionDto
                {
                    code = t.payment_type_code,
                    name = ResolveTypeName(t)
                }).ToList();
                return ResultHelper.Success(options, "Success", options.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 更改單據繳款狀態為已繳款
        /// </summary>
        /// <param name="rno"></param>
        /// <returns></returns>
        public async Task<Result<string>> uploadStatus(string rno , string userid)
        {
            Result<string> result = new Result<string>();

            if (string.IsNullOrWhiteSpace(rno))
            {
                return ResultHelper.Error(result);
            }

            try
            {
                var paymenthead = await _headRepository.GetByRnoAsync(rno);
                var paymentdetail = await _detailRepository.GetByRnoAsync(rno);

                // 更改 head 跟 detail 繳款狀態
                if (paymenthead != null && paymentdetail != null && paymentdetail.Count() > 0)
                {
                    DateTime Now = DateTime.Now;
                    paymenthead.check_status = ERSConsts.ArPaymentCheckStatus.Paid.ToValue();
                    paymenthead.mdate = Now;
                    paymenthead.muser = userid;
                    await _headRepository.UpdateAsync(paymenthead);

                    paymentdetail.ForEach(x =>
                    {
                        x.check_status = ERSConsts.ArPaymentCheckStatus.Even.ToValue();
                        x.mdate = Now;
                        x.muser = userid;
                    });
                    await _detailRepository.UpdateManyAsync(paymentdetail,true);
                }

                return ResultHelper.Success(result.data);
            }
            catch {
                return ResultHelper.SystemError(result);
            };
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
        /// head.check_status=Paid 時才回寫對帳單 rno， 繳款方式現金排除
        /// </summary>
        private static bool IsPaidCheckStatus(string checkStatus, string paymentMethod)
        {
            return string.Equals(checkStatus, ERSConsts.ArPaymentCheckStatus.Paid.ToValue(),StringComparison.OrdinalIgnoreCase) && 
                paymentMethod != ERSConsts.ArPaymentMethod.CASH.ToString();
        }

        /// <summary>
        /// 客戶代碼檢核：Employee 且由繳款事項帶入者不檢核，其餘須存在於該公司 company_sap 的 ar_sys_sd_customer 且未凍結
        /// </summary>
        private async Task<string> ValidateCustomerCode(ArPaymentHeadDto head)
        {
            if (string.IsNullOrWhiteSpace(head.customer_code))
            {
                return null;
            }

            string code = head.customer_code.Trim().ToUpper();
            if (string.Equals(head.category, ERSConsts.ArCustomer.CategoryEmployee, StringComparison.OrdinalIgnoreCase))
            {
                string itemCustomerCode = (await _itemRepository.WithDetailsAsync())
                    .Where(w => w.isdeleted == false
                        && w.company == head.company
                        && w.payment_type_code == head.payment_type
                        && w.payment_subject == head.payment_subject)
                    .Select(w => w.customer_code)
                    .FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(itemCustomerCode) && itemCustomerCode.Trim().ToUpper() == code)
                {
                    return null;
                }
            }

            string companySap = (await _companyCategoryRepository.QueryCompanySap(head.company?.Trim()))?.Trim();
            if (string.IsNullOrEmpty(companySap))
            {
                return L["ArSysPaymentItem-CustomerCodeNotFound"];
            }

            List<ArSysSdCustomer> matched = (await _customerRepository.WithDetailsAsync())
                .Where(w => w.isdeleted == false
                    && w.customer_code != null
                    && w.customer_code.ToUpper() == code
                    && w.company_code == companySap)
                .ToList();
            if (matched.Count == 0)
            {
                return L["ArSysPaymentItem-CustomerCodeNotFound"];
            }

            bool hasActive = matched.Any(w => !IsCustomerBlocked(w.is_block));
            if (!hasActive)
            {
                return L["ArSysPaymentItem-CustomerCodeBlocked"];
            }

            return null;
        }

        /// <summary>
        /// 客戶凍結註記是否為 X
        /// </summary>
        private static bool IsCustomerBlocked(string isBlock)
        {
            if (string.IsNullOrWhiteSpace(isBlock))
            {
                return false;
            }

            return string.Equals(isBlock.Trim(), ERSConsts.ArCustomer.BlockedFlag, StringComparison.OrdinalIgnoreCase);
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

                await _headRepository.DeleteAsync(oldhead);
                if (oldDetail != null && oldDetail.Any())
                    await _detailRepository.DeleteManyAsync(oldDetail);
                if (oldFile != null && oldFile.Any())
                    await _fileRepository.DeleteManyAsync(oldFile);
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
            data.head.area = area;
            // 繳款事項查詢
            var paymentOptions = new ArPaymentOptionDto();
            var module = await _itemRepository.GetModuleByCompanyAndSubjectAsync(data.head.company, data.head.payment_subject);
            paymentOptions.module = module?.payment_subject_module ?? string.Empty;
            paymentOptions.tax_gl_account = module?.tax_gl_account ?? string.Empty;
            paymentOptions.tax_rate = module?.tax_rate ?? 0;

            data.option = paymentOptions;

            // 愛心碼說明：沒有愛心碼（未捐贈）時不查詢
            if (!string.IsNullOrWhiteSpace(data.head.charity_id))
            {
                var charity = await _charityRepository.FirstOrDefaultAsync(x => x.status == "A" && x.charity_id == data.head.charity_id);
                data.head.charity_name = $"{data.head.charity_id} : ({charity?.descr ?? string.Empty})";
            }
            else
            {
                data.head.charity_name = string.Empty;
            }

            if (data.files.Count > 0)
            {
                // 抓取完整的 Minio 路徑檔案
                foreach (var fd in data.files)
                {
                    fd.url = !String.IsNullOrEmpty(fd.path) ? 
                        await _minioRepository.PresignedGetObjectAsync(fd.path, area) : "";
                }
            }

            await FillNonTwBankNamesForView(data);

            // 對帳單實際繳款金額（Even／舊 Paid：現金用應繳、其餘走對帳單；溢／短／舊 IncorrectAmount 走富邦）
            foreach (ArPaymentDetailDto detail in data.details)
            {
                detail.check_status = ArPaymentCheckStatusHelper.NormalizeDetailStatus(detail.check_status);

                if (ArPaymentCheckStatusHelper.UseFubonActualAmount(detail.check_status))
                {
                    List<string> bankList = (detail.bank_account ?? string.Empty)
                        .Split(';', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .Where(x => x.Length > 0)
                        .ToList();
                    var amount = await _bankStmtDomainService.GetFubonAmount(bankList);
                    detail.actual_amount = amount.ToString();
                }
                else if (ArPaymentCheckStatusHelper.IsDetailEven(detail.check_status))
                {
                    if (head.payment_method == ERSConsts.ArPaymentMethod.CASH.ToString())
                    {
                        detail.actual_amount = detail.amount?.ToString() ?? "0";
                    }
                    else
                    {
                        var actualAmount = await _bankStmtDomainService.GetActialAmount(detail);
                        detail.actual_amount = actualAmount.status == 1
                            ? actualAmount.data
                            : "0";
                    }
                }
                else
                {
                    detail.actual_amount = "0";
                }
            }

            return data;
        }

        /// <summary>
        /// 非 TW：有承辦關需承辦已同意；無承辦關則任一關已同意後，依對帳單補銀行名稱／收款帳號供畫面顯示
        /// </summary>
        private async Task FillNonTwBankNamesForView(ArPaymentSlipDto data)
        {
            if (data?.head == null || data.details == null || string.IsNullOrWhiteSpace(data.head.rno))
            {
                return;
            }

            string area = await _companyCategoryRepository.QueryAreaByCompany(data.head.company) ?? string.Empty;
            if (string.Equals(area, ERSConsts.InvoiceArea.TW.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            List<ArApprovalFlow> flows = await _approvalFlowRepository.GetByRno(data.head.rno);
            string personInCharge = ERSConsts.FinanceSignType.PersonInCharge.ToValue();
            string approved = ERSConsts.FormStatus.Approved.ToValue();
            bool hasPicStep = flows.Any(flow =>
                string.Equals(flow.stepname, personInCharge, StringComparison.Ordinal));
            if (hasPicStep)
            {
                bool handlerApproved = flows.Any(flow =>
                    string.Equals(flow.stepname, personInCharge, StringComparison.Ordinal)
                    && string.Equals(flow.status, approved, StringComparison.OrdinalIgnoreCase));
                if (!handlerApproved)
                {
                    return;
                }
            }
            else
            {
                // CN 等常無承辦關：Stage1 任一關同意後即可顯示
                bool anyApproved = flows.Any(flow =>
                    string.Equals(flow.status, approved, StringComparison.OrdinalIgnoreCase));
                if (!anyApproved)
                {
                    return;
                }
            }

            foreach (ArPaymentDetailDto detail in data.details)
            {
                if (detail.stmt_id is not Guid stmtId || stmtId == Guid.Empty)
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(detail.bank_name))
                {
                    detail.bank_name = await _bankStmtDomainService.ResolveMatchedBankName(stmtId);
                }

                if (string.IsNullOrWhiteSpace(detail.bank_account))
                {
                    detail.bank_account = await _bankStmtDomainService.ResolveMatchedBankAccount(stmtId);
                }
            }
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

            PdfFontResolver.EnsureRegistered();

            byte[] pdfBytes;

            using (var templateStream = File.OpenRead(templatePath))
            using (var document = PdfReader.Open(templateStream, PdfDocumentOpenMode.Modify))
            using (var graphics = XGraphics.FromPdfPage(document.Pages[0]))
            {
                var font = new XFont(PdfFontResolver.CjkFamily, 8, XFontStyle.Regular);
                var boldFont = new XFont(PdfFontResolver.CjkFamily, 8, XFontStyle.Bold);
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
        /// 解析繳款類別顯示名稱（優先繁中）
        /// </summary>
        private static string ResolveTypeName(ArSysPaymentType type)
        {
            if (type == null)
            {
                return "";
            }

            if (!string.IsNullOrWhiteSpace(type.payment_type_name_zhtw))
            {
                return type.payment_type_name_zhtw;
            }

            if (!string.IsNullOrWhiteSpace(type.payment_type_name_en))
            {
                return type.payment_type_name_en;
            }

            return type.payment_type_name_zhcn ?? type.payment_type_code;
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
