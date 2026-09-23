using ERS.Context;
using ERS.DTO;
using ERS.DTO.AppConfig;
using ERS.DTO.Payment;
using ERS.IDomainServices;
using ERS.Localization;
using ERS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
namespace ERS.Controllers;
/* Inherit your controllers from this class.
 */
#if DEBUG
[AllowAnonymous]
#endif
public class DemoController : BaseController
{
    private IDemoService _IDemoService;
    private IPaymentService _PaymentService;
    private IAppConfigService _AppConfigService;
    private IMailDomainService _MailDomainService;
    public DemoController(
        IDemoService DemoService,
        IAppConfigService AppConfigService,
        IPaymentService PaymentService,
        IMailDomainService mailDomainService)
    {
        _IDemoService = DemoService;
        LocalizationResource = typeof(ERSResource);
        _AppConfigService = AppConfigService;
        _PaymentService = PaymentService;
        _MailDomainService = mailDomainService;
    }
    [HttpGet("test2")]
    public async Task test2(string rno)
    {
        var ererer = TimeZone.CurrentTimeZone.GetUtcOffset(DateTime.Now).Hours;
        var erer = RequestContext.Current.userid;
        var wer = DateTime.Now;
    }

    /// <summary>
    /// 【測試用】呼叫 SendMailToUserForPayment，參數取自 cash_payment_detail（payeeid / sysno / rno）
    /// </summary>
    [HttpPost("testSendPaymentEmail")]
    public async Task<Result<string>> TestSendPaymentEmail(
        [FromQuery] string emplid,
        [FromQuery] string sysno,
        [FromQuery] string rno)
    {
        Result<string> result = new Result<string> { status = 2 };
        if (string.IsNullOrWhiteSpace(emplid) || string.IsNullOrWhiteSpace(sysno))
        {
            result.message = "emplid、sysno 為必填；rno 可選";
            return result;
        }
        try
        {
            await _MailDomainService.SendMailToUserForPayment(emplid, sysno, rno);
            result.status = 1;
            result.message = "SendMailToUserForPayment 已執行（請查 mail_log 或收件匣；email 無效時可能靜默 return）";
        }
        catch (Exception ex)
        {
            result.message = ex.Message;
        }
        return result;
    }
}
