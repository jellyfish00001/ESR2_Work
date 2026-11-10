using ERS.DTO;
using ERS.DTO.ArSysBarcode;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    /// <summary>
    /// 手機條碼主檔
    /// </summary>
    public class ArSysBarcodeDomainService : CommonDomainService, IArSysBarcodeDomainService
    {
        private static readonly Regex BarcodeRegex = new Regex(@"^/[0-9A-Z.+\-]{7}$", RegexOptions.Compiled);
        private readonly IRepository<ArSysBarcode, Guid> _barcodeRepository;
        private readonly IRepository<ArSysCharity, Guid> _charityRepository;
        private readonly IArPaymentHeadRepository _paymentHeadRepository;
        private readonly IEmployeeInfoRepository _employeeInfoRepository;
        private readonly IAuthDomainService _authDomainService;
        private readonly IObjectMapper _objectMapper;

        public ArSysBarcodeDomainService(
            IRepository<ArSysBarcode, Guid> barcodeRepository,
            IRepository<ArSysCharity, Guid> charityRepository,
            IArPaymentHeadRepository paymentHeadRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IAuthDomainService authDomainService,
            IObjectMapper objectMapper)
        {
            _barcodeRepository = barcodeRepository;
            _charityRepository = charityRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _authDomainService = authDomainService;
            _objectMapper = objectMapper;
            _paymentHeadRepository = paymentHeadRepository;
        }

        /// <summary>
        /// 查詢指定工號的手機條碼
        /// </summary>
        public async Task<Result<ArSysBarcodeDto>> GetMine(string emplid)
        {
            Result<ArSysBarcodeDto> result = new Result<ArSysBarcodeDto>();
            if (string.IsNullOrWhiteSpace(emplid))
            {
                return result;
            }
            ArSysBarcode entity = await _barcodeRepository.FirstOrDefaultAsync(x => x.emplid == emplid);
            if (entity != null)
            {
                result.data = _objectMapper.Map<ArSysBarcode, ArSysBarcodeDto>(entity);
            }
            return result;
        }

        /// <summary>
        /// 根據工號查詢手機條碼列表
        /// </summary>
        public async Task<Result<List<ArSysBarcodeDto>>> GetByEmplid(string emplid)
        {
            Result<List<ArSysBarcodeDto>> result = new Result<List<ArSysBarcodeDto>>()
            {
                data = new List<ArSysBarcodeDto>()
            };
            if (string.IsNullOrWhiteSpace(emplid))
            {
                return result;
            }
            List<ArSysBarcode> list = await _barcodeRepository.GetListAsync(x => x.emplid == emplid);
            List<ArSysBarcodeDto> dataDto = new List<ArSysBarcodeDto>();
            if (list != null && list.Count > 0)
            {
                dataDto = _objectMapper.Map<List<ArSysBarcode>, List<ArSysBarcodeDto>>(list);

                foreach (var item in dataDto)
                {
                    var charitydata = await _charityRepository.FirstOrDefaultAsync(x => x.status == "A" && x.charity_id == item.charity_id);
                    item.charity_descr = charitydata?.descr ?? string.Empty;
                }

                result.data = dataDto;
            }

            return result;
        }

        /// <summary>
        /// 有效愛心碼下拉
        /// </summary>
        public async Task<Result<List<ArSysCharityOptionDto>>> GetCharities()
        {
            Result<List<ArSysCharityOptionDto>> result = new Result<List<ArSysCharityOptionDto>>()
            {
                data = new List<ArSysCharityOptionDto>()
            };
            result.data = await QueryActiveCharities();
            return result;
        }

        /// <summary>
        /// 儲存登入者手機條碼
        /// </summary>
        public async Task<Result<string>> Save(ArSysBarcodeSaveDto request, string userId)
        {
            Result<string> result = new Result<string>();
            if (string.IsNullOrWhiteSpace(userId))
            {
                result.status = 2;
                result.message = L["EmplidNotExist"];
                return result;
            }
            string error = await ValidateSave(request, userId);
            if (!string.IsNullOrEmpty(error))
            {
                result.status = 2;
                result.message = error;
                return result;
            }
            await Upsert(userId, request, userId);
            result.message = L["SaveSuccessMsg"];
            return result;
        }

        /// <summary>
        /// 大量上傳：全檔驗證後再批次寫入
        /// </summary>
        public async Task<Result<string>> BatchUpload(IFormFile excelFile, string userId)
        {
            Result<string> result = new Result<string>();

            bool hasBarcodeRole = await _authDomainService.IsAuthRole(userId, new List<string> { "AR_Barcode" });
            if (!hasBarcodeRole)
            {
                result.status = 2;
                result.message = L["Unauthorized"];
                return result;
            }

            if (excelFile == null)
            {
                result.status = 2;
                result.message = L["UploadExcelFormatError"];
                return result;
            }
            if (excelFile.ContentType != "application/vnd.ms-excel"
                && excelFile.ContentType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                result.status = 2;
                result.message = L["UploadExcelFormatError"];
                return result;
            }

            List<(int rowIndex, string[] cells)> uploadRows = ReadUploadRows(excelFile);
            if (uploadRows == null)
            {
                result.status = 2;
                result.message = L["UploadExcelFormatError"];
                return result;
            }

            // 與畫面預設一致：捐贈／列印空白時帶入 N
            const string defaultYn = "N";
            List<(int rowIndex, string emplid, ArSysBarcodeSaveDto saveDto)> preparedRows =
                new List<(int, string, ArSysBarcodeSaveDto)>();
            List<string> errors = new List<string>();
            HashSet<string> emplids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<ArSysCharityOptionDto> charities = await QueryActiveCharities();
            HashSet<string> charityIds = charities.Select(x => x.charity_id).ToHashSet();

            foreach ((int rowIndex, string[] cells) in uploadRows)
            {
                string emplid = GetUploadCell(cells, 0);
                string barcodeId = GetUploadCell(cells, 1);
                string donate = GetUploadCell(cells, 2).ToUpper();
                string charityId = GetUploadCell(cells, 3);
                string print = GetUploadCell(cells, 4).ToUpper();

                if (string.IsNullOrEmpty(donate))
                {
                    donate = defaultYn;
                }
                if (string.IsNullOrEmpty(print))
                {
                    print = defaultYn;
                }

                bool hasRowError = false;
                if (string.IsNullOrEmpty(emplid))
                {
                    errors.Add(String.Format(L["UploadExcelFormatError"], rowIndex, "EmplID", L["EmplidNotExist"]));
                    hasRowError = true;
                }
                else if (!emplids.Add(emplid))
                {
                    errors.Add(String.Format(L["UploadExcelFormatError"], rowIndex, "EmplID", emplid));
                    hasRowError = true;
                }
                else if (!await _employeeInfoRepository.EmpIsExist(emplid))
                {
                    errors.Add(String.Format(L["UploadExcelFormatError"], rowIndex, "EmplID", L["EmplidNotExist"]));
                    hasRowError = true;
                }

                ArSysBarcodeSaveDto saveDto = new ArSysBarcodeSaveDto
                {
                    barcode_id = barcodeId,
                    donate_indicator = donate,
                    charity_id = charityId,
                    print_indicator = print
                };
                List<(string column, string detail)> fieldErrors = ValidateFieldsAll(saveDto, charityIds);
                if (fieldErrors.Count > 0)
                {
                    foreach ((string column, string detail) fieldError in fieldErrors)
                    {
                        errors.Add(String.Format(L["UploadExcelFormatError"], rowIndex, fieldError.column, fieldError.detail));
                    }
                    hasRowError = true;
                }
                if (hasRowError)
                {
                    continue;
                }
                preparedRows.Add((rowIndex, emplid, saveDto));
            }

            if (errors.Count > 0)
            {
                result.status = 2;
                result.message = string.Join("\n", errors);
                return result;
            }

            foreach ((int rowIndex, string emplid, ArSysBarcodeSaveDto saveDto) item in preparedRows)
            {
                await Upsert(item.emplid, item.saveDto, userId);
            }
            result.message = L["SaveSuccessMsg"];
            return result;
        }

        /// <summary>
        /// 單筆儲存前驗證工號與欄位
        /// </summary>
        private async Task<string> ValidateSave(ArSysBarcodeSaveDto request, string emplid)
        {
            if (!await _employeeInfoRepository.EmpIsExist(emplid))
            {
                return L["EmplidNotExist"];
            }
            List<ArSysCharityOptionDto> charities = await QueryActiveCharities();
            HashSet<string> charityIds = charities.Select(x => x.charity_id).ToHashSet();
            return ValidateFields(request, charityIds);
        }

        /// <summary>
        /// 驗證條碼格式、Y/N 標識與愛心碼（回傳第一個錯誤）
        /// </summary>
        private string ValidateFields(ArSysBarcodeSaveDto request, HashSet<string> charityIds)
        {
            List<(string column, string detail)> errors = ValidateFieldsAll(request, charityIds);
            if (errors.Count == 0)
            {
                return null;
            }
            // detail 可能為空字串（如捐贈 Y 未填愛心碼），需帶欄位名避免被視為驗證通過
            return $"{errors[0].column}: {errors[0].detail}";
        }

        /// <summary>
        /// 驗證條碼格式、Y/N 標識與愛心碼（彙整全部欄位錯誤）
        /// </summary>
        private List<(string column, string detail)> ValidateFieldsAll(ArSysBarcodeSaveDto request, HashSet<string> charityIds)
        {
            List<(string column, string detail)> errors = new List<(string, string)>();
            if (request == null)
            {
                errors.Add(("BarcodeID", L["FormatError"]));
                return errors;
            }
            string barcode = "";
            if (request.barcode_id != null)
            {
                barcode = request.barcode_id.Trim();
            }
            string donate = "";
            if (request.donate_indicator != null)
            {
                donate = request.donate_indicator.Trim().ToUpper();
            }
            string print = "";
            if (request.print_indicator != null)
            {
                print = request.print_indicator.Trim().ToUpper();
            }
            // 捐贈發票為 Y 時列印發票一律 N
            if (donate == "Y")
            {
                print = "N";
            }
            string charity = "";
            if (request.charity_id != null)
            {
                charity = request.charity_id.Trim();
            }
            if (!BarcodeRegex.IsMatch(barcode))
            {
                errors.Add(("BarcodeID", barcode));
            }
            if (donate != "Y" && donate != "N")
            {
                errors.Add(("DonateIndicator", donate));
            }
            if (print != "Y" && print != "N")
            {
                errors.Add(("PrintIndicator", print));
            }
            if (donate == "Y")
            {
                if (string.IsNullOrEmpty(charity) || !charityIds.Contains(charity))
                {
                    errors.Add(("CharityID", charity));
                }
            }
            if (errors.Count > 0)
            {
                return errors;
            }
            request.barcode_id = barcode;
            request.donate_indicator = donate;
            request.print_indicator = print;
            request.charity_id = "";
            if (donate == "Y")
            {
                request.charity_id = charity;
            }
            return errors;
        }

        /// <summary>
        /// 依 emplid 新增或更新，並重置 reported_flag 為 N
        /// </summary>
        private async Task Upsert(string emplid, ArSysBarcodeSaveDto request, string operatorId)
        {
            DateTime now = DateTime.Now;
            string charityId = "";
            if (request.charity_id != null)
            {
                charityId = request.charity_id;
            }
            ArSysBarcode entity = await _barcodeRepository.FirstOrDefaultAsync(x => x.emplid == emplid);
            if (entity == null)
            {
                entity = new ArSysBarcode
                {
                    emplid = emplid,
                    barcode_id = request.barcode_id,
                    donate_indicator = request.donate_indicator,
                    charity_id = charityId,
                    print_indicator = request.print_indicator,
                    reported_flag = "N",
                    cuser = operatorId,
                    muser = operatorId,
                    cdate = now,
                    mdate = now
                };
                await _barcodeRepository.InsertAsync(entity);
                return;
            }
            entity.barcode_id = request.barcode_id;
            entity.donate_indicator = request.donate_indicator;
            entity.charity_id = charityId;
            entity.print_indicator = request.print_indicator;
            entity.reported_flag = "N";
            entity.muser = operatorId;
            entity.mdate = now;
            await _barcodeRepository.UpdateAsync(entity);

            //var arPaymentHead = await _paymentHeadRepository.GetUserAndStatusAsyncList(emplid, ERSConsts.FormStatus.Temporary.ToValue());
            //if (arPaymentHead != null)
            //{
            //    foreach (var headdata in arPaymentHead)
            //    {
            //        headdata.mobile_barcode = request.barcode_id;
            //        headdata.donate_invoice = request.donate_indicator;
            //        headdata.print_invoice = request.print_indicator;
            //        headdata.charity_id = charityId; 
            //        headdata.muser = operatorId;
            //        headdata.mdate = now;
            //    }
            //}
            //await _paymentHeadRepository.UpdateManyAsync(arPaymentHead);
        }

        /// <summary>
        /// 查詢有效且生效日符合的愛心碼（同 charity_id 取最新 effdt）
        /// </summary>
        private async Task<List<ArSysCharityOptionDto>> QueryActiveCharities()
        {
            DateTime today = DateTime.Today;
            List<ArSysCharity> list = await _charityRepository.GetListAsync(x => x.status == "A");
            return list
                .Where(x => !x.effdt.HasValue || x.effdt.Value.Date <= today)
                .GroupBy(x => x.charity_id)
                .Select(g => g.OrderByDescending(x => x.effdt ?? DateTime.MinValue).First())
                .OrderBy(x => x.charity_id)
                .Select(x => new ArSysCharityOptionDto
                {
                    charity_id = x.charity_id,
                    descr = x.descr
                })
                .ToList();
        }

        /// <summary>
        /// 讀取上傳列：必填欄空白但仍有其他欄位時也納入，並保留 Excel 列號
        /// </summary>
        private static List<(int rowNo, string[] cells)> ReadUploadRows(IFormFile excelFile)
        {
            const int columnCount = 5;
            IWorkbook workbook = WorkbookFactory.Create(excelFile.OpenReadStream());
            ISheet sheet = workbook.GetSheetAt(0);
            IRow headerRow = sheet.GetRow(0);
            if (headerRow == null || headerRow.LastCellNum < columnCount)
            {
                return null;
            }

            List<(int rowNo, string[] cells)> rows = new List<(int, string[])>();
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
    }
}
