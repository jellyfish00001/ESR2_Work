namespace ERS.DomainServices;

using Abp.Application.Services;
using EnumsNET;
using ERS.IDomainServices;
using ERS.IRepositories;
using global::Minio.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

    public ArPaymentCheckStatusSyncDomainService(IArPaymentHeadRepository arPaymentHeadRepository, 
        IArPaymentDetailRepository arPaymentDetailRepository,
        IBDCompanyCategoryRepository bDCompanyCategoryRepository,
        IARBankFubonRepository aRBankFubonRepository,
        Common.EmailHelper emailHelper,
        IAuthUserRoleRepository authUserRoleRepository,
        IEmployeeInfoRepository employeeInfoRepository,
        IArPaymentApprovalDomainService arPaymentApprovalDomainService)
    {
        _arPaymentHeadRepository = arPaymentHeadRepository;
        _arPaymentDetailRepository = arPaymentDetailRepository;
        _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
        _aRBankFubonRepository = aRBankFubonRepository;
        _EmailHelper = emailHelper;
        _authUserRoleRepository = authUserRoleRepository;
        _employeeInfoRepository = employeeInfoRepository;
        _arPaymentApprovalDomainService = arPaymentApprovalDomainService;
    }

    public async Task UpdateCheckStatus()
    {
        //所有 ar_payment_head. check_status 為Unpaid且company為TW公司別中所有ar_payment_detail
        //用ar_payment_detail.bank_account 先用; 處理成多個帳號陣列，去ar_bank_fubon抓取對應的bank_account，
        //將結果相加去比對ar_payment_detail.Amount，如果相同就在ar_payment_detail.check_status 放Paid，不同放IncorrectAmount
        //多筆ar_payment_detail檢查完畢後若有變動，更新ar_payment_head.check_status，只要有一筆IncorrectAmount就放IncorrectAmount，
        //如果都是Paid才能放Paid。 
        Console.WriteLine("UpdateCheckStatus start");
        var twCompanies = (await _bDCompanyCategoryRepository.getCompaniesByArea("TW"));
        var arPHead = (await _arPaymentHeadRepository.GetByCompaniesAndStatusAsyncList(twCompanies, "Unpaid"));//WithDetailsAsync()).Where(x => twCompanies.Contains(x.company) && x.check_status.Equals("Unpaid")).ToList();
        var rnos = arPHead.Select(x => x.rno).ToList();
        var details = (await _arPaymentDetailRepository.GetByRnosAsync(rnos));
        foreach(var head in arPHead)
        {
            var allPass = true;
            var mappingDetails = details.Where(x => x.rno.Equals(head.rno)).ToList();
            if (mappingDetails.Count == 0)
            {
                continue;
            }
            foreach(var  detail in mappingDetails)
            {
                if (!string.IsNullOrEmpty(detail.bank_account))
                {
                    var mappingBankInfo = (await _aRBankFubonRepository.GetByBankAccount(detail.bank_account));
                    if (mappingBankInfo != null)
                    {
                        if (!mappingBankInfo.amount.Equals(detail.amount))
                        {
                            allPass = false;
                        }
                    }
                }
                else
                {
                    allPass = false;
                    break;
                }
            }
            if (allPass)
            {
                head.check_status = "Paid";
            } else
            {
                head.check_status = "IncorrectAmount";
            }
            Console.WriteLine("更新表單狀態:" + head.rno + head.check_status);
            await _arPaymentHeadRepository.UpdateAsync(head);
            //產生第二階段簽核流程
            Console.WriteLine("產生第二階段簽核流程:" + head.rno);
            await _arPaymentApprovalDomainService.GenerateStage2(head.rno, head.cuser);
  
            


        }
        Console.WriteLine("UpdateCheckStatus end");
    }

    public async Task CheckPaymentStatus()
    {
        Console.WriteLine("CheckPaymentStatus start");
        var roleARFinance = ERSConsts.UserRole.AR_Finance;
        var todayBegin = DateTime.Today;
        var todayEnd = DateTime.Today.AddDays(1).AddSeconds(-1);
        var twCompanies = (await _bDCompanyCategoryRepository.getCompaniesByArea("TW"));
        var arPHead = (await _arPaymentHeadRepository.GetByCompaniesAndStatusAsyncList(twCompanies, "Unpaid")).Where(x => x.cdate >= todayBegin && x.cdate <= todayEnd).ToList();//WithDetailsAsync()).Where(x => twCompanies.Contains(x.company) && x.check_status.Equals("Unpaid") && x.cdate >= todayBegin && x.cdate <= todayEnd).ToList();


        var companies = arPHead.Select(x => x.company).ToList().Distinct();
        
        //send mail
        var tableRows = new StringBuilder();
        foreach (var company in companies)
        {
            Console.WriteLine("execute company:" + company);
            var authUser = (await _authUserRoleRepository.GetByCompanyAndRole(company, roleARFinance.ToString()));//WithDetailsAsync()).Where(x => x.company.Equals(company) && x.rolekey.Equals(roleARFinance)).ToList();
            var authUserAccount = authUser.Select(x => x.userkey).ToList();
            var authUserInfo = (await _employeeInfoRepository.QueryByEmplidLs(authUserAccount));//WithDetailsAsync()).Where(x => authUserAccount.Contains(x.emplid)).ToList();
            var authUserMailAddress = authUserInfo.Select(x => x.email_address_a).ToList();
            if (authUserMailAddress.IsNullOrEmpty())
            {
                continue;
            }
            var rnos = arPHead.Where(x => x.company.Equals(company)).Select(x => x.rno).ToList();
            var details = (await _arPaymentDetailRepository.GetByRnosAsync(rnos));
            Console.WriteLine("Append mail info");
            foreach (var detail in details)
            {
                tableRows.Append($@"
                <tr>
                    <td style=""border:1px solid #000;padding:5px 8px;"">{System.Net.WebUtility.HtmlEncode(detail.rno)}</td>
                    <td style=""border:1px solid #000;padding:5px 8px;"">{System.Net.WebUtility.HtmlEncode(arPHead.Where(x => x.rno.Equals(detail.rno)).FirstOrDefault()?.applicant_name)}</td>
                    <td style=""border:1px solid #000;padding:5px 8px;text-align:right;"">{detail.amount:N0}</td>
                    <td style=""border:1px solid #000;padding:5px 8px;"">{System.Net.WebUtility.HtmlEncode(detail.check_status)}</td>
                </tr>");
            }
            var body = $@"
            <html>
            <body>
            <p>Dear Admin<br><br>系統發現今日繳款異常項目如下，請確認!</p>
            <table style=""border-collapse:collapse;font-family:Arial,sans-serif;"">
                <thead>
                    <tr>
                        <th style=""border:1px solid #000;padding:5px 8px;"">繳款單號</th>
                        <th style=""border:1px solid #000;padding:5px 8px;"">申請人</th>
                        <th style=""border:1px solid #000;padding:5px 8px;"">繳款總金額</th>
                        <th style=""border:1px solid #000;padding:5px 8px;"">繳款狀態</th>
                    </tr>
                </thead>
                <tbody>{tableRows}</tbody>
            </table>
            </body>
            </html>";
            var recipient = string.Join(";", authUserMailAddress);
            _EmailHelper.SendEmail("繳款狀態通知", recipient, "", body);
        }
        Console.WriteLine("CheckPaymentStatus end");
    }
}
