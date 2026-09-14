using Abp.Domain.Uow;
using ERS.Domain.DomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.MobileSign;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NUglify.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Xml;

namespace ERS.Controllers
{
  [AllowAnonymous]
  [Route("api/[controller]")]
  public class MobileSignController : BaseController
    {
    private IMobileSignService _mobileSignService;
    private IMobileSignSyncDomainService _mobileSignSyncDomainService;
    private IHttpContextAccessor _httpContextAccessor;
    private ISendMobileLogRepository _sendMobileLogRepository;
    private IApprovalFlowDomainService _approvalFlowDomainService;
    private IUberDomainService _uberDomainService;
    private IApprovalFlowRepository _approvalFlowRepository;
    private ILogger<MobileSignController> _logger;

    public MobileSignController(
      IMobileSignService mobileSignService,
      IMobileSignSyncDomainService mobileSignSyncDomainService,
      IHttpContextAccessor httpContextAccessor,
      ISendMobileLogRepository sendMobileLogRepository,
      IApprovalFlowDomainService approvalFlowDomainService,
      IUberDomainService uberDomainService,
      IApprovalFlowRepository approvalFlowRepository,
      ILogger<MobileSignController> logger)
    {
      _mobileSignSyncDomainService = mobileSignSyncDomainService;
      _mobileSignService = mobileSignService;
      _httpContextAccessor = httpContextAccessor;
      _sendMobileLogRepository = sendMobileLogRepository;
      _approvalFlowDomainService = approvalFlowDomainService;
      _uberDomainService = uberDomainService;
      _approvalFlowRepository = approvalFlowRepository;
      _logger = logger;
    }

