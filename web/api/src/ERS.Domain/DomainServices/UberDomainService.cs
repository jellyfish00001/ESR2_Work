using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ERS.Application.Contracts.DTO.PapreSign;
using ERS.DomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.BDCompanyCategory;
using ERS.DTO.PapreSign;
using ERS.DTO.UberFare;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.Entities.Uber;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using ERS.Model;
using ERS.UberToERS;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NPOI.POIFS.Crypt.Dsig;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SharpCifs.Util.Sharpen;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Uow;

namespace ERS.Domain.DomainServices
{
    public class UberDomainService : CommonDomainService, IUberDomainService
    {

        private IRepository<BDForm, Guid> _bdformRepository;
        private IApprovalFlowDomainService _iApprovalFlowDomainService;
        private IUberTransactionalDayRepository _UberTransactionalDayRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IAutoNoRepository _autoNoRepository;
        private ICashHeadRepository _cashHeadRepository;
        private ICashDetailRepository _cashDetailRepository;
        private ICashAmountRepository _cashAmountRepository;
        private IBDCompanyCategoryRepository _bDCompanyCategoryRepository;
        private IBDCompanySiteRepository _bDCompanySiteRepository;
        private IHolidayRepository _holidayRepository;
        private IObjectMapper _objectMapper;
        private IApprovalFlowRepository _approvalFlowRepository;
        private ICashFileRepository _cashfileRepository;
        private IMinioDomainService _minioDomainService;
        private IMinioRepository _MinioRepository;
        private IMailDomainService _mailDomainService;
        private IUberMonthRawRepository _uberMonthRawRepository;
        private IUberMonthlyStatusRepository _uberMonthlyStatusRepository;
        private IUberMonthlyStatusDetailRepository _uberMonthlyStatusDetailRepository;
        private IConfiguration _configuration;
        private IUberGroupRepository _uberGroupRepository;
        private IBDBuslineRepository _bDBuslineRepository;
        private IUberWitravelSignlistRepository _uberWitravelSignlistRepository;
        private IAuthUserRoleRepository _authUserRoleRepository;
        private IProxyRepository _proxyRepository;
        private IEmpOrgRepository _EmpOrgRepository;

        public UberDomainService
        (
            IRepository<BDForm, Guid> bdformRepository,
            IUberTransactionalDayRepository UberTransactionalDayRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IAutoNoRepository autoNoRepository,
            ICashHeadRepository cashHeadRepository,
            ICashDetailRepository cashDetailRepository,
            IApprovalFlowDomainService approvalFlowDomainService,
            IBDCompanyCategoryRepository bDCompanyCategoryRepository,
            IBDCompanySiteRepository bDCompanySiteRepository,
            IObjectMapper objectMapper,
            ICashAmountRepository cashAmountRepository,
            IHolidayRepository holidayRepository,
            IApprovalFlowRepository approvalFlowRepository,
            ICashFileRepository cashFileRepository,
            IMinioDomainService minioDomainService,
            IMinioRepository minioRepository,
            IMailDomainService mailDomainService,
            IUberMonthRawRepository uberMonthRawRepository,
            IUberMonthlyStatusRepository uberMonthlyStatusRepository,
            IUberMonthlyStatusDetailRepository uberMonthlyStatusDetailRepository,
            IConfiguration configuration,
            IUberGroupRepository uberGroupRepository,
            IBDBuslineRepository bDBuslineRepository,
            IUberWitravelSignlistRepository uberWitravelSignlistRepository,
            IAuthUserRoleRepository authUserRoleRepository,
            IProxyRepository proxyRepository,
            IEmpOrgRepository empOrgRepository
        )
        {
            _bdformRepository = bdformRepository;
            _UberTransactionalDayRepository = UberTransactionalDayRepository;
            _EmployeeInfoRepository = employeeInfoRepository;
            _autoNoRepository = autoNoRepository;
            _cashHeadRepository = cashHeadRepository;
            _cashDetailRepository = cashDetailRepository;
            _iApprovalFlowDomainService = approvalFlowDomainService;
            _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
            _bDCompanySiteRepository = bDCompanySiteRepository;
            _objectMapper = objectMapper;
            _cashAmountRepository = cashAmountRepository;
            _holidayRepository = holidayRepository;
            _approvalFlowRepository = approvalFlowRepository;
            _cashfileRepository = cashFileRepository;
            _minioDomainService = minioDomainService;
            _MinioRepository = minioRepository;
            _mailDomainService = mailDomainService;
            _uberMonthRawRepository = uberMonthRawRepository;
            _uberMonthlyStatusRepository = uberMonthlyStatusRepository;
            _uberMonthlyStatusDetailRepository = uberMonthlyStatusDetailRepository;
            _configuration = configuration;
            _uberGroupRepository = uberGroupRepository;
            _bDBuslineRepository = bDBuslineRepository;
            _uberWitravelSignlistRepository = uberWitravelSignlistRepository;
            _authUserRoleRepository = authUserRoleRepository;
            _proxyRepository = proxyRepository;
            _EmpOrgRepository = empOrgRepository;
        }

