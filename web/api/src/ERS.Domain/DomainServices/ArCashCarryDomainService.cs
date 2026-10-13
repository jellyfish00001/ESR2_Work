using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArCashCarryDetail;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using Volo.Abp.ObjectMapping;
using CarryConsts = ERS.ERSConsts.ArCashCarry;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款入賬明細檢視、會計編輯、重產與檢核（產製委派 ArCashCarryHeadDetailDomainService）
    /// </summary>
    public class ArCashCarryDomainService : CommonDomainService, IArCashCarryDomainService
    {
        private readonly IArCashCarryheadRepository _carryHeadRepository;
        private readonly IArCashCarryDetailRepository _carryDetailRepository;
        private readonly IBDCompanyCategoryRepository _companyCategoryRepository;
        private readonly IArApprovalFlowRepository _arApprovalFlowRepository;
        private readonly IArCashCarryHeadDetailDomainService _generateDomainService;
        private readonly IAuthDomainService _authDomainService;
        private readonly IObjectMapper _objectMapper;

        /// <summary>
        /// 建構子
        /// </summary>
        public ArCashCarryDomainService(
            IArCashCarryheadRepository carryHeadRepository,
            IArCashCarryDetailRepository carryDetailRepository,
            IBDCompanyCategoryRepository companyCategoryRepository,
            IArApprovalFlowRepository arApprovalFlowRepository,
            IArCashCarryHeadDetailDomainService generateDomainService,
            IAuthDomainService authDomainService,
            IObjectMapper objectMapper)
        {
            _carryHeadRepository = carryHeadRepository;
            _carryDetailRepository = carryDetailRepository;
            _companyCategoryRepository = companyCategoryRepository;
            _arApprovalFlowRepository = arApprovalFlowRepository;
            _generateDomainService = generateDomainService;
            _authDomainService = authDomainService;
            _objectMapper = objectMapper;
        }

        /// <summary>
        /// 取回單張繳款單的入賬明細與目前使用者的檢視／編輯／重產權限
        /// </summary>
        public async Task<Result<ArCashCarryViewDto>> GetViewAsync(string rno, string userId)
        {
            Result<ArCashCarryViewDto> result = new Result<ArCashCarryViewDto>();
            if (string.IsNullOrWhiteSpace(rno))
            {
                return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
            }

            rno = rno.Trim();
            (bool canView, bool canOperate) = await ResolveAccessAsync(rno, userId);
            ArCashCarryViewDto view = new ArCashCarryViewDto { CanView = canView };
            if (!view.CanView)
            {
                return ResultHelper.Success(view, "OK");
            }

            List<ArCashCarryhead> heads = await QueryHeads(rno);
            bool allUnposted = heads.All(ArCashCarryHeadDetailDomainService.IsUnposted);
            view.CanRegenerate = canOperate && allUnposted;
            view.CanEdit = canOperate && allUnposted && heads.Count > 0;
            if (heads.Count == 0)
            {
                return ResultHelper.Success(view, L["ArCashCarry-NotGenerated", rno]);
            }

            List<ArCashCarrydetail> details = await QueryDetails(heads);
            view.Heads = ArCashCarryHeadDetailDomainService.ToHeadDtos(_objectMapper, heads, details);
            return ResultHelper.Success(view, "Success", details.Count);
        }

        /// <summary>
        /// 會計編輯白名單欄位（權限、Unposted、欄寬檢核後就地更新並寫 history_update）
        /// </summary>
        public async Task<Result<string>> UpdateDetailsAsync(
            string rno, List<ArCashCarrydetailEditDto> edits, string userId)
        {
            Result<string> result = new Result<string>();
            if (string.IsNullOrWhiteSpace(rno))
            {
                return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
            }

            if (edits == null || edits.Count == 0)
            {
                return ResultHelper.Error(result, L["ArCashCarry-EditEmpty"]);
            }

            rno = rno.Trim();
            if (!await HasPermissionAsync(rno, userId))
            {
                return ResultHelper.Error(result, L["ArCashCarry-EditForbidden"]);
            }

            // 編輯的 cd 必須全部存在
            List<Guid> ids = edits.Select(e => e.Id).Distinct().ToList();
            List<ArCashCarrydetail> details = await _carryDetailRepository.GetListAsync(d => ids.Contains(d.Id));
            if (details.Count != ids.Count)
            {
                return ResultHelper.Error(result, L["ArCashCarry-DetailIdNotFound"]);
            }

            // 所屬 ch 必須存在且仍為 Unposted
            List<Guid> headIds = details.Select(d => d.CashCarryHeadId).Distinct().ToList();
            List<ArCashCarryhead> heads = await _carryHeadRepository.GetListAsync(h => headIds.Contains(h.Id));
            ArCashCarryhead locked = heads.FirstOrDefault(h => !ArCashCarryHeadDetailDomainService.IsUnposted(h));
            if (heads.Count != headIds.Count || locked != null)
            {
                return ResultHelper.Error(result, L["ArCashCarry-NotEditable", locked?.Rno ?? rno]);
            }

            // 同一張單、白名單欄寬
            List<(string Key, object[] Args)> errors = CollectEditErrors(rno, edits, details);
            if (errors.Count > 0)
            {
                IEnumerable<string> messages = errors.Select(e => L[e.Key, e.Args].Value).Distinct();
                return ResultHelper.Error(result, string.Join(CarryConsts.ErrorSeparator, messages));
            }

            // 只套用白名單欄位，有異動才寫 history_update
            DateTime now = DateTime.Now;
            foreach (ArCashCarrydetailEditDto edit in edits)
            {
                ArCashCarrydetail detail = details.First(d => d.Id == edit.Id);
                List<string> changed = ApplyEdit(detail, edit);
                if (changed.Count == 0)
                {
                    continue;
                }

                detail.HistoryUpdate = AppendHistory(detail.HistoryUpdate, now, userId, changed);
                detail.muser = userId;
                detail.mdate = now;
            }

            await _carryDetailRepository.UpdateManyAsync(details, true);
            return ResultHelper.Success("OK");
        }

        /// <summary>
        /// 手動重產（限具繳款管理角色的 Finance1 待簽人）
        /// </summary>
        public async Task<Result<List<ArCashCarryheadDto>>> RegenerateAsync(string rno, string userId)
        {
            Result<List<ArCashCarryheadDto>> result = new Result<List<ArCashCarryheadDto>>();
            if (string.IsNullOrWhiteSpace(rno))
            {
                return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
            }

            if (!await HasPermissionAsync(rno.Trim(), userId))
            {
                return ResultHelper.Error(result, L["ArCashCarry-RegenerateForbidden"]);
            }

            return await _generateDomainService.GenerateAsync(rno, userId);
        }

        /// <summary>
        /// Finance 1 同意前檢核（ch 存在、借貸平衡、42180000 必填、欄寬）
        /// </summary>
        public async Task<Result<List<string>>> ValidateForFinance1Async(string rno)
        {
            Result<List<string>> result = new Result<List<string>> { data = new List<string>() };
            if (string.IsNullOrWhiteSpace(rno))
            {
                return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
            }

            rno = rno.Trim();
            List<ArCashCarryhead> heads = await QueryHeads(rno);
            List<(string Key, object[] Args)> errors = new List<(string Key, object[] Args)>();
            if (heads.Count == 0)
            {
                errors.AddRange(CollectFinance1Errors(rno, null, new List<ArCashCarrydetail>(), 0));
            }
            else
            {
                // 小數位依公司地區，同一單各 ch 公司相同取第一筆
                string company = heads[0].CompanyCode;
                int? amountDecimals = await ResolveCompanyAmountDecimals(company);
                if (!amountDecimals.HasValue)
                {
                    return ResultHelper.Error(result, L["ArCashCarry-CompanyNotSupported", company]);
                }

                // 逐 ch 收集錯誤
                List<ArCashCarrydetail> details = await QueryDetails(heads);
                foreach (ArCashCarryhead head in heads)
                {
                    errors.AddRange(CollectFinance1Errors(
                        rno, head, ArCashCarryHeadDetailDomainService.DetailsOf(head, details), amountDecimals.Value));
                }
            }

            // 錯誤去重後以 br 合併為一則訊息
            if (errors.Count == 0)
            {
                return ResultHelper.Success(result.data, "OK");
            }

            result.data = errors.Select(e => L[e.Key, e.Args].Value).Distinct().ToList();
            return ResultHelper.Error(result, string.Join(CarryConsts.ErrorSeparator, result.data));
        }

        /// <summary>
        /// 回壓 ch 與 cd 的 acctant
        /// </summary>
        public async Task<Result<string>> SetAcctantAsync(string rno, string acctant)
        {
            Result<string> result = new Result<string>();
            if (string.IsNullOrWhiteSpace(rno))
            {
                return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
            }

            List<ArCashCarryhead> heads = await _carryHeadRepository.GetByRnoAsyncList(new List<string> { rno.Trim() });
            if (heads.Count == 0)
            {
                return ResultHelper.Error(result, L["ArCashCarry-NotGenerated", rno.Trim()]);
            }

            DateTime now = DateTime.Now;
            List<ArCashCarrydetail> details = await QueryDetails(heads);
            foreach (ArCashCarryhead head in heads)
            {
                head.Acctant = acctant;
                head.muser = acctant;
                head.mdate = now;
            }

            foreach (ArCashCarrydetail detail in details)
            {
                detail.Acctant = acctant;
                detail.muser = acctant;
                detail.mdate = now;
            }

            await _carryHeadRepository.UpdateManyAsync(heads, true);
            await _carryDetailRepository.UpdateManyAsync(details, true);
            return ResultHelper.Success("OK");
        }

        /// <summary>
        /// 編輯／重產權限：具繳款管理角色且為最新一輪 Finance1 待簽人
        /// </summary>
        private async Task<bool> HasPermissionAsync(string rno, string userId)
        {
            (_, bool canOperate) = await ResolveAccessAsync(rno, userId);
            return canOperate;
        }

        /// <summary>
        /// 依繳款管理角色與最新一輪簽核流程計算檢視／操作權
        /// </summary>
        private async Task<(bool CanView, bool CanOperate)> ResolveAccessAsync(string rno, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return (false, false);
            }

            if (!await _authDomainService.IsArManageRole(userId))
            {
                return (false, false);
            }

            List<ArApprovalFlow> currentFlows = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
            return ResolveCarryAccess(currentFlows, userId);
        }

        /// <summary>
        /// 入賬明細存取權（對齊請款 rq804 流程判斷；呼叫端須先確認繳款管理角色）：
        /// 檢視＝最新一輪已到 Finance1（非 future）＋本單簽核人；操作＝檢視＋Finance1 待簽人
        /// </summary>
        internal static (bool CanView, bool CanOperate) ResolveCarryAccess(
            IReadOnlyCollection<ArApprovalFlow> currentFlows,
            string userId)
        {
            if (string.IsNullOrWhiteSpace(userId) || currentFlows == null || currentFlows.Count == 0)
            {
                return (false, false);
            }

            string finance1 = ERSConsts.FinanceSignType.Finance1.ToValue();
            List<ArApprovalFlow> finance1Flows = currentFlows
                .Where(f => string.Equals(f.stepname, finance1, StringComparison.Ordinal))
                .ToList();

            string future = ERSConsts.FormStatus.FutureApproval.ToValue();
            bool reachedFinance1 = finance1Flows.Any(f => !string.Equals(f.status, future, StringComparison.Ordinal));
            bool isSignMember = currentFlows.Any(f =>
                StringHelper.ContainsId(f.aassignedemplid, userId)
                || StringHelper.ContainsId(f.approveremplid, userId));
            if (!reachedFinance1 || !isSignMember)
            {
                return (false, false);
            }

            string pending = ERSConsts.FormStatus.PendingApproval.ToValue();
            bool isFinance1Pending = finance1Flows.Any(f =>
                string.Equals(f.status, pending, StringComparison.Ordinal)
                && StringHelper.ContainsId(f.aassignedemplid, userId));
            return (true, isFinance1Pending);
        }

        /// <summary>
        /// Finance 1 同意前檢核：ch 存在、借貸平衡（SA 除外）、42180000 必填、欄寬
        /// </summary>
        internal static List<(string Key, object[] Args)> CollectFinance1Errors(
            string rno,
            ArCashCarryhead head,
            IReadOnlyCollection<ArCashCarrydetail> details,
            int decimals)
        {
            List<(string Key, object[] Args)> errors = new List<(string Key, object[] Args)>();
            if (head == null)
            {
                errors.Add(("ArCashCarry-NotGenerated", new object[] { rno }));
                return errors;
            }

            // 借貸平衡不中斷，繼續檢查逐筆欄位
            (string balanceKey, object[] balanceArgs) = ArCashCarryHeadDetailDomainService.CheckHeadBalance(rno, head, details, decimals);
            if (balanceKey != null)
            {
                errors.Add((balanceKey, balanceArgs));
            }

            // 逐筆：42180000 須客戶代碼與 trading partner、SAP 欄寬
            foreach (ArCashCarrydetail detail in details.OrderBy(d => d.Item))
            {
                if (string.Equals(detail.AcctCode, CarryConsts.AcctCodeRequireCustomer, StringComparison.Ordinal)
                    && (string.IsNullOrWhiteSpace(detail.CusterCode) || string.IsNullOrWhiteSpace(detail.TradingPartner)))
                {
                    errors.Add(("ArCashCarry-CustomerTradingPartnerRequired", new object[] { detail.Item, detail.AcctCode }));
                }

                List<KeyValuePair<string, int>> exceeded =
                    FieldLengthHelper.FindExceeded(detail, CarryConsts.SapFieldLengths);
                foreach (KeyValuePair<string, int> limit in exceeded)
                {
                    errors.Add(("ArCashCarry-FieldTooLong", new object[] { detail.Item, limit.Key, limit.Value }));
                }
            }

            return errors;
        }

        /// <summary>
        /// 會計編輯存檔檢核：每筆 cd 須屬於同一張 rno、白名單欄位欄寬
        /// </summary>
        internal static List<(string Key, object[] Args)> CollectEditErrors(
            string rno,
            IReadOnlyCollection<ArCashCarrydetailEditDto> edits,
            IReadOnlyCollection<ArCashCarrydetail> details)
        {
            List<(string Key, object[] Args)> errors = new List<(string Key, object[] Args)>();
            foreach (ArCashCarrydetailEditDto edit in edits)
            {
                ArCashCarrydetail detail = details.FirstOrDefault(d => d.Id == edit.Id);
                if (detail == null || !string.Equals(detail.Rno, rno, StringComparison.Ordinal))
                {
                    errors.Add(("ArCashCarry-DetailIdNotFound", Array.Empty<object>()));
                    continue;
                }

                List<KeyValuePair<string, int>> exceeded =
                    FieldLengthHelper.FindExceeded(TrimEdit(edit), CarryConsts.EditableFieldLengths);
                foreach (KeyValuePair<string, int> limit in exceeded)
                {
                    errors.Add(("ArCashCarry-FieldTooLong", new object[] { detail.Item, limit.Key, limit.Value }));
                }
            }

            return errors;
        }

        /// <summary>
        /// 欄寬以去頭尾空白後的值計算（與存檔時 Trim 一致）
        /// </summary>
        private static ArCashCarrydetailEditDto TrimEdit(ArCashCarrydetailEditDto edit)
        {
            return new ArCashCarrydetailEditDto
            {
                Id = edit.Id,
                CusterCode = edit.CusterCode?.Trim(),
                TradingPartner = edit.TradingPartner?.Trim(),
                LineText = edit.LineText?.Trim(),
                Asinmnt = edit.Asinmnt?.Trim(),
                CostCenter = edit.CostCenter?.Trim(),
                OrderNo = edit.OrderNo?.Trim(),
                ProfiCenter1 = edit.ProfiCenter1?.Trim(),
            };
        }

        /// <summary>
        /// 依公司別地區取金額小數位，查無或不支援的地區回 null
        /// </summary>
        private async Task<int?> ResolveCompanyAmountDecimals(string company)
        {
            string area = await _companyCategoryRepository.QueryAreaByCompany(company);
            return ArCashCarryHeadDetailDomainService.ResolveAmountDecimals(area);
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
        /// 查多筆 ch 的全部 cd
        /// </summary>
        private async Task<List<ArCashCarrydetail>> QueryDetails(List<ArCashCarryhead> heads)
        {
            List<Guid> headIds = heads.Select(h => h.Id).ToList();
            return await _carryDetailRepository.GetListAsync(d => headIds.Contains(d.CashCarryHeadId));
        }

        /// <summary>
        /// 套用白名單欄位，回傳有變更的欄位名
        /// </summary>
        private static List<string> ApplyEdit(ArCashCarrydetail detail, ArCashCarrydetailEditDto edit)
        {
            List<string> changed = new List<string>();
            detail.CusterCode = ApplyField(detail.CusterCode, edit.CusterCode, "custercode", changed);
            detail.TradingPartner = ApplyField(detail.TradingPartner, edit.TradingPartner, "tradingpartner", changed);
            detail.LineText = ApplyField(detail.LineText, edit.LineText, "linetext", changed);
            detail.Asinmnt = ApplyField(detail.Asinmnt, edit.Asinmnt, "asinmnt", changed);
            detail.CostCenter = ApplyField(detail.CostCenter, edit.CostCenter, "costcenter", changed);
            detail.OrderNo = ApplyField(detail.OrderNo, edit.OrderNo, "order", changed);
            detail.ProfiCenter1 = ApplyField(detail.ProfiCenter1, edit.ProfiCenter1, "proficenter1", changed);
            return changed;
        }

        /// <summary>
        /// 單一欄位：null 表示不變更，去空白後與原值不同才記錄欄位名
        /// </summary>
        private static string ApplyField(string current, string edited, string fieldName, List<string> changed)
        {
            if (edited == null)
            {
                return current;
            }

            string value = edited.Trim();
            if (value == (current ?? string.Empty))
            {
                return current;
            }

            changed.Add(fieldName);
            return value;
        }

        /// <summary>
        /// 最新異動放最前面，超過欄寬時截掉舊紀錄
        /// </summary>
        private static string AppendHistory(string history, DateTime now, string userId, List<string> changed)
        {
            string entry = $"{now:yyyyMMddHHmm} {userId}:{string.Join(",", changed)}";
            string merged = entry;
            if (!string.IsNullOrEmpty(history))
            {
                merged = entry + "|" + history;
            }

            return StringHelper.Truncate(merged, CarryConsts.HistoryUpdateMaxLength);
        }
    }
}
