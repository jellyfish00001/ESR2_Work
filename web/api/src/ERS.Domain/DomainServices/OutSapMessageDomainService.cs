using ERS.DTO.CashCarryDetail;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Uow;
namespace ERS.DomainServices
{
    public class OutSapMessageDomainService : CommonDomainService, IOutSapMessageDomainService
    {
        private IOutSapMessageRepository _OutSapMessageRepository;
        private ICashCarrydetailRepository _CashCarrydetailRepository;
        private ICashCarryheadRepository _CashCarryheadRepository;
        private ICashDetailRepository _CashDetailRepository;
        private ICashHeadRepository _CashHeadRepository;
        private Common.EmailHelper _EmailHelper;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IMailtemplateRepository _MailtemplateRepository;
        private IAppConfigRepository _AppConfigRepository;
        private IApprovalFlowRepository _ApprovalFlowRepository;
        private IMailDomainService _MailDomainService;
        private IApprovalFlowDomainService _ApprovalFlowDomainService;
        private ICashCarryDetailDomainService _CashCarryDetailDomainService;
        private IObjectMapper _ObjectMapper;
        private IDFcostcenterRepository _DFcostcenterRepository;
        private IBDCompanyCategoryRepository _BDCompanyCategoryRepository;
        private IToSapLogRepository _toSapLogRepository;
        private IUnitOfWorkManager _unitOfWorkManager;
        private IAppConfigRepository _appConfigRepository;
        private IBDContactWindowRepository _BDContactWindowRepository;
        private IMailLogRepository _MailLogRepository;
        public OutSapMessageDomainService(
        IOutSapMessageRepository OutSapMessageRepository,
        ICashCarrydetailRepository CashCarrydetailRepository,
        ICashCarryheadRepository CashCarryheadRepository,
        ICashDetailRepository CashDetailRepository,
        ICashHeadRepository CashHeadRepository,
        IEmployeeInfoRepository EmployeeInfoRepository,
        IMailtemplateRepository MailtemplateRepository,
        IApprovalFlowRepository approvalFlowRepository,
        IAppConfigRepository AppConfigRepository,
        IMailDomainService mailDomainService,
        IApprovalFlowDomainService ApprovalFlowDomainService,
        ICashCarryDetailDomainService CashCarryDetailDomainService,
        IObjectMapper objectMapper,
        IDFcostcenterRepository DFcostcenterRepository,
        IBDCompanyCategoryRepository BDCompanyCategoryRepository,
        IToSapLogRepository toSapLogRepository,
        Common.EmailHelper EmailHelper,
        IUnitOfWorkManager unitOfWorkManager,
        IAppConfigRepository appConfigRepository,
        IBDContactWindowRepository BDContactWindowRepository,
        IMailLogRepository MailLogRepository

)
        {
            _OutSapMessageRepository = OutSapMessageRepository;
            _CashCarrydetailRepository = CashCarrydetailRepository;
            _CashCarryheadRepository = CashCarryheadRepository;
            _CashDetailRepository = CashDetailRepository;
            _CashHeadRepository = CashHeadRepository;
            _EmailHelper = EmailHelper;
            _EmployeeInfoRepository = EmployeeInfoRepository;
            _MailtemplateRepository = MailtemplateRepository;
            _ApprovalFlowRepository = approvalFlowRepository;
            _AppConfigRepository = AppConfigRepository;
            _MailDomainService = mailDomainService;
            _ApprovalFlowDomainService = ApprovalFlowDomainService;
            _CashCarryDetailDomainService = CashCarryDetailDomainService;
            _ObjectMapper = objectMapper;
            _DFcostcenterRepository = DFcostcenterRepository;
            _BDCompanyCategoryRepository = BDCompanyCategoryRepository;
            _toSapLogRepository = toSapLogRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _appConfigRepository = appConfigRepository;
            _BDContactWindowRepository = BDContactWindowRepository;
            _MailLogRepository = MailLogRepository;
        }

