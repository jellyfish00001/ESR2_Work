namespace ERS.DomainServices;

using Abp.Application.Services;
using EnumsNET;
using ERS.Entities;
using ERS.Entities.Bank;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using global::Minio.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Uow;

public class ArPaymentCheckStatusSyncDomainService : CommonDomainService, IArPaymentCheckStatusSyncDomainService
{
    private IArPaymentHeadRepository _arPaymentHeadRepository;
    private IArPaymentDetailRepository _arPaymentDetailRepository;
    private IBDCompanyCategoryRepository _bDCompanyCategoryRepository;
    private IARBankFubonRepository _aRBankFubonRepository;
    private readonly Common.EmailHelper _EmailHelper;
    private IAuthUserRoleRepository _authUserRoleRepository;
    private IEmployeeInfoRepository _employeeInfoRepository;
    private IArPaymentApprovalDomainService _arPaymentApprovalDomainService;
    private IErrorLogRepository _errorLogRepository;
    private readonly IAppConfigRepository _appConfigRepository;
    private readonly IArMailDomainService _arMailDomainService;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    public ArPaymentCheckStatusSyncDomainService(IArPaymentHeadRepository arPaymentHeadRepository, 
        IArPaymentDetailRepository arPaymentDetailRepository,
        IBDCompanyCategoryRepository bDCompanyCategoryRepository,
        IARBankFubonRepository aRBankFubonRepository,
        Common.EmailHelper emailHelper,
        IAuthUserRoleRepository authUserRoleRepository,
        IEmployeeInfoRepository employeeInfoRepository,
        IArPaymentApprovalDomainService arPaymentApprovalDomainService,
        IErrorLogRepository errorLogRepository,
        IAppConfigRepository appConfigRepository,
        IArMailDomainService arMailDomainService,
        IUnitOfWorkManager unitOfWorkManager)
    {
        _errorLogRepository = errorLogRepository;
        _arPaymentHeadRepository = arPaymentHeadRepository;
        _arPaymentDetailRepository = arPaymentDetailRepository;
        _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
        _aRBankFubonRepository = aRBankFubonRepository;
        _EmailHelper = emailHelper;
        _authUserRoleRepository = authUserRoleRepository;
        _employeeInfoRepository = employeeInfoRepository;
        _arPaymentApprovalDomainService = arPaymentApprovalDomainService;
        _appConfigRepository = appConfigRepository;
        _arMailDomainService = arMailDomainService;
        _unitOfWorkManager = unitOfWorkManager;
    }

