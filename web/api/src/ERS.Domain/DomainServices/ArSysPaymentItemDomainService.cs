using ERS.DTO;
using ERS.DTO.ArSysPaymentItem;
using ERS.DTO.ArSysPaymentType;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款事項維護
    /// </summary>
    public class ArSysPaymentItemDomainService : CommonDomainService, IArSysPaymentItemDomainService
    {
        private IRepository<ArSysPaymentItem, Guid> _paymentItemRepository;
        private IRepository<ArSysPaymentType, Guid> _paymentTypeRepository;
        private IArSysAccountRepository _arSysAccountRepository;
        private IDFcostcenterRepository _costcenterRepository;
        private IEmployeeInfoRepository _employeeInfoRepository;
        private IRepository<ArSysSdCustomer, Guid> _vcfCustomerRepository;
        private IRepository<ArSysPaymentApprovalStep, Guid> _paymentApprovalStepRepository;
        private IBDCompanyCategoryRepository _bDCompanyCategoryRepository;
        private IMinioDomainService _minioDomainService;
        private IMinioRepository _minioRepository;
        private IObjectMapper _objectMapper;

        public ArSysPaymentItemDomainService(
            IRepository<ArSysPaymentItem, Guid> paymentItemRepository,
            IRepository<ArSysPaymentType, Guid> paymentTypeRepository,
            IArSysAccountRepository arSysAccountRepository,
            IDFcostcenterRepository costcenterRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IRepository<ArSysSdCustomer, Guid> vcfCustomerRepository,
            IRepository<ArSysPaymentApprovalStep, Guid> paymentApprovalStepRepository,
            IBDCompanyCategoryRepository bDCompanyCategoryRepository,
            IMinioDomainService minioDomainService,
            IMinioRepository minioRepository,
            IObjectMapper objectMapper)
        {
            _paymentItemRepository = paymentItemRepository;
            _paymentTypeRepository = paymentTypeRepository;
            _arSysAccountRepository = arSysAccountRepository;
            _costcenterRepository = costcenterRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _vcfCustomerRepository = vcfCustomerRepository;
            _paymentApprovalStepRepository = paymentApprovalStepRepository;
            _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
            _minioDomainService = minioDomainService;
            _minioRepository = minioRepository;
            _objectMapper = objectMapper;
        }

        /// <summary>
        /// 繳款事項分頁查詢
        /// </summary>
        public async Task<Result<List<ArSysPaymentItemDto>>> QueryPageArSysPaymentItem(
            Request<ArSysPaymentItemDto> request, bool nopage)
        {
            Result<List<ArSysPaymentItemDto>> result = new Result<List<ArSysPaymentItemDto>>();
            try
            {
                // 查詢條件預設
                if (request == null)
                {
                    request = new Request<ArSysPaymentItemDto>();
                }
                if (request.data == null)
                {
                    request.data = new ArSysPaymentItemDto();
                }

                // 軟刪除外，依公司／類別／事項篩選
                IQueryable<ArSysPaymentItem> query = (await _paymentItemRepository.WithDetailsAsync())
                    .Where(w => w.isdeleted == false)
                    .WhereIf(!string.IsNullOrWhiteSpace(request.data.company), w => w.company == request.data.company.Trim())
                    .WhereIf(request.data.companyList != null && request.data.companyList.Count > 0,
                        w => request.data.companyList.Contains(w.company))
                    .WhereIf(!string.IsNullOrWhiteSpace(request.data.payment_type_code),
                        w => w.payment_type_code == request.data.payment_type_code.Trim())
                    .WhereIf(!string.IsNullOrWhiteSpace(request.data.payment_subject),
                        w => w.payment_subject == request.data.payment_subject.Trim());

                List<ArSysPaymentItem> items = query.OrderBy(w => w.company).ThenBy(w => w.payment_type_code)
                    .ThenBy(w => w.payment_subject).ToList();
                List<ArSysPaymentItemDto> mapped = await MapQueryDtos(items);
                // 下載時一次回全部列
                if (nopage)
                {
                    return ResultHelper.Success(mapped, "Success", mapped.Count);
                }

                // 分頁
                int pageIndex = request.pageIndex > 0 ? request.pageIndex : 1;
                int pageSize = request.pageSize > 0 ? request.pageSize : 10;
                List<ArSysPaymentItemDto> paged = mapped
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                return ResultHelper.Success(paged, "Success", mapped.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        public async Task<Result<List<ArSysPaymentTypeDto>>> GetPaymentTypes(string company, string keyword)
        {
            Result<List<ArSysPaymentTypeDto>> result = new Result<List<ArSysPaymentTypeDto>>();
            try
            {
                List<ArSysPaymentTypeDto> dtos = (await _paymentTypeRepository.WithDetailsAsync())
                    .Where(w => w.isdeleted == false)
                    .OrderBy(w => w.payment_type_code)
                    .ToList()
                    .Select(w =>
                    {
                        ArSysPaymentTypeDto dto = _objectMapper.Map<ArSysPaymentType, ArSysPaymentTypeDto>(w);
                        dto.payment_type_name = ResolveTypeName(w.payment_type_code, w);
                        return dto;
                    }).ToList();
                // 繳款類別主檔不依公司別篩選，回傳全部
                dtos = FilterTypeByKeyword(dtos, keyword).ToList();
                return ResultHelper.Success(dtos, "Success", dtos.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 繳款事項下拉
        /// </summary>
        public async Task<Result<List<string>>> GetPaymentSubjects(string company, string paymentTypeCode, string keyword)
        {
            Result<List<string>> result = new Result<List<string>>();
            try
            {
                if (string.IsNullOrWhiteSpace(paymentTypeCode))
                {
                    return ResultHelper.Success(new List<string>(), "Success");
                }

                IQueryable<ArSysPaymentItem> query = (await _paymentItemRepository.WithDetailsAsync())
                    .Where(w => w.isdeleted == false && w.payment_type_code == paymentTypeCode.Trim())
                    .WhereIf(!string.IsNullOrWhiteSpace(company), w => w.company == company.Trim());
                IEnumerable<string> subjects = query
                    .Select(w => w.payment_subject)
                    .Where(w => !string.IsNullOrWhiteSpace(w))
                    .Distinct()
                    .OrderBy(w => w)
                    .ToList();
                // 關鍵字過濾後最多 10 筆
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string kw = keyword.Trim();
                    subjects = subjects.Where(w => w.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0);
                }
                List<string> list = subjects.Take(ERSConsts.ArPaymentItem.LookupTake).ToList();
                return ResultHelper.Success(list, "Success", list.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 成本中心下拉
        /// </summary>
        public async Task<Result<List<ArSysPaymentItemDto>>> GetCostCenters(string company, string keyword)
        {
            Result<List<ArSysPaymentItemDto>> result = new Result<List<ArSysPaymentItemDto>>();
            try
            {
                IQueryable<DFcostcenter> query = await BuildCostCenterQuery(company, keyword, false);
                if (query == null)
                {
                    return ResultHelper.Success(new List<ArSysPaymentItemDto>(), "Success");
                }

                List<string> codes = query
                    .Select(w => w.kostl)
                    .Distinct()
                    .OrderBy(w => w)
                    .Take(ERSConsts.ArPaymentItem.LookupTake)
                    .ToList();
                // 同一 kostl 只留最新版本
                List<DFcostcenter> details = (await _costcenterRepository.WithDetailsAsync())
                    .Where(w => codes.Contains(w.kostl))
                    .ToList();
                List<ArSysPaymentItemDto> rows = codes
                    .Select(code => MapCostCenterDto(PickLatestCostCenter(details, code)))
                    .Where(w => w != null && !string.IsNullOrWhiteSpace(w.cost_center))
                    .ToList();
                return ResultHelper.Success(rows, "Success", rows.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 利潤中心下拉
        /// </summary>
        public async Task<Result<List<ArSysPaymentItemDto>>> GetProfitCenters(string company, string keyword)
        {
            Result<List<ArSysPaymentItemDto>> result = new Result<List<ArSysPaymentItemDto>>();
            try
            {
                IQueryable<DFcostcenter> query = await BuildCostCenterQuery(company, keyword, true);
                if (query == null)
                {
                    return ResultHelper.Success(new List<ArSysPaymentItemDto>(), "Success");
                }

                List<string> codes = query
                    .Select(w => w.prctr.ToUpper())
                    .Distinct()
                    .OrderBy(w => w)
                    .Take(ERSConsts.ArPaymentItem.LookupTake)
                    .ToList();
                // 利潤中心無獨立名稱主檔，只回代碼
                List<ArSysPaymentItemDto> rows = codes.Select(code => new ArSysPaymentItemDto
                {
                    profit_center = code
                }).ToList();
                return ResultHelper.Success(rows, "Success", rows.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 會計科目下拉
        /// </summary>
        public async Task<Result<List<ArSysPaymentItemDto>>> GetAccountCodes(string company, string keyword)
        {
            Result<List<ArSysPaymentItemDto>> result = new Result<List<ArSysPaymentItemDto>>();
            try
            {
                if (string.IsNullOrWhiteSpace(company))
                {
                    return ResultHelper.Success(new List<ArSysPaymentItemDto>(), "Success");
                }

                IQueryable<ArSysAccount> query = (await _arSysAccountRepository.WithDetailsAsync())
                    .Where(w => w.company == company.Trim());
                // 代碼或名稱模糊搜尋
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string kw = keyword.Trim().ToLower();
                    query = query.Where(w =>
                        (w.acctcode != null && w.acctcode.ToLower().Contains(kw))
                        || (w.acctname != null && w.acctname.ToLower().Contains(kw)));
                }

                List<ArSysPaymentItemDto> rows = query
                    .OrderBy(w => w.acctcode)
                    .Take(ERSConsts.ArPaymentItem.LookupTake)
                    .ToList()
                    .Select(w => new ArSysPaymentItemDto
                    {
                        gl_account = w.acctcode,
                        invoice_name = w.acctname
                    })
                    .ToList();
                return ResultHelper.Success(rows, "Success", rows.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 客戶代碼下拉
        /// </summary>
        public async Task<Result<List<ArSysPaymentItemDto>>> GetCustomers(string company, string keyword)
        {
            Result<List<ArSysPaymentItemDto>> result = new Result<List<ArSysPaymentItemDto>>();
            try
            {
                if (string.IsNullOrWhiteSpace(company))
                {
                    return ResultHelper.Success(new List<ArSysPaymentItemDto>(), "Success");
                }

                // 以公司別對應的 company_sap 篩客戶公司代碼
                string companySap = (await _bDCompanyCategoryRepository.QueryCompanySap(company.Trim()))?.Trim();
                if (string.IsNullOrEmpty(companySap))
                {
                    return ResultHelper.Success(new List<ArSysPaymentItemDto>(), "Success");
                }

                IQueryable<ArSysSdCustomer> query = (await _vcfCustomerRepository.WithDetailsAsync())
                    .Where(w => w.isdeleted == false)
                    .Where(w => w.company_code == companySap)
                    .Where(w => w.is_block == null || w.is_block.Trim().ToUpper() != ERSConsts.ArCustomer.BlockedFlag);

                // 代碼或名稱模糊搜尋
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string kw = keyword.Trim().ToLower();
                    query = query.Where(w =>
                        (w.customer_code != null && w.customer_code.ToLower().Contains(kw))
                        || (w.customer_name != null && w.customer_name.ToLower().Contains(kw)));
                }

                List<ArSysPaymentItemDto> rows = query
                    .OrderBy(w => w.customer_code)
                    .Take(ERSConsts.ArPaymentItem.LookupTake)
                    .ToList()
                    .Select(w => new ArSysPaymentItemDto
                    {
                        customer_code = w.customer_code,
                        customer_name = w.customer_name
                    })
                    .ToList();
                return ResultHelper.Success(rows, "Success", rows.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 維護事項客製模組下拉（回傳全部，不套用 ERSConsts.ArPaymentItem.LookupTake）
        /// </summary>
        public Task<Result<List<PaymentSubjectModuleOptionDto>>> GetPaymentSubjectModules()
        {
            List<PaymentSubjectModuleOptionDto> list = ERSConsts.PaymentSubjectModuleLabels
                .OrderBy(pair => pair.Key)
                .Select(pair => new PaymentSubjectModuleOptionDto
                {
                    code = pair.Key,
                    name = pair.Value,
                    label = pair.Key + ":" + pair.Value,
                })
                .ToList();
            return Task.FromResult(ResultHelper.Success(list, "Success", list.Count));
        }

        /// <summary>
        /// 繳款事項新增
        /// </summary>
        public async Task<Result<string>> AddArSysPaymentItem(ArSysPaymentItemDto request, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                // 正規化並檢核
                NormalizeParam(request);
                await ApplyTaxRateDefaults(request);
                string error = await ValidateSave(request, null, false);
                if (!string.IsNullOrEmpty(error))
                {
                    return ResultHelper.Error(result, error);
                }

                ArSysPaymentItem entity = _objectMapper.Map<ArSysPaymentItemDto, ArSysPaymentItem>(request);
                await _paymentItemRepository.InsertAsync(entity);
                string assignError = await SaveAssignSteps(request, entity.Id, userId);
                if (!string.IsNullOrEmpty(assignError))
                {
                    return ResultHelper.Error(result, assignError);
                }
                return ResultHelper.Success(entity.Id.ToString(), L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 繳款事項編輯
        /// </summary>
        public async Task<Result<string>> EditArSysPaymentItem(ArSysPaymentItemDto request, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (request == null || request.Id == Guid.Empty)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                ArSysPaymentItem exist = await _paymentItemRepository.FindAsync(request.Id);
                if (exist == null || exist.isdeleted)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                // 編輯不可改業務 PK，先帶回既有值再檢核
                request.company = exist.company;
                request.payment_type_code = exist.payment_type_code;
                request.payment_subject = exist.payment_subject;
                NormalizeParam(request);
                await ApplyTaxRateDefaults(request);
                string error = await ValidateSave(request, exist.Id, false);
                if (!string.IsNullOrEmpty(error))
                {
                    return ResultHelper.Error(result, error);
                }

                bool isdeleted = exist.isdeleted;
                string cuser = exist.cuser;
                DateTime? cdate = exist.cdate;
                string sopPath = exist.sop_path;
                string sopFilename = exist.sop_filename;
                // 映射後還原審計欄位與既有 SOP
                _objectMapper.Map(request, exist);
                exist.isdeleted = isdeleted;
                exist.cuser = cuser;
                exist.cdate = cdate;
                exist.sop_path = sopPath;
                exist.sop_filename = sopFilename;
                // 僅處理清除 SOP，上傳改走獨立 API
                string sopError = await ApplySop(exist, null, userId, request.clear_sop);
                if (!string.IsNullOrEmpty(sopError))
                {
                    return ResultHelper.Error(result, sopError);
                }

                await _paymentItemRepository.UpdateAsync(exist);
                string assignError = await SaveAssignSteps(request, exist.Id, userId);
                if (!string.IsNullOrEmpty(assignError))
                {
                    return ResultHelper.Error(result, assignError);
                }
                return ResultHelper.Success(result.data, L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 上傳繳款事項 SOP
        /// </summary>
        public async Task<Result<string>> UploadArSysPaymentItemSop(Guid id, IFormFile sopFile, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (id == Guid.Empty || sopFile == null || sopFile.Length == 0)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                ArSysPaymentItem exist = await _paymentItemRepository.FindAsync(id);
                if (exist == null || exist.isdeleted)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                string sopError = await ApplySop(exist, sopFile, userId, false);
                if (!string.IsNullOrEmpty(sopError))
                {
                    return ResultHelper.Error(result, sopError);
                }

                await _paymentItemRepository.UpdateAsync(exist);
                return ResultHelper.Success(result.data, L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 取得繳款事項 SOP 檔案連結（MinIO 簽名網址）
        /// </summary>
        public async Task<Result<string>> GetArSysPaymentItemSopUrl(Guid id)
        {
            Result<string> result = new Result<string>();
            try
            {
                ArSysPaymentItem exist = id == Guid.Empty ? null : await _paymentItemRepository.FindAsync(id);
                if (exist == null || exist.isdeleted || string.IsNullOrWhiteSpace(exist.sop_path))
                {
                    return ResultHelper.Error(result, L["ArSysPaymentItem-SopNotFound"]);
                }

                string area = await _minioDomainService.GetMinioArea(exist.cuser, exist.company);
                string url = await _minioRepository.PresignedGetObjectAsync(exist.sop_path, area);
                if (string.IsNullOrWhiteSpace(url))
                {
                    return ResultHelper.Error(result, L["ArSysPaymentItem-SopNotFound"]);
                }
                return ResultHelper.Success(url, "Success");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 繳款事項刪除
        /// </summary>
        public async Task<Result<string>> DeleteArSysPaymentItem(ArSysPaymentItemDto request)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (request == null || request.Id == Guid.Empty)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                ArSysPaymentItem exist = await _paymentItemRepository.FindAsync(request.Id);
                if (exist == null || exist.isdeleted)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                await _paymentItemRepository.DeleteAsync(exist);
                await DeleteAssignSteps(exist.Id);
                return ResultHelper.Success(result.data, L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 下載繳款事項 Excel
        /// </summary>
        public async Task<byte[]> GetArSysPaymentItemExcel(Request<ArSysPaymentItemDto> request)
        {
            Result<List<ArSysPaymentItemDto>> query = await QueryPageArSysPaymentItem(request, true);
            List<ArSysPaymentItemDto> source = query.data ?? new List<ArSysPaymentItemDto>();
            // 標題依目前語系，欄位順序與上傳相同
            List<string> headers = GetExcelHeaderTexts().ToList();
            List<object[]> rows = new List<object[]>();
            foreach (ArSysPaymentItemDto item in source)
            {
                rows.Add(new object[]
                {
                    item.company ?? "",
                    item.payment_type_code ?? "",
                    item.payment_subject ?? "",
                    item.payment_subject_module ?? "",
                    item.invoice_name ?? "",
                    item.gl_account ?? "",
                    item.tax_gl_account ?? "",
                    item.tax_rate,
                    item.tax_code ?? "",
                    item.assignment ?? "",
                    item.cost_center ?? "",
                    item.profit_center ?? "",
                    item.customer_code ?? "",
                    item.finance1_pic ?? "",
                    item.finance2_pic ?? "",
                    item.person_in_charge ?? "",
                    item.comments ?? "",
                    NormalizeIsenable(item.isenable)
                });
            }

            return NPOIHelper.CreateExcelBytes(headers, rows, "sheet");
        }

        /// <summary>
        /// 大量上傳繳款事項
        /// </summary>
        public async Task<Result<string>> BatchUploadArSysPaymentItem(IFormFile excelFile, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (excelFile == null)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                bool isExcel = excelFile.ContentType == "application/vnd.ms-excel"
                    || excelFile.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                if (!isExcel)
                {
                    return ResultHelper.Error(result, L["InvalidRequest"]);
                }

                List<string> errors = new List<string>();
                List<(ArSysPaymentItemDto Param, ArSysPaymentItem Exist)> rowsToSave = new List<(ArSysPaymentItemDto, ArSysPaymentItem)>();
                // 公司別空白的列也要讀入，才能回報必填錯誤
                foreach ((int rowNo, string[] cells) uploadRow in ReadUploadRows(excelFile))
                {
                    int rowNo = uploadRow.rowNo;
                    string[] cells = uploadRow.cells;
                    // 依欄位順序組 Dto
                    if (!TryParseOptionalDecimal(GetUploadCell(cells, 7), out decimal? taxRate))
                    {
                        errors.Add($"Row {rowNo}: tax_rate invalid");
                        continue;
                    }

                    ArSysPaymentItemDto param = new ArSysPaymentItemDto
                    {
                        company = GetUploadCell(cells, 0),
                        payment_type_code = GetUploadCell(cells, 1),
                        payment_subject = GetUploadCell(cells, 2),
                        payment_subject_module = GetUploadCell(cells, 3),
                        invoice_name = GetUploadCell(cells, 4),
                        gl_account = GetUploadCell(cells, 5),
                        tax_gl_account = GetUploadCell(cells, 6),
                        tax_rate = taxRate,
                        tax_code = GetUploadCell(cells, 8),
                        assignment = GetUploadCell(cells, 9),
                        cost_center = GetUploadCell(cells, 10),
                        profit_center = GetUploadCell(cells, 11),
                        customer_code = GetUploadCell(cells, 12),
                        finance1_pic = GetUploadCell(cells, 13),
                        finance2_pic = GetUploadCell(cells, 14),
                        person_in_charge = GetUploadCell(cells, 15),
                        comments = GetUploadCell(cells, 16),
                    };
                    string isenableRaw = GetUploadCell(cells, 17);
                    if (!TryParseIsenable(isenableRaw, out string isenable))
                    {
                        errors.Add($"Row {rowNo}: isenable must be Y or N");
                        continue;
                    }
                    param.isenable = isenable;
                    NormalizeParam(param);
                    await ApplyTaxRateDefaults(param);
                    // 依業務 PK 判斷新增或更新
                    ArSysPaymentItem exist = (await _paymentItemRepository.WithDetailsAsync())
                        .FirstOrDefault(w => w.isdeleted == false
                            && w.company == param.company
                            && w.payment_type_code == param.payment_type_code
                            && w.payment_subject == param.payment_subject);
                    Guid? excludeId = null;
                    if (exist != null)
                    {
                        excludeId = exist.Id;
                    }

                    List<string> rowErrors = await ValidateSaveAll(param, excludeId, true);
                    if (rowErrors.Count > 0)
                    {
                        foreach (string rowError in rowErrors)
                        {
                            errors.Add($"Row {rowNo}: {rowError}");
                        }
                        continue;
                    }

                    rowsToSave.Add((param, exist));
                }

                if (errors.Count > 0)
                {
                    return ResultHelper.Error(result, string.Join("\n", errors));
                }

                foreach ((ArSysPaymentItemDto param, ArSysPaymentItem exist) in rowsToSave)
                {
                    if (exist == null)
                    {
                        // 無對應 PK 則新增
                        ArSysPaymentItem entity = _objectMapper.Map<ArSysPaymentItemDto, ArSysPaymentItem>(param);
                        await _paymentItemRepository.InsertAsync(entity);
                    }
                    else
                    {
                        // 已存在則覆蓋欄位並保留 SOP／主鍵／審計欄位
                        // 先帶入既有 Id，避免 Map 把 Guid.Empty 覆寫主鍵
                        param.Id = exist.Id;
                        bool isdeleted = exist.isdeleted;
                        string cuser = exist.cuser;
                        DateTime? cdate = exist.cdate;
                        string sopPath = exist.sop_path;
                        string sopFilename = exist.sop_filename;
                        _objectMapper.Map(param, exist);
                        exist.isdeleted = isdeleted;
                        exist.cuser = cuser;
                        exist.cdate = cdate;
                        exist.sop_path = sopPath;
                        exist.sop_filename = sopFilename;
                        await _paymentItemRepository.UpdateAsync(exist);
                    }
                }

                return ResultHelper.Success(result.data, L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 查詢結果補繳款類別名稱
        /// </summary>
        private async Task<List<ArSysPaymentItemDto>> MapQueryDtos(List<ArSysPaymentItem> items)
        {
            // 一次載入類別主檔，避免逐列查詢
            List<ArSysPaymentType> types = (await _paymentTypeRepository.WithDetailsAsync())
                .Where(w => w.isdeleted == false)
                .ToList();
            Dictionary<string, ArSysPaymentType> typeMap = types
                .GroupBy(w => w.payment_type_code)
                .ToDictionary(g => g.Key, g => g.First());
            Dictionary<string, string> emplidNameMap = await BuildEmplidNameMap(
                items.SelectMany(item => new[]
                {
                    NormalizeEmplids(item.finance1_pic),
                    NormalizeEmplids(item.finance2_pic),
                    NormalizeEmplids(item.person_in_charge),
                }));
            List<Guid> paymentItemIds = items.Select(item => item.Id).ToList();
            Dictionary<Guid, List<ArSysPaymentApprovalStep>> assignStepsByPaymentItemId =
                await LoadAssignStepsByPaymentItemIds(paymentItemIds);
            Dictionary<string, EmployeeInfo> approverMap = await BuildApproverEmployeeMap(assignStepsByPaymentItemId.Values);
            List<ArSysPaymentItemDto> result = new List<ArSysPaymentItemDto>();
            foreach (ArSysPaymentItem item in items)
            {
                ArSysPaymentItemDto dto = _objectMapper.Map<ArSysPaymentItem, ArSysPaymentItemDto>(item);
                if (typeMap.TryGetValue(item.payment_type_code ?? "", out ArSysPaymentType type))
                {
                    dto.payment_type_name = ResolveTypeName(item.payment_type_code, type);
                }
                else
                {
                    dto.payment_type_name = item.payment_type_code;
                }
                dto.payment_subject_module_text = ResolvePaymentSubjectModuleText(item.payment_subject_module);
                // 舊資料可能存「工號 姓名」，回傳前只留工號，畫面與再存檔皆以工號為準
                dto.finance1_pic = NormalizeEmplids(item.finance1_pic);
                dto.finance2_pic = NormalizeEmplids(item.finance2_pic);
                dto.person_in_charge = NormalizeEmplids(item.person_in_charge);
                dto.finance1_pic_name = ResolveEmplidNames(dto.finance1_pic, emplidNameMap);
                dto.finance2_pic_name = ResolveEmplidNames(dto.finance2_pic, emplidNameMap);
                dto.person_in_charge_name = ResolveEmplidNames(dto.person_in_charge, emplidNameMap);
                if (assignStepsByPaymentItemId.TryGetValue(item.Id, out List<ArSysPaymentApprovalStep> approvalSteps))
                {
                    dto.assignSteps = BuildAssignSteps(approvalSteps, approverMap);
                }
                else
                {
                    dto.assignSteps = new List<AssignStep>();
                }
                result.Add(dto);
            }
            return result;
        }

        /// <summary>
        /// 批次查詢工號對應姓名
        /// </summary>
        private async Task<Dictionary<string, string>> BuildEmplidNameMap(IEnumerable<string> emplidFields)
        {
            List<string> allIds = emplidFields
                .Where(w => !string.IsNullOrWhiteSpace(w))
                .SelectMany(w => w.Split(';'))
                .Select(w => w.Trim())
                .Where(w => !string.IsNullOrWhiteSpace(w))
                .Distinct()
                .ToList();
            if (allIds.Count == 0)
            {
                return new Dictionary<string, string>();
            }

            List<EmployeeInfo> employees = await _employeeInfoRepository.QueryByEmplids(allIds);
            return employees.ToDictionary(
                w => w.emplid,
                w => string.IsNullOrWhiteSpace(w.name_a) ? (w.name ?? "") : w.name_a);
        }

        /// <summary>
        /// 依工號順序組出分號分隔姓名
        /// </summary>
        private static string ResolveEmplidNames(string emplids, Dictionary<string, string> nameMap)
        {
            if (string.IsNullOrWhiteSpace(emplids))
            {
                return "";
            }

            List<string> names = emplids.Split(';')
                .Select(w => w.Trim())
                .Where(w => !string.IsNullOrWhiteSpace(w))
                .Select(id => nameMap.TryGetValue(id, out string name) && !string.IsNullOrWhiteSpace(name) ? name : id)
                .ToList();
            return string.Join(";", names);
        }

        /// <summary>
        /// 依目前語系取繳款類別名稱
        /// </summary>
        private string ResolveTypeName(string code, ArSysPaymentType type)
        {
            return ResolveTypeName(code, type.payment_type_name_zhtw, type.payment_type_name_zhcn,
                type.payment_type_name_en, type.payment_type_name_es, type.payment_type_name_vn, type.payment_type_name_cz);
        }

        /// <summary>
        /// 依語系挑選類別名稱，空白則回退繁中／英文／代碼
        /// </summary>
        private string ResolveTypeName(string code, string zhtw, string zhcn, string en, string es, string vn, string cz)
        {
            string culture = CultureInfo.CurrentCulture.Name;
            string name;
            if (culture == "zh-TW")
            {
                name = zhtw;
            }
            else if (culture == "zh-CN")
            {
                name = zhcn;
            }
            else if (culture == "es-ES" || culture == "es_ES")
            {
                name = es;
            }
            else if (culture == "vi")
            {
                name = vn;
            }
            else if (culture == "cs")
            {
                name = cz;
            }
            else
            {
                name = en;
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                return name;
            }
            if (!string.IsNullOrWhiteSpace(zhtw))
            {
                return zhtw;
            }
            if (!string.IsNullOrWhiteSpace(en))
            {
                return en;
            }
            return code;
        }

        /// <summary>
        /// 繳款類別下拉關鍵字過濾
        /// </summary>
        private List<ArSysPaymentTypeDto> FilterTypeByKeyword(List<ArSysPaymentTypeDto> dtos, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return dtos;
            }
            string kw = keyword.Trim();
            return dtos.Where(w =>
                (!string.IsNullOrEmpty(w.payment_type_code)
                    && w.payment_type_code.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                || (!string.IsNullOrEmpty(w.payment_type_name)
                    && w.payment_type_name.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                || (!string.IsNullOrEmpty(w.payment_type_name_zhtw)
                    && w.payment_type_name_zhtw.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                || (!string.IsNullOrEmpty(w.payment_type_name_en)
                    && w.payment_type_name_en.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
            ).ToList();
        }

        /// <summary>
        /// 組成本中心／利潤中心下拉查詢
        /// </summary>
        private async Task<IQueryable<DFcostcenter>> BuildCostCenterQuery(string company, string keyword, bool profitOnly)
        {
            if (string.IsNullOrWhiteSpace(company))
            {
                return null;
            }

            string prefix = company.Trim();
            if (prefix.Length >= 2)
            {
                prefix = prefix.Substring(prefix.Length - 2);
            }
            string prefixLower = prefix.ToLower();
            DateTime now = DateTime.Now;
            // 公司後兩碼對 kostl 前綴，且落在有效期間
            IQueryable<DFcostcenter> query = (await _costcenterRepository.WithDetailsAsync())
                .Where(w => w.kostl != null && w.kostl.ToLower().StartsWith(prefixLower))
                .Where(w => (w.datab == null || w.datab <= now) && (w.datbi == null || w.datbi >= now));
            if (profitOnly)
            {
                query = query.Where(w => w.prctr != null && w.prctr != "");
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim().ToLower();
                if (profitOnly)
                {
                    query = query.Where(w => w.prctr != null && w.prctr.ToLower().Contains(kw));
                }
                else
                {
                    query = query.Where(w =>
                        w.kostl.ToLower().Contains(kw)
                        || (w.ktext_cc != null && w.ktext_cc.ToLower().Contains(kw))
                        || (w.ltext_cc != null && w.ltext_cc.ToLower().Contains(kw)));
                }
            }
            return query;
        }

        /// <summary>
        /// 成本中心下拉列
        /// </summary>
        private static ArSysPaymentItemDto MapCostCenterDto(DFcostcenter row)
        {
            if (row == null)
            {
                return null;
            }
            return new ArSysPaymentItemDto
            {
                cost_center = row.kostl,
                cost_center_name = row.ktext_cc,
                profit_center = string.IsNullOrWhiteSpace(row.prctr) ? "" : row.prctr.Trim().ToUpperInvariant()
            };
        }

        /// <summary>
        /// 同一 kostl 取最新版本
        /// </summary>
        private static DFcostcenter PickLatestCostCenter(List<DFcostcenter> rows, string kostl)
        {
            return rows
                .Where(w => string.Equals(w.kostl, kostl, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(w => w.version_id)
                .ThenByDescending(w => w.datbi)
                .FirstOrDefault();
        }

        /// <summary>
        /// 儲存前去除空白並正規化工號、利潤中心
        /// </summary>
        private void NormalizeParam(ArSysPaymentItemDto request)
        {
            if (request == null)
            {
                return;
            }
            request.company = request.company?.Trim();
            request.payment_type_code = request.payment_type_code?.Trim();
            request.payment_subject = request.payment_subject?.Trim();
            request.payment_subject_module = request.payment_subject_module?.Trim();
            if (!string.IsNullOrWhiteSpace(request.payment_subject_module))
            {
                // Excel 可能帶 code:label，只保留代碼
                int moduleColonIdx = request.payment_subject_module.IndexOf(':');
                if (moduleColonIdx > 0)
                {
                    request.payment_subject_module = request.payment_subject_module.Substring(0, moduleColonIdx).Trim();
                }
            }
            request.customer_code = request.customer_code?.Trim();
            if (!string.IsNullOrWhiteSpace(request.customer_code))
            {
                // Excel 可能帶 code:name，只保留代碼
                int colonIdx = request.customer_code.IndexOf(':');
                if (colonIdx > 0)
                {
                    request.customer_code = request.customer_code.Substring(0, colonIdx).Trim();
                }
            }
            request.invoice_name = request.invoice_name?.Trim();
            request.gl_account = request.gl_account?.Trim();
            request.tax_gl_account = request.tax_gl_account?.Trim();
            request.tax_code = request.tax_code?.Trim();
            request.assignment = request.assignment?.Trim();
            request.isenable = NormalizeIsenable(request.isenable);
            request.comments = request.comments?.Trim();
            request.cost_center = request.cost_center?.Trim();
            request.profit_center = request.profit_center?.Trim();
            request.finance1_pic = NormalizeEmplids(request.finance1_pic);
            request.finance2_pic = NormalizeEmplids(request.finance2_pic);
            request.person_in_charge = NormalizeEmplids(request.person_in_charge);
            if (!string.IsNullOrWhiteSpace(request.profit_center))
            {
                request.profit_center = request.profit_center.ToUpperInvariant();
            }
        }

        /// <summary>
        /// 工號以分號分隔去重；每段只取第一個空白前的工號（舊資料／Excel 可能為「工號 姓名」）
        /// </summary>
        private static string NormalizeEmplids(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
            List<string> ids = value.Split(';')
                .Select(w => w.Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault())
                .Where(w => !string.IsNullOrWhiteSpace(w))
                .Distinct()
                .ToList();
            return string.Join(";", ids);
        }

        /// <summary>
        /// 新增／編輯／上傳共用檢核（回傳第一個錯誤）
        /// </summary>
        private async Task<string> ValidateSave(ArSysPaymentItemDto request, Guid? excludeId, bool checkDropdownSource)
        {
            List<string> errors = await ValidateSaveAll(request, excludeId, checkDropdownSource);
            if (errors.Count == 0)
            {
                return null;
            }
            return errors[0];
        }

        /// <summary>
        /// 新增／編輯／上傳共用檢核（回傳全部錯誤）
        /// </summary>
        private async Task<List<string>> ValidateSaveAll(ArSysPaymentItemDto request, Guid? excludeId, bool checkDropdownSource)
        {
            List<string> errors = new List<string>();

            if (request == null)
            {
                errors.Add(L["AddFail"]);
                return errors;
            }

            // 必填欄位：逐欄指出，不回傳籠統的新增失敗
            AddRequiredError(errors, request.company, L["company"]);
            AddRequiredError(errors, request.payment_type_code, L["ArSysPaymentItem-PaymentType"]);
            AddRequiredError(errors, request.payment_subject, L["ArSysPaymentItem-PaymentSubject"]);
            AddRequiredError(errors, request.payment_subject_module, L["ArSysPaymentItem-PaymentSubjectModule"]);
            AddRequiredError(errors, request.finance1_pic, L["ArSysPaymentItem-Finance1"]);
            AddRequiredError(errors, request.gl_account, L["ArSysPaymentItem-GlAccount"]);
            // customer_code 規格為選填；有值時於下方 ValidateCustomerCode 檢核

            // 公司＋類別＋事項皆有值才查重複，避免必填空白時誤判
            if (!string.IsNullOrWhiteSpace(request.company)
                && !string.IsNullOrWhiteSpace(request.payment_type_code)
                && !string.IsNullOrWhiteSpace(request.payment_subject))
            {
                bool duplicated = (await _paymentItemRepository.WithDetailsAsync())
                    .Any(w => w.isdeleted == false
                        && w.company == request.company
                        && w.payment_type_code == request.payment_type_code
                        && w.payment_subject == request.payment_subject
                        && (!excludeId.HasValue || w.Id != excludeId.Value));
                if (duplicated)
                {
                    errors.Add(L["ArSysPaymentItem-SubjectExist"]);
                }
            }

            if (!string.IsNullOrWhiteSpace(request.payment_subject_module))
            {
                string moduleError = ValidatePaymentSubjectModule(request.payment_subject_module);
                if (!string.IsNullOrEmpty(moduleError))
                {
                    errors.Add(moduleError);
                }
            }

            string isenableError = ValidateIsenable(request.isenable);
            if (!string.IsNullOrEmpty(isenableError))
            {
                errors.Add(isenableError);
            }

            string invoiceNameError = await ValidateInvoiceName(request);
            if (!string.IsNullOrEmpty(invoiceNameError))
            {
                errors.Add(invoiceNameError);
            }

            string taxRateError = ValidateTaxRate(request);
            if (!string.IsNullOrEmpty(taxRateError))
            {
                errors.Add(taxRateError);
            }

            // 編輯時畫面會保留舊值，客戶後來被凍結仍可能送回，畫面與 Excel 都需檢核
            if (!string.IsNullOrWhiteSpace(request.customer_code))
            {
                string customerError = await ValidateCustomerCode(request.company, request.customer_code);
                if (!string.IsNullOrEmpty(customerError))
                {
                    errors.Add(customerError);
                }
            }

            // 畫面下拉已限制來源，僅 Excel 上傳再對主檔檢核
            if (!checkDropdownSource)
            {
                return errors;
            }

            // 有值才做主檔檢核；空白已在必填列出，避免同一欄重複報錯
            if (!string.IsNullOrWhiteSpace(request.payment_type_code))
            {
                ArSysPaymentType type = (await _paymentTypeRepository.WithDetailsAsync())
                    .FirstOrDefault(w => w.isdeleted == false && w.payment_type_code == request.payment_type_code);
                if (type == null)
                {
                    errors.Add(L["ArSysPaymentItem-PaymentTypeNotFound"]);
                }
            }

            // 公司別不存在時，科目／成本中心依公司別比對必然失敗，只回報公司別錯誤
            bool companyInvalid = false;
            if (!string.IsNullOrWhiteSpace(request.company))
            {
                bool companyExists = (await _bDCompanyCategoryRepository.WithDetailsAsync())
                    .Any(w => w.isdeleted == false && w.company == request.company);
                if (!companyExists)
                {
                    companyInvalid = true;
                    errors.Add(string.Format(L["ArSysPaymentItem-FieldNotFound"], L["company"]));
                }
            }

            if (!companyInvalid && !string.IsNullOrWhiteSpace(request.gl_account))
            {
                string acctError = await ValidateAcctcode(request.company, request.gl_account, L["ArSysPaymentItem-GlAccount"]);
                if (!string.IsNullOrEmpty(acctError))
                {
                    errors.Add(acctError);
                }
            }
            if (!companyInvalid && !string.IsNullOrWhiteSpace(request.tax_gl_account))
            {
                string taxError = await ValidateAcctcode(request.company, request.tax_gl_account, L["ArSysPaymentItem-TaxGlAccount"]);
                if (!string.IsNullOrEmpty(taxError))
                {
                    errors.Add(taxError);
                }
            }

            if (!companyInvalid && !string.IsNullOrWhiteSpace(request.cost_center))
            {
                string costError = await ValidateCostCenter(request.company, request);
                if (!string.IsNullOrEmpty(costError))
                {
                    errors.Add(costError);
                }
            }

            if (!string.IsNullOrWhiteSpace(request.profit_center) && !IsValidProfitCenter(request.profit_center))
            {
                errors.Add(L["ArSysPaymentItem-ProfitCenterInvalid"]);
            }

            if (!string.IsNullOrWhiteSpace(request.finance1_pic))
            {
                string emplError = await ValidateEmplids(request.finance1_pic, "finance1_pic");
                if (!string.IsNullOrEmpty(emplError))
                {
                    errors.Add(emplError);
                }
            }
            if (!string.IsNullOrWhiteSpace(request.finance2_pic))
            {
                string emplError = await ValidateEmplids(request.finance2_pic, "finance2_pic");
                if (!string.IsNullOrEmpty(emplError))
                {
                    errors.Add(emplError);
                }
            }
            if (!string.IsNullOrWhiteSpace(request.person_in_charge))
            {
                string emplError = await ValidateEmplids(request.person_in_charge, "person_in_charge");
                if (!string.IsNullOrEmpty(emplError))
                {
                    errors.Add(emplError);
                }
            }

            return errors;
        }

        /// <summary>
        /// 必填欄位空白時加入「欄位必填不可空」
        /// </summary>
        private bool AddRequiredError(List<string> errors, string value, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return false;
            }
            errors.Add(string.Format(L["ArSysPaymentItem-FieldRequired"], fieldName));
            return true;
        }

        /// <summary>
        /// 讀取繳款事項加簽步驟（ar_sys_payment_approval_step.payment_subject_id）
        /// </summary>
        private async Task<Dictionary<Guid, List<ArSysPaymentApprovalStep>>> LoadAssignStepsByPaymentItemIds(List<Guid> paymentItemIds)
        {
            if (paymentItemIds == null || paymentItemIds.Count == 0)
            {
                return new Dictionary<Guid, List<ArSysPaymentApprovalStep>>();
            }

            List<ArSysPaymentApprovalStep> steps = (await _paymentApprovalStepRepository.WithDetailsAsync())
                .Where(w => !w.isdeleted && paymentItemIds.Contains(w.payment_subject_id))
                .AsNoTracking()
                .ToList();
            return steps.GroupBy(w => w.payment_subject_id).ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// 批次查詢加簽人員主檔（姓名以主檔為準，含英文名）
        /// </summary>
        private async Task<Dictionary<string, EmployeeInfo>> BuildApproverEmployeeMap(
            IEnumerable<List<ArSysPaymentApprovalStep>> stepGroups)
        {
            List<string> emplids = stepGroups
                .SelectMany(w => w)
                .Select(w => w.approver_emplid?.Trim())
                .Where(w => !string.IsNullOrWhiteSpace(w))
                .Distinct()
                .ToList();
            if (emplids.Count == 0)
            {
                return new Dictionary<string, EmployeeInfo>();
            }

            List<EmployeeInfo> employees = await _employeeInfoRepository.QueryByEmplids(emplids);
            return employees
                .GroupBy(w => w.emplid)
                .ToDictionary(g => g.Key, g => g.First());
        }

        /// <summary>
        /// 將加簽明細轉為前端 AssignStep 結構
        /// </summary>
        private static List<AssignStep> BuildAssignSteps(
            List<ArSysPaymentApprovalStep> approvalSteps,
            Dictionary<string, EmployeeInfo> approverMap)
        {
            List<AssignStep> assignSteps = new List<AssignStep>();
            if (approvalSteps == null || approvalSteps.Count == 0)
            {
                return assignSteps;
            }

            IEnumerable<IGrouping<(string step, string stepName), ArSysPaymentApprovalStep>> groups = approvalSteps
                .GroupBy(w => (step: w.step ?? "", stepName: w.step_name ?? ""))
                .OrderBy(g => ParseStepOrder(g.Key.stepName))
                .ThenBy(g => g.Key.step);
            foreach (IGrouping<(string step, string stepName), ArSysPaymentApprovalStep> group in groups)
            {
                AssignStep assignStep = new AssignStep
                {
                    name = group.Key.step,
                    order = ParseStepOrder(group.Key.stepName),
                    approverList = group.Select(w =>
                    {
                        approverMap.TryGetValue(w.approver_emplid?.Trim() ?? "", out EmployeeInfo employee);
                        return new ERS.Application.Contracts.DTO.EmployeeInfo.EmployeeInfoDto
                        {
                            emplid = w.approver_emplid,
                            name = string.IsNullOrWhiteSpace(employee?.name) ? w.approver_name : employee.name,
                            nameA = string.IsNullOrWhiteSpace(employee?.name_a) ? w.approver_name : employee.name_a,
                        };
                    }).ToList(),
                };
                assignSteps.Add(assignStep);
            }

            return assignSteps;
        }

        /// <summary>
        /// 解析加簽順序
        /// </summary>
        private static decimal ParseStepOrder(string stepName)
        {
            if (decimal.TryParse(stepName, out decimal order))
            {
                return order;
            }
            return 0;
        }

        /// <summary>
        /// 儲存繳款事項加簽步驟
        /// </summary>
        private async Task<string> SaveAssignSteps(ArSysPaymentItemDto request, Guid paymentItemId, string userId)
        {
            await DeleteAssignSteps(paymentItemId);
            if (request.assignSteps == null || request.assignSteps.Count == 0)
            {
                return null;
            }

            List<ArSysPaymentApprovalStep> approvalSteps = new List<ArSysPaymentApprovalStep>();
            foreach (AssignStep assignStep in request.assignSteps)
            {
                string stepName = assignStep?.name?.Trim();
                if (string.IsNullOrWhiteSpace(stepName))
                {
                    return L["AddFail"];
                }
                if (stepName.Length > 10)
                {
                    return L["AddFail"];
                }

                string stepOrder = assignStep.order <= 0 ? "" : assignStep.order.ToString(CultureInfo.InvariantCulture);
                if (string.IsNullOrWhiteSpace(stepOrder))
                {
                    return L["AddFail"];
                }

                if (assignStep?.approverList == null || assignStep.approverList.Count == 0)
                {
                    return L["ApproverEmplidRequired"];
                }

                foreach (ERS.Application.Contracts.DTO.EmployeeInfo.EmployeeInfoDto approver in assignStep.approverList)
                {
                    string emplid = approver?.emplid?.Trim();
                    if (string.IsNullOrEmpty(emplid))
                    {
                        return L["ApproverEmplidRequired"];
                    }
                    if (emplid.Length > 20)
                    {
                        return string.Format(L["ApproverEmplidTooLong"], emplid, 20);
                    }

                    string approverName = !string.IsNullOrWhiteSpace(approver.name)
                        ? approver.name.Trim()
                        : approver.nameA?.Trim();
                    ArSysPaymentApprovalStep approvalStep = new ArSysPaymentApprovalStep
                    {
                        payment_subject_id = paymentItemId,
                        step = stepName,
                        step_name = stepOrder,
                        approver_emplid = emplid,
                        approver_name = approverName,
                        company = request.company,
                        cuser = userId,
                        cdate = DateTime.Now,
                        muser = userId,
                        mdate = DateTime.Now,
                    };
                    approvalSteps.Add(approvalStep);
                }
            }

            if (approvalSteps.Count > 0)
            {
                await _paymentApprovalStepRepository.InsertManyAsync(approvalSteps);
            }
            return null;
        }

        /// <summary>
        /// 刪除繳款事項加簽步驟
        /// </summary>
        private async Task DeleteAssignSteps(Guid paymentItemId)
        {
            List<ArSysPaymentApprovalStep> data = (await _paymentApprovalStepRepository.WithDetailsAsync())
                .Where(w => w.payment_subject_id == paymentItemId)
                .AsNoTracking()
                .ToList();
            if (data.Count > 0)
            {
                await _paymentApprovalStepRepository.DeleteManyAsync(data);
            }
        }

        /// <summary>
        /// 維護事項客製模組代碼須存在於允許清單
        /// </summary>
        private string ValidatePaymentSubjectModule(string moduleCode)
        {
            if (string.IsNullOrWhiteSpace(moduleCode))
            {
                return L["AddFail"];
            }
            if (!ERSConsts.PaymentSubjectModuleLabels.ContainsKey(moduleCode))
            {
                return L["ArSysPaymentItem-PaymentSubjectModuleInvalid"];
            }
            return null;
        }

        /// <summary>
        /// 列表顯示：模組名稱
        /// </summary>
        private static string ResolvePaymentSubjectModuleText(string moduleCode)
        {
            if (string.IsNullOrWhiteSpace(moduleCode))
            {
                return "";
            }
            if (ERSConsts.PaymentSubjectModuleLabels.TryGetValue(moduleCode, out string label))
            {
                return label;
            }
            return moduleCode;
        }

        /// <summary>
        /// 利潤中心須為 6 碼大寫英數
        /// </summary>
        private bool IsValidProfitCenter(string profitCenter)
        {
            if (profitCenter.Length != 6)
            {
                return false;
            }
            foreach (char c in profitCenter)
            {
                if (!char.IsUpper(c) && !char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 會計科目須存在於 ar_sys_account；錯誤訊息帶欄位名稱（50會計科目／50稅金科目）
        /// </summary>
        private async Task<string> ValidateAcctcode(string company, string acctcode, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(acctcode))
            {
                return null;
            }

            // 公司別空白時仍查科目是否存在，避免必填略過後漏掉其他欄位錯誤
            if (string.IsNullOrWhiteSpace(company))
            {
                bool exists = (await _arSysAccountRepository.WithDetailsAsync())
                    .Any(w => w.acctcode == acctcode);
                if (!exists)
                {
                    return string.Format(L["ArSysPaymentItem-FieldNotFound"], fieldName);
                }
                return null;
            }

            ArSysAccount account = await _arSysAccountRepository.GetArSysAccount(acctcode, company);
            if (account == null)
            {
                return string.Format(L["ArSysPaymentItem-FieldNotFound"], fieldName);
            }
            return null;
        }

        /// <summary>
        /// 成本中心須存在，且 kostl 前綴為公司後兩碼
        /// </summary>
        private async Task<string> ValidateCostCenter(string company, ArSysPaymentItemDto request)
        {
            if (string.IsNullOrWhiteSpace(request.cost_center))
            {
                return null;
            }

            // 公司別空白時只查成本中心是否存在，不套公司前綴
            if (string.IsNullOrWhiteSpace(company))
            {
                DFcostcenter anyMatch = (await _costcenterRepository.WithDetailsAsync())
                    .FirstOrDefault(w => w.kostl != null && w.kostl.ToUpper() == request.cost_center.ToUpper());
                if (anyMatch == null || string.IsNullOrWhiteSpace(anyMatch.kostl))
                {
                    return L["ArSysPaymentItem-CostCenterNotFound"];
                }
                request.cost_center = anyMatch.kostl;
                return null;
            }

            string prefix = company;
            if (company.Length >= 2)
            {
                prefix = company.Substring(company.Length - 2);
            }

            DFcostcenter matched = (await _costcenterRepository.WithDetailsAsync())
                .FirstOrDefault(w => w.kostl != null && w.kostl.ToUpper() == request.cost_center.ToUpper());
            if (matched == null || string.IsNullOrWhiteSpace(matched.kostl)
                || !matched.kostl.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return L["ArSysPaymentItem-CostCenterNotFound"];
            }

            request.cost_center = matched.kostl;
            return null;
        }

        /// <summary>
        /// 客戶代碼須存在於 ar_sys_sd_customer 且未凍結（is_block 不為 X）
        /// </summary>
        private async Task<string> ValidateCustomerCode(string company, string customerCode)
        {
            if (string.IsNullOrWhiteSpace(customerCode))
            {
                return null;
            }

            string code = customerCode.Trim().ToUpper();
            List<ArSysSdCustomer> matched = (await _vcfCustomerRepository.WithDetailsAsync())
                .Where(w => w.isdeleted == false
                    && w.customer_code != null
                    && w.customer_code.ToUpper() == code)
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
        /// 工號須存在且在職（termination_dt 為空）
        /// </summary>
        private async Task<string> ValidateEmplids(string value, string field)
        {
            List<string> ids = value.Split(';').Select(w => w.Trim()).Where(w => !string.IsNullOrWhiteSpace(w)).ToList();
            foreach (string emplid in ids)
            {
                EmployeeInfo employee = await _employeeInfoRepository.QueryByEmplid(emplid);
                if (employee == null || employee.termination_dt != null)
                {
                    return string.Format(L["ArSysPaymentItem-EmplInvalid"], field, emplid);
                }
            }
            return null;
        }

        /// <summary>
        /// 上傳或清除 SOP（路徑寫入 MinIO）
        /// </summary>
        private async Task<string> ApplySop(ArSysPaymentItem entity, IFormFile sopFile, string userId, bool clearSop)
        {
            if (sopFile != null && sopFile.Length > 0)
            {
                // 有新檔則覆蓋舊 SOP
                string area = await _minioDomainService.GetMinioArea(userId, entity.company);
                if (!string.IsNullOrWhiteSpace(entity.sop_path))
                {
                    await _minioDomainService.RemoveObjectAsync(entity.sop_path, area);
                }
                using Stream stream = sopFile.OpenReadStream();
                entity.sop_path = await _minioDomainService.PutPaymentSopAsync(
                    entity.company, userId, sopFile.FileName, stream, sopFile.ContentType, area);
                entity.sop_filename = sopFile.FileName;
                return null;
            }

            if (clearSop)
            {
                // 使用者清除 SOP
                if (!string.IsNullOrWhiteSpace(entity.sop_path))
                {
                    string area = await _minioDomainService.GetMinioArea(userId, entity.company);
                    await _minioDomainService.RemoveObjectAsync(entity.sop_path, area);
                }
                entity.sop_path = null;
                entity.sop_filename = null;
            }
            return null;
        }

        /// <summary>
        /// 下載／上傳共用 Excel 標題（依目前語系）
        /// </summary>
        private string[] GetExcelHeaderTexts()
        {
            return new string[]
            {
                L["company"],
                L["ArSysPaymentItem-PaymentType"],
                L["ArSysPaymentItem-PaymentSubject"],
                L["ArSysPaymentItem-PaymentSubjectModule"],
                L["ArSysPaymentItem-InvoiceName"],
                L["ArSysPaymentItem-GlAccount"],
                L["ArSysPaymentItem-TaxGlAccount"],
                L["ArSysPaymentItem-TaxRate"],
                L["ArSysPaymentItem-TaxCode"],
                L["ArSysPaymentItem-Assignment"],
                L["ArSysPaymentItem-CostCenter"],
                L["ArSysPaymentItem-ProfitCenter"],
                L["ArSysPaymentItem-CustomerCode"],
                L["ArSysPaymentItem-Finance1"],
                L["ArSysPaymentItem-Finance2"],
                L["ArSysPaymentItem-PersonInCharge"],
                L["ArSysPaymentItem-Comments"],
                L["ArSysPaymentItem-Isenable"]
            };
        }

        /// <summary>
        /// 讀取上傳列：公司別空白但仍有其他欄位時也納入，並保留 Excel 列號
        /// </summary>
        private static List<(int rowNo, string[] cells)> ReadUploadRows(IFormFile excelFile)
        {
            const int columnCount = 18;
            List<(int rowNo, string[] cells)> rows = new List<(int, string[])>();
            IWorkbook workbook = WorkbookFactory.Create(excelFile.OpenReadStream());
            ISheet sheet = workbook.GetSheetAt(0);
            for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                {
                    continue;
                }
                string[] cells = new string[columnCount];
                bool hasValue = false;
                for (int k = 0; k < columnCount; k++)
                {
                    cells[k] = ExcelHelper.GetCellStringValue(row.GetCell(k));
                    if (!string.IsNullOrWhiteSpace(cells[k]))
                    {
                        hasValue = true;
                    }
                }
                if (!hasValue)
                {
                    continue;
                }
                rows.Add((i + 1, cells));
            }
            return rows;
        }

        /// <summary>
        /// 讀取上傳列儲存格文字
        /// </summary>
        private static string GetUploadCell(string[] cells, int index)
        {
            if (cells == null || index < 0 || index >= cells.Length || cells[index] == null)
            {
                return "";
            }
            return cells[index].Trim();
        }

        /// <summary>
        /// 解析選填數值欄；空白為 null，無法解析回 false
        /// </summary>
        private static bool TryParseOptionalDecimal(string raw, out decimal? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(raw))
            {
                return true;
            }

            if (decimal.TryParse(raw.Trim(), out decimal parsed))
            {
                value = parsed;
                return true;
            }

            return false;
        }

        /// <summary>
        /// 讀取 Excel 儲存格文字
        /// </summary>
        private static string GetCell(System.Data.DataRow row, int index)
        {
            if (row == null || index >= row.ItemArray.Length || row[index] == null || row[index] == DBNull.Value)
            {
                return "";
            }
            return row[index].ToString().Trim();
        }

        /// <summary>
        /// 解析 Excel isenable（僅接受 DB 值：Y／N）
        /// </summary>
        private static bool TryParseIsenable(string value, out string isenable)
        {
            isenable = "Y";
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }
            string text = value.Trim().ToUpperInvariant();
            if (text == "Y" || text == "N")
            {
                isenable = text;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 正規化 isenable 為 Y／N
        /// </summary>
        private static string NormalizeIsenable(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "Y";
            }
            string text = value.Trim().ToUpperInvariant();
            if (text == "Y" || text == "N")
            {
                return text;
            }
            return text;
        }

        /// <summary>
        /// 檢核 isenable 須為 Y 或 N
        /// </summary>
        private string ValidateIsenable(string value)
        {
            string normalized = NormalizeIsenable(value);
            if (normalized != "Y" && normalized != "N")
            {
                return L["ArSysPaymentItem-IsenableInvalid"];
            }
            return null;
        }

        /// <summary>
        /// 發票品名：長度上限 256；TW 地區公司別必填
        /// </summary>
        private async Task<string> ValidateInvoiceName(ArSysPaymentItemDto request)
        {
            if (!string.IsNullOrEmpty(request.invoice_name)
                && request.invoice_name.Length > ERSConsts.ArPaymentItem.InvoiceNameMaxLength)
            {
                return L["ArSysPaymentItem-InvoiceNameTooLong", ERSConsts.ArPaymentItem.InvoiceNameMaxLength];
            }

            string area = "";
            if (!string.IsNullOrWhiteSpace(request.company))
            {
                area = await _bDCompanyCategoryRepository.QueryAreaByCompany(request.company);
            }
            if (string.Equals(area, "TW", StringComparison.OrdinalIgnoreCase)
                && string.IsNullOrWhiteSpace(request.invoice_name))
            {
                return L["ArSysPaymentItem-InvoiceNameRequiredForTw"];
            }

            return null;
        }

        /// <summary>
        /// TW 公司稅率固定為 0.05（畫面／Excel 皆強制覆寫）
        /// </summary>
        private async Task ApplyTaxRateDefaults(ArSysPaymentItemDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.company))
            {
                return;
            }

            string area = await _bDCompanyCategoryRepository.QueryAreaByCompany(request.company);
            if (string.Equals(area, "TW", StringComparison.OrdinalIgnoreCase))
            {
                request.tax_rate = 0.05m;
            }
        }

        /// <summary>
        /// 稅率：有稅金科目時必填；不可為負、不可超過 1（TW 已由 ApplyTaxRateDefaults 固定 0.05）
        /// </summary>
        private string ValidateTaxRate(ArSysPaymentItemDto request)
        {
            if (!string.IsNullOrWhiteSpace(request.tax_gl_account) && !request.tax_rate.HasValue)
            {
                return string.Format(L["ArSysPaymentItem-FieldRequired"], L["ArSysPaymentItem-TaxRate"]);
            }

            if (request.tax_rate.HasValue
                && (request.tax_rate.Value < 0m || request.tax_rate.Value > 1m))
            {
                return L["ArSysPaymentItem-TaxRateRange"];
            }

            return null;
        }
    }
}