    /// <summary>
    /// MCP 手機簽核回傳XML解析
    /// </summary>
    [HttpPost("callback")]
    [UnitOfWork]
    public async Task<MobileOutput> CallbackAsync()
    {
      // 回傳成功失敗狀態
      MobileOutput mobileOutput = new MobileOutput();
      try
      {
        // 在这里获取请求正文的值
        string requestBody = "";
        HttpContext context = _httpContextAccessor.HttpContext;
        if (context != null)
        {
          using (StreamReader reader = new StreamReader(context.Request.Body))
          {
            requestBody = await reader.ReadToEndAsync();
          }
        }
        // 创建一个XmlDocument对象并加载XML字符串
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.LoadXml(requestBody);
        // 使用XPath选择器选择具体的字段
        XmlNode formIdNode = xmlDoc.SelectSingleNode("//FORMDATA/FORMID");
        string rno = formIdNode?.InnerText;
        XmlNode formCodeNode = xmlDoc.SelectSingleNode("//FORMDATA/FORMTYPE");
        string formCode = formCodeNode?.InnerText;
        XmlNode fromsitenode = xmlDoc.SelectSingleNode("//FORMDATA/FROMSITE");
        string fromsite = fromsitenode?.InnerText;
        XmlNode userIdNode = xmlDoc.SelectSingleNode("//FORMDATA/USERID");
        string userid = userIdNode?.InnerText;
        XmlNode signresultNode = xmlDoc.SelectSingleNode("//FORMDATA/CHKRESULT");
        string signresult = signresultNode?.InnerText;
        XmlNode messageIdNode = xmlDoc.SelectSingleNode("//FORMDATA/MESSAGEID");
        string messageId = messageIdNode?.InnerText;
        XmlNode signRemarkNode = xmlDoc.SelectSingleNode("//FORMDATA/APPRSUMMARY");
        string signRemark = signRemarkNode?.InnerText;
        // 以此类推，从XML文档中选择和提取其他的字段
        _logger.LogDebug("手机签核回调参数抽取 {Rno}, {SignResult}, {SignRemark}, {MessageId}, {UserId}", rno, signresult,
          signRemark, messageId, userid);

        // CASH_UBER：解析可編欄位
        if (string.Equals(formCode, "CASH_UBER", StringComparison.OrdinalIgnoreCase))
        {
          try
          {

            // key → 值；表單未必有全部 key，缺漏只 warn、不擋簽核、不落庫
            //Dictionary<string, string> uberFields = UberMobileEditableFieldsParser.TryParse(xmlDoc, out List<string> missingUberKeys);
            //uberFields.TryGetValue(UberMobileEditableFieldsParser.KeyProjectCode, out string projectCode);
            //uberFields.TryGetValue(UberMobileEditableFieldsParser.KeyApplicationReason, out string applicationReason);
            //uberFields.TryGetValue(UberMobileEditableFieldsParser.KeyPassengers , out string passengers);
            //uberFields.TryGetValue(UberMobileEditableFieldsParser.KeyRemarks, out string remarks);
            //uberFields.TryGetValue(UberMobileEditableFieldsParser.KeyBusline, out string buslineId);

            string projectCode = UberMobileEditableFieldsParser.GetRadioResult(xmlDoc, UberMobileEditableFieldsParser.KeyProjectCode);
            string applicationReason = UberMobileEditableFieldsParser.GetRadioResult(xmlDoc, UberMobileEditableFieldsParser.KeyApplicationReason);
            string passengers = UberMobileEditableFieldsParser.GetRadioResult(xmlDoc, UberMobileEditableFieldsParser.KeyPassengers);
            string remarks = UberMobileEditableFieldsParser.GetRadioResult(xmlDoc, UberMobileEditableFieldsParser.KeyRemarks);
            string buslineId = UberMobileEditableFieldsParser.GetRadioResult(xmlDoc, UberMobileEditableFieldsParser.KeyBusline);

            // 不是 申請人簽核或補件步驟，導致無法落庫
            bool canSubmit = await _approvalFlowRepository.CheckCanEdit(rno,
                new List<string> { ERSConsts.FormStatus.PendingApproval.ToValue()},
                new List<string> { ERSConsts.FinanceSignType.UberApplyer.ToValue(), ERSConsts.FinanceSignType.ApplicantSupplement.ToValue() });

            if (canSubmit)
            {
                CashUberHeadDto cashUberHeadDto = new CashUberHeadDto
                {
                    Rno = rno,
                    buslineid = buslineId,
                    applicationReason = applicationReason,
                    passengers = decimal.TryParse(passengers, out decimal passengerCount)
                        ? passengerCount
                        : null,
                    ProjectCode = projectCode,
                    remarks = remarks,
                    company = fromsite,
                };

                // 送單新增必填項檢測如果有誤簽核失敗
                var result = await _uberDomainService.Submit(cashUberHeadDto, userid, true);
                if (result.status != 1)
                {
                    _logger.LogWarning(result.message,
                        "CASH_UBER MCP editable fields parse failed (non-blocking). Rno={Rno}", rno);

                    mobileOutput.rtnCode = 0;
                    mobileOutput.rtnMsg = result.message;
                    return mobileOutput;
                }
            }
          }
          catch (Exception parseEx)
          {
            _logger.LogWarning(parseEx,
              "CASH_UBER MCP editable fields parse failed (non-blocking). Rno={Rno}", rno);
          }
        }

        SignDto signDto = new()
        {
          company = fromsite,
          rno = rno,
          formCode = formCode,
          remark = signRemark
        };
        // 取對應LogId
        SendMobileLog sendMobileLog = await _sendMobileLogRepository.GetDataByMessageId(messageId);
        // 如沒有訊息當作例外拋出(附上XML內容)
        if (sendMobileLog == null)
        {
          throw new Exception("手机签核無拋送紀錄: " + xmlDoc.OuterXml);
        }
        // 可能有一個流程可以多人簽核，要再用 flowId 再取一次 Log
        IList<SendMobileLog> sendMobileLogs = await _sendMobileLogRepository.GetDataByFlowId(sendMobileLog.flow_id);
        ProcessFlowDto request = new ProcessFlowDto
        {
          rno = rno,
          approverEmplid = userid,
          comment = signRemark,
          token = this.token,
        };
        //取回傳狀態訊息
        switch (signresult)
        {
          // 已批准
          case "Approve":
            foreach (var MobileLog in sendMobileLogs)
            {
              MobileLog.signstatus = ERSConsts.FormStatus.Approved.ToValue();
              // 走同意簽核流程
              await _approvalFlowDomainService.Approve(request);
            }
            break;
          // 已拒绝
          case "Reject":
            foreach (var MobileLog in sendMobileLogs)
            {
              MobileLog.signstatus = ERSConsts.FormStatus.Rejected.ToValue();
              // 走拒絕簽核流程
              await _approvalFlowDomainService.Reject(request);
            }
            break;
          default:
            break;
        }

        // 更改狀態為 M 默認已抽單
        sendMobileLogs.ForEach(sendMobileLog => { sendMobileLog.recallstatus = "M"; });
        // 新狀態押回Log
        await _sendMobileLogRepository.UpdateManyAsync(sendMobileLogs);

        mobileOutput.rtnCode = 1;
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "callback Error");
        mobileOutput.rtnCode = 0;
        mobileOutput.rtnMsg = "ex.Source: " + ex.Source + "ex.Message: " + ex.Message;
      }

