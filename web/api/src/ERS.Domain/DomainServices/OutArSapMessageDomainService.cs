using ERS.DTO.CashCarryDetail;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Uow;

namespace ERS.DomainServices
{
    public class OutArSapMessageDomainService : CommonDomainService, IOutArSapMessageDomainService
    {
        private readonly IOutArSapMessageRepository _outArSapMessageRepository;
        private IArCashCarryDetailRepository _ArCashCarrydetailRepository;
        private IArCashCarryheadRepository _ArCashCarryheadRepository;
        private IArPaymentDetailRepository _ArPaymentDetailRepository;
        private IArPaymentHeadRepository _ArPaymentHeadRepository;
        private Common.EmailHelper _EmailHelper;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IMailtemplateRepository _MailtemplateRepository;
        private IAppConfigRepository _AppConfigRepository;
        private IMailDomainService _MailDomainService;
        private ICashCarryDetailDomainService _CashCarryDetailDomainService;
        private IDFcostcenterRepository _DFcostcenterRepository;
        private IBDCompanyCategoryRepository _BDCompanyCategoryRepository;
        private IToSapLogRepository _toSapLogRepository;
        private IBDContactWindowRepository _BDContactWindowRepository;
        private IMailLogRepository _MailLogRepository;
        private IUnitOfWorkManager _unitOfWorkManager;
        private IArPaymentApprovalDomainService _arPaymentApprovalDomainService;

        public OutArSapMessageDomainService(
        IOutArSapMessageRepository OutArSapMessageRepository,
        IArCashCarryDetailRepository ArCashCarryDetailRepository,
        IArCashCarryheadRepository ArCashCarryheadRepository,
        IArPaymentDetailRepository ArPaymentDetailRepository,
        IArPaymentHeadRepository ArPaymentHeadRepository,
        IEmployeeInfoRepository EmployeeInfoRepository,
        IMailtemplateRepository MailtemplateRepository,
        IAppConfigRepository AppConfigRepository,
        IMailDomainService mailDomainService,
        ICashCarryDetailDomainService CashCarryDetailDomainService,
        IDFcostcenterRepository DFcostcenterRepository,
        IBDCompanyCategoryRepository BDCompanyCategoryRepository,
        IToSapLogRepository toSapLogRepository,
        Common.EmailHelper EmailHelper,
        IBDContactWindowRepository BDContactWindowRepository,
        IMailLogRepository MailLogRepository,
        IUnitOfWorkManager unitOfWorkManager,
        IArPaymentApprovalDomainService arPaymentApprovalDomainService

)
        {
            _outArSapMessageRepository = OutArSapMessageRepository;
            _ArCashCarrydetailRepository = ArCashCarryDetailRepository;
            _ArCashCarryheadRepository = ArCashCarryheadRepository;
            _ArPaymentDetailRepository = ArPaymentDetailRepository;
            _ArPaymentHeadRepository = ArPaymentHeadRepository;
            _EmployeeInfoRepository = EmployeeInfoRepository;
            _MailtemplateRepository = MailtemplateRepository;
            _AppConfigRepository = AppConfigRepository;
            _MailDomainService = mailDomainService;
            _CashCarryDetailDomainService = CashCarryDetailDomainService;
            _DFcostcenterRepository = DFcostcenterRepository;
            _BDCompanyCategoryRepository = BDCompanyCategoryRepository;
            _toSapLogRepository = toSapLogRepository;
            _arPaymentApprovalDomainService = arPaymentApprovalDomainService;
            _BDContactWindowRepository = BDContactWindowRepository;
            _MailLogRepository = MailLogRepository;
            _unitOfWorkManager = unitOfWorkManager; 
            _EmailHelper = EmailHelper;
        }

