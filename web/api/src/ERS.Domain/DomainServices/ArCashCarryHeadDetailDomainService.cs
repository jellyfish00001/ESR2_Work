using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.ArCashCarryDetail;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.Entities.Bank;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model.ArCashCarry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using CarryAccount = ERS.Model.ArCashCarry.ArCashCarryGeneralModel.CarryAccount;
using CarryConsts = ERS.ERSConsts.ArCashCarry;
using CarryLine = ERS.Model.ArCashCarry.ArCashCarryGeneralModel.CarryLine;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款入賬明細產製（檢視、會計編輯與檢核見 ArCashCarryDomainService）
    /// 產製流程：建立資料集 → 逐筆判定 DR／SA → 每類一筆 ch：共通 Default 分錄 → 依地區（TW／CN）調整欄位 → SA 欄位 → 借貸平衡 → 寫入
    /// </summary>
    public class ArCashCarryHeadDetailDomainService : CommonDomainService, IArCashCarryHeadDetailDomainService
    {
        private readonly IArCashCarryheadRepository _carryHeadRepository;
        private readonly IArCashCarryDetailRepository _carryDetailRepository;
        private readonly IArPaymentHeadRepository _headRepository;
        private readonly IArPaymentDetailRepository _detailRepository;
        private readonly IArSysPaymentItemRepository _itemRepository;
        private readonly IArSysPaymentTypeRepository _typeRepository;
        private readonly IRepository<ArBankFubon, Guid> _fubonRepository;
        private readonly IArBankStmtQrRepository _qrRepository;
        private readonly IArBankStmtIcbcRepository _icbcRepository;
        private readonly IArBankStmtCcbRepository _ccbRepository;
        private readonly IArBankStmtUnifiedRepository _unifiedRepository;
        private readonly IBDCompanyCategoryRepository _companyCategoryRepository;
        private readonly IEmployeeInfoRepository _employeeInfoRepository;
        private readonly IAutoNoRepository _autoNoRepository;
        private readonly ICurrencyDomainService _currencyDomainService;
        private readonly IFubonDomainService _fubonDomainService;
        private readonly IObjectMapper _objectMapper;
        private readonly ILogger<ArCashCarryHeadDetailDomainService> _logger;
        private readonly IToSapLogRepository _ToSapLogRepository;
        private readonly Common.EmailHelper _EmailHelper;
        private readonly IAppConfigRepository _appConfigRepository;
        private readonly IBDContactWindowRepository _bDContactWindowRepository;
        private readonly ICompanyRepository _CompanyRepository;
        /// <summary>
        /// 建構子
        /// </summary>
        public ArCashCarryHeadDetailDomainService(
            IArCashCarryheadRepository carryHeadRepository,
            IArCashCarryDetailRepository carryDetailRepository,
            IArPaymentHeadRepository headRepository,
            IArPaymentDetailRepository detailRepository,
            IArSysPaymentItemRepository itemRepository,
            IArSysPaymentTypeRepository typeRepository,
            IRepository<ArBankFubon, Guid> fubonRepository,
            IArBankStmtQrRepository qrRepository,
            IArBankStmtIcbcRepository icbcRepository,
            IArBankStmtCcbRepository ccbRepository,
            IArBankStmtUnifiedRepository unifiedRepository,
            IBDCompanyCategoryRepository companyCategoryRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IAutoNoRepository autoNoRepository,
            ICurrencyDomainService currencyDomainService,
            IFubonDomainService fubonDomainService,
            IObjectMapper objectMapper,
            IAppConfigRepository appConfigRepository,
            ILogger<ArCashCarryHeadDetailDomainService> logger,
            IBDContactWindowRepository bDContactWindowRepository,
            IToSapLogRepository toSapLogRepository,
            ICompanyRepository companyRepository,
            Common.EmailHelper emailHelper)
        {
            _carryHeadRepository = carryHeadRepository;
            _carryDetailRepository = carryDetailRepository;
            _appConfigRepository = appConfigRepository;
            _bDContactWindowRepository = bDContactWindowRepository;
            _EmailHelper = emailHelper;
            _headRepository = headRepository;
            _detailRepository = detailRepository;
            _itemRepository = itemRepository;
            _typeRepository = typeRepository;
            _fubonRepository = fubonRepository;
            _qrRepository = qrRepository;
            _icbcRepository = icbcRepository;
            _ccbRepository = ccbRepository;
            _unifiedRepository = unifiedRepository;
            _companyCategoryRepository = companyCategoryRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _autoNoRepository = autoNoRepository;
            _currencyDomainService = currencyDomainService;
            _fubonDomainService = fubonDomainService;
            _objectMapper = objectMapper;
            _logger = logger;
            _CompanyRepository = companyRepository;
            _ToSapLogRepository = toSapLogRepository;
        }

        /// <summary>
        /// 產生或重產入賬明細（僅無 ch，或全部為 Unposted／NoNeedPost 時允許）
        /// </summary>
        public async Task<Result<List<ArCashCarryheadDto>>> GenerateAsync(string rno, string userId)
        {
            Result<List<ArCashCarryheadDto>> result = new Result<List<ArCashCarryheadDto>>();
            if (string.IsNullOrWhiteSpace(rno))
            {
                return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
            }

            // 已有 Posted／Posting 等不可覆蓋的 ch 時不可重產；NoNeedPost 可整批重寫
            rno = rno.Trim();
            List<ArCashCarryhead> existingHeads = await QueryHeads(rno);
            if (existingHeads.Any(h => !IsReplaceableCarryStatus(h)))
            {
                return ResultHelper.Error(result, L["ArCashCarry-NotRegeneratable", rno]);
            }

            // 載入來源資料並逐筆判定 DR／SA，所有檢核錯誤一次回傳
            ArCashCarryGeneralModel model = await PrepareGeneralModel(rno, userId);
            List<string> docTypes = new List<string>();
            if (model.Lines.Count > 0)
            {
                docTypes = ResolveDocTypes(model);
            }

            if (!model.IsValid)
            {
                return ResultHelper.Error(result, Localize(model));
            }

            // A09 薪資退回理應全為跨月 SA，出現 DR 只記錄不擋
            if (docTypes.Contains(CarryConsts.DocTypeDr) && string.Equals(
                model.Item.payment_subject_module, CarryConsts.ModuleSalaryRefund, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("ArCashCarry A09 slip has DR lines: {Rno}", rno);
            }

            // 每個文件類型各產一筆 ch（DR seq 1、SA 接續），各自取 carryno／zmesgid
            DateTime now = DateTime.Now;
            for (int i = 0; i < docTypes.Count; i++)
            {
                string carryNo = await _autoNoRepository.CreateArCarryNo();
                string zmesgid = await _autoNoRepository.CreateArRno();
                BuildCarryHeadAndDetails(model, docTypes[i], i + 1, carryNo, zmesgid, now);
            }

            // 逐 ch 借貸平衡（DR／SA 皆比對）
            foreach (ArCashCarryhead head in model.CarryHeads)
            {
                (string balanceKey, object[] balanceArgs) = CheckHeadBalance(
                    rno, head, DetailsOf(head, model.CarryDetails), model.AmountDecimals);
                if (balanceKey != null)
                {
                    model.Fail(balanceKey, balanceArgs);
                }
            }

            if (!model.IsValid)
            {
                return ResultHelper.Error(result, Localize(model));
            }

            ApplyNoNeedPostStatus(model);

            // 刪舊可覆蓋的 ch 後寫入新 ch／cd
            await DeleteReplaceableCarry(existingHeads);
            await _carryHeadRepository.InsertManyAsync(model.CarryHeads, true);
            await _carryDetailRepository.InsertManyAsync(model.CarryDetails, true);

            _logger.LogInformation(
                "ArCashCarry generated {Rno}: carrynos={CarryNos}, doctypes={DocTypes}, lines={Count}",
                rno,
                string.Join(",", model.CarryHeads.Select(h => h.CarryNo)),
                string.Join(",", docTypes),
                model.CarryDetails.Count);
            return ResultHelper.Success(
ToHeadDtos(_objectMapper, model.CarryHeads, model.CarryDetails),
                "Success",
                model.CarryDetails.Count);
        }

        /// <summary>
        /// 載入繳款單頭／明細／事項／公司別／匯率／交易時間並做基本檢核；
        /// 錯誤全部收集，只有單頭不存在時立即結束
        /// </summary>
        private async Task<ArCashCarryGeneralModel> PrepareGeneralModel(string rno, string userId)
        {
            ArCashCarryGeneralModel model = new ArCashCarryGeneralModel { Rno = rno, UserId = userId };

            // 單頭不存在才結束；AR01 仍產生明細，狀態在寫入前改為 NoNeedPost
            model.Head = await _headRepository.GetByRnoAsync(rno);
            if (model.Head == null)
            {
                model.Fail("ArCashCarry-HeadNotFound", rno);
                return model;
            }

            // 明細、繳款事項（gl_account 必填）、客戶代碼
            List<ArPaymentDetail> details = await _detailRepository.GetByRnoAsync(rno);
            if (details.Count == 0)
            {
                model.Fail("ArCashCarry-DetailNotFound", rno);
            }

            ArPaymentHead head = model.Head;
            model.Item = await (await _itemRepository.WithDetailsAsync())
                .AsNoTracking()
                .FirstOrDefaultAsync(i =>
                    i.company == head.company
                    && i.payment_type_code == head.payment_type
                    && i.payment_subject == head.payment_subject);
            if (model.Item == null)
            {
                model.Fail("ArCashCarry-PaymentItemNotFound", rno, head.payment_subject);
            }
            else if (string.IsNullOrWhiteSpace(model.Item.gl_account))
            {
                model.Fail("ArCashCarry-GlAccountRequired", rno, head.payment_subject);
            }

            if (string.IsNullOrWhiteSpace(head.customer_code))
            {
                model.Fail("ArCashCarry-CustomerCodeRequired", rno);
            }

            // 公司別：本位幣、地區（TW／CN 決定金額小數位）
            model.CompanyInfo = await (await _companyCategoryRepository.WithDetailsAsync())
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.company == head.company);
            bool hasCompany = model.CompanyInfo != null && !string.IsNullOrWhiteSpace(model.CompanyInfo.BaseCurrency);
            if (!hasCompany)
            {
                model.Fail("ArCashCarry-CompanyCategoryNotFound", head.company);
            }
            else
            {
                model.Area = StringHelper.NormalizeCode(model.CompanyInfo.Area);
                int? amountDecimals = ResolveAmountDecimals(model.Area);
                if (amountDecimals.HasValue)
                {
                    model.AmountDecimals = amountDecimals.Value;
                }
                else
                {
                    model.Fail("ArCashCarry-CompanyNotSupported", head.company);
                }
            }

            // 幣別須單一，再依填單日取對本位幣匯率
            if (details.Count > 0)
            {
                model.Currency = ResolveSingleCurrency(details);
                if (model.Currency == null)
                {
                    model.Fail("ArCashCarry-MultiCurrency", rno);
                }
            }

            if (hasCompany && model.Currency != null)
            {
                (decimal actualRate, decimal rawRate, decimal _) =
                    await _currencyDomainService.queryRate3(model.Currency, model.CompanyInfo.BaseCurrency, head.cdate);
                if (actualRate <= 0 || rawRate <= 0)
                {
                    model.Fail("ArCashCarry-RateNotFound", model.Currency, model.CompanyInfo.BaseCurrency);
                }
                else
                {
                    model.Rate = rawRate;
                    model.ActualRate = actualRate;
                }
            }

            // 申請人工號（TW Assignment 用）與 order 是否改帶專案代碼
            model.ApplicantEmplid = await ResolveApplicantEmplid(head);
            model.UseProjectOrder = await IsProjectOrderPaymentType(head.payment_type);

            // 依行號逐筆拆帳號與交易時間，每筆各自收集錯誤
            List<ArPaymentDetail> ordered = details
                .OrderBy(d => ParseLineNo(d.line_no))
                .ThenBy(d => d.cdate)
                .ToList();
            for (int i = 0; i < ordered.Count; i++)
            {
                int carryItem = ResolveCarryItem(ordered[i].line_no, i);
                CarryLine line = await BuildLine(model, ordered[i], carryItem);
                if (line != null)
                {
                    model.Lines.Add(line);
                }
            }

            return model;
        }

        /// <summary>
        /// 拆匯款帳號與金額並解析交易時間，失敗時記錄於 model 並回 null
        /// </summary>
        private async Task<CarryLine> BuildLine(ArCashCarryGeneralModel model, ArPaymentDetail detail, int carryItem)
        {
            string lineNo = DisplayLineNo(detail, carryItem);
            decimal amount = detail.amount ?? 0m;
            if (amount <= 0)
            {
                model.Fail("ArCashCarry-AmountInvalid", model.Rno, lineNo);
                return null;
            }

            // 匯款帳號：單一帳號整筆金額；多帳號依開立時規則（每帳號上限 30000）拆金額
            IReadOnlyList<string> bankAccounts = _fubonDomainService.ParseBankAccounts(detail.bank_account);
            List<CarryAccount> accounts = new List<CarryAccount>();
            if (bankAccounts.Count <= 1)
            {
                string single = string.Empty;
                if (bankAccounts.Count == 1)
                {
                    single = bankAccounts[0];
                }

                accounts.Add(new CarryAccount { BankAccount = single, Amount = amount });
            }
            else
            {
                IReadOnlyList<decimal> splitAmounts = _fubonDomainService.SplitPaymentAmounts(amount);
                if (splitAmounts.Count != bankAccounts.Count)
                {
                    model.Fail("ArCashCarry-AccountSplitMismatch", model.Rno, lineNo);
                    return null;
                }

                for (int i = 0; i < bankAccounts.Count; i++)
                {
                    accounts.Add(new CarryAccount { BankAccount = bankAccounts[i], Amount = splitAmounts[i] });
                }
            }

            // 溢繳／舊 IncorrectAmount 且實繳＞應繳：各 VA 改用富邦實繳金額入帳
            bool bookActual = false;
            if (ArPaymentCheckStatusHelper.IsDetailOverpaid(detail.check_status)
                || ArPaymentCheckStatusHelper.IsLegacyIncorrectAmount(detail.check_status))
            {
                List<CarryAccount> actualAccounts = new List<CarryAccount>();
                decimal actualTotal = 0m;
                bool anyMissing = false;
                foreach (CarryAccount account in accounts)
                {
                    if (string.IsNullOrWhiteSpace(account.BankAccount))
                    {
                        anyMissing = true;
                        break;
                    }

                    decimal? fubonAmt = await FindFubonAmount(account.BankAccount, detail.Id);
                    if (!fubonAmt.HasValue || fubonAmt.Value <= 0m)
                    {
                        anyMissing = true;
                        break;
                    }

                    actualAccounts.Add(new CarryAccount
                    {
                        BankAccount = account.BankAccount,
                        Amount = fubonAmt.Value
                    });
                    actualTotal += fubonAmt.Value;
                }

                if (!anyMissing
                    && (ArPaymentCheckStatusHelper.IsDetailOverpaid(detail.check_status)
                        || actualTotal > amount))
                {
                    accounts = actualAccounts;
                    bookActual = true;
                }
            }

            // 交易時間：有 stmt_id 取對帳單；現金無對帳單／VA 則用填單日；其餘查富邦入帳
            DateTime? stmtTxnTime = null;
            if (detail.stmt_id.HasValue)
            {
                stmtTxnTime = await FindStmtTxnTime(detail.stmt_id.Value);
            }

            bool isCash = IsCashPaymentMethod(model.Head?.payment_method);
            foreach (CarryAccount account in accounts)
            {
                if (stmtTxnTime.HasValue)
                {
                    account.TxnTime = stmtTxnTime;
                }
                else if (isCash)
                {
                    account.TxnTime = model.Head.cdate;
                }
                else
                {
                    account.TxnTime = await FindFubonTxnTime(account.BankAccount, detail.Id);
                }

                if (!account.TxnTime.HasValue)
                {
                    model.Fail("ArCashCarry-TxnTimeNotFound", model.Rno, lineNo);
                    return null;
                }
            }

            return new CarryLine
            {
                Detail = detail,
                CarryItem = carryItem,
                Accounts = accounts,
                BookActualAmount = bookActual
            };
        }

        /// <summary>
        /// 依 stmt_id 依序查 QR／ICBC／CCB／Unified 取交易時間（查找順序同 BindPaymentSlipRnoAsync）
        /// </summary>
        private async Task<DateTime?> FindStmtTxnTime(Guid stmtId)
        {
            if (stmtId == Guid.Empty)
            {
                return null;
            }

            ArBankStmtQr qr = await _qrRepository.FindAsync(stmtId);
            if (qr != null)
            {
                return qr.txnTime;
            }

            ArBankStmtIcbc icbc = await _icbcRepository.FindAsync(stmtId);
            if (icbc != null)
            {
                return icbc.txnTime;
            }

            ArBankStmtCcb ccb = await _ccbRepository.FindAsync(stmtId);
            if (ccb != null)
            {
                return ccb.txnTime;
            }

            ArBankStmtUnified unified = await _unifiedRepository.FindAsync(stmtId);
            if (unified != null)
            {
                return unified.txnTime;
            }

            return null;
        }

        /// <summary>
        /// 是否為現金繳款（無對帳單／虛擬帳號）
        /// </summary>
        private static bool IsCashPaymentMethod(string paymentMethod)
        {
            return string.Equals(
                paymentMethod?.Trim(),
                ERSConsts.ArPaymentMethod.CASH.ToString(),
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 依虛擬帳號查富邦明細交易時間（優先取已壓上同一 detail 的列）
        /// </summary>
        private async Task<DateTime?> FindFubonTxnTime(string bankAccount, Guid detailId)
        {
            if (string.IsNullOrWhiteSpace(bankAccount))
            {
                return null;
            }

            List<ArBankFubon> rows = await (await _fubonRepository.GetQueryableAsync())
                .AsNoTracking()
                .Where(f => f.bank_account == bankAccount)
                .ToListAsync();
            if (rows.Count == 0)
            {
                return null;
            }

            ArBankFubon matched = rows.FirstOrDefault(f => detailId.Equals(f.ar_payment_detail));
            if (matched != null)
            {
                return matched.txn_time;
            }

            return rows.Max(f => f.txn_time);
        }

        /// <summary>
        /// 依虛擬帳號查富邦入帳金額（優先同一 detail；否則同帳號加總）
        /// </summary>
        private async Task<decimal?> FindFubonAmount(string bankAccount, Guid detailId)
        {
            if (string.IsNullOrWhiteSpace(bankAccount))
            {
                return null;
            }

            List<ArBankFubon> rows = await (await _fubonRepository.GetQueryableAsync())
                .AsNoTracking()
                .Where(f => f.bank_account == bankAccount)
                .ToListAsync();
            if (rows.Count == 0)
            {
                return null;
            }

            List<ArBankFubon> matched = rows
                .Where(f => detailId.Equals(f.ar_payment_detail))
                .ToList();
            if (matched.Count > 0)
            {
                return matched.Sum(f => f.amount);
            }

            return rows.Sum(f => f.amount);
        }

        /// <summary>
        /// 依 applicant_name 查工號；查無或多筆時以填單人工號比對，仍無法唯一則放空
        /// </summary>
        private async Task<string> ResolveApplicantEmplid(ArPaymentHead head)
        {
            string name = head.applicant_name?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            List<string> emplids = await (await _employeeInfoRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(e => e.name == name || e.name_a == name)
                .Select(e => e.emplid)
                .Distinct()
                .ToListAsync();
            if (emplids.Count == 1)
            {
                return emplids[0];
            }

            if (!string.IsNullOrWhiteSpace(head.cuser) && emplids.Contains(head.cuser))
            {
                return head.cuser;
            }

            _logger.LogWarning(
                "ArCashCarry applicant emplid not unique for {Rno}: name={Name}, matches={Count}",
                head.rno, name, emplids.Count);
            return null;
        }

        /// <summary>
        /// 繳款類別名稱是否為遺失賠償／特賣
        /// </summary>
        private async Task<bool> IsProjectOrderPaymentType(string paymentTypeCode)
        {
            if (string.IsNullOrWhiteSpace(paymentTypeCode))
            {
                return false;
            }

            ArSysPaymentType type = (await _typeRepository.GetActiveByCodesAsync(new List<string> { paymentTypeCode }))
                .FirstOrDefault();
            if (type == null)
            {
                return false;
            }

            string[] names = { type.payment_type_name_zhtw, type.payment_type_name_zhcn, type.payment_type_name_en };
            return names.Any(n => !string.IsNullOrEmpty(n)
                && CarryConsts.ProjectOrderKeywords.Any(k => n.Contains(k, StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>
        /// 單內所有明細須同一幣別，不一致或未填回 null
        /// </summary>
        internal static string ResolveSingleCurrency(IEnumerable<ArPaymentDetail> details)
        {
            List<string> currencies = details
                .Select(d => (d.currency ?? string.Empty).Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (currencies.Count != 1 || string.IsNullOrEmpty(currencies[0]))
            {
                return null;
            }

            return currencies[0];
        }

        /// <summary>
        /// 逐筆明細判定文件類型寫入 CarryLine.DocType（同月 DR、跨月 SA），回傳出現的類型（DR 在前）；
        /// 逐筆收集交易時間缺漏或帳號月份混合的錯誤，有錯誤時回空清單
        /// </summary>
        internal static List<string> ResolveDocTypes(ArCashCarryGeneralModel model)
        {
            List<string> docTypes = new List<string>();
            if (!model.Head.cdate.HasValue)
            {
                model.Fail("ArCashCarry-HeadDateMissing", model.Rno);
                return docTypes;
            }

            string fillMonth = FormatYearMonth(model.Head.cdate.Value);
            if (model.Lines.Count == 0)
            {
                model.Fail("ArCashCarry-TxnTimeNotFound", model.Rno, string.Empty);
                return docTypes;
            }

            // 每筆明細的所有帳號收款月份需一致：全同填單月 DR、全不同 SA、混合回錯
            foreach (CarryLine line in model.Lines)
            {
                string lineNo = DisplayLineNo(line.Detail, line.CarryItem);
                if (line.Accounts.Count == 0 || line.Accounts.Any(a => !a.TxnTime.HasValue))
                {
                    model.Fail("ArCashCarry-TxnTimeNotFound", model.Rno, lineNo);
                    continue;
                }

                int sameMonthCount = line.Accounts.Count(a => FormatYearMonth(a.TxnTime.Value) == fillMonth);
                if (sameMonthCount == line.Accounts.Count)
                {
                    line.DocType = CarryConsts.DocTypeDr;
                }
                else if (sameMonthCount == 0)
                {
                    line.DocType = CarryConsts.DocTypeSa;
                }
                else
                {
                    model.Fail("ArCashCarry-MixedDocType", model.Rno, lineNo);
                }
            }

            if (!model.IsValid)
            {
                return docTypes;
            }

            // 固定 DR 在前，決定 ch 的 seq 順序
            foreach (string docType in new[] { CarryConsts.DocTypeDr, CarryConsts.DocTypeSa })
            {
                if (model.Lines.Any(l => l.DocType == docType))
                {
                    docTypes.Add(docType);
                }
            }

            return docTypes;
        }

        /// <summary>
        /// 依文件類型產生一筆 ch 與其 cd（Default 模板→地區調整→SA 欄位），附加到 model.CarryHeads／CarryDetails
        /// </summary>
        internal static void BuildCarryHeadAndDetails(
            ArCashCarryGeneralModel model,
            string docType,
            int seq,
            string carryNo,
            string zmesgid,
            DateTime now)
        {
            // 1. Default 模板：只取同類型明細組借貸，本 ch 有錯就不加入 model
            ArCashCarryhead head = CreateHead(model, docType, seq, carryNo, zmesgid, now);
            List<ArCashCarrydetail> details = new List<ArCashCarrydetail>();
            int errorCount = model.Errors.Count;
            foreach (CarryLine line in model.Lines.Where(l => l.DocType == docType))
            {
                AppendDefaultLine(model, head, details, line, model.AmountDecimals, now);
            }

            if (model.Errors.Count > errorCount)
            {
                return;
            }

            // 2. 地區調整（TW／CN 的日期、記帳碼、ref、Line Text 等）
            AreaHeadsAndDetails(model, head, details);
            if (model.Errors.Count > errorCount)
            {
                return;
            }

            // 3. SA 最後覆寫 Assignment／Line Text
            if (docType == CarryConsts.DocTypeSa)
            {
                AdjustSaDetails(model, details);
            }

            model.CarryHeads.Add(head);
            model.CarryDetails.AddRange(details);
        }

        /// <summary>
        /// 共通模板 ch 固定欄位（doctyp／seq 依傳入類型與順序）
        /// </summary>
        private static ArCashCarryhead CreateHead(
            ArCashCarryGeneralModel model,
            string docType,
            int seq,
            string carryNo,
            string zmesgid,
            DateTime now)
        {
            ArPaymentHead h = model.Head;
            ArCashCarryhead head = new ArCashCarryhead
            {
                CarryNo = carryNo,
                CompanyCode = h.company,
                company = h.company,
                BaseCurr = model.CompanyInfo.BaseCurrency,
                CompanySap = model.CompanyInfo.CompanySap,
                Doctyp = docType,
                Rate = model.Rate,
                Rno = h.rno,
                PostStatus = ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString(),
                Seq = seq,
                Zmesgid = zmesgid,
                cuser = model.UserId,
                cdate = now,
                muser = model.UserId,
                mdate = now
            };
            head.SetId(Guid.NewGuid());
            return head;
        }

        /// <summary>
        /// 組單筆明細的借方與貸方金額，稅額按帳號比例分攤，actamt2 尾差調到最後一筆貸方；
        /// DR 先產借方再產 50；SA 先產 50 再加總產借方 40；溢繳時金額以富邦實繳並依繳款事項稅率重算稅金
        /// </summary>
        private static void AppendDefaultLine(
            ArCashCarryGeneralModel model,
            ArCashCarryhead head,
            List<ArCashCarrydetail> details,
            CarryLine line,
            int decimals,
            DateTime now)
        {
            // 借方基準：Even／短缺用應繳；溢繳用各 VA 富邦實繳合計
            decimal debit1;
            if (line.BookActualAmount)
            {
                debit1 = AmountHelper.Round(line.Accounts.Sum(a => a.Amount), decimals);
            }
            else
            {
                debit1 = AmountHelper.Round(line.Detail.amount ?? 0m, decimals);
            }

            decimal debit2 = AmountHelper.Exchange(debit1, model.ActualRate, decimals);
            bool isSa = head.Doctyp == CarryConsts.DocTypeSa;

            // DR：先產借方合計（地區調整再寫 01／09）
            if (!isSa)
            {
                ArCashCarrydetail debit = CreateDetail(model, head, details, line, now);
                debit.AcctCode = model.Head.customer_code;
                debit.Actamt1 = debit1;
                debit.Actamt2 = debit2;
                details.Add(debit);
            }

            // 金額按帳號分配，稅額再按帳號金額比例分攤（尾差放最後一筆）
            List<decimal> accountAmounts =
                AmountHelper.Allocate(debit1, line.Accounts.Select(a => a.Amount).ToList(), decimals);
            decimal taxTotal = ResolveTaxTotal(model, line, debit1, decimals);
            bool hasTaxLine = !string.IsNullOrWhiteSpace(model.Item?.tax_gl_account) && taxTotal > 0m;
            List<decimal> accountTaxes = new List<decimal>();
            if (hasTaxLine)
            {
                accountTaxes = AmountHelper.Allocate(taxTotal, accountAmounts, decimals);
            }

            // 貸方：每個帳號一筆 50 會科（扣稅後）＋一筆 50 稅金
            List<ArCashCarrydetail> credits = new List<ArCashCarrydetail>();
            for (int i = 0; i < line.Accounts.Count; i++)
            {
                decimal tax = 0m;
                if (hasTaxLine)
                {
                    tax = accountTaxes[i];
                }

                decimal gl = accountAmounts[i] - tax;
                if (gl < 0m)
                {
                    model.Fail("ArCashCarry-TaxExceedsAmount", model.Rno, line.Detail.line_no);
                    return;
                }

                if (gl > 0m)
                {
                    credits.Add(CreateCredit(model, head, details, line, line.Accounts[i], model.Item.gl_account, gl, now));
                }

                if (tax > 0m)
                {
                    // 50 稅金：Actamt＝稅額；TaxAmt＝未稅淨額（繳款金額扣除稅金）
                    ArCashCarrydetail taxCredit = CreateCredit(
                        model, head, details, line, line.Accounts[i], model.Item.tax_gl_account, tax, now);
                    taxCredit.TaxAmt1 = gl;
                    credits.Add(taxCredit);
                }
            }

            // 本位幣逐筆換算，最後一筆貸方吸收尾差使合計等於借方本位幣
            decimal allocated = 0m;
            for (int i = 0; i < credits.Count; i++)
            {
                if (i == credits.Count - 1)
                {
                    credits[i].Actamt2 = debit2 - allocated;
                }
                else
                {
                    credits[i].Actamt2 = AmountHelper.Exchange(credits[i].Actamt1, model.ActualRate, decimals);
                    allocated += credits[i].Actamt2;
                }

                // Tax Base LC＝Tax Base × 匯率（與請款稅行一致）
                if (credits[i].TaxAmt1.HasValue)
                {
                    credits[i].TaxAmt2 = AmountHelper.Exchange(credits[i].TaxAmt1.Value, model.ActualRate, decimals);
                }
            }

            // SA：加總本 line 貸方 50 後產借方 40（acctcode＝customer_code）
            if (isSa)
            {
                AppendSaDebitFromCredits(model, head, details, line, credits, now);
            }
        }

        /// <summary>
        /// SA：加總本 line 已產的 50 分錄金額，產生一筆借方 40
        /// </summary>
        private static void AppendSaDebitFromCredits(
            ArCashCarryGeneralModel model,
            ArCashCarryhead head,
            List<ArCashCarrydetail> details,
            CarryLine line,
            IReadOnlyCollection<ArCashCarrydetail> credits,
            DateTime now)
        {
            if (credits == null || credits.Count == 0)
            {
                return;
            }

            ArCashCarrydetail debit = CreateDetail(model, head, details, line, now);
            debit.PostKey = CarryConsts.PostKeyDebitSa;
            debit.AcctCode = model.Head.customer_code;
            debit.Actamt1 = credits.Sum(c => c.Actamt1);
            debit.Actamt2 = credits.Sum(c => c.Actamt2);
            details.Add(debit);
        }

        /// <summary>
        /// 稅金合計：溢繳依繳款事項 tax_rate 重算；Even 等維持 detail.tax_amount
        /// </summary>
        private static decimal ResolveTaxTotal(
            ArCashCarryGeneralModel model,
            CarryLine line,
            decimal debit1,
            int decimals)
        {
            if (!line.BookActualAmount)
            {
                return AmountHelper.Round(line.Detail.tax_amount ?? 0m, decimals);
            }

            decimal taxRate = model.Item?.tax_rate ?? 0m;
            if (taxRate <= 0m || string.IsNullOrWhiteSpace(model.Item?.tax_gl_account))
            {
                return 0m;
            }

            // 含稅實繳 ÷ (1+rate) = 未稅；差額為稅（對齊開立頁 calculateDerivedAmounts）
            decimal untaxed = AmountHelper.Round(debit1 / (1m + taxRate), decimals);
            decimal tax = debit1 - untaxed;
            if (tax < 0m)
            {
                return 0m;
            }

            return tax;
        }

        /// <summary>
        /// 建立貸方 50 分錄並記錄對應匯款帳號
        /// </summary>
        private static ArCashCarrydetail CreateCredit(
            ArCashCarryGeneralModel model,
            ArCashCarryhead head,
            List<ArCashCarrydetail> details,
            CarryLine line,
            CarryAccount account,
            string acctCode,
            decimal amount1,
            DateTime now)
        {
            ArCashCarrydetail credit = CreateDetail(model, head, details, line, now);
            credit.PostKey = CarryConsts.PostKeyCredit;
            credit.AcctCode = acctCode;
            credit.Actamt1 = amount1;
            // 42180000：產製時帶入表頭客戶碼（TradingPartner 仍由會計維護）
            ArCashCarryDomainService.ApplyCusterCodeFromHead(credit, model.Head?.customer_code);
            details.Add(credit);
            model.CreditAccounts[credit.Id] = account;
            return credit;
        }

        /// <summary>
        /// 建立 cd 並帶入共通固定欄位（item 在所屬 ch 內依加入順序遞增，seq／doctyp 跟 ch）
        /// </summary>
        private static ArCashCarrydetail CreateDetail(
            ArCashCarryGeneralModel model,
            ArCashCarryhead head,
            List<ArCashCarrydetail> details,
            CarryLine line,
            DateTime now)
        {
            ArPaymentHead h = model.Head;
            int item = details.Count + 1;
            ArCashCarrydetail detail = new ArCashCarrydetail
            {
                CarryNo = head.CarryNo,
                CashCarryHeadId = head.Id,
                CarryItem = line.CarryItem,
                Seq = head.Seq,
                Item = item,
                Rno = h.rno,
                DocDate = h.cdate,
                CompanySap = head.CompanySap,
                BaseCurr = head.BaseCurr,
                Rate = model.Rate,
                DocHead = h.rno,
                DocTyp = head.Doctyp,
                PayTyp = string.Empty,
                ProfiCenter1 = model.Item.profit_center,
                FormCode = CarryConsts.FormCode,
                company = h.company,
                cuser = model.UserId,
                cdate = now,
                muser = model.UserId,
                mdate = now
            };
            detail.SetId(Guid.NewGuid());
            return detail;
        }

        /// <summary>
        /// 依地區調整 Default 模板欄位
        /// </summary>
        private static void AreaHeadsAndDetails(
            ArCashCarryGeneralModel model,
            ArCashCarryhead head,
            List<ArCashCarrydetail> details)
        {
            switch (model.Area)
            {
                case CarryConsts.AreaTw:
                    AdjustTwHeadsAndDetails(model, head, details);
                    break;
                case CarryConsts.AreaCn:
                    AdjustCnHeadsAndDetails(model, head, details);
                    break;
                default:
                    model.Fail("ArCashCarry-CompanyNotSupported", model.Head.company);
                    break;
            }
        }

        /// <summary>
        /// TW：ch postdate 由入帳 Job 帶入、docdate＝h.cdate、reference 空；cd 寫 PNAME／LIEYI／ZLHYD；借方 01，50 會科帶 ref1～3 與 order，50 稅金帶 taxamt
        /// </summary>
        private static void AdjustTwHeadsAndDetails(
            ArCashCarryGeneralModel model,
            ArCashCarryhead head,
            List<ArCashCarrydetail> details)
        {
            // ch：postdate 留給入帳 Job 帶入
            string rno = model.Head.rno;
            string ref2 = StringHelper.TakeRight(rno, CarryConsts.Ref2TailLength);
            string pname = StringHelper.Truncate(model.Item.invoice_name, 256);
            string lieyi = StringHelper.Truncate(model.Head.print_invoice, 1);
            string zlhyd = StringHelper.Truncate(model.Head.charity_id, 10);
            head.PostDate = null;
            head.DocDate = model.Head.cdate;
            head.Reference = null;

            foreach (ArCashCarrydetail detail in details)
            {
                detail.Pname = pname;
                detail.Lieyi = lieyi;
                detail.Zlhyd = zlhyd;
                detail.Ref = null;
                detail.LineText = string.Empty;
                if (IsDebit(detail))
                {
                    // 借方：DR＝01、SA＝40；共用 ref1～3、稅碼、成本中心、申請人工號
                    if (head.Doctyp == CarryConsts.DocTypeSa)
                    {
                        detail.PostKey = CarryConsts.PostKeyDebitSa;
                    }
                    else
                    {
                        detail.PostKey = CarryConsts.PostKeyDebitTw;
                    }

                    detail.Ref1 = CarryConsts.Ref1Tw;
                    detail.Ref2 = ref2;
                    detail.Ref3 = rno;
                    detail.TxtCode = model.Item.tax_code;
                    detail.CostCenter = model.Item.cost_center;
                    detail.Asinmnt = model.ApplicantEmplid;
                }
                else if (IsTaxCredit(detail))
                {
                    // 貸方 50 稅金：只帶稅碼
                    detail.Ref1 = string.Empty;
                    detail.TxtCode = model.Item.tax_code;
                }
                else
                {
                    // 貸方 50 會科：ref1～3、成本中心、order、申請人工號
                    detail.Ref1 = CarryConsts.Ref1Tw;
                    detail.Ref2 = ref2;
                    detail.Ref3 = rno;
                    detail.CostCenter = model.Item.cost_center;
                    detail.OrderNo = ResolveTwOrder(model, detail.CarryItem);
                    detail.Asinmnt = model.ApplicantEmplid;
                }
            }
        }

        /// <summary>
        /// CN：reference＝rno、ch postdate 放空（由 Job 帶入）、docdate＝h.cdate；借方 09＋O，貸方 linetext 帶收款年月與付款人；稅金行保留 Default 的 taxamt（未稅淨額）
        /// </summary>
        private static void AdjustCnHeadsAndDetails(
            ArCashCarryGeneralModel model,
            ArCashCarryhead head,
            List<ArCashCarrydetail> details)
        {
            // ch：postdate 一律放空由入帳 Job 帶入；docdate 一律填單日
            ArPaymentHead h = model.Head;
            head.PostDate = null;
            head.DocDate = h.cdate;
            head.Reference = h.rno;

            // cd 共通：ref＝rno、成本中心；taxamt 沿用 Default（與 TW 同為未稅淨額及其 LC）
            foreach (ArCashCarrydetail detail in details)
            {
                bool isDebit = IsDebit(detail);
                bool isTax = IsTaxCredit(detail);
                detail.Ref = h.rno;
                detail.Ref1 = string.Empty;
                detail.CostCenter = model.Item.cost_center;
                if (isDebit)
                {
                    // 借方：DR＝09＋O；SA＝40（無 SpecGl）；Line Text／Assignment 先填 DR 預設，SA 由 AdjustSaDetails 覆寫
                    if (head.Doctyp == CarryConsts.DocTypeSa)
                    {
                        detail.PostKey = CarryConsts.PostKeyDebitSa;
                        detail.SpecGl = null;
                    }
                    else
                    {
                        detail.PostKey = CarryConsts.PostKeyDebitCn;
                        detail.SpecGl = CarryConsts.SpecGlDebitCn;
                    }

                    detail.LineText = StringHelper.Truncate(
                        FormatLineTextMonth(h.cdate) + " 收" + h.payment_subject, CarryConsts.LineTextMaxLength);
                    detail.Asinmnt = h.rno;
                    continue;
                }

                // 貸方 50：稅金帶稅碼，Line Text 收款年月＋付款人，Assignment 取事項設定
                if (isTax)
                {
                    detail.TxtCode = model.Item.tax_code;
                }

                detail.LineText = BuildCreditLineText(model, detail);
                detail.Asinmnt = model.Item.assignment;
            }
        }

        /// <summary>
        /// SA（地區調整後）：借方 Assignment＝事項＋收款月日、貸方＝gl_account；Line Text 借／貸同一套；A09 改用 XINZI 與繳回格式
        /// </summary>
        private static void AdjustSaDetails(ArCashCarryGeneralModel model, List<ArCashCarrydetail> details)
        {
            bool isSalaryRefund = string.Equals(
                model.Item.payment_subject_module, CarryConsts.ModuleSalaryRefund, StringComparison.OrdinalIgnoreCase);
            foreach (ArCashCarrydetail detail in details)
            {
                if (isSalaryRefund)
                {
                    detail.Asinmnt = BuildSalaryRefundAssignment(model, detail);
                    detail.LineText = BuildSalaryRefundLineText(model, detail);
                    continue;
                }

                if (IsDebit(detail))
                {
                    detail.Asinmnt = BuildSaDebitAssignment(model, detail);
                }
                else
                {
                    detail.Asinmnt = model.Item.gl_account;
                }

                detail.LineText = BuildCreditLineText(model, detail);
            }
        }

        /// <summary>
        /// SA 一般借方 Assignment：繳款事項＋對帳單交易時間月日（MMdd）
        /// </summary>
        private static string BuildSaDebitAssignment(ArCashCarryGeneralModel model, ArCashCarrydetail detail)
        {
            string monthDay = string.Empty;
            DateTime? txnTime = FindReceiptTxnTime(model, detail);
            if (txnTime.HasValue)
            {
                monthDay = txnTime.Value.ToString("MMdd");
            }

            return (model.Head.payment_subject ?? string.Empty) + monthDay;
        }

        /// <summary>
        /// SA A09 Assignment："XINZI"＋收款年月（yyyyMM）＋"-"＋company
        /// </summary>
        private static string BuildSalaryRefundAssignment(ArCashCarryGeneralModel model, ArCashCarrydetail detail)
        {
            string receiptMonth = string.Empty;
            DateTime? txnTime = FindCreditTxnTime(model, detail);
            if (txnTime.HasValue)
            {
                receiptMonth = FormatYearMonth(txnTime.Value);
            }

            return CarryConsts.SalaryRefundAssignmentPrefix + receiptMonth + "-" + model.Head.company;
        }

        /// <summary>
        /// SA A09 Line Text：填單年月＋"繳回"＋收款年月＋繳款事項＋"-"＋銀行（d.bank_name）＋company
        /// </summary>
        private static string BuildSalaryRefundLineText(ArCashCarryGeneralModel model, ArCashCarrydetail detail)
        {
            ArPaymentDetail paymentDetail = FindLine(model, detail.CarryItem)?.Detail;
            string bank = (paymentDetail?.bank_name ?? string.Empty).Trim();
            string receiptMonth = FormatLineTextMonth(FindCreditTxnTime(model, detail));
            string text = FormatLineTextMonth(model.Head.cdate) + "繳回" + receiptMonth
                + model.Head.payment_subject + "-" + bank + model.Head.company;
            return StringHelper.Truncate(text, CarryConsts.LineTextMaxLength);
        }

        /// <summary>
        /// 收款交易時間：貸方取對應帳號；借方取該 line 第一筆有 txn_time 的帳號
        /// </summary>
        private static DateTime? FindReceiptTxnTime(ArCashCarryGeneralModel model, ArCashCarrydetail detail)
        {
            if (model.CreditAccounts.TryGetValue(detail.Id, out CarryAccount account))
            {
                return account.TxnTime;
            }

            CarryLine line = FindLine(model, detail.CarryItem);
            if (line == null)
            {
                return null;
            }

            return line.Accounts.FirstOrDefault(a => a.TxnTime.HasValue)?.TxnTime;
        }

        /// <summary>
        /// 貸方 cd 對應匯款帳號的收款交易時間（相容舊呼叫）
        /// </summary>
        private static DateTime? FindCreditTxnTime(ArCashCarryGeneralModel model, ArCashCarrydetail detail)
        {
            return FindReceiptTxnTime(model, detail);
        }

        /// <summary>
        /// TW 遺失賠償／特賣帶 Project Code，未填放 DEPT；其他事項放空
        /// </summary>
        private static string ResolveTwOrder(ArCashCarryGeneralModel model, int carryItem)
        {
            if (!model.UseProjectOrder)
            {
                return null;
            }

            string projectCode = FindLine(model, carryItem)?.Detail.project_code?.Trim();
            if (string.IsNullOrEmpty(projectCode))
            {
                return CarryConsts.OrderDefaultDept;
            }

            return projectCode;
        }

        /// <summary>
        /// 貸方 linetext（CN DR、SA 一般）：收款年月＋" 收"＋付款人（payer_name，無則 vendor_name）＋"繳"＋繳款事項
        /// </summary>
        private static string BuildCreditLineText(ArCashCarryGeneralModel model, ArCashCarrydetail detail)
        {
            ArPaymentDetail paymentDetail = FindLine(model, detail.CarryItem)?.Detail;
            string payer = paymentDetail?.payer_name;
            if (string.IsNullOrWhiteSpace(payer))
            {
                payer = paymentDetail?.vendor_name;
            }

            string receiptMonth = FormatLineTextMonth(FindCreditTxnTime(model, detail));
            string text = receiptMonth + " 收" + (payer ?? string.Empty).Trim() + "繳" + model.Head.payment_subject;
            return StringHelper.Truncate(text, CarryConsts.LineTextMaxLength);
        }

        /// <summary>
        /// 是否為 50 稅金行（Default 模板以 taxamt1 標記）
        /// </summary>
        private static bool IsTaxCredit(ArCashCarrydetail detail)
        {
            return !IsDebit(detail) && detail.TaxAmt1.HasValue;
        }

        /// <summary>
        /// 依 cd.carritem 找繳款明細
        /// </summary>
        private static CarryLine FindLine(ArCashCarryGeneralModel model, int carryItem)
        {
            return model.Lines.FirstOrDefault(l => l.CarryItem == carryItem);
        }

        /// <summary>
        /// 年月比對鍵 yyyyMM
        /// </summary>
        private static string FormatYearMonth(DateTime date)
        {
            return date.ToString(CarryConsts.YearMonthKeyFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// linetext 年月 yyyy/MM（無日期放空）
        /// </summary>
        private static string FormatLineTextMonth(DateTime? date)
        {
            if (!date.HasValue)
            {
                return string.Empty;
            }

            return date.Value.ToString(CarryConsts.LineTextMonthFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// carritem 對齊請款 cash_detail.seq：放繳款明細 line_no；非正整數時改用排序後的 1-based 序
        /// </summary>
        internal static int ResolveCarryItem(string lineNo, int index)
        {
            if (int.TryParse(lineNo, out int lineNumber) && lineNumber > 0)
            {
                return lineNumber;
            }

            return index + 1;
        }

        /// <summary>
        /// line_no 轉排序數值，非數字排最後
        /// </summary>
        private static int ParseLineNo(string lineNo)
        {
            if (int.TryParse(lineNo, out int value))
            {
                return value;
            }

            return int.MaxValue;
        }

        /// <summary>
        /// 錯誤訊息顯示用行號（無 line_no 時用序號）
        /// </summary>
        private static string DisplayLineNo(ArPaymentDetail detail, int carryItem)
        {
            if (string.IsNullOrWhiteSpace(detail.line_no))
            {
                return carryItem.ToString(CultureInfo.InvariantCulture);
            }

            return detail.line_no;
        }

        /// <summary>
        /// AR01 的入賬主檔直接寫 NoNeedPost，避免先落 Unposted 被拋送撈走
        /// </summary>
        private static void ApplyNoNeedPostStatus(ArCashCarryGeneralModel model)
        {
            if (!string.Equals(
                model.Head?.payment_type?.Trim(),
                ERSConsts.ArPaymentType_NoNeedPost,
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string noNeedPost = ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString();
            foreach (ArCashCarryhead head in model.CarryHeads)
            {
                head.PostStatus = noNeedPost;
            }
        }

        /// <summary>
        /// 只刪 Unposted 或 NoNeedPost 的 ch 與其 cd
        /// </summary>
        private async Task DeleteReplaceableCarry(List<ArCashCarryhead> heads)
        {
            List<Guid> headIds = heads.Where(IsReplaceableCarryStatus).Select(h => h.Id).ToList();
            if (headIds.Count == 0)
            {
                return;
            }

            await _carryDetailRepository.DeleteAsync(d => headIds.Contains(d.CashCarryHeadId), true);
            await _carryHeadRepository.DeleteAsync(h => headIds.Contains(h.Id), true);
        }

        /// <summary>
        /// 查 rno 的 ch（依 seq，同 seq 新到舊）
        /// </summary>
        private async Task<List<ArCashCarryhead>> QueryHeads(string rno)
        {
            List<ArCashCarryhead> heads = await _carryHeadRepository.GetByRnoAsyncList(new List<string> { rno });
            return heads.OrderBy(h => h.Seq).ThenByDescending(h => h.cdate).ToList();
        }

        /// <summary>
        /// model 全部檢核錯誤轉語系訊息（去重後以 br 分行，比照請款欄寬檢核）
        /// </summary>
        private string Localize(ArCashCarryGeneralModel model)
        {
            IEnumerable<string> messages = model.Errors.Select(e => L[e.Key, e.Args].Value).Distinct();
            return string.Join(CarryConsts.ErrorSeparator, messages);
        }

        public async Task SendArToSap()
        {
            try
            {
                // A. 查询符合条件的单据
                var allHeads = await _carryHeadRepository.GetUnpostedList();
                if (!allHeads.Any()) return;
                var rnoList = allHeads.Select(q => q.Rno).Distinct().ToList();
                if (!rnoList.Any()) return;

                // D.处理每一个 RNO,拆分reference，根据doctype抛送sap
                foreach (var rno in rnoList)
                {
                    try
                    {
                        // 处理单个 RNO
                        await ProcessSingleRnoAsync(rno);
                    }
                    catch (Exception ex)
                    {
                        // 捕获单次 RNO 的处理异常
                        _logger.LogError(ex, $"Failed to process RNO: {rno}");

                        // 可选：发送错误通知（例如通过邮件或日志）
                        await LogAndHandleExceptionAsync(rno, ex);
                    }
                }
            }
            catch (Exception ex)
            {
                // 捕获方法级别的异常
                await LogAndHandleExceptionAsync("SendArToSap", ex);
            }
        }
        public async Task ProcessSingleRnoAsync(string rno)
        {
            try
            {
                Console.WriteLine($"执行单号: {rno}");
                // 根据 RNO 获取已核准数据
                var ArHead = await _headRepository.GetApprovedData(rno, ERSConsts.FormStatus.Approved.ToValue());
                if (ArHead == null) return;

                // 單具類型
                string fromCode = ArHead.formcode;

                // 取對應明細
                List<ArPaymentDetail> cashDetails = await _detailRepository.GetByRnoAsync(rno);

                // 获取关联的 CarryHead 和 CarryDetails
                var ArcarryHeadList = await _carryHeadRepository.GetUnpostedListByRno(rno, ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString());
                if (!ArcarryHeadList.Any()) return;

                // // 用單據公司別取所屬地區
                // var company = await _CompanyRepository.GetCompanyByCode(ArHead.company);

                // // TW的海外營業稅（EXP54）單據需要特例處理，因為由附件上傳
                // bool isEXP54 = cashDetails.Any(cd => cd.expcode == "EXP54") && company.Area == "TW";

                // // 是否為薪資請款
                // bool isSalary = ArHead.formcode == ERSConsts.FormCode.CASH_X.ToString();

                // 获取公司时区对应时间
                var currentTime = await GetCompanyLocalTimeAsync(ArHead.company);

                // SA：同 rno 只拋送一次，避免多 Ref 重複拋送
                bool saProcedureCalled = false;

                // 调用 SAP 接口并更新状态
                foreach (var ArCarryHead in ArcarryHeadList)
                {
                    // 入帳時間
                    DateTime PostSAPTime = ArCarryHead.PostDate.HasValue ? ArCarryHead.PostDate.Value : currentTime;

                    // 更新 PostDate 字段
                    ArCarryHead.PostDate = PostSAPTime;

                    // 更新carrydetail的 PostDate 字段
                    List<ArCashCarrydetail> relatedDetails = await _carryDetailRepository.GetListByCashHeadId(ArCarryHead.Id);

                    // 表頭空補上 Acctant (避免會計一簽過偶爾有寫入錯誤)
                    if (string.IsNullOrEmpty(ArCarryHead.Acctant))
                    {
                        ArCarryHead.Acctant = relatedDetails.FirstOrDefault()?.Ref2;
                    }

                    DateTime modifyTime = DateTime.Now;
                    ArCarryHead.mdate = modifyTime;
                    foreach (var cashCarrydetail in relatedDetails)
                    {
                        cashCarrydetail.mdate = modifyTime;
                        cashCarrydetail.PostDate = PostSAPTime;
                        //回压baselinedate
                        // 用單據公司別取所屬地區,tw放空，cn区域放入账当下日期，
                        var area = await _CompanyRepository.GetArea(ArHead.company);
    
                        // currentTime
                         if (area == "TW")
                        {
                            cashCarrydetail.BasLinDate = null;
                        } else 
                        {
                            cashCarrydetail.BasLinDate = currentTime;
                        }  
                    }

                    // 在呼叫 SP 前先落地，避免同一 UoW 追蹤中的舊狀態覆寫 SP 更新結果（例如 post_status）。
                    await _carryHeadRepository.UpdateAsync(ArCarryHead, autoSave: true);
                    await _carryDetailRepository.UpdateManyAsync(relatedDetails, autoSave: true);

                    // 根据 Doctyp 调用不同存储过程
                    bool result = false;
                    switch (ArCarryHead.Doctyp)
                    {
                        case "DR":
                            result = await _carryHeadRepository.CallInsertToSAPProcedure_DR(rno, ArCarryHead.Acctant, ArCarryHead.Reference);
                            break;
                        case "SA":
                            // SA：同 rno 只允許拋送一次
                            if (!saProcedureCalled)
                            {
                                saProcedureCalled = true;
                                result = await _carryHeadRepository.CallInsertToSAPProcedure_SA(rno, ArCarryHead.Acctant);
                                break;
                            }
                            // 重複 rno 不同 Ref 略過
                            await _ToSapLogRepository.InsertAsync(new ToSapLog
                            {
                                rno = rno,
                                logType = "SendArToSap",
                                cuser = "Job_SA",
                                cdate = DateTime.Now,
                                tosapmessage = $"Skip duplicate SA procedure call. Reference:{ArCarryHead.Reference}"
                            }, autoSave: true);
                            result = true;
                            break;
                        case "AR":
                            //result = await _ApprovalFlowRepository.CallInsertToSAPProcedure_AR(rno, carryHead.Acctant);
                            break;
                    }

                    if (!result)
                    {
                        // 存储失败日志
                        var errorLog = new ToSapLog
                        {
                            rno = rno,
                            logType = "SendArToSap",
                            cuser = $"Job_{ArCarryHead.Doctyp}",
                            cdate = DateTime.Now,
                            tosapmessage = $"CallInsertToSAPProcedure_{ArCarryHead.Doctyp} Failed"
                        };
                        await _ToSapLogRepository.InsertAsync(errorLog, true);
                    }
                }
            }
            catch (Exception ex)
            {
                await LogAndHandleExceptionAsync(rno, ex);
            }
        }
         /// <summary>
        /// 公司所屬時區換算當前時間
        /// </summary>
        private async Task<DateTime> GetCompanyLocalTimeAsync(string company)
        {
            List<BDCompanyCategory> BDCompanyCategoryList = await _companyCategoryRepository.QueryTimeZoneByCompany(company);
            var timezoneBycompany = BDCompanyCategoryList.FirstOrDefault();
            if (timezoneBycompany != null && timezoneBycompany.TimeZone != 8)
            {
                int timeZone = timezoneBycompany.TimeZone;

                // 获取当前 UTC 时间
                DateTime utcNow = DateTime.UtcNow;

                // 转换为公司时区时间
                TimeZoneInfo tzInfo = TimeZoneInfo.CreateCustomTimeZone(
                    "CustomZone",
                    TimeSpan.FromHours(timeZone),
                    "CustomZone",
                    "CustomZone");
                return TimeZoneInfo.ConvertTimeFromUtc(utcNow, tzInfo);
            }
            else
            {
                return DateTime.Now;
            }
        }
        
        
                /// <summary>
        /// 拋送錯誤 LOG 寄信 IT 聯絡窗口
        /// </summary>
        private async Task LogAndHandleExceptionAsync(string rno, Exception ex)
        {
            // 记录日志
            _logger.LogError(ex, $"Processing failed for RNO: {rno}");

            ArPaymentHead Arhead = await _headRepository.GetByRnoAsync(rno);
            string company = Arhead != null ? Arhead.company : "ALL";
            // 获取接收邮件的收件人
            var mailTo = await _appConfigRepository.GetReplaceMailBySite("IT")
                          ?? await _bDContactWindowRepository.QueryEmailByCompany(company);

            if (mailTo != null && mailTo.Any())
            {
                var primaryRecipient = mailTo.First();
                var ccRecipients = string.Join(";", mailTo.Skip(1));

                // 发送错误邮件
                _EmailHelper.SendEmail($"SendArToSap Failed for {rno}", primaryRecipient, ccRecipients, ex.ToString());
            }
        }

        /// <summary>
        /// actamt1、actamt2 依地區小數位分別檢查借貸平衡，平衡時回 (null, null)
        /// </summary>
        internal static (string Key, object[] Args) CheckBalance(
            string rno,
            IReadOnlyCollection<ArCashCarrydetail> details,
            int decimals)
        {
            if (details == null || details.Count == 0)
            {
                return ("ArCashCarry-NotGenerated", new object[] { rno });
            }

            decimal debit1 = details.Where(IsDebit).Sum(d => d.Actamt1);
            decimal credit1 = details.Where(d => !IsDebit(d)).Sum(d => d.Actamt1);
            decimal debit2 = details.Where(IsDebit).Sum(d => d.Actamt2);
            decimal credit2 = details.Where(d => !IsDebit(d)).Sum(d => d.Actamt2);
            if (!AmountHelper.IsEqual(debit1, credit1, decimals) || !AmountHelper.IsEqual(debit2, credit2, decimals))
            {
                return ("ArCashCarry-Unbalanced", new object[] { rno, debit1, credit1, debit2, credit2 });
            }

            return (null, null);
        }

        /// <summary>
        /// 單一 ch 借貸平衡檢核（DR／SA 皆比對 actamt1／actamt2）
        /// </summary>
        internal static (string Key, object[] Args) CheckHeadBalance(
            string rno,
            ArCashCarryhead head,
            IReadOnlyCollection<ArCashCarrydetail> details,
            int decimals)
        {
            return CheckBalance(rno, details, decimals);
        }

        /// <summary>
        /// 地區金額小數位（TW 0、CN 2，先正規化），不支援的地區回 null
        /// </summary>
        internal static int? ResolveAmountDecimals(string area)
        {
            switch (StringHelper.NormalizeCode(area))
            {
                case CarryConsts.AreaTw:
                    return CarryConsts.TwAmountDecimals;
                case CarryConsts.AreaCn:
                    return CarryConsts.CnAmountDecimals;
                default:
                    return null;
            }
        }

        /// <summary>
        /// 是否為借方行（非 50）
        /// </summary>
        internal static bool IsDebit(ArCashCarrydetail detail)
        {
            return detail.PostKey != CarryConsts.PostKeyCredit;
        }

        /// <summary>
        /// ch 是否可被重產覆蓋（未入帳或無需入帳）
        /// </summary>
        internal static bool IsReplaceableCarryStatus(ArCashCarryhead head)
        {
            return IsUnposted(head)
                || StringHelper.EqualsEnum(head.PostStatus, ERSConsts.CashCarryDetailStatusEnum.NoNeedPost);
        }

        /// <summary>
        /// ch 是否為未入帳
        /// </summary>
        internal static bool IsUnposted(ArCashCarryhead head)
        {
            return StringHelper.EqualsEnum(head.PostStatus, ERSConsts.CashCarryDetailStatusEnum.Unposted);
        }

        /// <summary>
        /// 取屬於指定 ch 的 cd
        /// </summary>
        internal static List<ArCashCarrydetail> DetailsOf(ArCashCarryhead head, IEnumerable<ArCashCarrydetail> details)
        {
            return details.Where(d => d.CashCarryHeadId == head.Id).ToList();
        }

        /// <summary>
        /// 多筆 ch 依 seq 轉 DTO，各自帶所屬 cd（依 item 排序；AutoMapper：ERSDomainAutoMapperProfile）
        /// </summary>
        internal static List<ArCashCarryheadDto> ToHeadDtos(
            IObjectMapper objectMapper,
            List<ArCashCarryhead> heads,
            List<ArCashCarrydetail> details)
        {
            List<ArCashCarryheadDto> dtos = new List<ArCashCarryheadDto>();
            foreach (ArCashCarryhead head in heads.OrderBy(h => h.Seq))
            {
                ArCashCarryheadDto dto = objectMapper.Map<ArCashCarryhead, ArCashCarryheadDto>(head);
                dto.CarryDetails = objectMapper.Map<List<ArCashCarrydetail>, List<ArCashCarrydetailDto>>(
                    DetailsOf(head, details).OrderBy(d => d.Item).ToList());
                dtos.Add(dto);
            }

            return dtos;
        }
    }
}
