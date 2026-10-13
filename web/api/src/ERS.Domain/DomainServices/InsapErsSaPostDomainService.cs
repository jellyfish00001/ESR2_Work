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
    public class InsapErsSaPostDomainService : CommonDomainService, IInsapErsSaPostDomainService

    {
        private IInsapErsSaPostRepository _InsapErsSaPostRepository;
        private ICashCarrydetailRepository _CashCarrydetailRepository;
        private ICashCarryheadRepository _CashCarryheadRepository;
        private ICashDetailRepository _CashDetailRepository;
        private ICashHeadRepository _CashHeadRepository;
        private Volo.Abp.Uow.IUnitOfWorkManager _unitOfWorkManager;
        private Common.EmailHelper _EmailHelper;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IMailtemplateRepository _MailtemplateRepository;
        private IAppConfigRepository _AppConfigRepository;
        private IApprovalFlowRepository _ApprovalFlowRepository;
        private IMailDomainService _MailDomainService;
        private IApprovalFlowDomainService _ApprovalFlowDomainService;
        private ICashCarryDetailDomainService _CashCarryDetailDomainService;
        private IDFcostcenterRepository _DFcostcenterRepository;
        private IBDCompanyCategoryRepository _BDCompanyCategoryRepository;
        private IToSapLogRepository _toSapLogRepository;
        private IObjectMapper _ObjectMapper;
        private IAppConfigRepository _appConfigRepository;
        private IBDContactWindowRepository _BDContactWindowRepository;
        private IMailLogRepository _MailLogRepository;

        public InsapErsSaPostDomainService(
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
        IDFcostcenterRepository DFcostcenterRepository,
        IBDCompanyCategoryRepository BDCompanyCategoryRepository,
        IToSapLogRepository toSapLogRepository,
        IInsapErsSaPostRepository InsapErsSaPostRepository,
        Common.EmailHelper EmailHelper,
        IObjectMapper ObjectMapper,
        Volo.Abp.Uow.IUnitOfWorkManager unitOfWorkManager,
        IAppConfigRepository appConfigRepository,
        IBDContactWindowRepository BDContactWindowRepository,
        IMailLogRepository MailLogRepository
)
        {
            _InsapErsSaPostRepository = InsapErsSaPostRepository;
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
            _DFcostcenterRepository = DFcostcenterRepository;
            _BDCompanyCategoryRepository = BDCompanyCategoryRepository;
            _toSapLogRepository = toSapLogRepository;
            _ObjectMapper = ObjectMapper;
            _unitOfWorkManager = unitOfWorkManager;
            _appConfigRepository = appConfigRepository;
            _BDContactWindowRepository = BDContactWindowRepository;
            _MailLogRepository = MailLogRepository;
        }

        public async Task HandleSapData_SA()
        {
            try
            {
                // 1. 获取并预处理数据
                var allMessages = await _InsapErsSaPostRepository.GetAllList();
                if (!allMessages.Any()) return;

                // 2. 处理消息
                await ProcessMessages(allMessages);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"1: {ex.Message}");
            }
        }

        public async Task HandleArSapDataJob_SA()
        {
            try
            {
                // 1. 获取并预处理数据
                var allMessages = await _InsapErsSaPostRepository.GetAllList();
                if (!allMessages.Any()) return;

                // 2. 处理消息
                await ProcessMessages(allMessages);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"1: {ex.Message}");
            }
        }
        private async Task ProcessMessages(List<InsapErsSaPost> AllList)
        {
            //1.获取所有rno
            var AllRnos = AllList.Select(x => x.zzimpn).Distinct().ToList();
            HashSet<string> rnoSetE = new HashSet<string>();
            HashSet<string> rnoSetS = new HashSet<string>();

            ConcurrentBag<InsapErsSaPost> allErrorData = new ConcurrentBag<InsapErsSaPost>();

            foreach (var rno in AllRnos)
            {
                try
                {
                    //查看报销单此次抛送的carryhead  By  rno and reference
                    var CashCarryheadList = await _CashCarryheadRepository.GetSaData(rno);
                    List<InsapErsSaPost> insapErsSaPosts = AllList.Where(x => x.zzimpn == rno).ToList();
                    // 如果当前单号没有回传数据，直接跳过
                    if (CashCarryheadList.Count == 0)
                    {
                        Console.WriteLine($"reference {rno} 的 SAP 回传数据为空，等待后续回传。");
                    }

                    // 判断RNO回传数据SA数据是否完整=detail总数
                    List<CashCarrydetail> headDetailList = await _CashCarrydetailRepository.GetListBydocType(rno, "SA");
                    if (headDetailList.Count != insapErsSaPosts.Count)
                    {
                        Console.WriteLine($"reference {rno} sap数据和入账明细数据总数不相等");
                    }

                    //如果都回传过来的再去根据回传结果去更新
                    var errorData = AllList
                        .Where(x => x.zzimpn == rno && x.zstat == "E")
                        .ToList();

                    var succcesDdata = AllList
                        .Where(x => x.zzimpn == rno && x.zstat == "S")
                        .ToList();

                    // 处理成功数据
                    if (succcesDdata?.Any() == true)
                    {
                        bool ProcessSuccess = await ProcessSAsuccessStatus(succcesDdata);
                        if (ProcessSuccess)
                        {
                            foreach (var succcesDdataItem in succcesDdata)
                            {
                                succcesDdataItem.status = "Y";
                                await _InsapErsSaPostRepository.UpdateAsync(succcesDdataItem);
                                if (succcesDdataItem.zzimpn != null)
                                {
                                    rnoSetS.Add(succcesDdataItem.zzimpn); // 自动避免重复
                                }
                            }

                        }
                    }
                    //处理错误数据
                    if (errorData?.Any() == true)
                    {
                        await ProcessErrorMessages(errorData);

                        // 收集所有的error数据
                        // 将错误数据添加到全局集合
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
                foreach (var groupItem in allErrorData.ToList().Where(x => !string.IsNullOrEmpty(x.xref2)).GroupBy(x => x.xref2))
                {
                    var messagesForRecipient = groupItem.ToList();
                    // A2. 获取收件人公司
                    var firstMessage = messagesForRecipient.FirstOrDefault();
                    if (firstMessage != null && !string.IsNullOrWhiteSpace(firstMessage.zzimpn))
                    {
                        CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(firstMessage.zzimpn);
                        defaultCompany = cashHead?.company ?? "";
                    }
                    string recipient = groupItem.Key; // 收件人

                    // B. 查询收款人下所有入账失败的单据的入账明细
                    // . 获取所有不重复的rno
                    var distinctRnos = messagesForRecipient
                        .Where(x => !string.IsNullOrEmpty(x.zzimpn))
                        .Select(x => x.zzimpn)
                        .Distinct()
                        .ToList();

                    //C. 查询所有rno对应的入账明细发送邮件附件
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
                    byte[] excelBytes = OutSapMessageDomainService.CreateSapErrorDetailsExcel(
                        allCashCarryDetails, includeSapMessage: true);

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
                } catch (Exception ex){
                    await sendMailExceptionLog("", ex, defaultCompany, "", recipient, "SA-SAP回传Error数据通知会计", "");
                }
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
                            await sendMailExceptionLog(rnoItem, ex, cashHead.company, cashHead.formcode, cashHead.cuser, "updateCashHeadStatus", "SAHandleSapData");
                        }
                        if (!success)
                        {
                            await sendMailExceptionLog(rnoItem, null, cashHead.company, cashHead.formcode, cashHead.cuser, "updateCashHeadStatusfalse", "SAHandleSapData");
                        }
                        //如果传票全部成功，增加签核人-- PRD先拿掉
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

                    continue;
                }

            }
        }

        private async Task<bool> ProcessSAsuccessStatus(List<InsapErsSaPost> outsapdataList)
        {
            try
            {

                foreach (InsapErsSaPost outsapdata in outsapdataList)
                {
                    List<CashCarrydetail> cashCarrydetails = await _CashCarrydetailRepository.GetListByRnoAndItemAnddoctype(outsapdata.zzimpn, (int)outsapdata.buzei, outsapdata.xblnr, "SA");

                    if (cashCarrydetails == null || !cashCarrydetails.Any())
                        return false;

                    // 2. 更新主表carryDetail数据docno
                    foreach (var carrydetail in cashCarrydetails)
                    {
                        carrydetail.docno = outsapdata.belnr;
                    }
                    await _CashCarrydetailRepository.UpdateManyAsync(cashCarrydetails);

                    // 3. 更新cash_carryhead.post_status='Posted'和docno
                    if (await _InsapErsSaPostRepository.IsSAdetailAllSucess(outsapdata.zzimpn, outsapdata.xblnr))
                    {
                        CashCarryhead carryhed = (await _CashCarryheadRepository.GetListByRef(outsapdata.zzimpn, outsapdata.xblnr)).FirstOrDefault();

                        if (carryhed != null)
                        {
                            carryhed.DocNo = outsapdata.belnr;
                            carryhed.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Posted.ToString();
                            await _CashCarryheadRepository.UpdateAsync(carryhed);
                        }

                    }
                    //4. 更新单据cashdetail根据单号rno和reference
                    List<CashDetail> cashDetails = await _CashDetailRepository.GetCashDetailsByReference(outsapdata.zzimpn, outsapdata.xblnr);
                    foreach (var cashDetail in cashDetails)
                    {
                        cashDetail.DocNo = outsapdata.belnr;
                        await _CashDetailRepository.UpdateAsync(cashDetail);
                    }

                }
                return true; // 所有操作成功完成

            }
            catch
            {
                return false; // 任何异常情况返回false
            }
        }

        private async Task ProcessErrorMessages(List<InsapErsSaPost> errorData)
        {
            var carryDetailList = new List<CashCarrydetail>();
            var MailInsapErsSaPostList = new List<InsapErsSaPost>();

            var pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();

            foreach (var errormesg in errorData)
            {
                try
                {
                    // 1. 更新CashCarrydetail的sapmessage
                    CashCarrydetail detail = (await _CashCarrydetailRepository.GetListByRnoAndItemAnddoctype(errormesg.zzimpn, (int)errormesg.buzei, errormesg.xblnr, "SA")).FirstOrDefault();

                    if (detail != null)
                    {
                        detail.sapmessage = errormesg.zmesg;
                        await _CashCarrydetailRepository.UpdateAsync(detail);
                        carryDetailList.Add(detail);
                    }
                    //2. 更新cash_carryhead.post_status='PostedFail'和errormesage
                    if (!await _InsapErsSaPostRepository.IsSAdetailAllSucess(errormesg.zzimpn, errormesg.xblnr))
                    {
                        CashCarryhead carryhed = (await _CashCarryheadRepository.GetListByRef(errormesg.zzimpn, errormesg.xblnr)).FirstOrDefault();

                        if (carryhed != null)
                        {
                            carryhed.PostStatus = ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString();
                            await _CashCarryheadRepository.UpdateAsync(carryhed);
                        }
                    }

                    // 3.更新InsapErsSaPost状态
                    errormesg.status = "Y";
                    await _InsapErsSaPostRepository.UpdateAsync(errormesg);
                    MailInsapErsSaPostList.Add(errormesg);
                }

                catch (Exception ex)
                {
                    Console.WriteLine($"Error in carryDetailList: {ex.Message}");

                    continue;
                }
            }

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
    }
}