        public async Task HandleArSapDataJob_DR()
        {
            try
            {
                // 1. 获取并预处理数据
                var allMessages = await _outArSapMessageRepository.GetAllList();
                if (!allMessages.Any()) return;

                // 2. 处理消息
                await ProcessMessages(allMessages);

            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "HandleArSapDataJob_DR failed");
            }
        }
        private async Task ProcessMessages(List<OutArSapMessage> AllList)
        {
            var AllRnos = AllList
                .Where(message => !string.IsNullOrWhiteSpace(message.rno))
                .Select(message => message.rno)
                .Distinct()
                .ToList();
            HashSet<string> rnoSetS = new HashSet<string>();
            HashSet<string> rnoSetE = new HashSet<string>();
            var allErrorData = new List<OutArSapMessage>();

            var data = await _ArCashCarryheadRepository.SapGetHead(ERSConsts.CashCarryDetailStatusEnum.Posting.ToString());

            foreach (var message in AllList.Where(message => string.IsNullOrWhiteSpace(message.rno)))
            {
                Logger.LogWarning("Skip AR SAP callback with missing rno. messageId={MessageId}", message.Id);
            }

            foreach (var rno in AllRnos)
            {
                try
                {
                    var postingHeads = data.Where(head => head.Rno == rno).ToList();
                    var messagesForRno = AllList.Where(message => message.rno == rno).ToList();
                    var errorData = AllList
                        .Where(message => message.rno == rno && message.zzstatus == "E")
                        .ToList();
                    var successData = messagesForRno
                        .Where(message => message.zzstatus == "S")
                        .ToList();

                    // 处理成功数据
                    foreach (var successMessage in successData)
                    {
                        if (await ProcessCarrySuccessStatus(successMessage, postingHeads))
                        {
                            rnoSetS.Add(rno);
                        }
                    }

                    if (errorData.Count > 0)
                    {
                        var processedErrors = await ProcessErrorMessages(errorData, postingHeads);
                        allErrorData.AddRange(processedErrors);
                        foreach (var processedError in processedErrors)
                        {
                            rnoSetE.Add(processedError.rno);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Failed to process AR SAP callbacks for rno {Rno}", rno);
                }
            }
            // 5. 汇总错误数据并发送邮件
            if (allErrorData.Any())
            {
                Logger.LogInformation("共有 {Count} 条错误数据需要发送邮件。", allErrorData.Count);

                string defaultCompany = "ALL";
                foreach (var groupItem in allErrorData.ToList().Where(x => !string.IsNullOrEmpty(x.accountId)).GroupBy(x => x.accountId))
                {
                    var messagesForRecipient = groupItem.ToList();
                    // A2. 获取收件人公司
                    var firstMessage = messagesForRecipient.FirstOrDefault();
                    if (firstMessage != null && !string.IsNullOrWhiteSpace(firstMessage.rno))
                    {
                        ArPaymentHead ArHead = await _ArPaymentHeadRepository.GetByRnoAsync(firstMessage.rno);
                        defaultCompany = ArHead?.company ?? "";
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
                    if (await _ArCashCarryheadRepository.ArIsPosted(rnoItem))
                    {
                        ArPaymentHead arHead = await _ArPaymentHeadRepository.GetByRnoAsync(rnoItem);
                        if (arHead == null)
                        {
                            Logger.LogWarning("AR payment head not found for posted rno {Rno}.", rnoItem);
                            continue;
                        }

                        arHead.status = ERSConsts.FormStatus.Posted.ToValue();
                        //us区域入账成功无需加签
                        var excludedCompanies = await GetExcludedCompaniesAsync();
                        bool success = false;
                        try
                        {
                            success = await _ArPaymentHeadRepository.UpdateArPaymentHeadStatusToPostedByDapper(rnoItem);
                        }
                        catch (Exception ex)
                        {
                            await sendMailExceptionLog(rnoItem, ex, arHead.company, arHead.formcode, arHead.cuser, "updateArPaymentHeadStatus", "HandleSapData");
                        }
                        if (!success)
                        {
                            await sendMailExceptionLog(rnoItem, null, arHead.company, arHead.formcode, arHead.cuser, "updateArPaymentHeadStatusfalse", "HandleSapData");
                        }
                        using (var uok = _unitOfWorkManager.Begin())
                        {
                            if (!excludedCompanies.Contains(arHead.company))
                            {
                                //如果传票全部成功，增加签核人-- PRD先拿掉
                                var result = await _arPaymentApprovalDomainService.AddARPostReviewer(arHead, "post", ERSConsts.FinanceSignType.PostReview.ToValue());
                            }
                            await uok.CompleteAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Failed to add post reviewer for rno {Rno}", rnoItem);
                    continue;
                }

            }

            //失败信息需要 更新 ArHead 状态
            var rnoListE = rnoSetE.ToList();
            foreach (var item in rnoListE)
            {
                try
                {
                    // 更新 ArHead 状态
                    ArPaymentHead ArHead = await _ArPaymentHeadRepository.GetByRnoAsync(item);
                    // 取公司地區
                    string companyArea = await _BDCompanyCategoryRepository.QueryAreaByCompany(ArHead.company);

                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error processing rno {Rno}", item);
                    continue; // 遇到单号失败，继续下一个单号
                }
            }

        }

        private async Task<List<OutArSapMessage>> ProcessErrorMessages(
            List<OutArSapMessage> errorData,
            List<ArCashCarryhead> postingHeads)
        {
            var processedMessages = new List<OutArSapMessage>();
            var groupedErrors = errorData.GroupBy(message => new
            {
                message.rno,
                message.buzei,
                message.zmesgid
            });

            foreach (var errorGroup in groupedErrors)
            {
                var records = errorGroup.ToList();
                var firstRecord = records[0];
                var postingHead = FindPostingHead(firstRecord.rno, firstRecord.zmesgid, postingHeads);
                if (postingHead == null)
                {
                    continue;
                }

                try
                {
                    using (var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
                    {
                        var carryHead = await _ArCashCarryheadRepository.GetAsync(postingHead.Id);
                        var details = await ResolveCarryDetailsByOutSapAsync(carryHead, firstRecord.buzei);
                        if (details.Count == 0)
                        {
                            Logger.LogWarning(
                                "Skip AR SAP error callback because no matching carry details were found. rno={Rno}, zmesgid={MessageId}, buzei={Item}",
                                firstRecord.rno,
                                firstRecord.zmesgid,
                                firstRecord.buzei);
                            continue;
                        }

                        var messageText = string.Join(";", records.Select(message => message.zmes));
                        foreach (var detail in details)
                        {
                            detail.SapMessage = messageText;
                            await _ArCashCarrydetailRepository.UpdateAsync(detail);
                        }

                        carryHead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString();
                        await _ArCashCarryheadRepository.UpdateAsync(carryHead);

                        foreach (var record in records)
                        {
                            var message = await _outArSapMessageRepository.GetAsync(record.Id);
                            message.status = "Y";
                            await _outArSapMessageRepository.UpdateAsync(message);
                        }

                        await uow.CompleteAsync();
                    }

                    processedMessages.AddRange(records);
                }
                catch (Exception ex)
                {
                    Logger.LogError(
                        ex,
                        "Failed to process AR SAP error callback group. rno={Rno}, zmesgid={MessageId}, buzei={Item}",
                        firstRecord.rno,
                        firstRecord.zmesgid,
                        firstRecord.buzei);
                }
            }

            return processedMessages;
        }

        private async Task<bool> ProcessCarrySuccessStatus(
            OutArSapMessage message,
            List<ArCashCarryhead> postingHeads)
        {
            var postingHead = FindPostingHead(message.rno, message.zmesgid, postingHeads);
            if (postingHead == null)
            {
                return false;
            }

            try
            {
                using (var uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
                {
                    var carryHead = await _ArCashCarryheadRepository.GetAsync(postingHead.Id);
                    var matchingDetails = await ResolveCarryDetailsByOutSapAsync(carryHead, message.buzei);
                    if (matchingDetails.Count == 0)
                    {
                        Logger.LogWarning(
                            "Skip AR SAP success callback because no matching carry details were found. rno={Rno}, zmesgid={MessageId}, buzei={Item}",
                            message.rno,
                            message.zmesgid,
                            message.buzei);
                        return false;
                    }

                    foreach (var detail in matchingDetails)
                    {
                        detail.DocNo = message.belnr;
                        await _ArCashCarrydetailRepository.UpdateAsync(detail);
                    }

                    var updatedDetailIds = matchingDetails.Select(detail => detail.Id).ToHashSet();
                    var relatedPostingDetails = await GetCarryDetailsForUpdateAsync(carryHead.Id);
                    foreach (var detail in relatedPostingDetails)
                    {
                        if (updatedDetailIds.Contains(detail.Id))
                        {
                            continue;
                        }

                        detail.DocNo = message.belnr;
                        await _ArCashCarrydetailRepository.UpdateAsync(detail);
                    }

                    carryHead.DocNo = message.belnr;
                    carryHead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Posted.ToString();
                    await _ArCashCarryheadRepository.UpdateAsync(carryHead);

                    var messageToUpdate = await _outArSapMessageRepository.GetAsync(message.Id);
                    messageToUpdate.status = "Y";
                    await _outArSapMessageRepository.UpdateAsync(messageToUpdate);

                    await uow.CompleteAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(
                    ex,
                    "Failed to process AR SAP success callback. rno={Rno}, zmesgid={MessageId}, buzei={Item}",
                    message.rno,
                    message.zmesgid,
                    message.buzei);
                return false;
            }
        }

        private ArCashCarryhead FindPostingHead(
            string rno,
            string zmesgid,
            List<ArCashCarryhead> postingHeads)
        {
            if (string.IsNullOrWhiteSpace(zmesgid))
            {
                Logger.LogWarning(
                    "Skip AR SAP callback because its required zmesgid is empty. rno={Rno}",
                    rno);
                return null;
            }

            var matches = postingHeads
                .Where(head => head.Rno == rno &&
                    string.Equals(head.Zmesgid, zmesgid, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (matches.Count != 1)
            {
                Logger.LogWarning(
                    "Skip AR SAP callback because its Posting carry head is missing or ambiguous. rno={Rno}, zmesgid={MessageId}, matchCount={MatchCount}",
                    rno,
                    zmesgid,
                    matches.Count);
                return null;
            }

            return matches[0];
        }

        private async Task<List<ArCashCarrydetail>> ResolveCarryDetailsByOutSapAsync(
            ArCashCarryhead carryHead,
            decimal? buzei)
        {
            if (buzei.HasValue && buzei.Value != 0 &&
                (buzei.Value < 1 || buzei.Value > int.MaxValue || decimal.Truncate(buzei.Value) != buzei.Value))
            {
                Logger.LogWarning(
                    "Skip AR SAP callback with invalid buzei. rno={Rno}, zmesgid={MessageId}, buzei={Item}",
                    carryHead.Rno,
                    carryHead.Zmesgid,
                    buzei);
                return new List<ArCashCarrydetail>();
            }

            var details = await GetCarryDetailsForUpdateAsync(carryHead.Id);
            if (buzei.HasValue && buzei.Value != 0)
            {
                var item = decimal.ToInt32(buzei.Value);
                details = details.Where(detail => detail.Item == item).ToList();
            }

            var docType = (carryHead.Doctyp ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(docType))
            {
                details = details
                    .Where(detail => string.Equals(
                        (detail.DocTyp ?? string.Empty).Trim(),
                        docType,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return details;
        }

        private async Task<List<ArCashCarrydetail>> GetCarryDetailsForUpdateAsync(Guid headId)
        {
            var query = await _ArCashCarrydetailRepository.GetQueryableAsync();
            return await query.AsTracking()
                .Where(detail => detail.CashCarryHeadId == headId && !detail.isdeleted)
                .ToListAsync();
        }

        //查询出入账明细发邮件
        public async Task<List<CashCarryDetailDto>> GetCarryDetailByRno(string rno)
        {
            List<ArCashCarryhead> carryHeads = await _ArCashCarryheadRepository.GetListByRno(rno);
            List<string> carryNos = carryHeads.Select(head => head.CarryNo).ToList();
            List<ArCashCarrydetail> allDetails =
                await _ArCashCarrydetailRepository.GetListByCarryNosAndRnoAsync(carryNos, rno);
            List<CashCarryDetailDto> detailDtos = new List<CashCarryDetailDto>();

            foreach (ArCashCarrydetail detail in allDetails)
            {
                CashCarryDetailDto dto = MapArCashCarryDetailToDto(detail);
                ArCashCarryhead carryHead = carryHeads.FirstOrDefault(head => head.Id == detail.CashCarryHeadId);
                if (carryHead != null)
                {
                    dto.post_status = carryHead.PostStatus;
                }
                dto.costcenterStatus = await _DFcostcenterRepository.checkCostcenterStatus(detail.CostCenter);
                detailDtos.Add(dto);
            }
            return detailDtos;
        }

        private static CashCarryDetailDto MapArCashCarryDetailToDto(ArCashCarrydetail detail)
        {
            return new CashCarryDetailDto
            {
                Id = detail.Id.ToString(),
                carryno = detail.CarryNo,
                carritem = detail.CarryItem,
                CarryItem = detail.CarryItem,
                seq = detail.Seq,
                docdate = detail.DocDate.GetValueOrDefault(),
                postdate = detail.PostDate,
                companysap = detail.CompanySap,
                basecurr = detail.BaseCurr,
                rate = detail.Rate,
                @ref = detail.Ref,
                dochead = detail.DocHead,
                doctyp = detail.DocTyp,
                postkey = detail.PostKey,
                acctcode = detail.AcctCode,
                specgl = detail.SpecGl,
                actamt1 = detail.Actamt1,
                actamt2 = detail.Actamt2,
                payterm = detail.PayTerm,
                paytyp = detail.PayTyp,
                baslindate = detail.BasLinDate.GetValueOrDefault(),
                txtcode = detail.TxtCode,
                taxamt1 = detail.TaxAmt1,
                taxamt2 = detail.TaxAmt2,
                wtaxtyp = detail.WTaxTyp,
                wtaxcode = detail.WTaxCode,
                wtaxamt1 = detail.WTaxAmt1,
                wtaxamt2 = detail.WTaxAmt2,
                costcenter = detail.CostCenter,
                order = detail.OrderNo,
                linetext = detail.LineText,
                asinmnt = detail.Asinmnt,
                proficenter1 = detail.ProfiCenter1,
                proficenter2 = detail.ProfiCenter2,
                custercode = detail.CusterCode,
                plant = detail.Plant,
                busityp = detail.BusiTyp,
                ecuster = detail.ECuster,
                mtrldiv = detail.MtrlDiv,
                salsdiv = detail.SalsDiv,
                ref1 = detail.Ref1,
                ref2 = detail.Ref2,
                ref3 = detail.Ref3,
                formcode = detail.FormCode,
                rno = detail.Rno,
                tradingpartner = detail.TradingPartner,
                acctant = detail.Acctant,
                sapmessage = detail.SapMessage,
                docno = detail.DocNo,
                item = detail.Item
            };
        }

        private async Task<List<ArPaymentHead>> GetValidArPaymentHeadsAsync(List<string> rnos)
        {
            if (rnos == null || rnos.Count == 0)
            {
                return new List<ArPaymentHead>();
            }

            List<string> invalidStatuses =
            [
                ERSConsts.FormStatus.Rejected.ToValue(),
                ERSConsts.FormStatus.Canceled.ToValue(),
                ERSConsts.FormStatus.Returned.ToValue()
            ];
            List<ArPaymentHead> heads = await _ArPaymentHeadRepository.GetByRnoAsyncList(rnos);
            return heads
                .Where(head => !head.isdeleted && !invalidStatuses.Contains(head.status))
                .ToList();
        }

        //发送sap日志邮件--程式异常的抛送
        public async Task ToSapLogMail()
        {
            try
            {
                // 1. 获取并预处理数据
                Logger.LogInformation("ToSapLogMail started at {Time}", DateTime.Now);
                try
                {
                    // 1. 获取并预处理数据

                    var PostingFailList = await _ArCashCarryheadRepository.SapGetHead(ERSConsts.CashCarryDetailStatusEnum.PostingFail.ToString());

                    if (PostingFailList.Any())
                    {

                        var rnoListpost = PostingFailList.Select(q => q.Rno).Distinct().ToList();
                        var approvedRnoList = await GetValidArPaymentHeadsAsync(rnoListpost);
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
                    Logger.LogError(ex, "ToSapLogMail failed");
                }

            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "ToSapLogMail outer failed");
            }

        }

        //定时提醒会计处理入账回传错误的数据，postedFail的数据
        public async Task ReminderPostedFailMail()
        {

            // 1. 获取并预处理数据
            Logger.LogInformation("ReminderPostedFailMail started at {Time}", DateTime.Now);
            try
            {
                string defaultCompany = "ALL";

                // A. 获取PostedFail数据
                var PostFailList = await _ArCashCarryheadRepository.SapGetHead(ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString());
                if (!PostFailList.Any()) return;

                foreach (var groupItem in PostFailList.ToList().Where(x => !string.IsNullOrEmpty(x.Acctant)).GroupBy(x => x.Acctant))
                {
                    var messagesForRecipient = groupItem.ToList();
                    // A2. 获取收件人公司
                    var firstMessage = messagesForRecipient.FirstOrDefault();
                    if (firstMessage != null && !string.IsNullOrWhiteSpace(firstMessage.Rno))
                    {
                        ArPaymentHead arHead = await _ArPaymentHeadRepository.GetByRnoAsync(firstMessage.Rno);
                        defaultCompany = arHead?.company ?? "";
                    }
                    string recipient = groupItem.Key; // 收件人

                    // B. 查询收款人下所有入账失败的单据的入账明细
                    // . 获取所有不重复的rno
                    var rnoListpost = messagesForRecipient
                        .Where(x => !string.IsNullOrEmpty(x.Rno))
                        .Select(x => x.Rno)
                        .Distinct()
                        .ToList();

                    var approvedRnoList = await GetValidArPaymentHeadsAsync(rnoListpost);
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

                    string fileName = $"DRSAP_PostBack_Error_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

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
                Logger.LogError(ex, "ReminderPostedFailMail failed");
            }
        }

        //告知会计抛送sap错误的数据，待It处理后抛送，PostingFail的数据
        public async Task NotifyPostingFailMail()
        {

            // 1. 获取并预处理数据
            Logger.LogInformation("NotifyPostingFailMail started at {Time}", DateTime.Now);
            try
            {
                string defaultCompany = "ALL";

                // 1. 获取并预处理数据
                var PostingFailList = await _ArCashCarryheadRepository.SapGetHead(ERSConsts.CashCarryDetailStatusEnum.PostingFail.ToString());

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

                    var approvedRnoList = await GetValidArPaymentHeadsAsync(rnoListpost);
                    if (!approvedRnoList.Any()) return;
                    var rnoListForAccountant = approvedRnoList.Select(q => q.rno).Distinct().ToList();
                    if (!rnoListForAccountant.Any())
                    {
                        Logger.LogWarning("No Rno found for Acctant: {Acctant}", acctant);
                        continue;
                    }

                    // 4. 查询与该会计相关的日志(Log数据)
                    var dataList = await _toSapLogRepository.GetAllList(rnoListForAccountant);
                    // 如果当前会计无日志数据，跳过
                    if (dataList == null || dataList.Count == 0)
                    {
                        Logger.LogWarning("Posting dataList No Data for Acctant: {Acctant}", acctant);
                        continue;
                    }

                    // 5. 获取与该会计相关的第一个异常业务单取默认公司信息
                    var firstMessage = group.FirstOrDefault(); // 取当前分组的首个对象
                    if (firstMessage != null && !string.IsNullOrWhiteSpace(firstMessage.Rno))
                    {
                        var arHead = await _ArPaymentHeadRepository.GetByRnoAsync(firstMessage.Rno);
                        defaultCompany = arHead?.company ?? "ALL"; // 默认公司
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
                Logger.LogError(ex, "NotifyPostingFailMail failed");
            }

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
            string errorDetails = ex?.ToString() ?? $"Operation failed: {apiService}";
            mailLog.remark = errorDetails;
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
                _EmailHelper.SendEmail($"SendToSap Failed for {rno}", primaryRecipient, ccRecipients, errorDetails);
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
         /// 查询不需要加签postereview的公司
        /// </summary>
        private async Task<List<string>> GetExcludedCompaniesAsync()
        {
            var companyListRaw = await _AppConfigRepository.GetValue("no_needAddPostReview");
            return !string.IsNullOrEmpty(companyListRaw?.value)
                ? companyListRaw.value.Split(',').ToList()
                : new List<string>();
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