        [UnitOfWork]
        public async Task RejectMail()
        {
            Console.WriteLine("Get CashHead formcode is CASH_UBER ");

            // 暫存.待簽核.未來簽核 狀態
            List<string> statusList = new List<string>
            {
                ERSConsts.FormStatus.Temporary.ToValue(),
                ERSConsts.FormStatus.PendingApproval.ToValue(),
                ERSConsts.FormStatus.FutureApproval.ToValue()
            };

            // 抓取 CASH_UBER 單據
            List<CashHead> toRejectList = (await _cashHeadRepository.WithDetailsAsync())
                .Where(w => w.formcode == ERSConsts.FormCode.CASH_UBER.ToString() && statusList.Contains(w.status))
                .ToList();

            if (toRejectList == null || !toRejectList.Any())
            {
                Console.WriteLine("No uber receipt Data.");
                return;
            }

            try
            {
                var mailParams = new List<MailParam>();

                foreach (CashHead reject in toRejectList)
                {
                    // 確認簽核流程
                    ApprovalFlow approvalflowdata = await _approvalFlowRepository.GetApprovalFlowByRnoStatus(reject.rno, reject.status);

                    if (approvalflowdata is null)
                    {
                        Console.WriteLine($"No approval process information or cdate is null: rno - {reject.rno}");
                        continue; // 跳出迴圈
                    }

                    // 計算日期到下個月五號還有幾天
                    int roundedDays = await CalculateDaysDifference(reject.cdate.Value.Date);

                    // 如果時間天數符合要求，加入待處理的郵件列表 (月底前 15天 12天 小於3天前)
                    if (roundedDays == 20 || roundedDays == 12 || roundedDays <= 8)
                    {
                        mailParams.Add(new MailParam
                        {
                            rno = approvalflowdata.rno,
                            signUser = approvalflowdata.aassignedemplid,
                            company = approvalflowdata.company,
                        });
                    }
                }

                // 將收集好的郵件參數進行批量處理
                foreach (var param in mailParams)
                {
                    await _mailDomainService.RemindMail(param);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Reject Mail: {ex.Message}");
                throw;
            }

            return;
        }

        [UnitOfWork]
        public async Task TransactionToReject()
        {
            Console.WriteLine("Get CashHead formcode is CASH_UBER ");

            // 暫存.待簽核.未來簽核 狀態
            List<string> statusList = new List<string>
            {
                ERSConsts.FormStatus.Temporary.ToValue(),
                ERSConsts.FormStatus.PendingApproval.ToValue(),
                ERSConsts.FormStatus.FutureApproval.ToValue()
            };

            // 計算當前月份的前一個月
            DateTime currentDate = DateTime.Now;
            DateTime previousMonth = new DateTime(currentDate.Year, currentDate.Month, 1).AddMonths(-1);

            // 抓取 CASH_UBER 前一個月單據
            List<CashHead> toRejectList = (await _cashHeadRepository.WithDetailsAsync())
                .Where(w => w.formcode == ERSConsts.FormCode.CASH_UBER.ToString() && statusList.Contains(w.status) && w.cdate.HasValue &&
                            w.cdate.Value.Year == previousMonth.Year && w.cdate.Value.Month == previousMonth.Month)
                .ToList();

            if (toRejectList == null || !toRejectList.Any())
            {
                Console.WriteLine("No transactions to reject.");
                return;
            }

            Console.WriteLine("Automatically reject documents on the 5th of each month");
            try
            {
                foreach (CashHead toReject in toRejectList)
                {
                    ProcessFlowDto rejectData = new ProcessFlowDto
                    {
                        rno = toReject.rno,
                        approverEmplid = "system",
                        comment = "The system is arranged on the 5th of each month",
                        paperSign = false
                    };

                    // 駁回單據
                    await _iApprovalFlowDomainService.ProgramJobReject(rejectData);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Transaction To Reject: {ex.Message}");
                throw;
            }
        }

        [UnitOfWork]
        public async Task MonthlyData()
        {
            List<UberMonthlyStatus> ubermonthlyStatus = (await _uberMonthlyStatusRepository.GetUberMonthQuery()).Where(w => w.status == null).ToList();
            if (ubermonthlyStatus == null || !ubermonthlyStatus.Any())
            {
                Console.WriteLine("No monthly data");
                return;
            }

            foreach (var data in ubermonthlyStatus)
            {
                List<UberMonthRaw> uberMonthRaws = await _uberMonthRawRepository.GetUberMonthByfileName(data.FileName, ERSConsts.Job_Name_MonthyJob, data.company);
                if (uberMonthRaws == null || !uberMonthRaws.Any())
                {
                    Console.WriteLine($"No raw data for file: {data.FileName}");
                    continue;
                }

                await CheckGroupStatus(uberMonthRaws, data);
            }
        }

        async Task<int> CalculateDaysDifference(DateTime cdate)
        {
            // 計算 cdate 的下一個月的 5 號日期
            DateTime nextMonthFifth = new DateTime(cdate.Year, cdate.Month, 5).AddMonths(1).Date;

            // 計算月份間距
            int monthDifference = (nextMonthFifth.Year - cdate.Year) * 12 + (nextMonthFifth.Month - cdate.Month);

            // 如果月份不同，按跨月份日數計算
            if (monthDifference > 0)
            {
                // 起始月剩餘天數
                int daysUntilEndOfMonth = DateTime.DaysInMonth(cdate.Year, cdate.Month) - cdate.Day;

                // 結束月的過去天數
                int daysFromStartOfMonth = nextMonthFifth.Day;

                // 合計天數差
                return daysUntilEndOfMonth + daysFromStartOfMonth;
            }
            else
            {
                // 同月情況，直接計算天數差
                return (nextMonthFifth - cdate).Days;
            }
        }

        public async Task<XSSFWorkbook> DownloadUberTransactional(Request<QueryUberTransactionalDto> request)
        {
            Result<List<UberTransactionalDayDto>> result = await GetUberTransactional(request, true);
            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet");
            if (result != null && result.data.Count() > 0)
            {
                for (int i = 0; i < result.data.Count; i++)
                {
                    IRow dataRow = sheet.CreateRow(i + 1);
                    dataRow.CreateCell(0).SetCellValue(result.data[i].TripId?.ToString());
                    dataRow.CreateCell(1).SetCellValue(result.data[i].RequestDate.ToString());
                    dataRow.CreateCell(2).SetCellValue(result.data[i].City?.ToString());
                    dataRow.CreateCell(3).SetCellValue(result.data[i].PickupAddress?.ToString());
                    dataRow.CreateCell(4).SetCellValue(result.data[i].DropOffAddress?.ToString());
                    dataRow.CreateCell(5).SetCellValue(result.data[i].TransactionTimestamp?.ToString());
                    dataRow.CreateCell(6).SetCellValue(result.data[i].RequestDateUtc?.ToString());
                    dataRow.CreateCell(7).SetCellValue(result.data[i].RequestTimeUtc?.ToString());
                    dataRow.CreateCell(8).SetCellValue(result.data[i].RequestDate?.ToString());
                    dataRow.CreateCell(9).SetCellValue(result.data[i].RequestTime?.ToString());
                    dataRow.CreateCell(10).SetCellValue(result.data[i].DropOffDateUtc?.ToString());
                    dataRow.CreateCell(11).SetCellValue(result.data[i].DropOffTimeUtc?.ToString());
                    dataRow.CreateCell(12).SetCellValue(result.data[i].DropOffDate?.ToString());
                    dataRow.CreateCell(13).SetCellValue(result.data[i].DropOffTime?.ToString());
                    dataRow.CreateCell(14).SetCellValue(result.data[i].RequestTimezoneOffsetFromUtc?.ToString());
                    dataRow.CreateCell(15).SetCellValue(result.data[i].FirstName?.ToString());
                    dataRow.CreateCell(16).SetCellValue(result.data[i].LastName?.ToString());
                    dataRow.CreateCell(17).SetCellValue(result.data[i].Email?.ToString());
                    dataRow.CreateCell(18).SetCellValue(result.data[i].EmployeeId?.ToString());
                    dataRow.CreateCell(19).SetCellValue(result.data[i].Service?.ToString());
                    dataRow.CreateCell(20).SetCellValue(result.data[i].Distance?.ToString());
                    dataRow.CreateCell(21).SetCellValue(result.data[i].Duration?.ToString());
                    dataRow.CreateCell(22).SetCellValue(result.data[i].ExpenseCode?.ToString());
                    dataRow.CreateCell(23).SetCellValue(result.data[i].ExpenseMemo?.ToString());
                    dataRow.CreateCell(24).SetCellValue(result.data[i].Invoices?.ToString());
                    dataRow.CreateCell(25).SetCellValue(result.data[i].Program?.ToString());
                    dataRow.CreateCell(26).SetCellValue(result.data[i].Group?.ToString());
                    dataRow.CreateCell(27).SetCellValue(result.data[i].PaymentMethod?.ToString());
                    dataRow.CreateCell(28).SetCellValue(result.data[i].TransactionType?.ToString());
                    dataRow.CreateCell(29).SetCellValue(result.data[i].FareInLocalCurrency?.ToString());
                    dataRow.CreateCell(30).SetCellValue(result.data[i].TaxesInLocalCurrency?.ToString());
                    dataRow.CreateCell(31).SetCellValue(result.data[i].TipInLocalCurrency?.ToString());
                    dataRow.CreateCell(32).SetCellValue(result.data[i].TransactionAmountInLocalCurrency?.ToString());
                    dataRow.CreateCell(33).SetCellValue(result.data[i].LocalCurrencyCode?.ToString());
                    dataRow.CreateCell(34).SetCellValue(result.data[i].FareInHomeCurrency?.ToString());
                    dataRow.CreateCell(35).SetCellValue(result.data[i].TaxesInHomeCurrency?.ToString());
                    dataRow.CreateCell(36).SetCellValue(result.data[i].TipInHomeCurrency?.ToString());
                    dataRow.CreateCell(37).SetCellValue(result.data[i].TransactionAmountInHomeCurrency?.ToString());
                    dataRow.CreateCell(38).SetCellValue(result.data[i].EstimatedServiceAndTechnologyFee?.ToString());
                    dataRow.CreateCell(39).SetCellValue(result.data[i].rno?.ToString());
                    string signStatus = result.data[i].SignStatus;
                    string signStatusLocalizationKey = signStatus == ERSConsts.FormStatus.Temporary.ToValue()
                        ? "uber_not_submitted"
                        : signStatus;
                    string signStatusLabel = string.IsNullOrEmpty(signStatus)
                        ? string.Empty
                        : L[signStatusLocalizationKey];
                    dataRow.CreateCell(40).SetCellValue(signStatusLabel);
                }
            }
            else
            {
                IRow dataRow = sheet.CreateRow(0);
            }
            IRow rowHeader = sheet.CreateRow(0);
            rowHeader.CreateCell(0).SetCellValue(L["TripId"]);
            rowHeader.CreateCell(1).SetCellValue(L["RequestDate"]);
            rowHeader.CreateCell(2).SetCellValue(L["City"]);
            rowHeader.CreateCell(3).SetCellValue(L["PickupAddress"]);
            rowHeader.CreateCell(4).SetCellValue(L["DropOffAddress"]);
            rowHeader.CreateCell(5).SetCellValue(L["TransactionTimestamp"]);
            rowHeader.CreateCell(6).SetCellValue(L["RequestDateUtc"]);
            rowHeader.CreateCell(7).SetCellValue(L["RequestTimeUtc"]);
            rowHeader.CreateCell(8).SetCellValue(L["RequestDateLocal"]);
            rowHeader.CreateCell(9).SetCellValue(L["RequestTimeLocal"]);
            rowHeader.CreateCell(10).SetCellValue(L["DropOffDateUtc"]);
            rowHeader.CreateCell(11).SetCellValue(L["DropOffTimeUtc"]);
            rowHeader.CreateCell(12).SetCellValue(L["DropOffDate"]);
            rowHeader.CreateCell(13).SetCellValue(L["DropOffTime"]);
            rowHeader.CreateCell(14).SetCellValue(L["RequestTimezoneOffsetFromUtc"]);
            rowHeader.CreateCell(15).SetCellValue(L["FirstName"]);
            rowHeader.CreateCell(16).SetCellValue(L["LastName"]);
            rowHeader.CreateCell(17).SetCellValue(L["Email"]);
            rowHeader.CreateCell(18).SetCellValue(L["EmployeeId"]);
            rowHeader.CreateCell(19).SetCellValue(L["Service"]);
            rowHeader.CreateCell(20).SetCellValue(L["Distance"]);
            rowHeader.CreateCell(21).SetCellValue(L["Duration"]);
            rowHeader.CreateCell(22).SetCellValue(L["ExpenseCode"]);
            rowHeader.CreateCell(23).SetCellValue(L["ExpenseMemo"]);
            rowHeader.CreateCell(24).SetCellValue(L["Invoices"]);
            rowHeader.CreateCell(25).SetCellValue(L["Program"]);
            rowHeader.CreateCell(26).SetCellValue(L["Group"]);
            rowHeader.CreateCell(27).SetCellValue(L["UberPaymentMethod"]);
            rowHeader.CreateCell(28).SetCellValue(L["TransactionType"]);
            rowHeader.CreateCell(29).SetCellValue(L["FareInLocalCurrency"]);
            rowHeader.CreateCell(30).SetCellValue(L["TaxesInLocalCurrency"]);
            rowHeader.CreateCell(31).SetCellValue(L["TipInLocalCurrency"]);
            rowHeader.CreateCell(32).SetCellValue(L["TransactionAmountInLocalCurrency"]);
            rowHeader.CreateCell(33).SetCellValue(L["LocalCurrencyCode"]);
            rowHeader.CreateCell(34).SetCellValue(L["FareInHomeCurrency"]);
            rowHeader.CreateCell(35).SetCellValue(L["TaxesInHomeCurrency"]);
            rowHeader.CreateCell(36).SetCellValue(L["TipInHomeCurrency"]);
            rowHeader.CreateCell(37).SetCellValue(L["TransactionAmountInHomeCurrency"]);
            rowHeader.CreateCell(38).SetCellValue(L["EstimatedServiceAndTechnologyFee"]);
            rowHeader.CreateCell(39).SetCellValue(L["rno"]);
            rowHeader.CreateCell(40).SetCellValue(L["SignStatus"]);
            return workbook;
        }

        /// <summary>
        /// 依 rno 查詢單筆 Uber 日結資料 (提供前端金額異常提醒使用)
        /// 只有真的查到同 TripId、金額互為正負的對應那一筆才回傳成功
        /// </summary>
        public async Task<Result<UberTransactionalDayDto>> GetUberdayQueryByRno(string rno)
        {
            var result = new Result<UberTransactionalDayDto>()
            {
                data = new UberTransactionalDayDto()
            };

            if (string.IsNullOrEmpty(rno))
            {
                return ResultHelper.Error(result, L["RnoHaveNoData"]);
            }

            UberTransactionalDay currentTransactionalDay = await _UberTransactionalDayRepository.GetUberTransactionalDayByRno(rno);
            if (currentTransactionalDay == null)
            {
                return ResultHelper.Error(result, L["NoDataFound"]);
            }

            // 金額互為正負才視為對應的抵銷紀錄，查不到就視為異常，不回傳成功
            UberTransactionalDay counterpartTransactionalDay = await _UberTransactionalDayRepository.GetUberTransactionalDayByIdAndAmount(
                currentTransactionalDay.TripId, -currentTransactionalDay.TransactionAmountInHomeCurrency);

            if (counterpartTransactionalDay == null)
            {
                return ResultHelper.Error(result, L["NoDataFound"]);
            }

            result.data = _objectMapper.Map<UberTransactionalDay, UberTransactionalDayDto>(counterpartTransactionalDay);
            return ResultHelper.Success(result.data);
        }

        public async Task<Result<List<UberTransactionalDayDto>>> GetUberTransactional(Request<QueryUberTransactionalDto> request, bool isPage = false)
        {
            var result = new Result<List<UberTransactionalDayDto>>()
            {
                data = new List<UberTransactionalDayDto>()
            };

            int pageIndex = request.pageIndex > 0 ? request.pageIndex : 1; // 頁碼
            int pageSize = request.pageSize > 0 ? request.pageSize : 10;  // 每頁大小
            var normalizedRno = request.data.rno?.Trim().ToUpper();

            // signStatus、rno 需以查表後的實際狀態/單號為準，這裡先不過濾，避免用尚未回填的舊值過濾掉資料
            var query = (await _UberTransactionalDayRepository.WithDetailsAsync())
                .WhereIf(request.data.startDate.HasValue, q => q.RequestDate >= request.data.startDate.Value.Date)
                .WhereIf(request.data.endDate.HasValue, q => q.RequestDate <= request.data.endDate.Value.Date)
                .WhereIf(!string.IsNullOrEmpty(request.data.tripId), q => q.TripId.Contains(request.data.tripId))
                .WhereIf(!request.data.cuser.IsNullOrEmpty(), q => q.EmployeeId == request.data.cuser)
                .WhereIf(!request.data.company.IsNullOrEmpty(), q => request.data.company.Contains(q.Company))
                .WhereIf(!request.data.program.IsNullOrEmpty(), q => request.data.program.Contains(q.Program));

            List<UberTransactionalDay> matchedEntities = query.ToList();

            // 無資料則直接返回
            if (!matchedEntities.Any())
            {
                return ResultHelper.Error<List<UberTransactionalDayDto>>(result, L["NoDataFound"]);
            }

            // 將資料從實體轉換為 DTO
            List<UberTransactionalDayDto> uberTransactionalDayList = _objectMapper.Map<List<UberTransactionalDay>, List<UberTransactionalDayDto>>(matchedEntities);

            // 適用一般車資/夜間加班/交通車無法搭乘方案的資料，狀態來自 CashHead (以 rno 對應)
            var cashHeadPrograms = new List<string>
            {
                ERSConsts.UberProgram.GENERAL_BUSINESS.ToValue(),
                ERSConsts.UberProgram.LATE_NIGHT_OVERTIME.ToValue(),
                ERSConsts.UberProgram.FULL_SHUTTLE.ToValue()
            };

            var ersItems = uberTransactionalDayList.Where(i => cashHeadPrograms.Contains(i.Program)).ToList();
            var witravelItems = uberTransactionalDayList.Where(i => !cashHeadPrograms.Contains(i.Program)).ToList();

            // 批次查詢 CashHead，避免逐筆查詢資料庫
            var rnoList = ersItems.Select(i => i.rno).Where(rno => !string.IsNullOrEmpty(rno)).Distinct().ToList();
            if (rnoList.Any())
            {
                IList<CashHead> cashHeads = await _cashHeadRepository.GetCashHead(rnoList);
                var cashHeadMap = cashHeads.ToDictionary(c => c.rno, c => c.status);

                foreach (var item in ersItems)
                {
                    if (item.rno != null && cashHeadMap.TryGetValue(item.rno, out var status))
                    {
                        item.SignStatus = status;
                        item.status = status;
                    }
                }
            }

            // uber_witravel_signlist 的 status_code 對照 ERS 簽核狀態，讓前端傳入的 signStatus 篩選條件可一併比對
            var witravelStatusMap = ERSConsts.UberWitravelStatusMap;

            // 其餘方案的資料，狀態來自 uber_witravel_signlist (以 TripId 對應)
            var tripIdList = witravelItems.Select(i => i.TripId).Where(tripId => !string.IsNullOrEmpty(tripId)).Distinct().ToList();
            if (tripIdList.Any())
            {
                List<UberWitravelSignlist> witravelList = await _uberWitravelSignlistRepository.GetWitravelByIds(tripIdList);
                var witravelMap = witravelList.ToDictionary(w => w.TripId, w => w);

                foreach (var item in witravelItems)
                {
                    if (item.TripId != null && witravelMap.TryGetValue(item.TripId, out var witravel))
                    {
                        var mappedStatus = witravelStatusMap.TryGetValue(witravel.StatusCode, out var status) ? status : witravel.StatusCode;
                        item.SignStatus = mappedStatus;
                        item.status = witravel.StatusCode;
                        item.rno = witravel.UberFormNumber;
                    }
                }
            }

            // 查表回填完成後，才依實際 signStatus、rno 過濾
            var filteredList = uberTransactionalDayList
                .WhereIf(!request.data.signStatus.IsNullOrEmpty(), i => request.data.signStatus.Contains(i.SignStatus))
                .WhereIf(!string.IsNullOrEmpty(normalizedRno), i => (i.rno ?? string.Empty).ToUpper().Contains(normalizedRno))
                .ToList();

            // 計算總數
            result.total = filteredList.Count;

            // 無資料則直接返回
            if (result.total == 0)
            {
                return ResultHelper.Error<List<UberTransactionalDayDto>>(result, L["NoDataFound"]);
            }

            // 應用分頁 (Skip 和 Take)，isPage 為 true 時代表匯出全部資料，不做分頁
            result.data = isPage
                ? filteredList.OrderByDescending(q => q.TransactionTimestamp).ToList()
                : filteredList
                    .OrderByDescending(q => q.TransactionTimestamp)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

            return ResultHelper.Success(result.data, "Success", result.total);
        }

        public async Task<Result<List<PaperDto>>> GetUnsignUber(Request<PaperQueryDto> request)
        {
            Result<List<PaperDto>> result = new Result<List<PaperDto>>();

            var cashHeads = await _cashHeadRepository.CashHeadsByformcode(ERSConsts.FormCode.CASH_UBER.ToString());
            if (!cashHeads.Any())
            {
                return ResultHelper.Error(result, L["NoData"]);
            }

            var rnoList = cashHeads.Select(ch => ch.rno).ToList();
            var casgDetails = await _cashDetailRepository.GetCashDetail(rnoList);

            List<string> proxyUserIds = await _proxyRepository.GetProxy(request.data.emplid);
            var flows = await _approvalFlowRepository.WithDetailsAsync();
            var allUserIds = new HashSet<string>(proxyUserIds) { request.data.emplid };

            // 过滤出当前用户相关的待审批流程
            var flowsList = flows.Where(flow => flow.status == ERSConsts.FormStatus.PendingApproval.ToValue()).ToList();
            var ausersQuery = (from flow in flowsList
                               let assignedIds = (flow.aassignedemplid ?? "")
                                   .Split(';', StringSplitOptions.RemoveEmptyEntries)
                                   .Select(x => x.Trim())
                                   .ToList()
                               where assignedIds.Any(id => allUserIds.Contains(id))
                               select flow).ToList();

            var query = from cashHead in cashHeads
                        join approvalFlow in ausersQuery
                            on cashHead.rno equals approvalFlow.rno
                        join cashDetail in casgDetails
                            on cashHead.rno equals cashDetail.rno
                        select new PaperDto
                        {
                            rno = cashHead.rno,
                            formcode = cashHead.formcode,
                            formname = "UBER 車資",
                            cemplid = cashHead.cuser,
                            cname = cashHead.cname,
                            cdate = cashHead.cdate,
                            step = approvalFlow.step,
                            stepname = approvalFlow.stepname,
                            apid = "sign-uber-fare",
                            payment = cashHead.paymentdate,
                            status = cashHead.status,
                            emplid = request.data.emplid,
                            program = cashHead.Program,
                            amount = cashHead.amount,
                            currency = cashHead.currency,
                            rdate = cashDetail.rdate,
                            origin = cashDetail.Origin,
                            destination = cashDetail.Destination,
                            isUberApplyer = approvalFlow.stepname == ERSConsts.FinanceSignType.UberApplyer.ToValue()
                            || approvalFlow.stepname == ERSConsts.FinanceSignType.ApplicantSupplement.ToValue() ? true : false
                        };

            // 分頁處理
            int pageIndex = request.pageIndex <= 0 ? 1 : request.pageIndex;
            int pageSize = request.pageSize <= 0 ? 10 : request.pageSize;

            var pagedResult = query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return ResultHelper.Success(result.data = pagedResult, "Success", query.Count());
        }

        /// <summary>
        /// 根據方案類型存取不同的資料
        /// </summary>
        public async Task<Result<string>> Submit(CashUberHeadDto cashUberHeadDto, string userid, bool isMCP)
        {
            try
            {
                Result<string> result = new Result<string>();

                CashHead cashHead = await _cashHeadRepository.GetByNo(cashUberHeadDto.Rno);
                List<CashDetail> cashDetailList = await _cashDetailRepository.GetCashDetailsByNo(cashUberHeadDto.Rno);
                List<CashDetail> newCashDetailList = _objectMapper.Map<List<CashDetail>, List<CashDetail>>(cashDetailList);

                if (cashHead == null || !cashDetailList.Any())
                {
                    return ResultHelper.Error(result, L["RnoHaveNoData"]);
                }

                // 手機 MCP 無法帶入 Program
                if (string.IsNullOrEmpty(cashUberHeadDto.Program))
                {
                    cashUberHeadDto.Program = cashHead.Program;
                }

                // 查詢當前提交申請者是否已經簽核
                bool canSubmit = await _approvalFlowRepository.CheckCanEdit(cashUberHeadDto.Rno,
                    new List<string> { ERSConsts.FormStatus.PendingApproval.ToValue() },
                    new List<string> { ERSConsts.FinanceSignType.UberApplyer.ToValue(), ERSConsts.FinanceSignType.ApplicantSupplement.ToValue() });

                bool canSubmitApplicant = await _approvalFlowRepository.CheckCanEdit(cashUberHeadDto.Rno,
                    new List<string> { ERSConsts.FormStatus.PendingApproval.ToValue() },
                    new List<string> { ERSConsts.FinanceSignType.ApplicantSupplement.ToValue() });

                // 各方案
                if (cashUberHeadDto.Program == ERSConsts.UberProgram.FULL_SHUTTLE.ToValue())
                {
                    var bDBusLine = await _bDBuslineRepository.WithDetailsAsync();
                    cashHead.applicationReason = cashUberHeadDto.applicationReason;
                    cashHead.buslineid = cashUberHeadDto.buslineid;
                    cashHead.passengers = cashUberHeadDto?.passengers;

                    var buslineName = bDBusLine.Where(b => b.BuslineId == cashUberHeadDto.buslineid).FirstOrDefault();

                    foreach (var cashDetail in newCashDetailList)
                    {
                        cashDetail.summary = $"{cashHead.applicationReason} {buslineName?.LineName} {ExtractStreetName(cashDetail.Origin)}-{ExtractStreetName(cashDetail.Destination)}";
                    }
                }
                else if (cashUberHeadDto.Program == ERSConsts.UberProgram.DOMESTIC_TRIP.ToValue())
                {
                    cashHead.BusinessTripNo = cashUberHeadDto.BusinessTripNo;
                    cashHead.applicationReason = cashUberHeadDto.applicationReason;
                    cashHead.projectcode = cashUberHeadDto.ProjectCode;

                }
                else if (cashUberHeadDto.Program == ERSConsts.UberProgram.GENERAL_BUSINESS.ToValue())
                {
                    cashHead.applicationReason = cashUberHeadDto.applicationReason;
                    cashHead.projectcode = cashUberHeadDto.ProjectCode;

                    foreach (var cashDetail in newCashDetailList)
                    {
                        cashDetail.summary = $"{cashHead.applicationReason}{ExtractStreetName(cashDetail.Origin)}-{ExtractStreetName(cashDetail.Destination)}";
                    }
                }
                else if (cashUberHeadDto.Program == ERSConsts.UberProgram.LATE_NIGHT_OVERTIME.ToValue())
                {
                    cashHead.projectcode = cashUberHeadDto.ProjectCode;
                    foreach (var cashDetail in newCashDetailList)
                    {
                        string timeOnly = cashDetail.rdate?.ToString("HH:mm");
                        cashDetail.summary = $"{cashUberHeadDto.Program}{timeOnly}{ExtractStreetName(cashDetail.Origin)}-{ExtractStreetName(cashDetail.Destination)}";
                    }
                }
                else
                {
                    cashHead.projectcode = cashUberHeadDto.ProjectCode;
                    foreach (var cashDetail in newCashDetailList)
                    {
                        string timeOnly = cashDetail.rdate?.ToString("HH:mm");
                        cashDetail.summary = $"{ExtractStreetName(cashDetail.Origin)}-{ExtractStreetName(cashDetail.Destination)}";
                    }
                }

                // 申請人需再 WEB 執行才能走下方流程
                if (canSubmit && !isMCP)
                {
                    switch (cashUberHeadDto.company)
                    {
                        // WIH 公司別不分方案都須添加乘車人數，並且分攤部門統一使用 deptid
                        case ERSConsts.Company_Code_WIH:
                            cashHead.passengers = cashUberHeadDto?.passengers;
                            foreach (var cashDetail in newCashDetailList)
                            {
                                cashDetail.deptid = cashUberHeadDto.deptid;
                            }

                            // 部門如果在生成簽核單據有查詢異常應該終止
                            var resultSignWIH = await _iApprovalFlowDomainService.ApplyUberApprovalFlowSecond(cashHead, newCashDetailList, userid);
                            if (resultSignWIH.status == 3)
                            {
                                return ResultHelper.Error(result, resultSignWIH.message);
                            }

                            break;
                        // 其他公司別
                        default:
                            var deptDataList = JsonSerializer.Deserialize<List<departCost>>(cashUberHeadDto.deptid);

                            foreach (var cashDetail in newCashDetailList)
                            {
                                var deptInfo = deptDataList.FirstOrDefault(x => x.id == cashDetail.Id);

                                if (deptInfo != null)
                                {
                                    cashDetail.deptid = deptInfo.deptId;
                                }
                            }

                            // 補件單據才需要重複生成簽核流程
                            if (canSubmitApplicant)
                            {
                                // 這段只用來產生新的簽核流程，如果 deptid 直接便更會影響顯示，在顯示上有 string (MLLF00) 或 JSON
                                List<CashDetail> uberCashDetailList = _objectMapper.Map<List<CashDetail>, List<CashDetail>>(newCashDetailList);
                                uberCashDetailList.ForEach(x =>
                                {
                                    x.deptid = cashUberHeadDto.deptid;
                                });

                            }
                            break;
                    }
                }

                // CashHead
                cashHead.mdate = DateTime.Now;
                cashHead.muser = !string.IsNullOrWhiteSpace(cashUberHeadDto.Emplid) ? cashUberHeadDto.Emplid : userid;
                cashHead.status = ERSConsts.FormStatus.PendingApproval.ToValue();

                // 同步日結月結的狀態
                var day = await _UberTransactionalDayRepository.GetUberTransactionalDayByRno(cashHead.rno);
                if (day != null)
                {
                    day.SignStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
                    day.muser = userid;
                    day.mdate = DateTime.Now;
                    await _UberTransactionalDayRepository.UpdateAsync(day);
                }

                var monthly = await _uberMonthlyStatusDetailRepository.GetUberMonthlyDetailByRno(cashHead.rno);
                if (monthly.Count > 0)
                {
                    foreach (var data in monthly)
                    {
                        data.signStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
                        data.muser = userid;
                        data.mdate = DateTime.Now;
                    }

                    await _uberMonthlyStatusDetailRepository.UpdateManyAsync(monthly);
                }

                // CashDetail
                foreach (var cashDetail in newCashDetailList)
                {
                    cashDetail.SetId(GuidGenerator.Create());
                    cashDetail.remarks = cashUberHeadDto.remarks;
                    cashDetail.cdate = DateTime.Now;
                }

                await _cashDetailRepository.DeleteManyAsync(cashDetailList);
                await _cashDetailRepository.InsertManyAsync(newCashDetailList);
                await _cashHeadRepository.UpdateAsync(cashHead, true);

                return ResultHelper.Success<string>(cashUberHeadDto.Rno, L["SaveSuccessMsg"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(new Result<string>(), ex.Message);
            }
        }

        public async Task<Result<List<UberMonthlyStatusDto>>> GetUberMonthQuery(Request<UberMonthlyDto> request, string userid)
        {
            // 定义返回的结果
            Result<List<UberMonthlyStatusDto>> result = new Result<List<UberMonthlyStatusDto>>();

            // 从 Repository 获取数据
            var uberMonthlyData = await _uberMonthlyStatusRepository.GetUberMonthQuery();
            if (!uberMonthlyData.Any())
            {
                return ResultHelper.Error(result, L["NoData"]);
            }

            var uberMonthlyDetailFileter = uberMonthlyData
                .WhereIf(request.data.company?.Any() == true, record => request.data.company.Contains(record.company))
                .WhereIf(request.data.monthly?.Any() == true, record => record.monthly == DateTime.Parse(request.data.monthly).ToString("yyyyMM"))
                .ToList();

            // 添加分页逻辑
            int skipCount = (request.pageIndex - 1) * request.pageSize;
            List<UberMonthlyStatus> pagedData = uberMonthlyDetailFileter
                .Skip(skipCount)
                .Take(request.pageSize)
                .ToList();

            // 映射数据到 DTO
            List<UberMonthlyStatusDto> uberMonthlyList = _objectMapper.Map<List<UberMonthlyStatus>, List<UberMonthlyStatusDto>>(pagedData);
            foreach (var dto in uberMonthlyList)
            {
                dto.url = !string.IsNullOrEmpty(dto?.path) ? await _MinioRepository.PresignedGetObjectAsync(dto.path, ERSConsts.InvoiceArea.TW.ToString()) : "";
            }

            return ResultHelper.Success(result.data = uberMonthlyList, "Success", uberMonthlyDetailFileter.Count);
        }

        public async Task<Result<List<UberMonthlyStatusDetailDto>>> GetUberMonthQueryDetil(Request<UberMonthlyDto> request, string userid, bool isdownload = false)
        {
            // 定义返回的结果
            Result<List<UberMonthlyStatusDetailDto>> result = new Result<List<UberMonthlyStatusDetailDto>>();

            // 確認是否有資料
            if (request.data == null)
            {
                return ResultHelper.Error(result, L["NoData"]);
            }

            // 获取符合条件的数据
            var uberMonthlyDetail = await _uberMonthlyStatusDetailRepository.GetUberMonthlyDetailByFileRno(request.data.fileRno);

            var uberMonthlyDetailFileter = uberMonthlyDetail
                .WhereIf(!string.IsNullOrEmpty(request.data.rno), record => record.rno == request.data.rno)
                .WhereIf(
                    !string.IsNullOrEmpty(request.data.tripId),
                    record =>
                        (record.MonthTripId?.Contains(request.data.tripId) ?? false)
                        ||
                        (record.DayTripId?.Contains(request.data.tripId) ?? false)
                )
                .WhereIf(request.data.status?.Any() == true, record => request.data.status.Contains(record.status))
                .WhereIf(request.data.program?.Any() == true, record => request.data.program.Contains(record.Program))
                .WhereIf(request.data.signState?.Any() == true, record => request.data.signState.Contains(record.signStatus))
                .WhereIf(request.data.isRecognized?.Any() == true, record => request.data.isRecognized.Contains(record.islist))
                .OrderBy(record => record.MonthTripId)
                .ToList();

            if (!uberMonthlyDetailFileter.Any())
            {
                return ResultHelper.Error(result, L["NoData"]);
            }

            // 判斷是否為下載全部資料
            List<UberMonthlyStatusDetail> resultData;
            if (isdownload)
            {
                // 如果 isdownload 為 true，就不進行分頁，查詢全部資料
                resultData = uberMonthlyDetailFileter;
            }
            else
            {
                // 否則執行分頁邏輯
                int skipCount = (request.pageIndex - 1) * request.pageSize;
                resultData = uberMonthlyDetailFileter
                    .Skip(skipCount)
                    .Take(request.pageSize)
                    .ToList();
            }

            // 映射數據到 DTO
            List<UberMonthlyStatusDetailDto> uberMonthlyList = _objectMapper.Map<List<UberMonthlyStatusDetail>, List<UberMonthlyStatusDetailDto>>(resultData);

            // 返回成功結果
            return ResultHelper.Success(result.data = uberMonthlyList, "Success", uberMonthlyDetailFileter.Count);
        }

        public async Task<FileResult> UberMonthTransformation(string fileRno, string userid, string selectedUberId)
        {

            var uberMonths = await _uberMonthlyStatusDetailRepository.GetUberMonthlyDetailByFileRno(fileRno);
            using var newStream = new MemoryStream();
            var newWorkbook = new XSSFWorkbook(); // 創建新工作簿
            var newSheet = newWorkbook.CreateSheet("ProcessedData");

            // 創建標題行
            var headerRow = newSheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue(L["ExpenseCategory"]);
            headerRow.CreateCell(1).SetCellValue(L["expdeptid"]);
            headerRow.CreateCell(2).SetCellValue(L["cash5-excel-title-contractor"]);
            headerRow.CreateCell(3).SetCellValue(L["cash5-excel-title-unifycode"]);
            headerRow.CreateCell(4).SetCellValue(L["cash5-excel-title-summary"]);
            headerRow.CreateCell(5).SetCellValue(L["RequestNo"]);
            headerRow.CreateCell(6).SetCellValue(L["cash5-excel-title-invoice"]);
            headerRow.CreateCell(7).SetCellValue(L["cash5-excel-title-rdate"]);
            headerRow.CreateCell(8).SetCellValue(L["cash5-excel-title-importtax"]);
            headerRow.CreateCell(9).SetCellValue(L["cash5-excel-title-tradepromotionfee"]);
            headerRow.CreateCell(10).SetCellValue(L["cash5-excel-title-taxexpense"]);
            headerRow.CreateCell(11).SetCellValue(L["Total-TaxFees"]);
            headerRow.CreateCell(12).SetCellValue(L["Taxbase"]);
            headerRow.CreateCell(13).SetCellValue("Project Code");
            headerRow.CreateCell(14).SetCellValue("Assignment");

            // 根據需要添加其他標題字段

            // 寫入數據
            try
            {
                int currentRowIndex = 1; // 從第1行開始存儲數據
                foreach (var dto in uberMonths)
                {
                    var newRow = newSheet.CreateRow(currentRowIndex);

                    //  查詢日結資料
                    var uberdata = await _UberTransactionalDayRepository.GetUberTransactionalDayByIdAndAmount(dto.MonthTripId, dto.Month_TransactionAmountInHomeCurrency);
                    if (uberdata != null)
                    {
                        CashHead cashHeaddata = await _cashHeadRepository.GetByNo(uberdata.rno);
                        CashDetail cashDetail = await _cashDetailRepository.GetCashDetailByNo(uberdata.rno);

                        // 交通車無法搭乘
                        if (uberdata.Program == ERSConsts.UberProgram.FULL_SHUTTLE.ToValue())
                        {
                            var reasonValue = cashHeaddata?.applicationReason;

                            // 透過三元運算子簡化內容的判斷邏輯
                            string cellValue = reasonValue == ERSConsts.UberProgram.ReasonList_Carfull.ToValue()
                                ? ERSConsts.UberProgram.Company_shuttle_bus.ToValue()
                                : reasonValue == ERSConsts.UberProgram.ReasonList_Other.ToValue()
                                    ? ERSConsts.UberProgram.Company_shuttle_bus_manufacturer.ToValue()
                                    : string.Empty;

                            newRow.CreateCell(0).SetCellValue(cellValue);
                            newRow.CreateCell(1).SetCellValue(string.Empty);
                            newRow.CreateCell(14).SetCellValue(cashHeaddata.rno);
                        }
                        else
                        {
                            newRow.CreateCell(0).SetCellValue(ERSConsts.UberProgram.Taxi_fare.ToValue());
                            newRow.CreateCell(1).SetCellValue(dto.expenseCode ?? string.Empty);

                            // 一般車資 & 夜間加班
                            if (uberdata.Program == ERSConsts.UberProgram.GENERAL_BUSINESS.ToValue() ||
                                uberdata.Program == ERSConsts.UberProgram.LATE_NIGHT_OVERTIME.ToValue())
                            {
                                newRow.CreateCell(14).SetCellValue(uberdata.rno);
                            }
                            // 其餘方案抓 Witravel單號
                            else
                            {
                                var witraveData = await _uberWitravelSignlistRepository.GetWitravelById(dto.DayTripId);
                                newRow.CreateCell(14).SetCellValue(
                                    witraveData != null ? witraveData.UberFormNumber : string.Empty
                                );
                            }
                        }

                        var employeeData = await _EmployeeInfoRepository.QueryByEmplid(uberdata.EmployeeId);

                        newRow.CreateCell(2).SetCellValue(uberdata.EmployeeId ?? string.Empty);
                        newRow.CreateCell(3).SetCellValue(ERSConsts.Uber_Tax_No);
                        newRow.CreateCell(4).SetCellValue(
                            (
                                !string.IsNullOrWhiteSpace(cashDetail?.summary)
                                    ? $"{employeeData?.name}{cashDetail.summary}"
                                    : $"{employeeData?.name}{ExtractStreetName(uberdata.PickupAddress)}-{ExtractStreetName(uberdata.DropOffAddress)}"
                            ).Replace(" ", string.Empty)
                        );
                        newRow.CreateCell(5).SetCellValue(string.Empty);
                        newRow.CreateCell(6).SetCellValue(!string.IsNullOrEmpty(selectedUberId) ? selectedUberId : string.Empty);
                        newRow.CreateCell(7).SetCellValue(uberdata.DropOffDate?.ToString("yyyy/MM/dd") ?? string.Empty);
                        newRow.CreateCell(8).SetCellValue((double)(uberdata.TransactionAmountInHomeCurrency ?? 0));
                        newRow.CreateCell(9).SetCellValue(0);
                        newRow.CreateCell(10).SetCellValue(0);
                        newRow.CreateCell(11).SetCellValue((double)(uberdata.TransactionAmountInHomeCurrency ?? 0));
                        newRow.CreateCell(12).SetCellValue(0);
                        newRow.CreateCell(13).SetCellValue(cashHeaddata?.projectcode ?? string.Empty);

                        // 廠商報銷會根據 費用類型 + 承辦人 + "-" + 摘要 <= 37 字元限制
                        // Cash5 中 summary = col2 + "-" + col4
                        // 最終檢查：(col0 + col2 + "-" + col4).Length <= 37
                        string col0 = newRow.GetCell(0)?.StringCellValue ?? string.Empty;
                        string col2 = newRow.GetCell(2)?.StringCellValue ?? string.Empty;
                        string col4 = newRow.GetCell(4)?.StringCellValue ?? string.Empty;

                        // 檢查總長度：col0 + col2 + "-" + col4
                        // -1 是為了 "-" 分隔符
                        if ((col0.Length + col2.Length + 1 + col4.Length) > 37)
                        {
                            int maxCol4Length = 36 - col0.Length - col2.Length; // 37 - 1(dash) = 36
                            if (maxCol4Length < 0) maxCol4Length = 0; // 保護，避免負數

                            // 截斷 col4 到允許的最大長度
                            col4 = col4.Substring(0, Math.Min(col4.Length, maxCol4Length));

                            // 更新第 4 欄位的值
                            newRow.GetCell(4).SetCellValue(col4);
                        }

                        currentRowIndex++;
                    }

                    continue;
                }

                newWorkbook.Write(newStream);
                newStream.Flush();

                // 返回文件下載
                string fileName = $"ProcessedExcel_{DateTime.Now:yyyy-MM-dd}.xlsx";
                return await Task.FromResult(new FileContentResult(newStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                // 返回文件下載
                string fileName = $"ProcessedExcel_{DateTime.Now:yyyy-MM-dd}.xlsx";
                return await Task.FromResult(new FileContentResult(newStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                });
            }
        }

        public async Task<FileResult> UberDetailDownload(Request<UberMonthlyDto> data, string userid)
        {
            using var newStream = new MemoryStream();
            var newWorkbook = new XSSFWorkbook(); // 創建新工作簿
            string fileName = $"ProcessedExcel_{DateTime.Now:yyyy-MM-dd}.xlsx";

            // 查詢過濾資料
            var queryDetail = await GetUberMonthQueryDetil(data, userid, true);
            if (queryDetail.status != 1)
            {
                return await Task.FromResult(new FileContentResult(newStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                });
            }

            List<UberMonthlyStatusDetailDto> queryData = queryDetail.data;
            var newSheet = newWorkbook.CreateSheet("ProcessedData");

            // 創建標題行
            var headerRow = newSheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue(L["Status"]);
            headerRow.CreateCell(1).SetCellValue(L["UberDayTripId"]);
            headerRow.CreateCell(2).SetCellValue(L["UberMonthlyTripId"]);
            headerRow.CreateCell(3).SetCellValue(L["TransactionAmountInHomeCurrencyDay"]);
            headerRow.CreateCell(4).SetCellValue(L["TransactionAmountInHomeCurrencyMonthly"]);
            headerRow.CreateCell(5).SetCellValue(L["rno"]);
            headerRow.CreateCell(6).SetCellValue(L["RnoStatus"]);
            headerRow.CreateCell(7).SetCellValue(L["DropOffDate"]);
            headerRow.CreateCell(8).SetCellValue(L["Email"]);
            headerRow.CreateCell(9).SetCellValue(L["Program"]);
            headerRow.CreateCell(10).SetCellValue(L["expensedept"]);
            headerRow.CreateCell(11).SetCellValue(L["isList"]);

            // 寫入數據
            int currentRowIndex = 1; // 從第1行開始存儲數據
            foreach (var dto in queryData)
            {
                var newRow = newSheet.CreateRow(currentRowIndex);
                newRow.CreateCell(0).SetCellValue(dto.status == true ? L["accord"] : L["not-accord"]);
                newRow.CreateCell(1).SetCellValue(dto.DayTripId ?? string.Empty);
                newRow.CreateCell(2).SetCellValue(dto.MonthTripId ?? string.Empty);
                newRow.CreateCell(3).SetCellValue((double)(dto.Day_TransactionAmountInHomeCurrency ?? 0));
                newRow.CreateCell(4).SetCellValue((double)(dto.Month_TransactionAmountInHomeCurrency ?? 0));
                newRow.CreateCell(5).SetCellValue(dto.rno ?? string.Empty);
                string signStatus = dto.signStatus;
                string signStatusLocalizationKey = signStatus == ERSConsts.FormStatus.Temporary.ToValue()
                    ? "uber_not_submitted"
                    : signStatus;
                string signStatusLabel = string.IsNullOrEmpty(signStatus)
                    ? string.Empty
                    : L[signStatusLocalizationKey];
                newRow.CreateCell(6).SetCellValue(signStatusLabel);
                newRow.CreateCell(7).SetCellValue(dto.DropOffDate?.ToString("yyyy/MM/dd") ?? string.Empty);
                newRow.CreateCell(8).SetCellValue(dto.Email ?? string.Empty);
                newRow.CreateCell(9).SetCellValue(dto.Program ?? string.Empty);
                newRow.CreateCell(10).SetCellValue(dto.expenseCode ?? string.Empty);
                newRow.CreateCell(11).SetCellValue(dto.islist == true ? "Y" : "N");

                currentRowIndex++;
            }

            newWorkbook.Write(newStream);
            newStream.Flush();

            // 返回文件下載
            return await Task.FromResult(new FileContentResult(newStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FileDownloadName = fileName
            });
        }

        public async Task<Result<string>> DeleteUberMonth(string fileRno, string userid)
        {
            Result<string> result = new Result<string>();

            if (fileRno == null)
            {
                return ResultHelper.Error(result, L["NoData"]);
            }

            UberMonthlyStatus deleteData = await _uberMonthlyStatusRepository.GetUberMonthByRno(fileRno);
            List<UberMonthlyStatusDetail> deleteDataList = await _uberMonthlyStatusDetailRepository.GetUberMonthlyDetailByFileRno(fileRno);
            if (!deleteDataList.Any() || deleteData == null)
            {
                return ResultHelper.Error(result, L["NoData"]);
            }

            try
            {
                await _uberMonthlyStatusRepository.DeleteAsync(deleteData);
                await _uberMonthlyStatusDetailRepository.DeleteManyAsync(deleteDataList);
                return ResultHelper.Success(result.data);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<string>> ReloadUberMonth(string fileRno, string userid)
        {
            Result<string> result = new Result<string>();

            try
            {
                var monthly = await _uberMonthlyStatusRepository.GetUberMonthByRno(fileRno);
                if (monthly == null)
                {
                    return ResultHelper.Error(result, L["NoData"]);
                }

                List<UberMonthRaw> uberMonthRaws = await _uberMonthRawRepository.GetUberMonthByfileName(monthly.FileName, ERSConsts.Job_Name_MonthyJob, monthly.company);
                if (uberMonthRaws == null || !uberMonthRaws.Any())
                {
                    return ResultHelper.Error(result, L["NoData"]);
                }

                // 比對用的暫存資料，reload 時直接物理刪除；CheckGroupStatus 會重新比對並寫入最新結果
                List<UberMonthlyStatusDetail> uberMonthlyStatusDetail = await _uberMonthlyStatusDetailRepository.GetUberMonthlyDetailByFileRno(fileRno);
                if (uberMonthlyStatusDetail != null || uberMonthRaws.Any())
                {
                    await _uberMonthlyStatusDetailRepository.DeleteManyAsync(uberMonthlyStatusDetail);
                }

                await CheckGroupStatus(uberMonthRaws, monthly);

                return ResultHelper.Success(result.data);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<string>> RenewStatus(string fileRno, string userid)
        {
            Result<string> result = new Result<string>();

            if (fileRno == null)
            {
                return ResultHelper.Error(result, L["NoData"]);
            }

            UberMonthlyStatus Data = await _uberMonthlyStatusRepository.GetUberMonthByRno(fileRno);
            if (Data == null)
            {
                return ResultHelper.Error(result, L["NoData"]);
            }

            try
            {
                Data.status = ERSConsts.UberMonthlyStatus.Confirmed.ToValue();
                Data.muser = userid;
                Data.mdate = DateTime.Now;

                await _uberMonthlyStatusRepository.UpdateAsync(Data);
                return ResultHelper.Success(result.data);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        public async Task<Result<List<string>>> GetGroupCompany(string userid)
        {
            List<string> roles = new List<string>() { "Admin", "UberAdmin" };
            List<string> companylistroles = await _authUserRoleRepository.GetUserRoleCompanys(userid, roles);

            if (companylistroles == null || companylistroles.Count <= 0)
            {
                return ResultHelper.Error(new Result<List<string>> { data = new List<string>() }, L["NoData"]);
            }

            List<string> uberGroup = (await _uberGroupRepository.GetAllUberGroup())
                                     .Select(ug => ug.company)
                                     .ToList();

            var filteredList = companylistroles
                               .Where(c => uberGroup.Contains(c))
                               .ToList();

            return ResultHelper.Success(filteredList);
        }

        public async Task<Result<List<string>>> GetApplicationCompany(string userid)
        {
            // 獲取資料
            List<CashHead> cashHeadUberList = await _cashHeadRepository.CashHeadsByformcodeAndCuser("CASH_UBER", userid);
            List<string> ApplicationCompanyList = cashHeadUberList.Select(x => x.company).Distinct().ToList();
            return ResultHelper.Success(ApplicationCompanyList);
        }

        public async Task<Result<string>> newApprovalFlow(string rno)
        {
            if (string.IsNullOrEmpty(rno))
            {
                return ResultHelper.Error(new Result<string>(), L["noData"]);
            }

            CashHead cashead = await _cashHeadRepository.GetCashHeadByNo(rno);
            List<CashDetail> cashDetail = await _cashDetailRepository.GetCashDetailsByNo(rno);

            // 查詢不到資料一律抱錯
            if (cashead is null && cashDetail?.Any() == true || cashDetail is null)
            {
                return ResultHelper.Error(new Result<string>(), L["noData"]);
            }

            await _iApprovalFlowDomainService.ApplyUberApprovalFlowSecond(cashead, cashDetail, cashead.cuser);

            return ResultHelper.Success<string>(string.Empty, L["Success"]);
        }

        public async Task<Result<List<ApplicationDto>>> GetUberMonthAgo(Request<CashHeadDto> request, bool checkoneMonthAgo)
        {
            // 如果請求資料為 null，返回空結果
            if (request is null)
            {
                return new Result<List<ApplicationDto>>()
                {
                    status = 2,
                    message = L["InvalidData"],
                };
            }

            // 獲取資料
            List<CashHead> cashHeadUberList = await _cashHeadRepository.CashHeadsByformcode("CASH_UBER");

            if (cashHeadUberList is not null)
            {
                // 費用發生日期和一個月前區間
                DateTime? rangeStart = null;
                DateTime? rangeEnd = null;
                if (!string.IsNullOrWhiteSpace(request.data?.rno))
                {
                    var baseDetails = await _cashDetailRepository.GetCashDetailsByNo(request.data.rno);
                    var baseDates = baseDetails
                        .Where(d => d?.rdate.HasValue == true)
                        .Select(d => d!.rdate!.Value.Date)
                        .ToList();
                    if (baseDates.Count > 0)
                    {
                        var minDate = baseDates.Min();
                        var maxDate = baseDates.Max();
                        rangeStart = minDate.AddDays(-30);
                        rangeEnd = maxDate;
                    }
                }
                // 若無內容則以當日去計算
                rangeStart ??= DateTime.Now.AddMonths(-1).Date;
                rangeEnd ??= DateTime.Now.Date;

                // 單據 幣別NTD UBER紀錄 TWD
                var curr = request.data.currency.Equals("NTD", StringComparison.OrdinalIgnoreCase) ? "TWD" : request.data.currency;

                // 篩選符合條件的資料
                cashHeadUberList = cashHeadUberList
                    .WhereIf(request.data.requestAmount != 0, w => w.amount == request.data.requestAmount) // 申請報銷金額
                    .WhereIf(!string.IsNullOrEmpty(request.data.currency), w => w.currency == curr) // 幣別
                    .WhereIf(!string.IsNullOrEmpty(request.data.payeeId), w => w.payeeId == request.data.payeeId) // 收款人
                    .ToList();

                List<ApplicationDto> result;

                if (checkoneMonthAgo)
                {
                    // 根據篩選後的 cashHeadUberList 找出 rno 值
                    var rnoList = cashHeadUberList.Select(ch => ch.rno).ToList();

                    // CashDetail 資料
                    List<CashDetail> cashDetails = await _cashDetailRepository.GetCashDetail(rnoList);
                    var start = rangeStart!.Value;
                    var end = rangeEnd!.Value;

                    // 依據「搭乘/費用日期 rdate」落在區間內的明細，決定要顯示哪些單據
                    var validRnoSet = (cashDetails ?? new List<CashDetail>())
                        .Where(d => d?.rdate.HasValue == true)
                        .Where(d => d!.rdate!.Value.Date >= start && d.rdate.Value.Date <= end)
                        .Select(d => d!.rno)
                        .Where(r => !string.IsNullOrWhiteSpace(r))
                        .ToHashSet();

                    cashHeadUberList = cashHeadUberList
                        .Where(h => validRnoSet.Contains(h.rno))
                        .ToList();

                    // 將 CashHead 和 CashDetail 映射到 ApplicationDto
                    result = cashHeadUberList
                        .Select(cashHead => new ApplicationDto
                        {
                            head = _objectMapper.Map<CashHead, CashHeadDto>(cashHead),
                            detail = cashDetails
                                .Where(detail => detail.rno == cashHead.rno)
                                .Where(detail => detail.rdate.HasValue && detail.rdate.Value.Date >= start && detail.rdate.Value.Date <= end)
                                .Select(detail => _objectMapper.Map<CashDetail, CashDetailDto>(detail))
                                .ToList()
                        })
                        .ToList();
                }
                else
                {
                    result = cashHeadUberList
                        .Select(cashHead => new ApplicationDto
                        {
                            head = _objectMapper.Map<CashHead, CashHeadDto>(cashHead)
                        })
                        .ToList();
                }

                return new Result<List<ApplicationDto>>
                {
                    status = 1,
                    data = result,
                    total = result.Count
                };
            }

            return new Result<List<ApplicationDto>>()
            {
                status = 0,
                message = L["HaveNoData"],
            };
        }

        public async Task<Result<bool>> isWeekday(string banquetDate, string Company)
        {
            Result<bool> result = new Result<bool>();
            string format = "yyyy/MM/dd";
            CultureInfo provider = CultureInfo.InvariantCulture;

            try
            {
                DateTime parsedDate = DateTime.ParseExact(banquetDate, format, provider);
                Console.WriteLine($"转换后的日期: {parsedDate}");

                // 檢查是否為 六日
                if (parsedDate.DayOfWeek == DayOfWeek.Saturday || parsedDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    result.data = true;
                    return result;
                }

                // 檢查是否為 國定假日
                var holidays = await _holidayRepository.GetHolidaysByCompany(Company);

                if (holidays.Any(h => h.HolidayDate.HasValue && h.HolidayDate.Value.Date == parsedDate))
                {
                    result.data = true;
                    return result;
                }

            }
            catch (FormatException)
            {
                Console.WriteLine("日期格式不正确。");
            }

            result.data = false;
            return result;
        }

        /// <summary>
        /// 月結資料用來比對日結是否資料上有差異
        /// 只針對金額比對
        /// </summary>
        private async Task<Result<string>> CheckGroupStatus(List<UberMonthRaw> records, UberMonthlyStatus uberMonthlyData)
        {
            Result<string> result = new Result<string>();

            // 定义返回的细节列表
            List<UberMonthlyStatusDetail> checkdataList = new List<UberMonthlyStatusDetail>();

            // 遍历每一条记录
            try
            {
                foreach (var record in records)
                {
                    // 抓取 uber日結資料
                    UberTransactionalDay uberDayData = await _UberTransactionalDayRepository.GetUberTransactionalDayByIdAndAmount(record.TripId, record.TransactionAmountInHomeCurrency);

                    // 月結調整單據狀態 不做比對
                    if (uberDayData?.SignStatus == ERSConsts.FormStatus.MonthAdjustment.ToValue())
                    {
                        continue;
                    }

                    // 抓取 Witravel单号
                    UberWitravelSignlist uberWitravel = await _uberWitravelSignlistRepository.GetWitravelById(record.TripId);

                    // 对比月结和日结交易金额
                    bool amountsMatch = uberDayData?.TransactionAmountInHomeCurrency == record.TransactionAmountInHomeCurrency;

                    // 確認方案類型
                    bool checkProgram = this.checkProgram(record.Program);

                    // 如果不匹配 (交易金额不同)，添加到返回详情
                    checkdataList.Add(new UberMonthlyStatusDetail
                    {
                        fileRno = uberMonthlyData.fileRno,
                        status = amountsMatch,
                        DayTripId = uberDayData?.TripId ?? string.Empty,
                        MonthTripId = record.TripId,
                        Day_TransactionAmountInHomeCurrency = uberDayData?.TransactionAmountInHomeCurrency ?? 0,
                        Month_TransactionAmountInHomeCurrency = record.TransactionAmountInHomeCurrency ?? 0,
                        rno = checkProgram
                            ? (uberDayData?.rno ?? string.Empty)
                            : (uberWitravel?.UberFormNumber ?? string.Empty),
                        signStatus = checkProgram
                            ? (uberDayData?.SignStatus ?? string.Empty)
                            : (uberWitravel?.StatusCode != null && ERSConsts.UberWitravelStatusMap.TryGetValue(uberWitravel.StatusCode, out var mappedStatus)
                                ? mappedStatus
                                : (uberWitravel?.StatusName ?? ERSConsts.FormStatus.Temporary.ToValue())),
                        DropOffDate = record.DropOffDate,
                        Email = record.Email,
                        Program = record.Program,
                        expenseCode = record.ExpenseCode,
                        islist = uberDayData?.SignStatus == ERSConsts.FormStatus.Approved.ToValue() ? true: false,
                        cuser = ERSConsts.Job_Name_MonthyJob,
                        cdate = DateTime.Now,
                        company = record.Company
                    });
                }

                if (!checkdataList.Any())
                {
                    return ResultHelper.Error(result, L["NoData"]);
                }

                // 判断所有条目的 status 值
                bool isAllMatched = checkdataList.All(x => (bool)x.status);

                // 设置状态和其它属性
                uberMonthlyData.status = isAllMatched
                    ? ERSConsts.UberMonthlyStatus.Matched.ToValue()
                    : ERSConsts.UberMonthlyStatus.DataMismatch.ToValue();

                uberMonthlyData.muser = ERSConsts.Job_Name_MonthyJob;
                uberMonthlyData.mdate = DateTime.Now;

                // 更新原本的狀態
                await _uberMonthlyStatusRepository.UpdateAsync(uberMonthlyData);

                // 新增比對結果
                await _uberMonthlyStatusDetailRepository.InsertManyAsync(checkdataList, true);

                // 返回所有详情
                return ResultHelper.Success(result.data);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
                throw;
            }
        }

        // 生成 Excel 欄位對應字典 (利用 Reflection)
        private Dictionary<int, PropertyInfo> GenerateFieldMapForDTO<T>()
        {
            // 显式使用 System.Attribute，避免命名空间冲突
            return typeof(T).GetProperties()
                .Where(prop => System.Attribute.IsDefined(prop, typeof(UberExcelDTO.ExcelColumnAttribute))) // 检查是否定义了 ExcelColumnAttribute
                .ToDictionary(
                    prop => ((UberExcelDTO.ExcelColumnAttribute)prop.GetCustomAttribute(typeof(UberExcelDTO.ExcelColumnAttribute))).Index,
                    prop => prop
                );
        }

        /// <summary>
        /// 讀取上傳檔案 A 欄位 (從 A2 開始) 的 TripId 清單，支援 .xlsx / .xls / .csv
        /// </summary>
        private async Task<List<string>> ReadTripIdsFromFile(IFormFile file, string extension)
        {
            var tripIds = new List<string>();

            if (extension == ".xlsx" || extension == ".xls")
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0;

                IWorkbook workbook = WorkbookFactory.Create(stream);
                ISheet sheet = workbook.GetSheetAt(0);

                // 從第 2 列開始 (index 1)，只取 A 欄 (index 0)
                for (int rowIdx = 1; rowIdx <= sheet.LastRowNum; rowIdx++)
                {
                    var row = sheet.GetRow(rowIdx);
                    if (row == null) continue;

                    var tripId = row.GetCell(0)?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(tripId))
                    {
                        tripIds.Add(tripId);
                    }
                }
            }
            else if (extension == ".csv")
            {
                using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8, true);
                string line;
                int currentRow = 0;

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    currentRow++;
                    if (currentRow == 1) continue; // 跳過標題列 (A1)

                    string[] columns = line.Split(',', StringSplitOptions.None);
                    string tripId = columns.Length > 0 ? columns[0]?.Trim() : null;
                    if (!string.IsNullOrEmpty(tripId))
                    {
                        tripIds.Add(tripId);
                    }
                }
            }
            else
            {
                throw new Exception("不支援的檔案格式，只接受 Excel 或 CSV 格式。");
            }

            return tripIds;
        }

        private async Task<List<UberExcelDTO>> ProcessExcelFile(IFormFile excelFile)
        {
            List<UberExcelDTO> excelDataList = new List<UberExcelDTO>();

            // 1. 保存文件到內存流
            using var stream = new MemoryStream();
            await excelFile.CopyToAsync(stream);
            stream.Position = 0;

            // 2. 讀取 Excel 文件
            XSSFWorkbook workbook = new XSSFWorkbook(stream);
            ISheet sheet = workbook.GetSheetAt(0); // 第一個工作表

            // 3. 使用 Reflection 工具生成欄位對應字典
            var fieldMap = GenerateFieldMapForDTO<UberExcelDTO>();

            // 4. 從第8行開始讀取(跳過標題行)
            for (int rowIdx = 6; rowIdx <= sheet.LastRowNum; rowIdx++)
            {
                var row = sheet.GetRow(rowIdx);
                if (row == null) continue; // 跳過空行

                // 映射行至 UberExcelDTO
                var dto = MapRowToDTO<UberExcelDTO>(row, fieldMap);
                excelDataList.Add(dto);
            }

            return excelDataList;
        }

        // 將資料行 (IRow) 映射到指定的 DTO
        private T MapRowToDTO<T>(IRow row, Dictionary<int, PropertyInfo> fieldMap) where T : new()
        {
            var dto = new T(); // 創建 DTO 新實例

            foreach (var kvp in fieldMap)
            {
                var cell = row.GetCell(kvp.Key);
                if (cell == null) continue;

                var property = kvp.Value;
                var cellValue = cell.ToString()?.Trim();

                // 根據屬性類型動態設置值
                if (property.PropertyType == typeof(DateTime?))
                {
                    property.SetValue(dto, DateTime.TryParse(cellValue, out var parsedDateTime) ? (DateTime?)parsedDateTime : null);
                }
                else if (property.PropertyType == typeof(DateOnly?))
                {
                    property.SetValue(dto, DateOnly.TryParse(cellValue, out var parsedDateOnly) ? (DateOnly?)parsedDateOnly : null);
                }
                else if (property.PropertyType == typeof(int?))
                {
                    property.SetValue(dto, int.TryParse(cellValue, out var parsedInt) ? (int?)parsedInt : null);
                }
                else if (property.PropertyType == typeof(decimal?))
                {
                    property.SetValue(dto, decimal.TryParse(cellValue, out var parsedDecimal) ? (decimal?)parsedDecimal : null);
                }
                else
                {
                    property.SetValue(dto, cellValue);
                }
            }

            return dto;
        }

        private async Task<List<UberExcelDTO>> ProcessCsvFile(IFormFile csvFile)
        {
            List<UberExcelDTO> csvDataList = new List<UberExcelDTO>();
            try
            {
                using (var reader = new StreamReader(csvFile.OpenReadStream(), Encoding.UTF8, true))
                {
                    string line;
                    int currentRow = 1; // 当前行号，用于跳过前 6 行
                    var fieldMap = GenerateFieldMapForDTO<UberExcelDTO>();

                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        if (currentRow <= 6) // 跳过 CSV 文件的前 6 行
                        {
                            currentRow++;
                            continue;
                        }

                        // 解析行内容到列
                        string[] columns = line.Split(',', StringSplitOptions.None); // 允许空值保留为“”

                        // 显式指定泛型类型并映射数据到 DTO
                        var dto = MapCsvToDTO<UberExcelDTO>(columns, fieldMap);
                        csvDataList.Add(dto);

                        currentRow++;
                    }
                }
            }
            catch (Exception ex)
            {
                // 日志记录异常
                Console.WriteLine($"Failed to process CSV: {ex.Message}");
            }
            return csvDataList;
        }

        private T MapCsvToDTO<T>(string[] rowData, Dictionary<int, PropertyInfo> fieldMap) where T : new()
        {
            var dto = new T(); // 創建 DTO 新實例

            foreach (var kvp in fieldMap)
            {
                int columnIndex = kvp.Key; // 按字典內的對應索引取 CSV 的資料
                var property = kvp.Value;

                if (columnIndex >= rowData.Length) continue; // 若索引超過行資料長度則跳過

                var cellValue = rowData[columnIndex]?.Trim();

                // 根據屬性類型動態設置值 (邏輯同原有 MapRowToDTO 方法)
                if (property.PropertyType == typeof(DateTime?))
                {
                    property.SetValue(dto, DateTime.TryParse(cellValue, out var parsedDateTime) ? (DateTime?)parsedDateTime : null);
                }
                else if (property.PropertyType == typeof(DateOnly?))
                {
                    property.SetValue(dto, DateOnly.TryParse(cellValue, out var parsedDateOnly) ? (DateOnly?)parsedDateOnly : null);
                }
                else if (property.PropertyType == typeof(int?))
                {
                    property.SetValue(dto, int.TryParse(cellValue, out var parsedInt) ? (int?)parsedInt : null);
                }
                else if (property.PropertyType == typeof(decimal?))
                {
                    property.SetValue(dto, decimal.TryParse(cellValue, out var parsedDecimal) ? (decimal?)parsedDecimal : null);
                }
                else
                {
                    property.SetValue(dto, cellValue);
                }
            }

            return dto;
        }
        public async Task<Result<string>> ExcelTransformation(IFormFile file, string userId, string selectedMonth, string selectedCompany)
        {
            Result<string> result = new Result<string>();

            try
            {
                string transformedMonth = selectedMonth.Replace("-", "");
                string extension = Path.GetExtension(file.FileName).ToLower(); // ".csv"

                // 檢測是否有相同的檔案 (確認檔名依據 上傳使用者 , 公司別 , 月結月份 , 狀態已確認)
                bool cehckFile = await _uberMonthlyStatusRepository.checkFileByCompany(
                    userId, selectedCompany, transformedMonth, ERSConsts.UberMonthlyStatus.Confirmed.ToValue());
                if (cehckFile)
                {
                    return ResultHelper.Error(result, L["FileAlreadyExists"]);
                }

                // 確認是否已有 FTP 資料進入到 DB
                UberMonthlyStatus monthly = await _uberMonthlyStatusRepository.checkFileFTP(selectedCompany, transformedMonth);
                if (monthly == null)
                {
                    return ResultHelper.Error(result, L["FileNotImportedFTP"]);
                }

                // 產生新的 UberMonthlyStatus
                UberMonthlyStatus newmonthly = new UberMonthlyStatus();

                // 將本次上傳的比對檔案存到 Minio，記錄檔名與路徑
                var fileRno = await GetFileRno(transformedMonth);
                newmonthly.SetId(GuidGenerator.Create());
                newmonthly.fileRno = fileRno;
                newmonthly.path = await SaveFile(file, newmonthly.fileRno, selectedCompany);
                newmonthly.FileName = file.FileName;
                newmonthly.monthly = transformedMonth;
                newmonthly.cuser = userId;
                newmonthly.cdate = DateTime.UtcNow;
                newmonthly.company = selectedCompany;
                newmonthly.status = ERSConsts.UberMonthlyStatus.Pending.ToValue();

                List<UberMonthlyStatusDetail> MonthlyDetailList = await _uberMonthlyStatusDetailRepository.GetUberMonthlyDetailByFileRno(monthly.fileRno);

                // file 副檔名判斷並比對：讀取上傳檔案 A 欄 (A2 開始) 的 TripId，比對到 MonthTripId 就標記 islist
                List<string> fileTripIds = await ReadTripIdsFromFile(file, extension);
                var fileTripIdSet = new HashSet<string>(fileTripIds);

                if (MonthlyDetailList.Count > 0)
                {
                    List<UberMonthlyStatusDetail> newMonthlyDetailList = _objectMapper.Map<List<UberMonthlyStatusDetail>, List<UberMonthlyStatusDetail>>(MonthlyDetailList);
                    foreach (var detail in newMonthlyDetailList)
                    {
                        detail.SetId(GuidGenerator.Create());
                        detail.fileRno = fileRno;

                        if (!string.IsNullOrEmpty(detail.MonthTripId) && fileTripIdSet.Contains(detail.MonthTripId))
                        {
                            detail.islist = true;
                        }

                        detail.muser = null;
                        detail.mdate = null;
                    }

                    // newmonthly、newMonthlyDetailList 皆為既有資料，這裡是更新而非新增
                    await _uberMonthlyStatusRepository.InsertAsync(newmonthly);
                    await _uberMonthlyStatusDetailRepository.InsertManyAsync(newMonthlyDetailList);
                }

                return ResultHelper.Success(result.data);
            }
            catch (Exception ex)
            {
                throw new Exception($"處理檔案時出錯: {ex.Message}");
            }
        }

        /// <summary>
        /// (舊) 月結上傳
        /// </summary>
        /// <param name="rno"></param>
        /// <returns></returns>
        //public async Task<Result<string>> ExcelTransformation(IFormFile file, string userId, string selectedMonth, string selectedCompany)
        //{
        //    List<UberExcelDTO> excelDataList = new List<UberExcelDTO>();
        //    try
        //    {
        //        string transformedMonth = selectedMonth.Replace("-", "");
        //        string fileRno = await GetFileRno(transformedMonth);
        //        string extension = Path.GetExtension(file.FileName).ToLower(); // ".csv"
        //        string nameWithoutExt = Path.GetFileNameWithoutExtension(file.FileName); // "daily_trips-2026_04_08-FN"

        //        // 檢測是否有相同的檔案 (確認檔名依據 上傳使用者 , 公司別 , 月結月份 , 狀態已確認)
        //        bool cehckFile = await _uberMonthlyStatusRepository.checkFileByCompany(
        //            userId, selectedCompany, transformedMonth, ERSConsts.UberMonthlyStatus.Confirmed.ToValue());
        //        if (cehckFile)
        //        {
        //            return ResultHelper.Error(new Result<string>(), L["FileAlreadyExists"]);
        //        }

        //        // 確認是否已有 FTP 資料進入到 DB
        //        string baseNameWithoutFN = nameWithoutExt.Substring(0, nameWithoutExt.Length - 3);
        //        var checkFileRemoveFN = await _uberMonthlyStatusRepository.checkFileFTP(selectedCompany, transformedMonth);
        //        if (checkFileRemoveFN == null)
        //        {
        //            return ResultHelper.Error(new Result<string>(), L["FileNotImportedFTP"]);
        //        }

        //        if (extension == ".xlsx" || extension == ".xls")
        //        {
        //            // 處理 Excel 檔案的邏輯 (原有邏輯)
        //            excelDataList = await ProcessExcelFile(file);
        //        }
        //        else if (extension == ".csv")
        //        {
        //            // 新增處理 CSV 檔案的邏輯
        //            excelDataList = await ProcessCsvFile(file);
        //        }
        //        else
        //        {
        //            throw new Exception("不支援的檔案格式，只接受 Excel 或 CSV 格式。");
        //        }

        //        // 轉換後沒有任何資料
        //        if (excelDataList == null || excelDataList.Count == 0)
        //        {
        //            return ResultHelper.Error(new Result<string>(), L["NoData"]);
        //        }

        //        // 新增 UberMonthlyStatus 資料
        //        UberMonthlyStatus monthstatusDataList = new UberMonthlyStatus();
        //        monthstatusDataList.fileRno = fileRno;
        //        monthstatusDataList.FileName = file.FileName;
        //        monthstatusDataList.monthly = transformedMonth;
        //        monthstatusDataList.status = ERSConsts.UberMonthlyStatus.Pending_Comparison.ToValue();
        //        monthstatusDataList.cuser = userId;
        //        monthstatusDataList.cdate = DateTime.Now;
        //        monthstatusDataList.company = selectedCompany;

        //        List<UberTransactionalDay> dayData = await _UberTransactionalDayRepository.GetUberTransactionalDayByMonth(selectedCompany, selectedMonth);

        //        // 使用 excelDataList 生成預處理完成的 Excel 結果
        //        return await UploadUberMonth(excelDataList, userId, fileRno, monthstatusDataList, file, dayData);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"處理檔案時出錯: {ex.Message}");
        //    }
        //}

        public async Task<Result<string>> CheckTravelDay(string rno)
        {
            Result<string> result = new Result<string>();

            if (string.IsNullOrEmpty(rno))
            {
                return ResultHelper.Error(result, L["RnoHaveNoData"]);
            }

            CashHead cashHeadData = await _cashHeadRepository.GetByNo(rno);
            List<CashDetail> cashDetailData = await _cashDetailRepository.GetCashDetailsByNo(rno);

            if (cashHeadData == null || !cashDetailData.Any() || cashDetailData[0].gotime == null)
            {
                return ResultHelper.Error(result, L["RnoHaveNoData"]);
            }

            List<Holiday> holidataData = await _holidayRepository.CheckIsHoliday(cashHeadData.company, cashDetailData[0].gotime);
            if (holidataData.Any())
            {
                result.data = string.Join(",", holidataData.Select(i => i.HolidayDescr));
                return ResultHelper.Success(result.data);
            }

            return ResultHelper.Success(result.data = string.Empty);
        }

        /// <summary>
        /// 月結檔案上傳進行認列比對，並將結果儲存到資料庫
        /// 同時將檔案儲存到 MinIO 以便後續查詢下載使用
        /// </summary>
        private async Task<Result<string>> UploadUberMonth(
            List<UberExcelDTO> excelDataList, string userid, string fileRno, UberMonthlyStatus Newubermonthlystatus, IFormFile file, List<UberTransactionalDay> dayData)
        {
            Result<string> result = new Result<string>();

            var monthDataList =
                (from monthData in excelDataList
                 join day in dayData
                     on new { TripId = monthData.trip_id, Amount = monthData.transaction_amt_in_local }
                     equals new { TripId = day.TripId, Amount = day.TransactionAmountInHomeCurrency }
                     into gj
                 from matchingDay in gj.DefaultIfEmpty()
                 select new UberMonthlyStatusDetail
                 {
                     fileRno = fileRno,
                     status = matchingDay != null, // 有 match 就 true
                     DayTripId = matchingDay?.TripId,
                     MonthTripId = monthData.trip_id,
                     Day_TransactionAmountInHomeCurrency = matchingDay?.TransactionAmountInHomeCurrency ?? 0,
                     Month_TransactionAmountInHomeCurrency = (decimal)monthData.transaction_amt_in_local,
                     rno = matchingDay?.rno,
                     signStatus = matchingDay?.SignStatus ?? string.Empty,
                     DropOffDate = monthData.drop_off_date,
                     Email = monthData.email,
                     Program = monthData.program,
                     expenseCode = monthData.expense_code,
                     islist = matchingDay != null,
                     cuser = userid,
                     cdate = DateTime.Now,
                     company = Newubermonthlystatus.company
                 })
                    .Concat(
                        from day in dayData
                        where !excelDataList.Any(m =>
                            m.trip_id == day.TripId &&
                            m.transaction_amt_in_local == day.TransactionAmountInHomeCurrency)
                        select new UberMonthlyStatusDetail
                        {
                            fileRno = fileRno,
                            status = false,
                            DayTripId = day.TripId,
                            MonthTripId = null,
                            Day_TransactionAmountInHomeCurrency = (decimal)day.TransactionAmountInHomeCurrency,
                            Month_TransactionAmountInHomeCurrency = 0,
                            rno = day.rno,
                            signStatus = day.SignStatus,
                            islist = false,
                            cuser = userid,
                            cdate = DateTime.Now,
                            company = Newubermonthlystatus.company
                        })
                    .ToList();

            // 存取 minio 獲取路徑
            string minioPath = await SaveFile(file, fileRno, Newubermonthlystatus.company);

            try
            {
                if (monthDataList.Any())
                {

                    bool isAllMatched = monthDataList.All(x => (bool)x.status);
                    Newubermonthlystatus.status = isAllMatched
                        ? ERSConsts.UberMonthlyStatus.Match.ToValue()
                        : ERSConsts.UberMonthlyStatus.DataMismatch.ToValue();
                    Newubermonthlystatus.path = minioPath;

                    await _uberMonthlyStatusRepository.InsertAsync(Newubermonthlystatus);
                    await _uberMonthlyStatusDetailRepository.InsertManyAsync(monthDataList);
                }

                return ResultHelper.Success(result.data);

            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        private string ExtractStreetName(string address)
        {
            // 定義按優先級的正則
            var patterns = new[]
            {
                @"鄉\s*([\u4e00-\u9fa5]{1,10}(?:路|街))",
                @"鎮\s*([\u4e00-\u9fa5]{1,10}(?:路|街))",
                @"區\s*([\u4e00-\u9fa5A-Za-z0-9]{1,15}(?:路|街|大道|線|巷|弄)(?:\d*段)?)",
                @"縣\s*([\u4e00-\u9fa5A-Za-z0-9]{1,20}(?:路|街|大道|線|巷|弄)(?:\d*段)?)",
                @"市\s*([\u4e00-\u9fa5A-Za-z0-9]{1,20}(?:路|街|大道|線|巷|弄)(?:\d*段)?)",
                @"([\u4e00-\u9fa5]{2}(?:市|縣))"
            };

            foreach (var pattern in patterns)
            {
                // 使用正則進行匹配
                var match = Regex.Match(address, pattern);

                // 如果成功匹配，返回第一個匹配到的路名
                if (match.Success)
                {
                    return match.Groups[1].Value;
                }
            }

            return address;
        }

        /// <summary>
        /// 方案驗證只要包含以下三種方案類別之一即可通過驗證
        /// [ 一般車資 ]  [ 夜間加班 ] [ 交通車無法搭乘 ]
        /// </summary>
        private bool checkProgram(string program)
        {
            var patterns = new[]
            {
                ERSConsts.UberProgram.GENERAL_BUSINESS.ToValue(),
                ERSConsts.UberProgram.LATE_NIGHT_OVERTIME.ToValue(),
                ERSConsts.UberProgram.FULL_SHUTTLE.ToValue()
            };

            // 如果 program 符合其中一個，就回傳 true
            return patterns.Any(p => program == p);
        }

        /// <summary>
        /// UNO + monthly (YYYYYMM) + 3位隨機數字，直到生成一個唯一的 fileRno 為止
        /// </summary>
        private async Task<string> GetFileRno(string monthly)
        {
            string fileRno;

            // Keep generating fileRno until a unique one is found
            do
            {
                string randomSuffix = new Random().Next(100, 999).ToString();
                fileRno = "UNO" + monthly + randomSuffix;
            }
            while (await _uberMonthlyStatusRepository.checkFileRNo(fileRno));

            return fileRno;
        }

        /// <summary>
        /// Minio 上傳檔案並記錄原始檔名與儲存路徑
        /// </summary>
        private async Task<string> SaveFile(IFormFile file, string fileRno, string company)
        {
            string fileName = file.FileName;
            string path = "";
            string type = string.IsNullOrEmpty(_configuration.GetSection("UnitTest")?.Value)
                ? file.ContentType
                : "image/jpeg";

            try
            {
                using (var stream = file.OpenReadStream())
                {
                    // 上传文件到 Minio
                    path = await _minioDomainService.UberPutObjectAsync(company, "month", fileName, stream, type, ERSConsts.InvoiceArea.TW.ToString());
                }
                return path;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to upload file to Minio: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 重构后的 TransactionToSign 方法 - 完整代码 (Version 4 - 合并版)
        /// 统一处理流程，不区分单/重复TripId
        /// </summary>
        [UnitOfWork]
        public async Task<Result<List<string>>> TransactionToSign()
        {
            try
            {
                // ===== 阶段1：获取完整的待处理交易列表 =====
                Console.WriteLine("TransactionToSign called in UberDomainService.");

                var allTransactions = await _UberTransactionalDayRepository.GetUberTransactionalDayToSign(
                    new List<string>
                    {
                        ERSConsts.UberProgram.GENERAL_BUSINESS.ToValue(),
                        ERSConsts.UberProgram.LATE_NIGHT_OVERTIME.ToValue(),
                        ERSConsts.UberProgram.FULL_SHUTTLE.ToValue()
                    });

                if (allTransactions == null || allTransactions.Count == 0)
                {
                    Console.WriteLine("No transactions to sign.");
                    return ResultHelper.Error(new Result<List<string>>(), L["NoDataFound"]);
                }

                Console.WriteLine("Number of transactions to sign: " + allTransactions.Count);

                // ===== 阶段2：按TripId分组处理 =====
                var groupedByTripId = allTransactions.GroupBy(x => x.TripId).ToList();

                var invalidDeptList = new List<string>();
                var toSignedList = new List<UberTransactionalDay>();

                // ===== 阶段3：统一处理每个TripId分组 =====
                foreach (var tripIdGroup in groupedByTripId)
                {
                    var groupTransactions = tripIdGroup.ToList();

                    try
                    {
                        var groupResult = await ProcessTripIdGroup(groupTransactions);
                        toSignedList.AddRange(groupResult.ToSignedList);
                        invalidDeptList.AddRange(groupResult.InvalidDepts);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Exception processing TripId group {tripIdGroup.Key}: {ex.Message}");
                    }
                }

                // ===== 阶段4：批量保存 =====
                if (toSignedList.Count > 0)
                {
                    Console.WriteLine($"Total transactions to be signed: {toSignedList.Count}");
                    await _UberTransactionalDayRepository.UpdateManyAsync(toSignedList, true);
                    Console.WriteLine($"Inserted {toSignedList.Count} transactions into UberTransactionalDay.");
                }

                // ===== 阶段5：Adjustment =====
                await MonthlyAdjustment();

                Console.WriteLine("TransactionToSign end in UberDomainService.");
                return ResultHelper.Success(invalidDeptList);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing transactions: {ex.Message}");
                return ResultHelper.SystemError(new Result<List<string>>(), ex.Message);
                throw;
            }
        }

        // ============================================================
        // 统一的TripId分组处理方法
        // ============================================================

        /// <summary>
        /// 处理同一TripId的分组
        /// 逻辑：
        /// 1. 检查该分组是否包含Adjustment
        /// 2. 有Adjustment且金额总和 ≠ 0 → 生成1个CashHead + 多个CashDetail
        /// 3. 有Adjustment且金额总和 = 0 → 标记为Refunded
        /// 4. 无Adjustment或只有单条交易 → 按单条逻辑处理（每条生成1个CashHead）
        /// </summary>
        private async Task<TransactionProcessResult> ProcessTripIdGroup(List<UberTransactionalDay> groupTransactions)
        {
            var result = new TransactionProcessResult();

            try
            {
                // 分离Adjustment和普通交易
                var adjustmentTransactions = groupTransactions
                    .Where(x => x.TransactionType == ERSConsts.Uber_TransactionType_Adjustment)
                    .ToList();

                // ===== 关键判断：是否存在Adjustment且交易数 > 1 =====
                if (adjustmentTransactions.Count > 0 && groupTransactions.Count > 1)
                {
                    // 作为一个分组处理（1个CashHead + 多个CashDetail）
                    Console.WriteLine($"Processing group TripId: {groupTransactions[0].TripId} with {groupTransactions.Count} transactions (includes Adjustment)");
                    return await ProcessGroupAsBundle(groupTransactions);
                }

                // ===== 普通情况：逐条处理 =====
                Console.WriteLine($"Processing TripId: {groupTransactions[0].TripId} as individual transactions");
                foreach (var transaction in groupTransactions)
                {
                    var singleResult = await ProcessSingleTransaction(transaction);
                    if (singleResult.Transaction != null)
                    {
                        result.ToSignedList.Add(singleResult.Transaction);
                    }
                    if (!string.IsNullOrEmpty(singleResult.InvalidDept))
                    {
                        result.InvalidDepts.Add(singleResult.InvalidDept);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in ProcessTripIdGroup: {ex.Message}");
                return result;
            }
        }

        // ============================================================
        // 分组处理（1个CashHead + 多个CashDetail）
        // ============================================================

        /// <summary>
        /// 将一个TripId分组作为整体处理
        /// 生成1个CashHead + N个CashDetail
        /// </summary>
        private async Task<TransactionProcessResult> ProcessGroupAsBundle(List<UberTransactionalDay> groupTransactions)
        {
            var result = new TransactionProcessResult();

            try
            {
                // 计算总金额
                decimal totalAmount = groupTransactions.Sum(x => x.TransactionAmountInHomeCurrency ?? 0);

                Console.WriteLine($"Group TripId: {groupTransactions[0].TripId}, Total amount: {totalAmount}, Transaction count: {groupTransactions.Count}");

                // 验证所有交易的基础数据
                var validTransactions = new List<UberTransactionalDay>();

                foreach (var transaction in groupTransactions)
                {
                    // 距离验证
                    if (transaction.Distance <= 0)
                    {
                        Console.WriteLine($"Invalid distance for TripId: {transaction.TripId}");
                        continue;
                    }

                    // 员工验证
                    var employee = await _EmployeeInfoRepository.QueryByEmplidTermination(transaction.EmployeeId);
                    if (employee == null)
                    {
                        Console.WriteLine($"Invalid employee for TripId: {transaction.TripId}");
                        continue;
                    }

                    validTransactions.Add(transaction);
                }

                if (validTransactions.Count == 0)
                {
                    Console.WriteLine($"No valid transactions in group");
                    return result;
                }

                // 获取员工信息（使用第一条有效交易）
                var employee_info = await _EmployeeInfoRepository.QueryByEmplidTermination(validTransactions[0].EmployeeId);

                // ===== 关键判断：金额总和 =====
                if (totalAmount == 0)
                {
                    // 金额合计为0 → 所有交易标记为Refunded
                    foreach (var transaction in groupTransactions)
                    {
                        transaction.SignStatus = ERSConsts.FormStatus.Refunded.ToValue();
                    }
                    result.ToSignedList.AddRange(groupTransactions);
                    Console.WriteLine($"Zero total - all transactions marked as Refunded");
                    return result;
                }

                // ===== 金额总和 ≠ 0：生成1个CashHead + 多个CashDetail =====
                var rno = await _autoNoRepository.CreateCashUberRNo();
                var detailList = new List<CashDetail>();

                // 为每条有效交易生成一个CashDetail
                foreach (var transaction in validTransactions)
                {
                    var detail = BuildCashDetail(transaction, employee_info, rno);
                    detailList.Add(detail);
                }

                // 生成CashHead（使用第一条交易的信息和总金额）
                var cashHead = BuildCashHead(validTransactions[0], employee_info, rno, totalAmount);

                // 生成CashAmount
                var cashAmount = BuildCashAmount(validTransactions[0], employee_info, rno, totalAmount);

                // 保存到数据库
                await _cashHeadRepository.InsertAsync(cashHead);
                await _cashDetailRepository.InsertManyAsync(detailList);
                await _cashAmountRepository.InsertAsync(cashAmount);

                // 申请审批流
                var approvalResult = await _iApprovalFlowDomainService.ApplyUberApprovalFlow(cashHead, detailList);

                if (approvalResult.status == 1)
                {
                    // 所有交易标记为PendingApproval并记录rno
                    foreach (var transaction in groupTransactions)
                    {
                        transaction.rno = rno;
                        transaction.SignStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
                    }
                    result.ToSignedList.AddRange(groupTransactions);
                    Console.WriteLine($"Successfully created CashHead {rno} with {detailList.Count} CashDetails");
                }
                else
                {
                    Console.WriteLine($"Failed approval flow: {approvalResult.message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in ProcessGroupAsBundle: {ex.Message}");
            }

            return result;
        }

        // ============================================================
        // 单条处理（1个CashHead + 1个CashDetail）
        // ============================================================

        /// <summary>
        /// 处理单条交易
        /// 每条交易生成1个CashHead + 1个CashDetail
        /// </summary>
        private async Task<SingleTransactionResult> ProcessSingleTransaction(UberTransactionalDay transaction)
        {
            var result = new SingleTransactionResult();

            try
            {
                // 如果是 Adjustment 先去找於日結是否已有不認列狀態單據
                // 如果有已有不認列修正為 月結調整
                if (transaction.TransactionType == ERSConsts.Uber_TransactionType_Adjustment)
                {
                    var uberTransaction = await _UberTransactionalDayRepository.GetUberTransactionalDayByIdAndStatus(transaction.TripId, ERSConsts.FormStatus.Unrecognized.ToValue());

                    // TODO 流程更新查詢 MonthlyDetail
                    //var uberTransaction = await _uberMonthlyStatusDetailRepository.GetUberMonthlyDetailByTrypId(transaction.TripId, transaction.Company, transaction.TransactionAmountInLocalCurrency);
                    if (uberTransaction != null)
                    {
                        transaction.SignStatus = ERSConsts.FormStatus.MonthAdjustment.ToValue();
                        result.Transaction = transaction;
                        return result;
                    }
                }

                // 距离验证
                if (transaction.Distance <= 0)
                {
                    Console.WriteLine($"Skipping transaction as Distance is invalid (<= 0) for EmployeeId: {transaction.EmployeeId}");
                    return result;
                }

                // 员工验证
                var employee = await _EmployeeInfoRepository.QueryByEmplidTermination(transaction.EmployeeId);
                if (employee == null)
                {
                    Console.WriteLine($"Skipping transaction as EmployeeId is not valid");
                    return result;
                }

                // 部门验证
                var empOrg = await _EmpOrgRepository.GetDeptid(transaction.ExpenseCode.ToString().ToUpper().Trim());
                bool skipDeptValidation =
                    transaction.Program == ERSConsts.UberProgram.FULL_SHUTTLE.ToValue()
                    && transaction.Company == ERSConsts.Company_Code_WHQ;

                if (empOrg is null && !skipDeptValidation)
                {
                    result.InvalidDept = $"TripId:{transaction.TripId}, Dept:{transaction.ExpenseCode}";
                    transaction.SignStatus = ERSConsts.FormStatus.nullDataDeptid.ToValue();
                    result.Transaction = transaction;
                    return result;
                }

                // 深夜加班检查
                if (transaction.Program == ERSConsts.UberProgram.LATE_NIGHT_OVERTIME.ToValue())
                {
                    var holidays = await _holidayRepository.GetHolidaysByCompany(transaction.Company);
                    DateTime transactionDateTime = transaction.TransactionTimestamp.Value.DateTime;

                    // 检查周末
                    if (transactionDateTime.DayOfWeek == DayOfWeek.Saturday || transactionDateTime.DayOfWeek == DayOfWeek.Sunday)
                    {
                        Console.WriteLine($"Transaction date falls on a weekend for index. Skipping...");
                        return result;
                    }

                    // 检查国定假日
                    if (holidays.Any(h => h.HolidayDate.HasValue && h.HolidayDate.Value.Date == transactionDateTime.Date))
                    {
                        Console.WriteLine($"Transaction date is a holiday for index. Skipping...");
                        return result;
                    }
                }

                // 生成ERS单据
                var rno = await _autoNoRepository.CreateCashUberRNo();

                var cashHead = BuildCashHead(transaction, employee, rno, transaction.TransactionAmountInHomeCurrency);
                var cashDetail = BuildCashDetail(transaction, employee, rno);
                var cashAmount = BuildCashAmount(transaction, employee, rno, transaction.TransactionAmountInHomeCurrency);

                var detailList = new List<CashDetail> { cashDetail };

                await _cashHeadRepository.InsertAsync(cashHead);
                await _cashDetailRepository.InsertManyAsync(detailList);
                await _cashAmountRepository.InsertAsync(cashAmount);

                // 申请审批流
                var approvalResult = await _iApprovalFlowDomainService.ApplyUberApprovalFlow(cashHead, detailList);

                if (approvalResult.status == 1)
                {
                    transaction.rno = rno;
                    transaction.SignStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
                    result.Transaction = transaction;
                    Console.WriteLine($"Successfully processed transaction - Rno: {rno}");
                }
                else
                {
                    Console.WriteLine($"Failed to create approval flow for Rno: {rno}. Error: {approvalResult.message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception processing single transaction: {ex.Message}");
            }

            return result;
        }

        // ============================================================
        // 月結 Adjustment 處理，
        // ============================================================
        private async Task<string> MonthlyAdjustment()
        {
            try
            {
                var adjustmentData = await _UberTransactionalDayRepository.GetUberTransactionalDayAdjustment();

                var updateData = new List<UberTransactionalDay>();

                foreach (var data in adjustmentData)
                {
                    var uberTransaction = await _UberTransactionalDayRepository.GetUberTransactionalDayByIdAndStatus(data.TripId, ERSConsts.FormStatus.Unrecognized.ToValue());

                    // TODO
                    //var uberTransaction = await _uberMonthlyStatusDetailRepository.GetUberMonthlyDetailByTrypId(data.TripId,data.Company,data.TransactionAmountInLocalCurrency);

                    if (uberTransaction != null)
                    {
                        data.SignStatus = ERSConsts.FormStatus.MonthAdjustment.ToValue();
                        updateData.Add(data);
                    }
                }

                if (updateData.Any())
                {
                    await _UberTransactionalDayRepository.UpdateManyAsync(updateData);
                }

                return "Success";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in MonthlyAdjustment: {ex.Message}");
                return ex.Message;
            }
        }

        // ============================================================
        // 构建对象方法
        // ============================================================
        private CashHead BuildCashHead(
            UberTransactionalDay transaction,
            EmployeeInfo employee,
            string rno,
            decimal? amount = null)
        {
            if (amount == null)
                amount = transaction.TransactionAmountInHomeCurrency;

            return new CashHead()
            {
                rno = rno,
                formcode = ERSConsts.FormCode.CASH_UBER.ToString(),
                payeeId = employee.emplid,
                payeename = employee.name,
                deptid = employee.deptid,
                Program = transaction.Program,
                projectcode = null,
                BusinessTripNo = null,
                company = transaction.Company,
                companysap = transaction.Company,
                cuser = employee.emplid,
                cname = employee.name,
                cdate = System.DateTime.Now,
                currency = transaction.LocalCurrencyCode,
                amount = amount,
                status = ERSConsts.FormStatus.PendingApproval.ToValue(),
            };
        }

        private CashDetail BuildCashDetail(
            UberTransactionalDay transaction,
            EmployeeInfo employee,
            string rno)
        {
            string formattedDate = DateTimeHelper.ConvertToDateFormat(transaction.RequestDate.ToString());
            string formattedTime = DateTimeHelper.ConvertTo24HourFormat(transaction.RequestTime.ToString());
            DateTime startDate = DateTimeHelper.ConvertToDateTime(formattedDate, formattedTime);

            return new CashDetail()
            {
                rno = rno,
                formcode = ERSConsts.FormCode.CASH_UBER.ToString(),
                rdate = startDate,
                expname = transaction.Program,
                senarioname = transaction.Program,
                Destination = transaction.City + transaction.DropOffAddress,
                Origin = transaction.City + transaction.PickupAddress,
                baseamt = transaction.TransactionAmountInHomeCurrency,
                basecurr = transaction.LocalCurrencyCode,
                currency = transaction.LocalCurrencyCode,
                amount = transaction.TransactionAmountInHomeCurrency,
                cuser = employee.emplid,
                cdate = System.DateTime.Now,
                muser = null,
                mdate = System.DateTime.Now,
                billNoAndSummary = transaction.ExpenseMemo,
                Passenger = transaction.FirstName + transaction.LastName,
                deptid = transaction.ExpenseCode.ToString().ToUpper().Trim(),
                company = transaction.Company,
                gotime = transaction.RequestDate,
                backtime = transaction.DropOffDate
            };
        }

        private CashAmount BuildCashAmount(
            UberTransactionalDay transaction,
            EmployeeInfo employee,
            string rno,
            decimal? amount = null)
        {
            if (amount == null)
                amount = transaction.TransactionAmountInHomeCurrency;

            return new CashAmount()
            {
                rno = rno,
                formcode = ERSConsts.FormCode.CASH_UBER.ToString(),
                amount = (decimal)amount,
                actamt = (decimal)amount,
                currency = transaction.LocalCurrencyCode,
                cuser = employee.emplid,
                cdate = System.DateTime.Now,
                company = transaction.Company,
            };
        }

        // ============================================================
        // 结果类定义
        // ============================================================

        private class TransactionProcessResult
        {
            public List<UberTransactionalDay> ToSignedList { get; set; } = new();
            public List<string> InvalidDepts { get; set; } = new();
        }

        private class SingleTransactionResult
        {
            public UberTransactionalDay Transaction { get; set; }
            public string InvalidDept { get; set; }
        }

        public async Task<Result<List<string>>> GetProgramList()
        {
            List<string> ls = (await _UberTransactionalDayRepository.WithDetailsAsync()).OrderBy(x => x.Program).Select(x => x.Program).Distinct().ToList();
            return ResultHelper.Success(ls);
        }

    }
}