      return mobileOutput;
    }

    /// <summary>
    /// 送出一單到手機(要是簽核中的)
    /// </summary>
    [HttpPost("MCPTest")]
    public Task<string> MCPTTest([FromBody] string rno)
    {
      return _mobileSignSyncDomainService.MCPTest(rno);
    }

    [HttpPost("test")]
    public Task<string> Test([FromBody] string rno)
    {
      return _mobileSignService.test(rno);
    }

    [HttpPost("recalllForm")]
    public async Task<Result<string>> RecalllForm([FromBody] string rno)
    {
      return await _mobileSignService.recalllForm(rno);
    }

    [HttpPost("sendMobileSign")]
    public async Task<Result<string>> SendMobileSignXMLData(string rno)
    {
      return await _mobileSignSyncDomainService.SendMobileSignXMLData(rno);
    }

    [HttpPost("recalllFormAll")]
    public async Task<Result<string>> RecalllFormAll()
    {
      return await _mobileSignService.recalllFormAll();
    }

    /// <summary>
    /// 批量抽單：依逗號分隔的單號(rno)將各單號下所有未抽回的 MCP 拋送單據抽回
    /// </summary>
    /// <param name="rnos">單號，多筆以逗號分隔，例如 "C25120803134,P202510310016"</param>
    [HttpPost("recalllFormAllByRnos")]
    [UnitOfWork(isTransactional: false)]
    public async Task<Result<string>> RecalllFormAllByRnos([FromBody] string rnos)
    {
      Result<string> result = new Result<string>();
      if (string.IsNullOrWhiteSpace(rnos))
      {
        result.status = -1;
        result.message = "請傳入單號(rnos)，多筆以逗號分隔";
        return result;
      }
      var rnoList = rnos.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
          .Select(r => r.Trim())
          .Where(r => !string.IsNullOrEmpty(r))
          .Distinct()
          .ToList();
      if (rnoList.Count == 0)
      {
        result.status = -1;
        result.message = "請傳入有效單號(rnos)，多筆以逗號分隔";
        return result;
      }
      var allLogs = new List<SendMobileLog>();
      foreach (var rno in rnoList)
      {
        IList<SendMobileLog> logs = await _sendMobileLogRepository.GetDataByRecallStatusAndRno("N", rno);
        if (logs != null && logs.Count > 0)
          allLogs.AddRange(logs);
      }
      if (allLogs.Count == 0)
      {
        result.message = "無需抽單的紀錄(指定單號下無未抽回之 MCP 拋送紀錄)";
        return result;
      }
      return await _mobileSignSyncDomainService.RecalllFormAll(allLogs);
    }

    [HttpPost("testMail")]
    public void testMail(int no)
    {
      _mobileSignService.testMail(no);
    }

    [HttpPost("recalllByMessageId")]
    public async Task<Result<string>> RecalllByMessageId()
    {
      return await _mobileSignService.recalllByMessageId();
    }

    /// <summary>
    /// Minio 連線測試：查詢 PendingApproval 單據並逐筆嘗試 Minio 連線，不需透過 Job 即可獨立呼叫 API 測試。
    /// </summary>
    /// <returns>測試結果摘要（筆數、成功/失敗/略過、錯誤明細）</returns>
    [HttpPost("minioConnectionTest")]
    [UnitOfWork(isTransactional: false)]
    public async Task<MinioConnectionTestResultDto> MinioConnectionTest()
    {
      return await _mobileSignSyncDomainService.MinioConnectionTestJob();
    }
  }
}