        public async Task HandleSapData()
        {
            try
            {
                // 1. 获取并预处理数据
                var allMessages = await _OutSapMessageRepository.GetAllList();
                if (!allMessages.Any()) return;

                // 2. 处理消息
                await ProcessMessages(allMessages);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"1: {ex.Message}");
            }
        }
        private async Task ProcessMessages(List<OutSapMessage> AllList)
        {
            //1.获取所有rno
            var AllRnos = AllList.Select(x => x.rno).Distinct().ToList();
            HashSet<string> rnoSetS = new HashSet<string>();
            HashSet<string> rnoSetE = new HashSet<string>();

            ConcurrentBag<OutSapMessage> allErrorData = new ConcurrentBag<OutSapMessage>();

            var data = await _CashCarryheadRepository.SapGetHead(ERSConsts.CashCarryDetailStatusEnum.Posting.ToString());

            foreach (var rno in AllRnos)
            {
                try
                {
                    //查看报销单此次抛送的carryhead
                    var CashCarryheadList = data.Where(x => x.Rno == rno).ToList();
                    var docTypeByMessageId = CashCarryheadList
                        .Where(x => !string.IsNullOrWhiteSpace(x.zmesgid) && !string.IsNullOrWhiteSpace(x.Doctyp))
                        .GroupBy(x => x.zmesgid, StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(x => x.Doctyp).FirstOrDefault(dt => !string.IsNullOrWhiteSpace(dt))?.Trim() ?? string.Empty,
                            StringComparer.OrdinalIgnoreCase);
                    var headIdByMessageId = CashCarryheadList
                        .Where(x => !string.IsNullOrWhiteSpace(x.zmesgid))
                        .GroupBy(x => x.zmesgid, StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(x => x.Id).FirstOrDefault(),
                            StringComparer.OrdinalIgnoreCase);

                    // 从 SAP 回传数据中筛选当前单号的回传记录，提取 zmesgid (messageid)
                    var currentRnoItems = AllList
                        .Where(x => x.rno == rno)      // 筛选回传记录中当前单号的数据
                        .GroupBy(x => x.zmesgid)       // 按 zmesgid 分组去重
                        .Select(g => g.Key)            // 提取唯一的 zmesgid （回传 messageid）
                        .ToHashSet();                  // 存入 HashSet，便于后续集合对比

                    // 如果当前单号没有回传数据，直接跳过
                    if (!currentRnoItems.Any())
                    {
                        Console.WriteLine($"单号 {rno} 的 SAP 回传数据为空，等待后续回传。");
                    }

                    // 获取该单号在抛送记录中的数量
                    var carryheadMessageIds = CashCarryheadList
                        .Where(x => !string.IsNullOrEmpty(x.zmesgid))  // 过滤 messageid 非空的抛送数据
                        .Select(x => x.zmesgid)
                        .ToHashSet();

                    // 判断回传数据是否完整（以 SAP 回传 messageid 为准）
                    if (currentRnoItems.Count < carryheadMessageIds.Count ||
                        !currentRnoItems.IsSupersetOf(carryheadMessageIds)) // 回传数据不完整
                    {
                        var missingMessageIds = carryheadMessageIds.Except(currentRnoItems);
                        Console.WriteLine($"单号 {rno} 回传数据不完整，缺失的 messageid: {string.Join(", ", missingMessageIds)}");
                    }
                    //如果都回传过来的再去根据回传结果去更新
                    // 从 AllList 中，筛选出符合 rno 和 zmesgid 的记录
                    var errorData = AllList
                        .Where(x => x.rno == rno && currentRnoItems.Contains(x.zmesgid) && x.zzstatus == "E")  // 筛选条件
                        .ToList();

                    List<OutSapMessage> succcesDdataList = AllList.Where(x => x.rno == rno && currentRnoItems.Contains(x.zmesgid) && x.zzstatus == "S").ToList();

                    // 处理成功数据
                    if (succcesDdataList.Count>0)
                    {
                        foreach (var succcesDdata in succcesDdataList) {
                            bool ProcessSuccess = await ProcessCarrySuccessStatus(succcesDdata, docTypeByMessageId, headIdByMessageId);
                            if (ProcessSuccess)
                            {
                                succcesDdata.status = "Y"; // 更新状态为已处理
                                await _OutSapMessageRepository.UpdateAsync(succcesDdata);
                                if (succcesDdata.rno != null)
                                {
                                    rnoSetS.Add(succcesDdata.rno); // 自动避免重复
                                }

                            }
                        }
                    }
                    //处理错误数据
                    if (errorData?.Any() == true)
                    {
                        await ProcessErrorMessages(errorData, docTypeByMessageId, headIdByMessageId);

                        // 收集所有的error数据
                        // 将错误数据添加到全局集合（线程安全）
                        foreach (var error in errorData)
                        {
                            allErrorData.Add(error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing rno {rno}: {ex.Message}");
                }
            }
            // 5. 汇总错误数据并发送邮件
            if (allErrorData.Any())
            {
                Console.WriteLine($"共有 {allErrorData.Count} 条错误数据需要发送邮件。");

                string defaultCompany = "ALL";
                foreach (var groupItem in allErrorData.ToList().Where(x => !string.IsNullOrEmpty(x.accountId)).GroupBy(x => x.accountId))
                {
                    var messagesForRecipient = groupItem.ToList();
                    // A2. 获取收件人公司
                    var firstMessage = messagesForRecipient.FirstOrDefault();
                    if (firstMessage != null && !string.IsNullOrWhiteSpace(firstMessage.rno))
                    {
                        CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(firstMessage.rno);
                        defaultCompany = cashHead?.company ?? "";
                    }
                    string recipient = groupItem.Key; // 收件人

                    // B. 查询收款人下所有入账失败的单据的入账明细
                    // . 获取所有不重复的rno
                    var distinctRnos = messagesForRecipient
                        .Where(x => !string.IsNullOrEmpty(x.rno))
                        .Select(x => x.rno)
                        .Distinct()
                        .ToList();

                    //C. 查询所有rno对应的CashCarryDetailDto并收集
                    List<CashCarryDetailDto> allCashCarryDetails = new List<CashCarryDetailDto>();
                    foreach (var rno in distinctRnos)
                    {
                        var result = await GetCarryDetailByRno(rno);
                        if (result != null)
                        {
                            allCashCarryDetails.AddRange(result);
                        }
                        rnoSetE.Add(rno);
                    }

                    //D.转成excel
                    byte[] excelBytes = CreateSapErrorDetailsExcel(allCashCarryDetails);

                    string fileName = $"SAP_Posting_Error_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                    try {
                    MailParam mailParam = new MailParam
                    {
                        company = defaultCompany,
                        file = new MemoryStream(excelBytes), // 重新创建流
                        fileName = fileName,
                        signUser = recipient,
                    };

                    //F: 调用邮件接口发送错误信息
                    await _MailDomainService.SapErrorEmail(mailParam, allCashCarryDetails);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog("", ex, defaultCompany, "", recipient, "KR-SAP回传Error数据通知会计", "");
                    }
                }
            }
            //入账成功的需要增加签核人
            var rnoListS = rnoSetS.ToList(); // 去重后的列表
            foreach (var rnoItem in rnoListS)
            {
                try
                {
                    //需要判断这个报销单所有入账明细都是成功或者都抛送的情况下才可以加签
                    if (await _CashCarryheadRepository.IsPosted(rnoItem))
                    {
                        //更新cashhead
                        CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(rnoItem);
                        cashHead.status = ERSConsts.FormStatus.Posted.ToValue();
                        //us区域入账成功无需加签
                        var excludedCompanies = await GetExcludedCompaniesAsync();
                        bool success = false;
                        try
                        {
                            success = await _CashHeadRepository.UpdatCashheadStatusToPostedByDapper(rnoItem);
                        }
                        catch (Exception ex)
                        {
                            await sendMailExceptionLog(rnoItem, ex, cashHead.company, cashHead.formcode, cashHead.cuser, "updateCashHeadStatus", "HandleSapData");
                        }
                        if (!success)
                        {
                            await sendMailExceptionLog(rnoItem, null, cashHead.company, cashHead.formcode, cashHead.cuser, "updateCashHeadStatusfalse", "HandleSapData");
                        }
                        using (var uok = _unitOfWorkManager.Begin())
                        {
                            if (!excludedCompanies.Contains(cashHead.company))
                            {
                                //如果传票全部成功，增加签核人-- PRD先拿掉
                                var result = await _ApprovalFlowDomainService.AddPostReviewer(cashHead, false, false, "post_payment", ERSConsts.FinanceSignType.PostReview.ToValue());
                            }
                            await uok.CompleteAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"S:增加签核人: {ex.Message}");
                    Console.WriteLine($"增加签核人测试: {ex.Message} \n" +
                 $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                 $"StackTrace:\n{ex.StackTrace}");
                    continue;
                }

            }

            //失败信息需要 更新CashHead状态
            var rnoListE = rnoSetE.ToList();
            foreach (var item in rnoListE)
            {
                try
                {
                    // 更新 cashhead 状态
                    CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(item);
                    // 取公司地區
                    string companyArea = await _BDCompanyCategoryRepository.QueryAreaByCompany(cashHead.company);

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing rno {item}: {ex.Message}");
                    continue; // 遇到单号失败，继续下一个单号
                }
            }

        }

        private async Task ProcessErrorMessages(List<OutSapMessage> errorData, Dictionary<string, string> docTypeByMessageId, Dictionary<string, Guid> headIdByMessageId)
        {
            var groupedErrors = errorData
                .GroupBy(x => new { x.rno, x.reference, x.buzei, x.zmesgid })
                .Select(g => new
                {
                    Key = g.Key,
                    Messages = string.Join(";", g.Select(x => x.zmes))
                });
            var carryDetailList = new List<CashCarrydetail>();
            var MailOutSapMessageList = new List<OutSapMessage>();

            var pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();

            foreach (var errorGroup in groupedErrors)
            {
                try
                {
                    List<CashCarrydetail> details = await ResolveCarryDetailsByOutSapAsync(
                        errorGroup.Key.rno,
                        errorGroup.Key.reference,
                        errorGroup.Key.buzei,
                        errorGroup.Key.zmesgid,
                        docTypeByMessageId,
                        headIdByMessageId);

                    if (details?.Any() == true)
                    {
                        foreach (var detail in details)
                        {
                            detail.sapmessage = errorGroup.Messages;
                            await _CashCarrydetailRepository.UpdateAsync(detail);
                            carryDetailList.Add(detail);
                        }
                    }

                    // 2.更新OutSapMessage状态
                    var recordsToUpdate = errorData
                       .Where(x => x.rno == errorGroup.Key.rno &&
                                            x.buzei == errorGroup.Key.buzei &&
                                            x.zmesgid == errorGroup.Key.zmesgid)
                       .ToList();

                    foreach (var record in recordsToUpdate)
                    {
                        record.status = "Y";
                        await _OutSapMessageRepository.UpdateAsync(record);
                        MailOutSapMessageList.Add(record);

                        //3.更新CashCarryHead状态入账失败
                        // 原写法（保留）：List<CashCarryhead> List = await _CashCarryheadRepository.GetListByRef(record.rno, record.xblnr);
                        List<CashCarryhead> List = await _CashCarryheadRepository.GetListByRef(record.rno, record.xblnr);
                        if ((List == null || !List.Any())
                            && !string.IsNullOrWhiteSpace(record.reference)
                            && !string.Equals(record.reference, record.xblnr, StringComparison.OrdinalIgnoreCase))
                        {
                            // 兜底：当 xblnr 与 reference 不一致时，再用 reference 查询一次
                            List = await _CashCarryheadRepository.GetListByRef(record.rno, record.reference);
                        }
                        if (!string.IsNullOrWhiteSpace(record.zmesgid))
                        {
                            List = List
                                .Where(h => string.Equals(h.zmesgid, record.zmesgid, StringComparison.OrdinalIgnoreCase))
                                .ToList();
                        }
                        if (List != null && List.Any())
                        {
                            foreach (var carryhed in List)
                            {
                                carryhed.PostStatus = ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString();
                                await _CashCarryheadRepository.UpdateAsync(carryhed);
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in carryDetailList: {ex.Message}");

                    continue;
                }
            }

        }

        private async Task<bool> ProcessCarrySuccessStatus(OutSapMessage outsapdata, Dictionary<string, string> docTypeByMessageId, Dictionary<string, Guid> headIdByMessageId)
        {
            try
            {
                List<CashCarrydetail> cashCarrydetails = await ResolveCarryDetailsByOutSapAsync(
                    outsapdata.rno,
                    outsapdata.reference,
                    outsapdata.buzei,
                    outsapdata.zmesgid,
                    docTypeByMessageId,
                    headIdByMessageId);
                if (cashCarrydetails == null || !cashCarrydetails.Any())
                    return false;

                // 2. 更新主表carryDetail数据docno
                foreach (var carrydetail in cashCarrydetails)
                {
                    carrydetail.docno = outsapdata.belnr;
                    await _CashCarrydetailRepository.UpdateAsync(carrydetail);

                }
                // 收集已經更新的實體 ID，避免重複更新造成追蹤衝突
                var updatedDetailIds = cashCarrydetails.Select(d => d.Id).ToHashSet();

                // 4. 更新cash_carryhead.post_status='Posted'和docno
                // 原写法（保留）：List<CashCarryhead> List = await _CashCarryheadRepository.GetListByRef(outsapdata.rno, outsapdata.xblnr);
                List<CashCarryhead> List = await _CashCarryheadRepository.GetListByRef(outsapdata.rno, outsapdata.xblnr);
                if ((List == null || !List.Any())
                    && !string.IsNullOrWhiteSpace(outsapdata.reference)
                    && !string.Equals(outsapdata.reference, outsapdata.xblnr, StringComparison.OrdinalIgnoreCase))
                {
                    // 兜底：当 xblnr 与 reference 不一致时，再用 reference 查询一次
                    List = await _CashCarryheadRepository.GetListByRef(outsapdata.rno, outsapdata.reference);
                }
                var carryhed = !string.IsNullOrWhiteSpace(outsapdata.zmesgid)
                    ? List.FirstOrDefault(h => string.Equals(h.zmesgid, outsapdata.zmesgid, StringComparison.OrdinalIgnoreCase))
                    : List.FirstOrDefault();
                if (carryhed != null)
                {
                    carryhed.DocNo = outsapdata.belnr;
                    carryhed.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Posted.ToString();
                    await _CashCarryheadRepository.UpdateAsync(carryhed);
                }
                else
                {
                    Console.WriteLine($"No matching cashcarryhead for success message. rno={outsapdata.rno}, reference={outsapdata.reference}, zmesgid={outsapdata.zmesgid}");
                    return false;
                }
                //3. 更新cashdetail根据carryhead的reference
                List<CashDetail> cashDetails = await _CashDetailRepository.GetCashDetailsByReference(carryhed.Rno, carryhed.Reference);
                foreach (var cashDetail in cashDetails)
                {
                    cashDetail.DocNo = outsapdata.belnr;
                    await _CashDetailRepository.UpdateAsync(cashDetail);

                    List<CashCarrydetail> relatedDetails = await _CashCarrydetailRepository.GetListByCashHeadId(carryhed.Id);

                    if (relatedDetails != null && relatedDetails.Any())
                    {
                        foreach (var detail in relatedDetails)
                        {
                            // 過濾掉已經在 cashCarrydetails 中更新過的實體，避免實體追蹤衝突
                            if (updatedDetailIds.Contains(detail.Id))
                                continue;

                            detail.docno = outsapdata.belnr;
                            await _CashCarrydetailRepository.UpdateAsync(detail);
                        }
                    }
                }

                return true; // 所有操作成功完成
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
                return false; // 任何异常情况返回false
            }
        }

        private async Task<List<CashCarrydetail>> ResolveCarryDetailsByOutSapAsync(
            string rno,
            string reference,
            decimal? buzei,
            string zmesgid,
            Dictionary<string, string> docTypeByMessageId,
            Dictionary<string, Guid> headIdByMessageId)
        {
            List<CashCarrydetail> details = new List<CashCarrydetail>();

            // 優先使用 cashcarryheadid 精準定位（同 rno+ref 可能存在 KR/KG 且 item 重複）
            if (!string.IsNullOrWhiteSpace(zmesgid)
                && headIdByMessageId != null
                && headIdByMessageId.TryGetValue(zmesgid, out var headId)
                && headId != Guid.Empty)
            {
                details = await _CashCarrydetailRepository.GetListByCashHeadId(headId);
            }

            // 兜底：當 messageid 無法對應到 head，再退回舊條件查詢
            if (details == null || !details.Any())
            {
                details = await _CashCarrydetailRepository.GetListByRnoAndRef(rno, reference);
            }

            if (details == null || !details.Any())
                return new List<CashCarrydetail>();

            if (buzei.HasValue && buzei.Value != 0)
            {
                int item = (int)buzei.Value;
                details = details.Where(d => d.item == item).ToList();
            }

            string docType = ResolveDocTypeByMessageId(docTypeByMessageId, zmesgid);
            if (!string.IsNullOrWhiteSpace(docType))
            {
                details = details
                    .Where(d => string.Equals((d.DocTyp ?? string.Empty).Trim(), docType, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                return details;
            }

            var distinctDocTypes = details
                .Select(d => (d.DocTyp ?? string.Empty).Trim().ToUpperInvariant())
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Distinct()
                .ToList();

            if (distinctDocTypes.Count > 1)
            {
                Console.WriteLine($"Skip ambiguous carry detail update: rno={rno}, reference={reference}, buzei={buzei}, zmesgid={zmesgid}, doctypes={string.Join(",", distinctDocTypes)}");
                return new List<CashCarrydetail>();
            }

            return details;
        }

        private static string ResolveDocTypeByMessageId(Dictionary<string, string> docTypeByMessageId, string zmesgid)
        {
            if (docTypeByMessageId == null || string.IsNullOrWhiteSpace(zmesgid))
                return string.Empty;

            return docTypeByMessageId.TryGetValue(zmesgid, out var docType)
                ? (docType ?? string.Empty).Trim()
                : string.Empty;
        }

        //查询出入账明细发邮件
        public async Task<List<CashCarryDetailDto>> GetCarryDetailByRno(string rno)
        {

            // 先查出單據資料
            List<CashCarryhead> cashCarryHeads = await _CashCarryheadRepository.GetListByRno(rno);
            // CarryNo 所有的 CashCarrydetail
            var carryNos = cashCarryHeads.Select(head => head.CarryNo).ToList();
            List<CashCarrydetail> allDetails = await _CashCarrydetailRepository.GetListByCarryNosAndRnoAsync(carryNos, rno);
            // AutoMapper 映射資料
            List<CashCarryDetailDto> detailDtos = _ObjectMapper.Map<List<CashCarrydetail>, List<CashCarryDetailDto>>(allDetails);

            foreach (var dto in detailDtos)
            {
                var carryHead = cashCarryHeads.FirstOrDefault(head => head.Reference == dto.@ref);
                if (carryHead != null)
                {
                    // 透過 Head 設定狀態
                    dto.post_status = carryHead.PostStatus;
                }
                // 查詢 costCenter 是否存在
                dto.costcenterStatus = await _DFcostcenterRepository.checkCostcenterStatus(dto.costcenter);
            }
            return detailDtos;
        }

        //发送sap日志邮件--程式异常的抛送
        public async Task ToSapLogMail()
        {
            try
            {
                // 1. 获取并预处理数据
                Console.WriteLine($"ToSapLogMail: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                try
                {
                    // 1. 获取并预处理数据

                    var PostingFailList = await _CashCarryheadRepository.getPostingFailData(ERSConsts.CashCarryDetailStatusEnum.PostingFail.ToString());

                    if (PostingFailList.Any())
                    {

                        var rnoListpost = PostingFailList.Select(q => q.Rno).Distinct().ToList();
                        var approvedRnoList = await _CashHeadRepository.getValidList(rnoListpost);
                        if (!approvedRnoList.Any()) return;
                        var rnoList = approvedRnoList.Select(q => q.rno).Distinct().ToList();

                        var DataList = await _toSapLogRepository.GetAllList(rnoList);

                        if (DataList.Count > 0)
                        {
                            await _MailDomainService.sapErrorLog(DataList);

                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ToSapLogMail: {ex.Message}");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"1: {ex.Message}");
            }

        }

        //定时提醒会计处理入账回传错误的数据，postedFail的数据
        public async Task ReminderPostedFailMail()
        {

            // 1. 获取并预处理数据
            Console.WriteLine($"ReminderPostedFailMail: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            try
            {
                string defaultCompany = "ALL";

                // A. 获取PostedFail数据
                var PostFailList = await _CashCarryheadRepository.getPostingFailData(ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString());
                if (!PostFailList.Any()) return;

                foreach (var groupItem in PostFailList.ToList().Where(x => !string.IsNullOrEmpty(x.Acctant)).GroupBy(x => x.Acctant))
                {
                    var messagesForRecipient = groupItem.ToList();
                    // A2. 获取收件人公司
                    var firstMessage = messagesForRecipient.FirstOrDefault();
                    if (firstMessage != null && !string.IsNullOrWhiteSpace(firstMessage.Rno))
                    {
                        CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(firstMessage.Rno);
                        defaultCompany = cashHead?.company ?? "";
                    }
                    string recipient = groupItem.Key; // 收件人

                    // B. 查询收款人下所有入账失败的单据的入账明细
                    // . 获取所有不重复的rno
                    var rnoListpost = messagesForRecipient
                        .Where(x => !string.IsNullOrEmpty(x.Rno))
                        .Select(x => x.Rno)
                        .Distinct()
                        .ToList();

                    var approvedRnoList = await _CashHeadRepository.getValidList(rnoListpost);
                    if (!approvedRnoList.Any()) return;
                    var distinctRnos = approvedRnoList.Select(q => q.rno).Distinct().ToList();

                    //C. 查询所有rno对应的CashCarryDetailDto并收集
                    List<CashCarryDetailDto> allCashCarryDetails = new List<CashCarryDetailDto>();
                    foreach (var rno in distinctRnos)
                    {
                        var result = await GetCarryDetailByRno(rno);
                        if (result != null)
                        {

                            allCashCarryDetails.AddRange(result);
                        }
                    }

                    //D.转成excel
                    byte[] excelBytes = CreateSapErrorDetailsExcel(allCashCarryDetails);

                    string fileName = $"SAP_PostBack_Error_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                    MailParam mailParam = new MailParam
                    {
                        company = defaultCompany,
                        file = new MemoryStream(excelBytes), // 重新创建流
                        fileName = fileName,
                        signUser = recipient,
                    };

                    //F: 调用邮件接口发送错误信息
                    try { 
                    await _MailDomainService.ReminderPostedFailMail(mailParam, allCashCarryDetails);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog("", ex, defaultCompany, "", recipient, "JOB-ReminderPostedFailMail定时提醒入账失败的数据", "ReminderPostedFailMail");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ReminderPostedFailMail: {ex.Message}");
            }
        }

        //告知会计抛送sap错误的数据，待It处理后抛送，PostingFail的数据
        public async Task NotifyPostingFailMail()
        {

            // 1. 获取并预处理数据
            Console.WriteLine($"NotifyPostingFailMail: {DateTime.Now:yyyy-MngiM-dd HH:mm:ss}");
            try
            {
                string defaultCompany = "ALL";

                // 1. 获取并预处理数据
                var PostingFailList = await _CashCarryheadRepository.getPostingFailData(ERSConsts.CashCarryDetailStatusEnum.PostingFail.ToString());

                if (PostingFailList == null || PostingFailList.Count == 0)
                    return;

                // 2. 按会计 (Acctant) 分组
                var groupedByAccountant = PostingFailList
                                          .Where(x => !string.IsNullOrEmpty(x.Acctant) && !string.IsNullOrWhiteSpace(x.Rno))
                                          .GroupBy(x => x.Acctant); // 每个会计为一组                    
                                                                    // 3. 遍历处理每个会计分组
                foreach (var group in groupedByAccountant)
                {
                    // Current会计 (Acctant)
                    string acctant = group.Key;

                    // 当前会计下关联的所有单号(Rno)
                    var rnoListpost = group.Select(x => x.Rno)
                                               .Distinct()
                                               .ToList();

                    var approvedRnoList = await _CashHeadRepository.getValidList(rnoListpost);
                    if (!approvedRnoList.Any()) return;
                    var rnoListForAccountant = approvedRnoList.Select(q => q.rno).Distinct().ToList();
                    if (!rnoListForAccountant.Any())
                    {
                        Console.WriteLine($"No Rno found for Acctant: {acctant}");
                        continue;
                    }

                    // 4. 查询与该会计相关的日志(Log数据)
                    var dataList = await _toSapLogRepository.GetAllList(rnoListForAccountant);
                    // 如果当前会计无日志数据，跳过
                    if (dataList == null || dataList.Count == 0)
                    {
                        Console.WriteLine($"Posting dataList No Data: {acctant}");
                        continue;
                    }

                    // 5. 获取与该会计相关的第一个异常业务单取默认公司信息
                    var firstMessage = group.FirstOrDefault(); // 取当前分组的首个对象
                    if (firstMessage != null && !string.IsNullOrWhiteSpace(firstMessage.Rno))
                    {
                        var cashHead = await _CashHeadRepository.GetCashHeadByNo(firstMessage.Rno);
                        defaultCompany = cashHead?.company ?? "ALL"; // 默认公司
                    }
                    MailParam mailParam = new MailParam
                    {
                        company = defaultCompany,
                        signUser = acctant,
                    };
                    try { 
                    await _MailDomainService.NotifyPostingFailMail(mailParam, dataList);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog("", ex, defaultCompany, "", acctant, "NotifyPostingFailMail-通知会计postingFail的数据", "NotifyPostingFailMail");
                    }
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine($"NotifyPostingFailMail: {ex.Message}");
            }

        }

        /// 查询不需要加签postereview的公司
        /// </summary>
        private async Task<List<string>> GetExcludedCompaniesAsync()
        {
            var companyListRaw = await _appConfigRepository.GetValue("no_needAddPostReview");
            return !string.IsNullOrEmpty(companyListRaw?.value)
                ? companyListRaw.value.Split(',').ToList()
                : new List<string>();
        }
        private async Task sendMailExceptionLog(string rno, Exception ex, string company, string formcode, string aassignedemplid, string apiService, string apiRemark)
        {
            // 记录日志
            // 获取接收邮件的收件人
            MailLog mailLog = new MailLog();
            mailLog.cdate = new DateTime();
            mailLog.company = company;
            mailLog.rno = rno;
            mailLog.formcode = formcode;
            mailLog.status = "N";
            mailLog.mail = apiService;
            mailLog.cuser = "API-LOG";
            mailLog.remark = ex.ToString();
            mailLog.mailContent = apiRemark;
            mailLog.emplid = aassignedemplid;
            mailLog.emailAddress = aassignedemplid;
            mailLog.isdeleted = false;
            await _MailLogRepository.InsertAsync(mailLog);

            // 获取接收邮件的收件人
            var mailTo = await _AppConfigRepository.GetReplaceMailBySite("IT")
                          ?? await _BDContactWindowRepository.QueryEmailByCompany(company);

            if (mailTo != null && mailTo.Any())
            {
                var primaryRecipient = mailTo.First();
                var ccRecipients = string.Join(";", mailTo.Skip(1));

                // 发送错误邮件
                _EmailHelper.SendEmail($"SendToSap Failed for {rno}", primaryRecipient, ccRecipients, ex.ToString());
            }
        }

        /// <summary>
        /// 組裝 SAP Error Details Excel（供 OutSap／Insap 共用；實際寫檔走 NPOIHelper）
        /// </summary>
        public static byte[] CreateSapErrorDetailsExcel(
            IList<CashCarryDetailDto> details, bool includeSapMessage = false)
        {
            List<object[]> rows = new List<object[]>();
            if (details != null)
            {
                foreach (CashCarryDetailDto item in details)
                {
                    if (item == null)
                    {
                        continue;
                    }
                    rows.Add(BuildSapErrorRow(item, includeSapMessage));
                }
            }
            return NPOIHelper.CreateSapErrorDetailsExcel(rows, includeSapMessage);
        }

        private static object[] BuildSapErrorRow(CashCarryDetailDto item, bool includeSapMessage)
        {
            string postDate = item.postdate.HasValue
                ? item.postdate.Value.ToString("yyyyMMdd")
                : string.Empty;

            List<object> cells = new List<object>
            {
                item.seq,
                item.docdate.ToString("yyyyMMdd"),
                postDate,
                item.companysap,
                item.basecurr,
                Convert.ToDouble(item.rate),
                item.@ref,
                item.dochead,
                item.doctyp,
                item.postkey,
                item.acctcode,
                item.specgl,
                Convert.ToDouble(item.actamt1),
                Convert.ToDouble(item.actamt2),
                item.payterm,
                item.paytyp,
                item.baslindate.ToString("yyyyMMdd"),
                item.txtcode,
                Convert.ToDouble(item.taxamt1),
                Convert.ToDouble(item.taxamt2),
                item.wtaxtyp,
                item.wtaxcode,
                Convert.ToDouble(item.wtaxamt1),
                Convert.ToDouble(item.wtaxamt2),
                item.costcenter,
                item.order,
                item.linetext,
                item.asinmnt,
                item.proficenter1,
                item.proficenter2,
                item.custercode,
                item.plant,
                item.busityp,
                item.ecuster,
                item.mtrldiv,
                item.salsdiv,
                item.ref1,
                item.ref2,
                item.ref3,
                item.unifycode,
                item.certificate
            };

            if (includeSapMessage)
            {
                cells.Add(item.sapmessage);
            }

            return cells.ToArray();
        }
    }
}