    public async Task UpdateCheckStatus()
    {
        // Keep repository queryables alive across the job's domain service calls.
        using (IUnitOfWork uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
        {
            // 明細依富邦實繳 vs 應繳寫 Even／Overpaid／Shortfall；表頭彙總 Paid／IncorrectAmount
            // Unpaid＝首次收款產 Stage2；IncorrectAmount／Paid＋pending＝補繳入帳後重算，狀態有變才 GenerateStage2
            Console.WriteLine("[" + DateTime.Now + "]" + "UpdateCheckStatus start");
            var twCompanies = (await _bDCompanyCategoryRepository.getCompaniesByArea("TW"));
            string pendingApproval = ERS.ERSConsts.FormStatus.PendingApproval.ToValue();
            List<string> statusLs = new List<string> { "Unpaid", "IncorrectAmount", "Paid" };
            List<ArPaymentHead> candidates =
                await _arPaymentHeadRepository.GetByCompaniesAndStatusAsyncList(twCompanies, statusLs);
            List<ArPaymentHead> arPHead = candidates
                .Where(h =>
                    string.Equals(h.check_status, "Unpaid", StringComparison.OrdinalIgnoreCase)
                    || (string.Equals(h.status, pendingApproval, StringComparison.OrdinalIgnoreCase)
                        && (string.Equals(h.check_status, "IncorrectAmount", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(h.check_status, "Paid", StringComparison.OrdinalIgnoreCase))))
                .GroupBy(h => h.rno, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();
            var rnos = arPHead.Select(x => x.rno).ToList();
            var details = (await _arPaymentDetailRepository.GetByRnosAsync(rnos));
            foreach (var head in arPHead)
            {
                var mappingDetails = details.Where(x => x.rno.Equals(head.rno)).ToList();
                if (mappingDetails.Count == 0)
                {
                    continue;
                }
                bool anyFoundInFubon = false;
                bool statusChange = false;
                string previousCheckStatus = head.check_status;
                List<ArBankFubon> updataFubon = new List<ArBankFubon>();
                foreach (var detail in mappingDetails)
                {
                    if (!string.IsNullOrEmpty(detail.bank_account))
                    {
                        var bankAccounts = detail.bank_account.Split(';');
                        decimal totalAmt = 0;

                        List<ArBankFubon> arBankFubons = null;
                        bool detailFoundInFubon = false;
                        foreach (var account in bankAccounts)
                        {
                            var mappingBankInfo = (await _aRBankFubonRepository.GetByBankAccount(account));
                            if (!mappingBankInfo.IsNullOrEmpty())
                            {
                                arBankFubons = mappingBankInfo;
                                detailFoundInFubon = true;
                                totalAmt += mappingBankInfo.Sum(x => x.amount);
                            }
                        }
                        if (detailFoundInFubon)
                        {
                            anyFoundInFubon = true;
                            decimal expected = detail.amount ?? 0m;
                            //明细状态有发生变化的，后面才需要产生二次签核流程--TODO
                            var newStatus = ArPaymentCheckStatusHelper.ResolveDetailStatus(expected, totalAmt);
                            if (!detail.check_status.Equals(newStatus))
                            {
                                statusChange = true;
                            }
                            detail.check_status = newStatus;
                            foreach (var arBankFubon in arBankFubons)
                            {
                                arBankFubon.ar_payment_detail = detail.Id;
                            }
                            
                            updataFubon.AddRange(arBankFubons);
                        }
                    }

                }


                //head.check_status = ArPaymentCheckStatusHelper.AggregateHeadStatus(
                //    mappingDetails.Select(x => x.check_status));

                var status = mappingDetails.Select(x => x.check_status).Distinct().ToList();
                if (status.Contains(ERSConsts.ArPaymentDetailCheckStatus.Shortfall.ToValue()) || status.Contains(ERSConsts.ArPaymentDetailCheckStatus.Overpaid.ToValue()))
                {
                    head.check_status = "IncorrectAmount";
                }
                // all Even
                if (status.Count == 1)
                {
                    if (ERSConsts.ArPaymentDetailCheckStatus.Even.ToValue().Equals(status[0]))
                    {
                        head.check_status = "Paid";
                    }
                }
                //在fubon找到資料，才會更新detail、head的狀態，才要去產生簽核流程
                if (anyFoundInFubon)
                {
                    Console.WriteLine("[" + DateTime.Now + "]" + "更新表單狀態:" + head.rno + head.check_status);
                    await _aRBankFubonRepository.UpdateManyAsync(updataFubon, autoSave: true);
                    await _arPaymentDetailRepository.UpdateManyAsync(mappingDetails, autoSave: true);
                    await _arPaymentHeadRepository.UpdateAsync(head, autoSave: true);
                    //產生第二階段簽核流程
                    Console.WriteLine("[" + DateTime.Now + "]" + "產生第二階段簽核流程:" + head.rno);
                    if (statusChange)
                    {
                        var stage2Result = await _arPaymentApprovalDomainService.GenerateStage2(head.rno, head.cuser);
                        if (stage2Result.status != 1)
                        {
                            await WriteStage2ErrorLog(head.rno, head.cuser, stage2Result.message);
                        }
                    }

                    bool becamePaid = string.Equals(head.check_status, "Paid", StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(previousCheckStatus, "Paid", StringComparison.OrdinalIgnoreCase);
                    if (becamePaid)
                    {
                        await SendPaidMail(head);
                    }
                }

            }
            await uow.CompleteAsync();
        }
        Console.WriteLine("[" + DateTime.Now + "]" + "UpdateCheckStatus end");
    }

    /// <summary>
    /// 繳款完成通知申請人；寄信失敗不影響狀態同步
    /// </summary>
    private async Task SendPaidMail(ArPaymentHead head)
    {
        try
        {
            MailParam mailParam = new MailParam
            {
                company = head.company,
                rno = head.rno,
                formcode = head.formcode,
                cuser = head.cuser
            };
            await _arMailDomainService.PaymentEmail(mailParam);
        }
        catch (Exception ex)
        {
            Console.WriteLine("繳款完成通知寄送失敗:" + head.rno + " " + ex.Message);
        }
    }

    /// <summary>
    /// Job 無畫面可提示，第二階段產生失敗寫入 error_log
    /// </summary>
    private async Task WriteStage2ErrorLog(string rno, string userId, string message)
    {
        Console.WriteLine("產生第二階段簽核流程失敗:" + rno + " " + message);
        try
        {
            ErrorLog errorLog = new ErrorLog
            {
                cuser = userId,
                cdate = DateTime.Now,
                Name = "ArPaymentCheckStatusSync",
                ApiPath = "ArPaymentCheckStatusSync/UpdateCheckStatus/GenerateStage2",
                ErrorMsg = $"rno={rno}: {message}",
                RequestContent = rno,
            };
            await _errorLogRepository.InsertAsync(errorLog, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine("寫入 error_log 失敗:" + rno + " " + ex.Message);
        }
    }

    public async Task CheckPaymentStatus()
    {
        Console.WriteLine("[" + DateTime.Now + "]" + "CheckPaymentStatus start");
        var roleARFinance = ERSConsts.UserRole.AR_Finance;
        var todayBegin = DateTime.Today;
        var todayEnd = DateTime.Today.AddDays(1).AddSeconds(-1);
        var twCompanies = (await _bDCompanyCategoryRepository.getCompaniesByArea("TW"));
        List<string> statusLs = new List<string> { "Unpaid" };
        var arPHeads = (await _arPaymentHeadRepository.GetByCompaniesAndStatusAsyncList(twCompanies, statusLs)).Where(x => x.cdate <= todayEnd).ToList();//WithDetailsAsync()).Where(x => twCompanies.Contains(x.company) && x.check_status.Equals("Unpaid") && x.cdate >= todayBegin && x.cdate <= todayEnd).ToList();


        var companies = arPHeads.Select(x => x.company).ToList().Distinct();
        
        //send mail
        var tableRows = new StringBuilder();
        foreach (var company in companies)
        {
            Console.WriteLine("execute company:" + company);
            string replaceMail = await QueryReplaceMail(company);
            var authUser = (await _authUserRoleRepository.GetByCompanyAndRole(company, roleARFinance.ToString()));//WithDetailsAsync()).Where(x => x.company.Equals(company) && x.rolekey.Equals(roleARFinance)).ToList();
            var authUserAccount = authUser.Select(x => x.userkey).ToList();
            var authUserInfo = (await _employeeInfoRepository.QueryByEmplidLs(authUserAccount));//WithDetailsAsync()).Where(x => authUserAccount.Contains(x.emplid)).ToList();
            var authUserMailAddress = authUserInfo.Select(x => x.email_address_a).ToList();
            if (authUserMailAddress.IsNullOrEmpty())
            {
                continue;
            }
            var rnos = arPHeads.Where(x => x.company.Equals(company)).Select(x => x.rno).ToList();
            var details = (await _arPaymentDetailRepository.GetByRnosAsync(rnos));
            Console.WriteLine("Append mail info");
            string applicantId = "";
            string applicantName = "";
            foreach (var detail in details)
            {
                var arPHead = arPHeads.Where(x => x.rno.Equals(detail.rno)).FirstOrDefault();
                if (arPHead != null) {
                    applicantId = arPHead.cuser;
                    applicantName = arPHead.applicant_name;
                }
                decimal totalAmt = 0;
                if (!string.IsNullOrEmpty(detail.bank_account))
                {
                    var bankAccounts = detail.bank_account.Split(';');
                    foreach (var account in bankAccounts)
                    {
                        var mappingBankInfo = (await _aRBankFubonRepository.GetByBankAccount(account));
                        if (!mappingBankInfo.IsNullOrEmpty())
                        {
                            totalAmt += mappingBankInfo.Sum(x => x.amount);
                        }
                    }
                }

                    tableRows.Append($@"
                <tr>
                    <td style=""border:1px solid #000;padding:5px 8px;"">{System.Net.WebUtility.HtmlEncode(detail.cdate?.ToString("yyyy-MM-dd"))}</td>
                    <td style=""border:1px solid #000;padding:5px 8px;"">{System.Net.WebUtility.HtmlEncode(detail.rno)}</td>
                    <td style=""border:1px solid #000;padding:5px 8px;"">{System.Net.WebUtility.HtmlEncode(detail.line_no)}</td>
                    <td style=""border:1px solid #000;padding:5px 8px;"">{System.Net.WebUtility.HtmlEncode(applicantId + " " +  applicantName) }</td>
                    <td style=""border:1px solid #000;padding:5px 8px;text-align:right;"">{detail.amount:N0}</td>
                    <td style=""border:1px solid #000;padding:5px 8px;text-align:right;"">{totalAmt:N0}</td>
                    <td style=""border:1px solid #000;padding:5px 8px;"">{System.Net.WebUtility.HtmlEncode(detail.check_status)}</td>
                </tr>");
            }
            var body = $@"
            <html>
            <body>
            <p>Dear Admin<br><br>系統發現截至今日繳款異常項目如下，請確認!</p>
            <table style=""border-collapse:collapse;font-family:Arial,sans-serif;"">
                <thead>
                    <tr>
                        <th style=""border:1px solid #000;padding:5px 8px;"">申請日期</th>
                        <th style=""border:1px solid #000;padding:5px 8px;"">繳款單號</th>
                        <th style=""border:1px solid #000;padding:5px 8px;"">項目序號</th>
                        <th style=""border:1px solid #000;padding:5px 8px;"">申請人</th>
                        <th style=""border:1px solid #000;padding:5px 8px;"">應繳金額</th>
                        <th style=""border:1px solid #000;padding:5px 8px;"">實繳金額</th>
                        <th style=""border:1px solid #000;padding:5px 8px;"">繳款狀態</th>
                    </tr>
                </thead>
                <tbody>{tableRows}</tbody>
            </table>
            </body>
            </html>";
            var recipient = string.Join(";", authUserMailAddress);
            Console.WriteLine("[" + DateTime.Now + "]" + company + "開始寄信：" + replaceMail ?? recipient);
            _EmailHelper.SendEmail("繳款狀態通知", replaceMail ?? recipient, "", body);
            Console.WriteLine("[" + DateTime.Now + "]" + company + "寄信結束");
        }
        Console.WriteLine("[" + DateTime.Now + "]" + "CheckPaymentStatus end");
    }

    private async Task<string> QueryReplaceMail(string company)
    {
        IList<string> mails = await _appConfigRepository.GetReplaceMailBySite(company);
        if (mails != null && mails.Count > 0)
        {
            return string.Join(";", mails);
        }

        return null;
    }
}
