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
        private readonly IArPaymentHeadRepository _paymentHeadRepository;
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
            IArPaymentHeadRepository paymentHeadRepository,
            IBDCompanyCategoryRepository companyCategoryRepository,
            IArApprovalFlowRepository arApprovalFlowRepository,
            IArCashCarryHeadDetailDomainService generateDomainService,
            IAuthDomainService authDomainService,
            IObjectMapper objectMapper)
        {
            _carryHeadRepository = carryHeadRepository;
            _carryDetailRepository = carryDetailRepository;
            _paymentHeadRepository = paymentHeadRepository;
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
            bool noNeedPostManage = await CanManageNoNeedPostAsync(rno, userId);
            ArCashCarryViewDto view = new ArCashCarryViewDto { CanView = canView || noNeedPostManage };
            if (!view.CanView)
            {
                return ResultHelper.Success(view, "OK");
            }

            List<ArCashCarryhead> heads = await QueryHeads(rno);
            // 空狀態不在讀取時自動補產（簽到 Finance1 已產；刪光後應露出重產鈕由會計手動重產）
            bool allUnposted = heads.Count == 0 || heads.All(ArCashCarryHeadDetailDomainService.IsUnposted);
            view.CanEdit = canOperate && allUnposted && heads.Count > 0;
            ArPaymentHead paymentHead = await _paymentHeadRepository.GetByRnoAsync(rno);
            view.CustomerCode = paymentHead?.customer_code?.Trim();
            // 有入賬主檔／明細時隱藏重產；僅空狀態可重產（可先刪光再重產）
            if (heads.Count == 0)
            {
                view.CanRegenerate = canOperate || noNeedPostManage;
                return ResultHelper.Success(view, L["ArCashCarry-NotGenerated", rno]);
            }

            view.CanRegenerate = false;
            List<ArCashCarrydetail> details = await QueryDetails(heads);
            view.Heads = ArCashCarryHeadDetailDomainService.ToHeadDtos(_objectMapper, heads, details);
            return ResultHelper.Success(view, "Success", details.Count);
        }

        /// <summary>
        /// 會計編輯／複製新增／刪除（權限、Unposted、欄寬、借貸平衡；日期異動同步 ch）
        /// </summary>
        public async Task<Result<string>> UpdateDetailsAsync(
            string rno, ArCashCarrydetailSaveDto save, string userId)
        {
            Result<string> result = new Result<string>();
            if (string.IsNullOrWhiteSpace(rno))
            {
                return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
            }

            List<ArCashCarrydetailEditDto> updates = save?.Updates ?? new List<ArCashCarrydetailEditDto>();
            List<ArCashCarrydetailInsertDto> inserts = save?.Inserts ?? new List<ArCashCarrydetailInsertDto>();
            List<Guid> deletes = (save?.Deletes ?? new List<Guid>()).Distinct().ToList();
            if (updates.Count == 0 && inserts.Count == 0 && deletes.Count == 0)
            {
                return ResultHelper.Error(result, L["ArCashCarry-EditEmpty"]);
            }

            rno = rno.Trim();
            if (!await HasPermissionAsync(rno, userId))
            {
                return ResultHelper.Error(result, L["ArCashCarry-EditForbidden"]);
            }

            List<ArCashCarryhead> heads = await QueryHeads(rno);
            if (heads.Count == 0)
            {
                return ResultHelper.Error(result, L["ArCashCarry-NotGenerated", rno]);
            }

            ArCashCarryhead locked = heads.FirstOrDefault(h => !ArCashCarryHeadDetailDomainService.IsUnposted(h));
            if (locked != null)
            {
                return ResultHelper.Error(result, L["ArCashCarry-NotEditable", rno]);
            }

            List<ArCashCarrydetail> allDetails = await QueryDetails(heads);
            Dictionary<Guid, ArCashCarrydetail> detailById = allDetails.ToDictionary(d => d.Id);
            HashSet<Guid> deleteSet = new HashSet<Guid>(deletes);

            foreach (Guid deleteId in deletes)
            {
                if (!detailById.ContainsKey(deleteId)
                    || !string.Equals(detailById[deleteId].Rno, rno, StringComparison.Ordinal))
                {
                    return ResultHelper.Error(result, L["ArCashCarry-DetailIdNotFound"]);
                }
            }

            List<(string Key, object[] Args)> errors = new List<(string Key, object[] Args)>();
            if (updates.Count > 0)
            {
                List<ArCashCarrydetail> updateTargets = updates
                    .Select(e => detailById.TryGetValue(e.Id, out ArCashCarrydetail d) ? d : null)
                    .Where(d => d != null)
                    .ToList();
                errors.AddRange(CollectEditErrors(rno, updates, updateTargets));
            }

            foreach (ArCashCarrydetailInsertDto insert in inserts)
            {
                if (!detailById.TryGetValue(insert.SourceId, out ArCashCarrydetail source)
                    || !string.Equals(source.Rno, rno, StringComparison.Ordinal)
                    || deleteSet.Contains(insert.SourceId))
                {
                    errors.Add(("ArCashCarry-DetailIdNotFound", Array.Empty<object>()));
                    continue;
                }

                errors.AddRange(CollectInsertFieldErrors(insert, source.Item));
            }

            if (errors.Count > 0)
            {
                IEnumerable<string> messages = errors.Select(e => L[e.Key, e.Args].Value).Distinct();
                return ResultHelper.Error(result, string.Join(CarryConsts.ErrorSeparator, messages));
            }

            // 允許刪光全部入賬明細（empty heads 於下方一併刪除）；Finance1 同意時再檢核須有明細
            string company = heads[0].CompanyCode;
            int? amountDecimals = await ResolveCompanyAmountDecimals(company);
            if (!amountDecimals.HasValue)
            {
                return ResultHelper.Error(result, L["ArCashCarry-CompanyNotSupported", company]);
            }

            ArPaymentHead paymentHead = await _paymentHeadRepository.GetByRnoAsync(rno);
            string customerCode = paymentHead?.customer_code?.Trim();

            DateTime now = DateTime.Now;
            List<ArCashCarrydetail> toDelete = allDetails.Where(d => deleteSet.Contains(d.Id)).ToList();
            List<ArCashCarrydetail> working = allDetails.Where(d => !deleteSet.Contains(d.Id)).ToList();
            List<ArCashCarrydetail> toInsert = new List<ArCashCarrydetail>();
            HashSet<Guid> headIdsToTouch = new HashSet<Guid>();

            foreach (ArCashCarrydetailEditDto edit in updates)
            {
                if (deleteSet.Contains(edit.Id))
                {
                    continue;
                }

                ArCashCarrydetail detail = working.First(d => d.Id == edit.Id);
                List<string> changed = ApplyEdit(detail, edit);
                ApplyCusterCodeFromHead(detail, customerCode);
                if (changed.Count == 0)
                {
                    continue;
                }

                detail.HistoryUpdate = AppendHistory(detail.HistoryUpdate, now, userId, changed);
                detail.muser = userId;
                detail.mdate = now;
                if (changed.Contains("docdate") || changed.Contains("postdate"))
                {
                    headIdsToTouch.Add(detail.CashCarryHeadId);
                }
            }

            foreach (ArCashCarrydetailInsertDto insert in inserts)
            {
                ArCashCarrydetail source = detailById[insert.SourceId];
                ArCashCarrydetail clone = CloneForInsert(source, now, userId);
                ApplyEdit(clone, ToEditDto(insert));
                ApplyCusterCodeFromHead(clone, customerCode);
                working.Add(clone);
                toInsert.Add(clone);
                headIdsToTouch.Add(clone.CashCarryHeadId);
            }

            foreach (ArCashCarrydetail detail in working)
            {
                ApplyCusterCodeFromHead(detail, customerCode);
            }

            foreach (IGrouping<Guid, ArCashCarrydetail> group in working.GroupBy(d => d.CashCarryHeadId))
            {
                ResequenceItems(group.OrderBy(d => d.Item).ThenBy(d => d.cdate).ToList());
            }

            List<(string Key, object[] Args)> balanceErrors = new List<(string Key, object[] Args)>();
            foreach (ArCashCarryhead head in heads)
            {
                List<ArCashCarrydetail> ofHead = working.Where(d => d.CashCarryHeadId == head.Id).ToList();
                if (ofHead.Count == 0)
                {
                    continue;
                }

                (string balanceKey, object[] balanceArgs) = ArCashCarryHeadDetailDomainService.CheckHeadBalance(
                    rno, head, ofHead, amountDecimals.Value);
                if (balanceKey != null)
                {
                    balanceErrors.Add((balanceKey, balanceArgs));
                }
            }

            if (balanceErrors.Count > 0)
            {
                IEnumerable<string> messages = balanceErrors.Select(e => L[e.Key, e.Args].Value).Distinct();
                return ResultHelper.Error(result, string.Join(CarryConsts.ErrorSeparator, messages));
            }

            if (toDelete.Count > 0)
            {
                await _carryDetailRepository.DeleteManyAsync(toDelete, true);
            }

            List<ArCashCarrydetail> toUpdate = working.Where(d => !toInsert.Contains(d)).ToList();
            if (toUpdate.Count > 0)
            {
                await _carryDetailRepository.UpdateManyAsync(toUpdate, true);
            }

            if (toInsert.Count > 0)
            {
                await _carryDetailRepository.InsertManyAsync(toInsert, true);
            }

            List<ArCashCarryhead> emptyHeads = heads
                .Where(h => !working.Any(d => d.CashCarryHeadId == h.Id))
                .ToList();
            if (emptyHeads.Count > 0)
            {
                await _carryHeadRepository.DeleteManyAsync(emptyHeads, true);
            }

            List<ArCashCarryhead> remainHeads = heads.Except(emptyHeads).ToList();
            if (headIdsToTouch.Count > 0 && remainHeads.Count > 0)
            {
                SyncHeadDatesFromDetails(remainHeads, working, headIdsToTouch, now, userId);
                await _carryHeadRepository.UpdateManyAsync(
                    remainHeads.Where(h => headIdsToTouch.Contains(h.Id)).ToList(), true);
            }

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

            if (!await HasPermissionAsync(rno.Trim(), userId)
                && !await CanManageNoNeedPostAsync(rno.Trim(), userId))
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
        /// AR01 已結案且入賬全為 NoNeedPost 時，繳款管理角色可檢視與重產
        /// </summary>
        private async Task<bool> CanManageNoNeedPostAsync(string rno, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId) || !await _authDomainService.IsArManageRole(userId))
            {
                return false;
            }

            List<ArCashCarryhead> heads = await QueryHeads(rno);
            if (heads.Count == 0)
            {
                return false;
            }

            return heads.All(h =>
                StringHelper.EqualsEnum(h.PostStatus, ERSConsts.CashCarryDetailStatusEnum.NoNeedPost));
        }

        /// <summary>
        /// 編輯／重產權限：Finance1 待簽人，或繳款管理角色且為本單簽核流程成員
        /// </summary>
        private async Task<bool> HasPermissionAsync(string rno, string userId)
        {
            (_, bool canOperate) = await ResolveAccessAsync(rno, userId);
            return canOperate;
        }

        /// <summary>
        /// 計算入賬明細檢視／操作權：Finance1 待簽人可操作；其餘需繳款管理角色且為本單簽核人
        /// </summary>
        private async Task<(bool CanView, bool CanOperate)> ResolveAccessAsync(string rno, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return (false, false);
            }

            List<ArApprovalFlow> currentFlows = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
            (bool canView, bool canOperate) = ResolveCarryAccess(currentFlows, userId);

            // Finance1 待簽人：即使未掛繳款管理角色也可檢視／編輯／重產
            if (canOperate)
            {
                return (true, true);
            }

            if (!await _authDomainService.IsArManageRole(userId))
            {
                return (false, false);
            }

            return (canView, canOperate);
        }

        /// <summary>
        /// 入賬明細存取權（對齊請款 rq804 流程判斷）：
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
        /// Finance 1 同意前檢核：ch 存在、借貸平衡、42180000 必填、欄寬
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
                DocDate = edit.DocDate,
                PostDate = edit.PostDate,
                PostKey = edit.PostKey?.Trim(),
                AcctCode = edit.AcctCode?.Trim(),
                Actamt1 = edit.Actamt1,
                Actamt2 = edit.Actamt2,
                TxtCode = edit.TxtCode?.Trim(),
                TaxAmt1 = edit.TaxAmt1,
                TaxAmt2 = edit.TaxAmt2,
                CostCenter = edit.CostCenter?.Trim(),
                LineText = edit.LineText?.Trim(),
                Asinmnt = edit.Asinmnt?.Trim(),
                ProfiCenter1 = edit.ProfiCenter1?.Trim(),
                CusterCode = edit.CusterCode?.Trim(),
                TradingPartner = edit.TradingPartner?.Trim(),
            };
        }

        /// <summary>
        /// 複製新增欄寬檢核（以來源行號提示）
        /// </summary>
        internal static List<(string Key, object[] Args)> CollectInsertFieldErrors(
            ArCashCarrydetailInsertDto insert, int sourceItem)
        {
            ArCashCarrydetailEditDto asEdit = ToEditDto(insert);
            asEdit.Id = Guid.Empty;
            List<KeyValuePair<string, int>> exceeded =
                FieldLengthHelper.FindExceeded(TrimEdit(asEdit), CarryConsts.EditableFieldLengths);
            return exceeded
                .Select(limit => ("ArCashCarry-FieldTooLong", new object[] { sourceItem, limit.Key, limit.Value }))
                .ToList();
        }

        /// <summary>
        /// InsertDto 轉白名單編輯 DTO（Id 空白）
        /// </summary>
        internal static ArCashCarrydetailEditDto ToEditDto(ArCashCarrydetailInsertDto insert)
        {
            return new ArCashCarrydetailEditDto
            {
                DocDate = insert.DocDate,
                PostDate = insert.PostDate,
                PostKey = insert.PostKey,
                AcctCode = insert.AcctCode,
                Actamt1 = insert.Actamt1,
                Actamt2 = insert.Actamt2,
                TxtCode = insert.TxtCode,
                TaxAmt1 = insert.TaxAmt1,
                TaxAmt2 = insert.TaxAmt2,
                CostCenter = insert.CostCenter,
                LineText = insert.LineText,
                Asinmnt = insert.Asinmnt,
                ProfiCenter1 = insert.ProfiCenter1,
                CusterCode = insert.CusterCode,
                TradingPartner = insert.TradingPartner,
            };
        }

        /// <summary>
        /// 自來源列複製：新 Id、清空 DocNo／SapMessage、標記 NEW
        /// </summary>
        internal static ArCashCarrydetail CloneForInsert(ArCashCarrydetail source, DateTime now, string userId)
        {
            ArCashCarrydetail clone = (ArCashCarrydetail)source.Clone();
            clone.SetId(Guid.NewGuid());
            clone.DocNo = null;
            clone.SapMessage = string.Empty;
            clone.HistoryUpdate = "[\"NEW\"]";
            clone.cuser = userId;
            clone.cdate = now;
            clone.muser = userId;
            clone.mdate = now;
            return clone;
        }

        /// <summary>
        /// 所屬 head 內依目前順序重編 Item 為 1..n
        /// </summary>
        internal static void ResequenceItems(IReadOnlyList<ArCashCarrydetail> orderedDetails)
        {
            for (int i = 0; i < orderedDetails.Count; i++)
            {
                orderedDetails[i].Item = i + 1;
            }
        }

        /// <summary>
        /// acctcode=42180000 且 CusterCode 空時帶入表頭客戶碼（不覆寫已填）
        /// </summary>
        internal static void ApplyCusterCodeFromHead(ArCashCarrydetail detail, string customerCode)
        {
            if (detail == null
                || !string.Equals(detail.AcctCode, CarryConsts.AcctCodeRequireCustomer, StringComparison.Ordinal)
                || !string.IsNullOrWhiteSpace(detail.CusterCode)
                || string.IsNullOrWhiteSpace(customerCode))
            {
                return;
            }

            detail.CusterCode = customerCode.Trim();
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
            detail.DocDate = ApplyDate(detail.DocDate, edit.DocDate, "docdate", changed);
            detail.PostDate = ApplyDate(detail.PostDate, edit.PostDate, "postdate", changed);
            detail.PostKey = ApplyField(detail.PostKey, edit.PostKey, "postkey", changed);
            detail.AcctCode = ApplyField(detail.AcctCode, edit.AcctCode, "acctcode", changed);
            detail.Actamt1 = ApplyAmount(detail.Actamt1, edit.Actamt1, "actamt1", changed);
            detail.Actamt2 = ApplyAmount(detail.Actamt2, edit.Actamt2, "actamt2", changed);
            detail.TxtCode = ApplyField(detail.TxtCode, edit.TxtCode, "txtcode", changed);
            detail.TaxAmt1 = ApplyNullableAmount(detail.TaxAmt1, edit.TaxAmt1, "taxamt1", changed);
            detail.TaxAmt2 = ApplyNullableAmount(detail.TaxAmt2, edit.TaxAmt2, "taxamt2", changed);
            detail.CostCenter = ApplyField(detail.CostCenter, edit.CostCenter, "costcenter", changed);
            detail.LineText = ApplyField(detail.LineText, edit.LineText, "linetext", changed);
            detail.Asinmnt = ApplyField(detail.Asinmnt, edit.Asinmnt, "asinmnt", changed);
            detail.ProfiCenter1 = ApplyField(detail.ProfiCenter1, edit.ProfiCenter1, "proficenter1", changed);
            detail.CusterCode = ApplyField(detail.CusterCode, edit.CusterCode, "custercode", changed);
            detail.TradingPartner = ApplyField(detail.TradingPartner, edit.TradingPartner, "tradingpartner", changed);
            return changed;
        }

        /// <summary>
        /// 明細日期異動後，以該 head 下第一筆有值的日期回寫 ch（畫面 fallback 用）
        /// </summary>
        private static void SyncHeadDatesFromDetails(
            List<ArCashCarryhead> heads,
            List<ArCashCarrydetail> details,
            HashSet<Guid> headIds,
            DateTime now,
            string userId)
        {
            foreach (Guid headId in headIds)
            {
                ArCashCarryhead head = heads.FirstOrDefault(h => h.Id == headId);
                if (head == null)
                {
                    continue;
                }

                List<ArCashCarrydetail> ofHead = details.Where(d => d.CashCarryHeadId == headId).ToList();
                DateTime? doc = ofHead.Select(d => d.DocDate).FirstOrDefault(d => d.HasValue);
                DateTime? post = ofHead.Select(d => d.PostDate).FirstOrDefault(d => d.HasValue);
                if (doc.HasValue)
                {
                    head.DocDate = doc;
                }
                if (post.HasValue)
                {
                    head.PostDate = post;
                }
                head.muser = userId;
                head.mdate = now;
            }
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
        /// 日期：null 表示不變更
        /// </summary>
        private static DateTime? ApplyDate(DateTime? current, DateTime? edited, string fieldName, List<string> changed)
        {
            if (!edited.HasValue)
            {
                return current;
            }

            DateTime next = edited.Value.Date;
            if (current.HasValue && current.Value.Date == next)
            {
                return current;
            }

            changed.Add(fieldName);
            return next;
        }

        /// <summary>
        /// 金額：null 表示不變更
        /// </summary>
        private static decimal ApplyAmount(decimal current, decimal? edited, string fieldName, List<string> changed)
        {
            if (!edited.HasValue)
            {
                return current;
            }

            if (current == edited.Value)
            {
                return current;
            }

            changed.Add(fieldName);
            return edited.Value;
        }

        /// <summary>
        /// 可空金額：null 表示不變更（無法透過編輯清空）
        /// </summary>
        private static decimal? ApplyNullableAmount(decimal? current, decimal? edited, string fieldName, List<string> changed)
        {
            if (!edited.HasValue)
            {
                return current;
            }

            if (current.HasValue && current.Value == edited.Value)
            {
                return current;
            }

            changed.Add(fieldName);
            return edited.Value;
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
