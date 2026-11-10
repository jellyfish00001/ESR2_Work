using ERS.DTO;
using ERS.DTO.ArBankStmt;
using ERS.DTO.ArPayment;
using ERS.DTO.ArSysAccount;
using ERS.Entities;
using ERS.Entities.Bank;
using ERS.IDomainServices;
using ERS.IRepositories;
using MathNet.Numerics.LinearAlgebra.Factorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.Extensions.Logging;
using Minio.DataModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using PdfSharpCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    /// <summary>
    /// ArBankStmt DomainService - 銀行對賬單業務邏輯實現
    /// 用戶需要在這裡實現具體的業務邏輯
    /// </summary>
    public class ArBankStmtDomainService : CommonDomainService, IArBankStmtDomainService
    {
        private ILogger<ArBankStmtDomainService> _logger;
        private readonly IArBankStmtQrRepository _qrRepository;
        private readonly IArBankStmtIcbcRepository _icbcRepository;
        private readonly IArBankStmtCcbRepository _ccbRepository;
        private readonly IArBankStmtUnifiedRepository _unifiedRepository;
        private readonly IRepository<ArBankFubon, Guid> _bankFubonRepository;
        private readonly IObjectMapper _objectMapper;
        private readonly IFubonDomainService _fubonDomainService;

        public ArBankStmtDomainService(
            ILogger<ArBankStmtDomainService> logger,
            IArBankStmtQrRepository qrRepository,
            IArBankStmtIcbcRepository icbcRepository,
            IArBankStmtCcbRepository ccbRepository,
            IArBankStmtUnifiedRepository unifiedRepository,
            IRepository<ArBankFubon, Guid> bankFubonRepository,
            IObjectMapper objectMapper,
            IFubonDomainService fubonDomainService)
        {
            _logger = logger;
            _qrRepository = qrRepository;
            _icbcRepository = icbcRepository;
            _ccbRepository = ccbRepository;
            _unifiedRepository = unifiedRepository;
            _bankFubonRepository = bankFubonRepository;
            _objectMapper = objectMapper;
            _fubonDomainService = fubonDomainService;
        }

        /// <summary>
        /// 查詢對賬單分頁數據
        /// 用戶需要根據 stmtType 調用對應的 Repository
        /// </summary>
        public async Task<Result<ArBankStmtDto>> QueryPageArBankStmt(Request<ArBankStmtQueryParamDto> request, bool isExcel = false)
        {
            Result<ArBankStmtDto> result = new()
            {
                data = new ArBankStmtDto()
            };

            try
            {
                if (string.IsNullOrWhiteSpace(request.data.stmtType))
                {
                    return ResultHelper.Error(result, L["NoData"]);
                }

                var pageIndex = request.pageIndex > 0 ? request.pageIndex : 1;
                var pageSize = request.pageSize > 0 ? request.pageSize : 10;

                switch (request.data.stmtType)
                {
                    case nameof(ERSConsts.ArBankStmtTypeList.qr):

                        return await HandleQuery<ArBankStmtQr,ArBankStmtQrQueryDto>(
                            result,
                            await _qrRepository.GetByStatusAsync(request.data.status,request.data.companyList,request.data.rno),
                            pageIndex,
                            pageSize,
                            isExcel,
                            (dto, list) => dto.ArBankStmtQr = list);

                    case nameof(ERSConsts.ArBankStmtTypeList.icbc):

                        return await HandleQuery<ArBankStmtIcbc,ArBankStmtIcbcQueryDto>(
                            result,
                            await _icbcRepository.GetByStatusAsync(request.data.status,request.data.companyList, request.data.rno),
                            pageIndex,
                            pageSize,
                            isExcel,
                            (dto, list) => dto.ArBankStmtIcbe = list);

                    case nameof(ERSConsts.ArBankStmtTypeList.ccb):

                        return await HandleQuery<ArBankStmtCcb,ArBankStmtCcbQueryDto>(
                            result,
                            await _ccbRepository.GetByStatusAsync(request.data.status,request.data.companyList, request.data.rno),
                            pageIndex,
                            pageSize,
                            isExcel,
                            (dto, list) => dto.ArBankStmtCc = list);

                    case nameof(ERSConsts.ArBankStmtTypeList.unified):

                        return await HandleQuery<ArBankStmtUnified,ArBankStmtUnifiedQueryDto>(
                            result,
                            await _unifiedRepository.GetByStatusAsync(request.data.status,request.data.companyList, request.data.rno),
                            pageIndex,
                            pageSize,
                            isExcel,
                            (dto, list) => dto.ArBankStmtUnified = list);

                    default:
                        return ResultHelper.Error(result, "Invalid stmtType");
                }
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 更新狀態（無須開單）
        /// 用戶需要在這裡實現狀態更新邏輯
        /// </summary>
        public async Task<Result<string>> UpdateStatusAsync(ArBankStmtUpdateStatusParamDto input, string userid)
        {
            Result<string> result = new Result<string>();

            try
            {
                if (string.IsNullOrWhiteSpace(input.stmtType))
                {
                    return ResultHelper.Error(result, L["NoData"]);
                }

                List<string> currentStatuses = await QueryCurrentStatuses(input.stmtType, input.ids);
                if (!IsExemptAllowed(input.newStatus, input.ids, currentStatuses))
                {
                    return ResultHelper.Error(result, L["ArBankStmt-OnlyUnpostedExempt"]);
                }

                switch (input.stmtType)
                {
                    case nameof(ERSConsts.ArBankStmtTypeList.qr):

                        await _qrRepository.UpdateStatusAsync(input.ids, input.newStatus, userid);
                        return ResultHelper.Success(result.data);

                    case nameof(ERSConsts.ArBankStmtTypeList.icbc):

                        await _icbcRepository.UpdateStatusAsync(input.ids, input.newStatus, userid);
                        return ResultHelper.Success(result.data);

                    case nameof(ERSConsts.ArBankStmtTypeList.ccb):

                        await _ccbRepository.UpdateStatusAsync(input.ids, input.newStatus, userid);
                        return ResultHelper.Success(result.data);

                    case nameof(ERSConsts.ArBankStmtTypeList.unified):

                        await _unifiedRepository.UpdateStatusAsync(input.ids, input.newStatus, userid);
                        return ResultHelper.Success(result.data);

                    default:
                        return ResultHelper.Error(result, "Invalid stmtType");
                }
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 依帳單類型查詢指定列目前的狀態（排除已刪除）
        /// </summary>
        private async Task<List<string>> QueryCurrentStatuses(string stmtType, List<Guid> ids)
        {
            List<Guid> idList = ids ?? new List<Guid>();
            switch (stmtType)
            {
                case nameof(ERSConsts.ArBankStmtTypeList.qr):
                    return (await _qrRepository.GetListAsync(x => idList.Contains(x.Id) && !x.isdeleted))
                        .Select(x => x.status).ToList();
                case nameof(ERSConsts.ArBankStmtTypeList.icbc):
                    return (await _icbcRepository.GetListAsync(x => idList.Contains(x.Id) && !x.isdeleted))
                        .Select(x => x.status).ToList();
                case nameof(ERSConsts.ArBankStmtTypeList.ccb):
                    return (await _ccbRepository.GetListAsync(x => idList.Contains(x.Id) && !x.isdeleted))
                        .Select(x => x.status).ToList();
                case nameof(ERSConsts.ArBankStmtTypeList.unified):
                    return (await _unifiedRepository.GetListAsync(x => idList.Contains(x.Id) && !x.isdeleted))
                        .Select(x => x.status).ToList();
                default:
                    return new List<string>();
            }
        }

        /// <summary>
        /// 無需開單只允許全部指定列皆存在且為未開單
        /// </summary>
        private static bool IsExemptAllowed(string newStatus, List<Guid> ids, List<string> currentStatuses)
        {
            string exempt = ERSConsts.ArPaymentBankStmtStatus.exempt.ToString();
            if (newStatus != exempt)
            {
                return true;
            }
            int requestedCount = ids?.Distinct().Count() ?? 0;
            if (requestedCount == 0 || currentStatuses.Count != requestedCount)
            {
                return false;
            }
            string unposted = ERSConsts.ArPaymentBankStmtStatus.unposted.ToString();
            return currentStatuses.All(status => status == unposted);
        }

        /// <summary>
        /// 上傳對賬單
        /// 根據 stmtType 讀取 Excel 並轉換到對應的 DTO，通過 ObjectMapper 轉換為 Entity
        /// </summary>
        public async Task<Result<List<ArBankStmtUploadErrorDto>>> UploadAsync(ArBankStmtUploadParamDto input, string userId)
        {
            var result = new Result<List<ArBankStmtUploadErrorDto>>();

            try
            {
                // 驗證參數
                if (input?.file == null)
                    return ResultHelper.Error(result, "File not provided");

                if (string.IsNullOrWhiteSpace(input.stmtType))
                    return ResultHelper.Error(result, "stmtType is required");

                if (string.IsNullOrWhiteSpace(input.company))
                    return ResultHelper.Error(result, "company is required");

                // 讀取 Excel 並導入
                using (var stream = input.file.OpenReadStream())
                {
                    var uploadRows = ReadExcelData(stream);
                    if (!uploadRows.Any())
                        return ResultHelper.Error(result, "No data found in Excel");

                    var errors = await ImportDataByType(input.stmtType, uploadRows, input.company, input.currency,userId);

                    return input.stmtType switch
                    {
                        nameof(ERSConsts.ArBankStmtTypeList.qr) =>
                            ResultHelper.Success(errors, BuildUploadErrorMessage("QrUploadError", errors)),

                        nameof(ERSConsts.ArBankStmtTypeList.icbc) =>
                            ResultHelper.Success(errors, BuildUploadErrorMessage("IcbcUploadError", errors)),

                        nameof(ERSConsts.ArBankStmtTypeList.ccb) =>
                            ResultHelper.Success(errors, BuildUploadErrorMessage("CcbUploadError", errors)),

                        nameof(ERSConsts.ArBankStmtTypeList.unified) =>
                            ResultHelper.Success(errors, BuildUploadErrorMessage("UnifiedUploadError", errors)),

                        _ => throw new InvalidOperationException($"Invalid stmtType: {input.stmtType}")
                    };
                }
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 下載對賬單 Excel
        /// </summary>
        public async Task<byte[]> GetArBankStmtExcel(Request<ArBankStmtQueryParamDto> request)
        {
            try
            {
                // 查詢數據
                var result = await QueryPageArBankStmt(request, true);

                if (result?.data == null)
                    return Array.Empty<byte>();

                var headers = GetExcelHeaders(request.data.stmtType).ToList();
                var dataRows = ExtractDataRows(result.data, request.data.stmtType);
                return NPOIHelper.CreateExcelBytes(headers, dataRows, "ArBankStmt");
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error generating Excel: {ex.Message}");
                return Array.Empty<byte>();
            }
        }

        #region Private Helper Methods

        /// <summary>
        /// 組合上傳失敗提示：失敗筆數與 Excel 列號（最多列出前 20 列）
        /// </summary>
        private string BuildUploadErrorMessage(string messageKey, List<ArBankStmtUploadErrorDto> errors)
        {
            var message = string.Format(L[messageKey], errors.Count);
            if (errors.Count == 0)
                return message;

            const int maxRows = 20;
            var distinctRows = errors.Select(e => e.rowNumber).Distinct().ToList();
            var rows = string.Join(", ", distinctRows.Take(maxRows));
            if (distinctRows.Count > maxRows)
                rows += "...";

            return $"{message}（{string.Format(L["UploadErrorRows"], rows)}）";
        }

        /// <summary>
        /// 讀取 Excel 數據 - 返回行數據列表
        /// </summary>
        private List<ArBankStmtUploadRow> ReadExcelData(Stream stream)
        {
            var rows = new List<ArBankStmtUploadRow>();

            var workbook = new XSSFWorkbook(stream);
            var sheet = workbook.GetSheetAt(0);

            // 從第二行開始讀取（第一行是 header）
            for (int i = 1; i <= sheet.LastRowNum; i++)
            {
                var row = sheet.GetRow(i);
                if (row == null) continue;

                var rowData = new List<string>();

                for (int j = 0; j < row.LastCellNum; j++)
                {
                    var cell = row.GetCell(j);
                    string cellValue = "";
                    
                    if (cell != null)
                    {
                        // 檢查是否是日期時間單元格（通過 CellType 和 DateFormat）
                        if (cell.CellType == CellType.Numeric)
                        {
                            try
                            {
                                // 使用 DateCellValue 直接獲取底層的日期時間值
                                // 這能繞過 Excel 的格式設置，取得完整的日期時間
                                if (DateUtil.IsCellDateFormatted(cell))
                                {
                                    var dateValue = cell.DateCellValue;
                                    if (dateValue.HasValue)
                                    {
                                        var dt = dateValue.Value;
                                        // 如果時間部分非零，則包含時間
                                        if (dt.Hour != 0 || dt.Minute != 0 || dt.Second != 0)
                                            cellValue = dt.ToString("yyyy/M/d hh:mm:ss tt");
                                        else
                                            cellValue = dt.ToString("yyyy/M/d");
                                    }
                                    else
                                    {
                                        cellValue = cell.ToString();
                                    }
                                }
                                else
                                {
                                    // 純數字，直接轉換
                                    cellValue = cell.ToString();
                                }
                            }
                            catch
                            {
                                // 如果日期轉換失敗，就用原始字符串表示
                                cellValue = cell.ToString();
                            }
                        }
                        else
                        {
                            // 其他類型（文本、公式等）直接轉換
                            cellValue = cell.ToString();
                        }
                    }
                    
                    rowData.Add(cellValue ?? "");
                }

                rows.Add(new ArBankStmtUploadRow { RowData = rowData, RowNumber = i + 1 });
            }

            return rows;
        }

        /// <summary>
        /// 根據帳單類型導入數據
        /// 基於 DTO 屬性順序進行反射映射
        /// </summary>
        private async Task<List<ArBankStmtUploadErrorDto>> ImportDataByType(string stmtType, List<ArBankStmtUploadRow> uploadRows, string company, string currency, string userId)
        {
            return stmtType switch
            {
                nameof(ERSConsts.ArBankStmtTypeList.qr) => 
                    await ImportGenericData<ArBankStmtQrQueryDto, ArBankStmtQr>(uploadRows, company, currency, userId, _qrRepository),
                
                nameof(ERSConsts.ArBankStmtTypeList.icbc) => 
                    await ImportGenericData<ArBankStmtIcbcQueryDto, ArBankStmtIcbc>(uploadRows, company, currency, userId, _icbcRepository),
                
                nameof(ERSConsts.ArBankStmtTypeList.ccb) => 
                    await ImportGenericData<ArBankStmtCcbQueryDto, ArBankStmtCcb>(uploadRows, company, currency, userId, _ccbRepository),
                
                nameof(ERSConsts.ArBankStmtTypeList.unified) => 
                    await ImportGenericData<ArBankStmtUnifiedQueryDto, ArBankStmtUnified>(uploadRows, company, currency, userId, _unifiedRepository),
                
                _ => throw new InvalidOperationException($"Invalid stmtType: {stmtType}")
            };
        }

        /// <summary>
        /// Key 值檢測：依資料表類型過濾掉檔案內重複與資料庫已存在的資料，回傳可新增的資料
        /// </summary>
        private async Task<List<TEntity>> checkKeyValueInsert<TEntity>(
            List<TEntity> dataList,
            Func<TEntity, int> rowNumberOf,
            List<ArBankStmtUploadErrorDto> errors) where TEntity : class
        {
            if (dataList == null || dataList.Count == 0)
                return dataList;

            object boxedList = dataList;

            if (boxedList is List<ArBankStmtQr> qrList)
            {
                var newList = await FilterExistingKeysAsync(
                    qrList,
                    e => e.icbcOrderNo,
                    batch => _qrRepository.GetExistingOrderNosAsync(batch.Select(e => e.icbcOrderNo).ToList()),
                    e => rowNumberOf((TEntity)(object)e),
                    errors);
                return (List<TEntity>)(object)newList;
            }

            // txnTime（分）+ balance
            if (boxedList is List<ArBankStmtIcbc> icbcList)
            {
                var newList = await FilterExistingKeysAsync(
                    icbcList,
                    ArBankStmtKeyBuilder.Icbc,
                    batch => _icbcRepository.GetExistingTxnTimeBalanceKeysAsync(batch),
                    e => rowNumberOf((TEntity)(object)e),
                    errors);
                return (List<TEntity>)(object)newList;
            }

            // detailNo
            if (boxedList is List<ArBankStmtCcb> ccbList)
            {
                var newList = await FilterExistingKeysAsync(
                    ccbList,
                    e => e.detailNo,
                    batch => _ccbRepository.GetExistingDetailNosAsync(batch.Select(e => e.detailNo).ToList()),
                    e => rowNumberOf((TEntity)(object)e),
                    errors);
                return (List<TEntity>)(object)newList;
            }

            // txnTime（分）+ ourAccount + amount
            if (boxedList is List<ArBankStmtUnified> unifiedList)
            {
                var company = unifiedList[0].company;
                var newList = await FilterExistingKeysAsync(
                    unifiedList,
                    ArBankStmtKeyBuilder.Unified,
                    batch => _unifiedRepository.GetExistingTxnTimeAccountAmountKeysAsync(company, batch),
                    e => rowNumberOf((TEntity)(object)e),
                    errors);
                return (List<TEntity>)(object)newList;
            }

            return dataList;
        }

        /// <summary>
        /// 過濾檔案內重複 Key（保留第一筆）與資料庫已存在的 Key；Key 為空白的資料不檢測
        /// findExistingKeys 接收一批資料，回傳其中資料庫已存在的 Key（格式須與 keySelector 一致）
        /// 被過濾的資料會以 Excel 列號記錄到 errors
        /// </summary>
        private async Task<List<T>> FilterExistingKeysAsync<T>(
            List<T> dataList,
            Func<T, string> keySelector,
            Func<List<T>, Task<HashSet<string>>> findExistingKeys,
            Func<T, int> rowNumberOf,
            List<ArBankStmtUploadErrorDto> errors)
        {
            var firstRowByKey = new Dictionary<string, int>();
            var distinctList = new List<T>();
            foreach (var e in dataList)
            {
                var key = keySelector(e);
                if (string.IsNullOrWhiteSpace(key))
                {
                    distinctList.Add(e);
                    continue;
                }

                if (firstRowByKey.TryAdd(key, rowNumberOf(e)))
                {
                    distinctList.Add(e);
                    continue;
                }

                errors.Add(new ArBankStmtUploadErrorDto
                {
                    rowNumber = rowNumberOf(e),
                    errorType = "DuplicateInFile",
                    keyValue = key,
                    duplicateOfRowNumber = firstRowByKey[key]
                });
            }

            var existingKeys = new HashSet<string>();
            var checkList = distinctList.Where(e => !string.IsNullOrWhiteSpace(keySelector(e)));
            // 分批查詢，避免 IN 條件過大
            foreach (var batch in checkList.Chunk(1000))
            {
                existingKeys.UnionWith(await findExistingKeys(batch.ToList()));
            }

            if (existingKeys.Any())
            {
                Logger.LogWarning($"{typeof(T).Name} skip existing keys: {string.Join(", ", existingKeys)}");
            }

            var result = new List<T>();
            foreach (var e in distinctList)
            {
                var key = keySelector(e);
                if (!string.IsNullOrWhiteSpace(key) && existingKeys.Contains(key))
                {
                    errors.Add(new ArBankStmtUploadErrorDto
                    {
                        rowNumber = rowNumberOf(e),
                        errorType = "DuplicateInDb",
                        keyValue = key
                    });
                    continue;
                }
                result.Add(e);
            }

            return result;
        }

        /// <summary>
        /// 泛型導入方法 - 根據 DTO 屬性順序映射 Excel 數據
        /// Excel 列順序應完全對應 DTO 屬性（id 和 isdeleted 除外）
        /// </summary>
        private async Task<List<ArBankStmtUploadErrorDto>> ImportGenericData<TDto, TEntity>(
            List<ArBankStmtUploadRow> uploadRows, 
            string company, 
            string currency,
            string userId,
            dynamic repository)
            where TDto : class, new()
            where TEntity : class, new()
        {
            var errors = new List<ArBankStmtUploadErrorDto>();
            if (!uploadRows.Any())
                return errors;

            var dtoList = new List<TDto>();
            var dtoRowNumbers = new List<int>();

            // 獲取 DTO 的所有屬性（過濾掉 id 和 isdeleted）
            var properties = typeof(TDto).GetProperties()
                .Where(p => 
                    p.Name != "id" && 
                    p.Name != "isdeleted" &&
                    p.Name != "currency" &&
                    p.Name != "rno" &&
                    p.Name != "status" &&
                    p.Name != "company" &&
                    p.CanWrite)
                .ToList();

            foreach (var row in uploadRows)
            {
                // 欄位是否都空值
                if (row.RowData.All(string.IsNullOrWhiteSpace))
                {
                    continue;
                }

                // 驗證字段數
                if (row.RowData.Count < properties.Count)
                {
                    Logger.LogWarning($"Row has {row.RowData.Count} fields, but {typeof(TDto).Name} requires {properties.Count + 1} fields");
                    errors.Add(new ArBankStmtUploadErrorDto { rowNumber = row.RowNumber, errorType = "InvalidFieldCount" });
                    continue;
                }

                try
                {
                    var dto = new TDto();
                    bool hasData = false;

                    // 索引 0 是序號列 (#)，跳過
                    for (int i = 0; i < properties.Count; i++)
                    {
                        var prop = properties[i];
                        var cellValue = row.RowData[i];
                        
                        if (string.IsNullOrWhiteSpace(cellValue))
                            continue;

                        try
                        {
                            hasData = true;
                            var convertedValue = ConvertValue(cellValue, prop.PropertyType);
                            prop.SetValue(dto, convertedValue);
                        }
                        catch (Exception ex)
                        {
                            Logger.LogWarning($"Error converting {prop.Name}: {ex.Message}");
                        }
                    }

                    if (!hasData)
                    {
                        errors.Add(new ArBankStmtUploadErrorDto { rowNumber = row.RowNumber, errorType = "ParseError" });
                        continue;
                    }

                    dtoList.Add(dto);
                    dtoRowNumbers.Add(row.RowNumber);
                }
                catch (Exception ex)
                {
                    Logger.LogWarning($"Error parsing row: {ex.Message}");
                    errors.Add(new ArBankStmtUploadErrorDto { rowNumber = row.RowNumber, errorType = "ParseError" });
                    continue;
                }
            }

            if (!dtoList.Any())
                return errors;

            // 轉換 DTO 到 Entity
            var entityList = _objectMapper.Map<List<TDto>, List<TEntity>>(dtoList);

            // 批量插入
            if (entityList.Any())
            {
                var now = DateTime.UtcNow;

                entityList.ForEach(entity =>
                {
                    typeof(TEntity).GetProperty("cdate")?.SetValue(entity, now);
                    typeof(TEntity).GetProperty("cuser")?.SetValue(entity, userId);
                    typeof(TEntity).GetProperty("company")?.SetValue(entity, company);
                    typeof(TEntity).GetProperty("currency")?.SetValue(entity, currency);
                    typeof(TEntity).GetProperty("status")?.SetValue(entity, "unposted");
                });

                // Key 值檢測，過濾重複資料後再批量插入（以 Entity 參考對應回 Excel 列號）
                var rowNumberByEntity = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);
                for (int i = 0; i < entityList.Count; i++)
                {
                    rowNumberByEntity[entityList[i]] = dtoRowNumbers[i];
                }

                entityList = await checkKeyValueInsert(entityList, e => rowNumberByEntity[e], errors);
                errors = errors.OrderBy(e => e.rowNumber).ToList();

                if (entityList.Any())
                {
                    await repository.InsertManyAsync(entityList);
                }
            }

            return errors;
        }

        /// <summary>
        /// 獲取 Excel Headers - 根據類型返回不同的欄位
        /// </summary>
        private string[] GetExcelHeaders(string stmtType)
        {
            return stmtType switch
            {
                nameof(ERSConsts.ArBankStmtTypeList.qr) => new[]
                {
                    "#", "Statement Date", "TXN Time", "Terminal ID", "ICBC Order No",
                    "3rd Party Order No", "Merchant Order No", "TXN Type", "Pay Type",
                    "Pay Method", "Merchant Extra", "Payer Bank", "DC Flag", "Card No",
                    "Merchant Custom Data", "Total Amount", "Paid Amount", "Fee Amount",
                    "Installment Fee", "Credit Amount", "Bonus Income", "Bonus Expense",
                    "Coupon Amount","RNO", "Status","Currency", "Company"
                },
                nameof(ERSConsts.ArBankStmtTypeList.icbc) => new[]
                {
                    "#", "Voucher No", "Our Account", "Counter Account", "TXN Time",
                    "DC Flag", "Debit Amount", "Credit Amount", "Counter Bank No",
                    "Summary", "Purpose", "Counter Name", "Balance", "Extra Info",
                    "RNO", "Status","Currency", "Company"
                },
                nameof(ERSConsts.ArBankStmtTypeList.ccb) => new[]
                {
                    "#", "TXN Time", "Debit Amount", "Credit Amount", "Balance",
                    "Currency", "Counter Name", "Counter Account", "Counter Bank",
                    "Post Date", "Summary", "Remark", "Detail No", "Corp Seq No",
                    "Voucher Type", "Voucher No", "Medium No", "RNO", "Status", "Company"
                },
                nameof(ERSConsts.ArBankStmtTypeList.unified) => new[]
                {
                    "#", "TXN Time", "Our Account", "Counter Account", "Payer Name",
                    "Pay Type", "Payer Bank", "DC Flag", "Currency", "Amount",
                    "Summary", "Remark", "RNO", "Status", "Company"
                },
                _ => new[] { "#" }
            };
        }

        /// <summary>
        /// 提取數據行 - 根據類型轉換到對應的 QueryDto 屬性
        /// </summary>
        private List<object[]> ExtractDataRows(ArBankStmtDto data, string stmtType)
        {
            var rows = new List<object[]>();
            int index = 0;

            switch (stmtType)
            {
                case nameof(ERSConsts.ArBankStmtTypeList.qr):
                    if (data.ArBankStmtQr != null)
                    {
                        foreach (var item in data.ArBankStmtQr)
                        {
                            rows.Add(new object[]
                            {
                                ++index, item.stmtDate, item.txnTime, item.terminalId,
                                item.icbcOrderNo, item.thirdPartyOrderNo, item.merchantOrderNo,
                                item.txnType, item.payType, item.payMethod, item.merchantExtra,
                                item.payerBank, item.dcFlag, item.cardNo, item.merchantCustomData,
                                item.totalAmount, item.paidAmount, item.feeAmount,
                                item.installmentFee, item.creditAmount, item.bonusIncome,
                                item.bonusExpense, item.couponAmount, item.rno, item.status,item.currency ,item.company
                            });
                        }
                    }
                    break;

                case nameof(ERSConsts.ArBankStmtTypeList.icbc):
                    if (data.ArBankStmtIcbe != null)
                    {
                        foreach (var item in data.ArBankStmtIcbe)
                        {
                            rows.Add(new object[]
                            {
                                ++index, item.voucherNo, item.ourAccount, item.counterAccount,
                                item.txnTime, item.dcFlag, item.debitAmount, item.creditAmount,
                                item.counterBankNo, item.summary, item.purpose, item.counterName,
                                item.balance, item.extraInfo,item.rno, item.status, item.currency, item.company
                            });
                        }
                    }
                    break;

                case nameof(ERSConsts.ArBankStmtTypeList.ccb):
                    if (data.ArBankStmtCc != null)
                    {
                        foreach (var item in data.ArBankStmtCc)
                        {
                            rows.Add(new object[]
                            {
                                ++index, item.txnTime, item.debitAmount, item.creditAmount,
                                item.balance, item.currency, item.counterName, item.counterAccount,
                                item.counterBank, item.postDate, item.summary, item.remark,
                                item.detailNo, item.corpSeqNo, item.voucherType, item.voucherNo,
                                item.mediumNo, item.rno, item.status, item.company
                            });
                        }
                    }
                    break;

                case nameof(ERSConsts.ArBankStmtTypeList.unified):
                    if (data.ArBankStmtUnified != null)
                    {
                        foreach (var item in data.ArBankStmtUnified)
                        {
                            rows.Add(new object[]
                            {
                                ++index, item.txnTime, item.ourAccount, item.counterAccount,
                                item.payerName, item.payType, item.payerBank, item.dcFlag,
                                item.currency, item.amount, item.summary, item.remark,
                                item.rno, item.status, item.company
                            });
                        }
                    }
                    break;
            }

            return rows;
        }

        /// <summary>
        /// 將字符串值轉換到目標類型
        /// </summary>
        private object ConvertValue(string value, Type targetType)
        {
            if (string.IsNullOrWhiteSpace(value))
                return targetType.IsValueType && Nullable.GetUnderlyingType(targetType) == null 
                    ? Activator.CreateInstance(targetType) 
                    : null;

            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            try
            {
                if (underlyingType == typeof(string))
                    return value;

                if (underlyingType == typeof(int))
                    return int.Parse(value);

                if (underlyingType == typeof(long))
                    return long.Parse(value);

                if (underlyingType == typeof(decimal))
                    return decimal.Parse(value);

                if (underlyingType == typeof(bool))
                    return bool.Parse(value);

                if (underlyingType == typeof(DateTime))
                    return ERS.Domain.Shared.Common.DateParseHelper.TryParseDateTime(value);

                if (underlyingType == typeof(Guid))
                    return Guid.Parse(value);

                return value;
            }
            catch (Exception ex)
            {
                Logger.LogWarning($"Failed to convert '{value}' to {targetType.Name}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Excel 上傳行數據結構
        /// </summary>
        private class ArBankStmtUploadRow
        {
            public List<string> RowData { get; set; }

            /// <summary>Excel 列號（標題列為 1）</summary>
            public int RowNumber { get; set; }
        }

        #endregion

        /// <summary>
        /// 取得 Excel 匯入數據
        /// </summary>
        public async Task<Result<ExcelDto<dynamic>>> GetArBankStmtExcelData(Request<ArBankStmtQueryParamDto> request)
        {
            var result = new Result<ExcelDto<dynamic>>();

            try
            {
                var queryResult = await QueryPageArBankStmt(request, true);
                
                if (queryResult?.data == null)
                    return ResultHelper.Error(result, "No data found");

                var excelDto = new ExcelDto<dynamic>
                {
                    header = GetExcelHeaders(request.data.stmtType),
                    body = ExtractDataRows(queryResult.data, request.data.stmtType)
                        .Select(row => (dynamic)row)
                        .ToList()
                };

                return ResultHelper.Success(result.data);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        private async Task<Result<ArBankStmtDto>> HandleQuery<TEntity, TDto>(
            Result<ArBankStmtDto> result,
            List<TEntity> data,
            int pageIndex,
            int pageSize,
            bool isExcel,
            Action<ArBankStmtDto, List<TDto>> setter)
        {
            int total = data.Count;
            // 下載需含查詢條件下全部資料，只有畫面查詢分頁
            if (!isExcel)
            {
                data = data
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            if (!data.Any())
            {
                return ResultHelper.Success(result.data, "Success", total);
            }

            var dtoList = _objectMapper.Map<List<TEntity>, List<TDto>>(data);

            setter(result.data, dtoList);

            return ResultHelper.Success(result.data,"Success", total);
        }

        /// <summary>
        /// 查詢已支付銀行單據（用於支付單據編輯）
        /// 根據支付方式查詢相應的已支付銀行單據
        /// </summary>
        public async Task<Result<ArBankStmtDto>> QueryPaidDocumentsAsync(ArBankStmtPaidDocumentsQueryDto queryParam)
        {
            Result<ArBankStmtDto> result = new()
            {
                data = new ArBankStmtDto()
            };

            try
            {
                if (string.IsNullOrWhiteSpace(queryParam?.PaymentMethod) ||
                    string.IsNullOrWhiteSpace(queryParam.PaymentDate) ||
                    string.IsNullOrWhiteSpace(queryParam.Company))
                {
                    return ResultHelper.Error(result, "Missing required parameters");
                }

                // 解析支付日期
                if (!DateTime.TryParse(queryParam.PaymentDate, out var paymentDate))
                {
                    return ResultHelper.Error(result, "Invalid payment date format");
                }

                // 根據支付方式查詢相應的單據
                switch (queryParam.PaymentMethod.ToUpper())
                {
                    case "QR":
                        return await QueryQrPaidDocuments(result, paymentDate, queryParam.slipCode, queryParam.Company);

                    case "REMIT":
                        return await QueryRemitPaidDocuments(result, paymentDate, queryParam.Company, queryParam.PayerName);

                    default:
                        return ResultHelper.Error(result, "Invalid payment method");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error querying paid documents: {ex.Message}");
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 查詢 QR 支付方式的已支付單據
        /// </summary>
        private async Task<Result<ArBankStmtDto>> QueryQrPaidDocuments(Result<ArBankStmtDto> result, DateTime paymentDate, string slipCode, string company)
        {
            var filtered = await _qrRepository.QueryPaidDocumentsAsync(paymentDate, slipCode, company);
            result.data.ArBankStmtQr = _objectMapper.Map<List<ArBankStmtQr>, List<ArBankStmtQrQueryDto>>(filtered);
            return ResultHelper.Success(result.data, "Success", filtered.Count);
        }

        /// <summary>
        /// 查詢 REMIT 支付方式的已支付單據（查詢 ICBC、CCB、Unified 三個表）
        /// </summary>
        private async Task<Result<ArBankStmtDto>> QueryRemitPaidDocuments(Result<ArBankStmtDto> result, DateTime paymentDate, string company, string payerName)
        {
            // 查詢 ICBC
            var filteredIcbc = await _icbcRepository.QueryPaidDocumentsAsync(paymentDate, company, payerName);
            result.data.ArBankStmtIcbe = _objectMapper.Map<List<ArBankStmtIcbc>, List<ArBankStmtIcbcQueryDto>>(filteredIcbc);

            // 查詢 CCB
            var filteredCcb = await _ccbRepository.QueryPaidDocumentsAsync(paymentDate, company, payerName);
            result.data.ArBankStmtCc = _objectMapper.Map<List<ArBankStmtCcb>, List<ArBankStmtCcbQueryDto>>(filteredCcb);

            // 查詢 Unified
            var filteredUnified = await _unifiedRepository.QueryPaidDocumentsAsync(paymentDate, company, payerName);
            result.data.ArBankStmtUnified = _objectMapper.Map<List<ArBankStmtUnified>, List<ArBankStmtUnifiedQueryDto>>(filteredUnified);

            var totalCount = filteredIcbc.Count + filteredCcb.Count + filteredUnified.Count;
            return ResultHelper.Success(result.data, "Success", totalCount);
        }

        /// <summary>
        /// Paid 繳款單送出時，將 rno 綁定至使用者選取的對帳單列
        /// </summary>
        public async Task<Result<string>> BindPaymentSlipRnoAsync(Guid stmtId, string rno)
        {
            Result<string> result = new Result<string> { data = string.Empty };
            if (stmtId == Guid.Empty || string.IsNullOrWhiteSpace(rno))
            {
                return ResultHelper.Error(result, "Invalid bind parameters");
            }

            // 前端 stmt_id 未帶來源表，依序查 QR／ICBC／CCB／Unified
            ArBankStmtQr qr = await _qrRepository.FindAsync(stmtId);
            if (qr != null)
            {
                return await BindPaymentSlipRnoInternal(
                    rno, 
                    value => { qr.rno = value; qr.status = ERSConsts.ArPaymentBankStmtStatus.posted.ToString(); }, 
                    () => _qrRepository.UpdateAsync(qr, true), result);
            }

            ArBankStmtIcbc icbc = await _icbcRepository.FindAsync(stmtId);
            if (icbc != null)
            {
                return await BindPaymentSlipRnoInternal(
                    rno, 
                    value => { icbc.rno = value; icbc.status = ERSConsts.ArPaymentBankStmtStatus.posted.ToString(); }, 
                    () => _icbcRepository.UpdateAsync(icbc, true), result);
            }

            ArBankStmtCcb ccb = await _ccbRepository.FindAsync(stmtId);
            if (ccb != null)
            {
                return await BindPaymentSlipRnoInternal(
                    rno, 
                    value => { ccb.rno = value; ccb.status = ERSConsts.ArPaymentBankStmtStatus.posted.ToString(); }, 
                    () => _ccbRepository.UpdateAsync(ccb, true), result);
            }

            ArBankStmtUnified unified = await _unifiedRepository.FindAsync(stmtId);
            if (unified != null)
            {
                return await BindPaymentSlipRnoInternal(
                    rno, 
                    value => { unified.rno = value; unified.status = ERSConsts.ArPaymentBankStmtStatus.posted.ToString(); }, 
                    () => _unifiedRepository.UpdateAsync(unified, true), result);
            }

            return ResultHelper.Error(result, "Bank statement not found");
        }

        /// <summary>
        /// 對帳單 rno 已有且不同則拒絕，避免一筆銀行明細綁兩張繳款單
        /// </summary>
        private async Task<Result<string>> BindPaymentSlipRnoInternal(
            string rno,
            Action<string> assignRno,
            Func<Task> updateAsync,
            Result<string> result)
        {
            assignRno(rno);
            await updateAsync();
            return ResultHelper.Success(result.data, result.message = rno);
        }

        /// <summary>
        /// 繳款單取消時釋放對帳單 rno（QR／ICBC／CCB／Unified 各表依單號清除）
        /// </summary>
        public async Task<Result<string>> UnbindPaymentSlipRnoAsync(string rno)
        {
            Result<string> result = new Result<string> { data = string.Empty };
            if (string.IsNullOrWhiteSpace(rno))
            {
                return ResultHelper.Error(result, "rno is required");
            }

            string paymentRno = rno.Trim();
            // 一張單可綁多筆同類對帳單；狀態需回 unposted，選取已繳款單據只列 unposted
            string unposted = ERSConsts.ArPaymentBankStmtStatus.unposted.ToString();
            int cleared = 0;

            List<ArBankStmtQr> qrs = await _qrRepository.GetListAsync(x => x.rno == paymentRno && !x.isdeleted);
            foreach (ArBankStmtQr qr in qrs)
            {
                qr.rno = null;
                qr.status = unposted;
                await _qrRepository.UpdateAsync(qr, true);
                cleared++;
            }

            List<ArBankStmtIcbc> icbcs = await _icbcRepository.GetListAsync(x => x.rno == paymentRno && !x.isdeleted);
            foreach (ArBankStmtIcbc icbc in icbcs)
            {
                icbc.rno = null;
                icbc.status = unposted;
                await _icbcRepository.UpdateAsync(icbc, true);
                cleared++;
            }

            List<ArBankStmtCcb> ccbs = await _ccbRepository.GetListAsync(x => x.rno == paymentRno && !x.isdeleted);
            foreach (ArBankStmtCcb ccb in ccbs)
            {
                ccb.rno = null;
                ccb.status = unposted;
                await _ccbRepository.UpdateAsync(ccb, true);
                cleared++;
            }

            List<ArBankStmtUnified> unifieds = await _unifiedRepository.GetListAsync(
                x => x.rno == paymentRno && !x.isdeleted);
            foreach (ArBankStmtUnified unified in unifieds)
            {
                unified.rno = null;
                unified.status = unposted;
                await _unifiedRepository.UpdateAsync(unified, true);
                cleared++;
            }

            return ResultHelper.Success(result.data, result.message = cleared.ToString());
        }

        /// <summary>
        /// 查詢對帳單實際繳款金額
        /// </summary>
        public async Task<Result<string>> GetActialAmount(ArPaymentDetailDto detailDto)
        {
            Result<string> result = new Result<string> { data = string.Empty };
            if (detailDto is null)
            {
                return ResultHelper.Error(result, "No data found");
            }

            // 先依 stmt_id 查已綁定的對帳單金額
            if (detailDto.stmt_id is Guid stmtId && stmtId != Guid.Empty)
            {
                decimal? stmtAmount = await FindStmtAmount(stmtId);
                if (stmtAmount.HasValue)
                {
                    return ResultHelper.Success(stmtAmount.Value.ToString(CultureInfo.InvariantCulture));
                }
            }

            // 再依 bank_account（; 分隔多帳號）加總富邦入帳金額
            if (!string.IsNullOrWhiteSpace(detailDto.bank_account))
            {
                List<string> accountList = _fubonDomainService.ParseBankAccounts(detailDto.bank_account).ToList();

                List<decimal> fubonAmounts = await (await _bankFubonRepository.GetQueryableAsync())
                    .AsNoTracking()
                    .Where(x => accountList.Contains(x.bank_account))
                    .Select(x => x.amount)
                    .ToListAsync();
                if (fubonAmounts.Count > 0)
                {
                    return ResultHelper.Success(fubonAmounts.Sum().ToString(CultureInfo.InvariantCulture));
                }
            }

            return ResultHelper.Error(result);
        }

        /// <summary>
        /// 工商對帳單固定銀行名稱
        /// </summary>
        public const string IcbcBankName = "中國工商銀行";

        /// <summary>
        /// 建設對帳單固定銀行名稱
        /// </summary>
        public const string CcbBankName = "中國建設銀行";

        /// <summary>
        /// 依對帳單所在資料表回傳非 TW 銀行名稱
        /// </summary>
        public async Task<string> ResolveMatchedBankName(Guid stmtId)
        {
            if (stmtId == Guid.Empty)
            {
                return string.Empty;
            }

            ArBankStmtQr qr = await _qrRepository.FindAsync(stmtId);
            if (qr != null)
            {
                return (qr.payerBank ?? string.Empty).Trim();
            }

            ArBankStmtIcbc icbc = await _icbcRepository.FindAsync(stmtId);
            if (icbc != null)
            {
                return IcbcBankName;
            }

            ArBankStmtCcb ccb = await _ccbRepository.FindAsync(stmtId);
            if (ccb != null)
            {
                return CcbBankName;
            }

            ArBankStmtUnified unified = await _unifiedRepository.FindAsync(stmtId);
            if (unified != null)
            {
                return (unified.payerBank ?? string.Empty).Trim();
            }

            return string.Empty;
        }


        /// <summary>
        /// 依對帳單所在資料表回傳非 TW 收款帳號
        /// </summary>
        public async Task<string> ResolveMatchedBankAccount(Guid stmtId)
        {
            if (stmtId == Guid.Empty)
            {
                return string.Empty;
            }

            ArBankStmtQr qr = await _qrRepository.FindAsync(stmtId);
            if (qr != null)
            {
                string thirdParty = (qr.thirdPartyOrderNo ?? string.Empty).Trim();
                if (!string.IsNullOrWhiteSpace(thirdParty))
                {
                    return thirdParty;
                }

                return (qr.cardNo ?? string.Empty).Trim();
            }

            ArBankStmtIcbc icbc = await _icbcRepository.FindAsync(stmtId);
            if (icbc != null)
            {
                return (icbc.ourAccount ?? string.Empty).Trim();
            }

            ArBankStmtCcb ccb = await _ccbRepository.FindAsync(stmtId);
            if (ccb != null)
            {
                return (ccb.counterAccount ?? string.Empty).Trim();
            }

            ArBankStmtUnified unified = await _unifiedRepository.FindAsync(stmtId);
            if (unified != null)
            {
                return (unified.ourAccount ?? string.Empty).Trim();
            }

            return string.Empty;
        }

        /// <summary>
        /// Ar_Paymeny_Detail 富邦入帳金額加總
        /// </summary>
        public async Task<decimal> GetFubonAmount(List<string> bankList)
        {
            var amount = await (await _bankFubonRepository.GetQueryableAsync())
                .Where(x => bankList.Contains(x.bank_account))
                .SumAsync(x => x.amount);

            return amount;
        }

        public async Task<Result<string>> fubonUpload(IFormFile file, string userid)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return ResultHelper.Error<string>(new Result<string>(),"File not provided");

                var dataList = new List<ArBankFubon>();

                using (var stream = file.OpenReadStream())
                {
                    var workbook = new XSSFWorkbook(stream);
                    var sheet = workbook.GetSheetAt(0);

                    // 從第二行開始讀取（第一行是 header）
                    for (int i = 1; i <= sheet.LastRowNum; i++)
                    {
                        var row = sheet.GetRow(i);
                        if (row == null) continue;

                        // 第一列：bank_account
                        var bankAccountCell = row.GetCell(0);
                        if (bankAccountCell == null || string.IsNullOrWhiteSpace(bankAccountCell.ToString()))
                            continue;

                        string bankAccount = bankAccountCell.ToString().Trim();

                        // 第二列：amount
                        var amountCell = row.GetCell(1);
                        if (amountCell == null)
                            continue;

                        decimal amount = 0;
                        try
                        {
                            if (amountCell.CellType == CellType.Numeric)
                            {
                                amount = Convert.ToDecimal(amountCell.NumericCellValue);
                            }
                            else
                            {
                                amount = decimal.Parse(amountCell.ToString());
                            }
                        }
                        catch
                        {
                            // 金額解析失敗，跳過此行
                            continue;
                        }

                        dataList.Add(new ArBankFubon
                        {
                            bank_account = bankAccount,
                            amount = amount,
                            line_content = $"1",
                            txn_time = DateTime.Now,
                            cdate = DateTime.Now,
                            cuser = userid,
                        });
                    }
                }

                if (!dataList.Any())
                    return ResultHelper.Error<string>(new Result<string>());

                // 處理新增或更新邏輯
                await _bankFubonRepository.InsertManyAsync(dataList);
                return ResultHelper.Success("Upload successful, " + dataList.Count + " records processed");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(new Result<string> (),ex.Message);
            }
        }

        /// <summary>
        /// 依 stmt_id 依序查 QR／ICBC／CCB／Unified 取入帳金額（欄位同開立頁選已繳款單據）
        /// </summary>
        private async Task<decimal?> FindStmtAmount(Guid stmtId)
        {
            ArBankStmtQr qr = await _qrRepository.FindAsync(stmtId);
            if (qr != null)
            {
                return qr.totalAmount;
            }

            ArBankStmtIcbc icbc = await _icbcRepository.FindAsync(stmtId);
            if (icbc != null)
            {
                return icbc.creditAmount;
            }

            ArBankStmtCcb ccb = await _ccbRepository.FindAsync(stmtId);
            if (ccb != null)
            {
                return ccb.creditAmount;
            }

            ArBankStmtUnified unified = await _unifiedRepository.FindAsync(stmtId);
            if (unified != null)
            {
                return unified.amount;
            }

            return null;
        }
    }
}
