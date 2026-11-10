using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Uow;
using ERS.Minio;

namespace ERS.DomainServices
{
    public class MailNotifyDomainService : IMailNotifyDomainService
    {
        private Common.EmailHelper _emailHelper;
        private IEmployeeInfoRepository _employeeInfoRepository;
        private IBDCompanyCategoryRepository _bdCompanyCategoryRepository;
        private IAppConfigRepository _appConfigRepository;
        private IAuthUserRoleRepository _authUserRoleRepository;
        private ILogger<MailNotifyDomainService> _logger;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private IMinioRepository _minioRepository;

        public MailNotifyDomainService(
            Common.EmailHelper emailHelper,
            IEmployeeInfoRepository employeeInfoRepository,
            IBDCompanyCategoryRepository bdCompanyCategoryRepository,
            IAppConfigRepository appConfigRepository,
            IAuthUserRoleRepository authUserRoleRepository,
            ILogger<MailNotifyDomainService> logger,
            IUnitOfWorkManager unitOfWorkManager,
            IMinioRepository minioRepository
        )
        {
            _emailHelper = emailHelper;
            _employeeInfoRepository = employeeInfoRepository;
            _bdCompanyCategoryRepository = bdCompanyCategoryRepository;
            _appConfigRepository = appConfigRepository;
            _authUserRoleRepository = authUserRoleRepository;
            _logger = logger;
            _unitOfWorkManager = unitOfWorkManager;
            _minioRepository = minioRepository;
        }
        public async Task NotifyNewEmpBarcodeJob(string companySap)
        {
            AppConfig appConfig = await _appConfigRepository.GetValue("NotifyNewEmpBarcode");//讀取是否要寄送給大家的設定
            List<EmployeeInfo> employees =await _employeeInfoRepository.GetLastMonthNewEmpByCompanySap(companySap);//取得通知人員

            if(appConfig == null){
                _logger.LogError("Appconfig未設定NotifyNewEmpBarcode");
                return;
            }

            if(employees == null || employees.Count == 0){
                _logger.LogError("No new employees found for companySap: {companySap}", companySap);
                return;
            }

            string mailBody = BuildNewEmployeeBarcodeMailBody();//信件內容

            if(appConfig.value == "YES"){//寄送通知給新進員工
              _logger.LogInformation("Sending email to new employee: {count}", employees.Count);
              foreach(EmployeeInfo employee in employees){
                _emailHelper.SendEmail("請至「ERS個人中心」維護電子發票載具資料", employee.email_address_a, "", mailBody);
              }
            }else{//寄送通知名冊給appconfig設定人員
              StringBuilder builder = new StringBuilder();
              builder.AppendLine("員工編號\t姓名\tSite\t到職日\tEmail");
              foreach (EmployeeInfo employee in employees){
                builder.AppendLine(
                  $"{employee.emplid}\t" +
                  $"{employee.name}\t" +
                  $"{employee.site}\t" +
                  $"{employee.hire_dt:yyyy-MM-dd}\t" +
                  $"{employee.email_address_a}"
                );
              }
              string fileContent=builder.ToString();
              byte[] fileBytes = Encoding.UTF8.GetBytes(fileContent);
              MemoryStream fileStream = new MemoryStream(fileBytes);
              _emailHelper.SendEmail("請至「ERS個人中心」維護電子發票載具資料(測試)", appConfig.value, "", mailBody, file: fileStream, fileName: "employee_list.txt");
            }            
        }

        private string BuildNewEmployeeBarcodeMailBody()
        {
          return """
            <html>
            <body>
                <p>同仁您好，</p>        
                <p>
                    提醒您至「ERS個人中心」完成電子發票載具資料維護，
                    以利未來如有開立電子發票需求時，可直接歸戶至您的載具。
                </p>        
                <p>如已完成維護，請忽略此通知。</p>        
                <p>操作說明</p>        
                <ol>
                    <li>
                        前往
                        <a href="https://ers.wistron.com/" target="_blank">
                            ERS 個人中心
                        </a>
                    </li>
                    <li>點擊個人中心，在打開的 Menu 中點擊手機條碼主檔</li>
                    <li>維護手機條碼</li>
                </ol>
            </body>
            </html>
            """;
        }

        public async Task NotifyDeptAssistantBarcodeJob()
        {
            AppConfig appConfig = await _appConfigRepository.GetValue("NotifyDeptAssistantBarcode");//讀取是否要寄送給大家的設定
            List<AuthUserRole> deptAssistants = new List<AuthUserRole>();
            using (IUnitOfWork uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true)){
              deptAssistants = await (await _authUserRoleRepository.WithDetailsAsync()).Where(role => role.rolekey == "AR_Barcode").ToListAsync();
              await uow.CompleteAsync();
            }  

            if(appConfig == null){
                _logger.LogError("Appconfig未設定NotifyDeptAssistantBarcode");
                return;
            }
            
            if(deptAssistants == null || deptAssistants.Count == 0){
                _logger.LogError("部門助理未設定或不存在");
                return;
            }

            string mailBody = BuildDeptAssistantBarcodeMailBody();

            if(appConfig.value == "YES"){//寄送通知給部門助理
              _logger.LogInformation("Sending email to department assistants: {count}", deptAssistants.Count);
              string sopPath="help/payment_sop/ALL/MobileBarcodeSOP.pdf";
              MemoryStream memoryStream = null;

              try{
                //去Minio取SOP檔案
                using (IUnitOfWork uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true)){
                  memoryStream = await _minioRepository.GetObjectAsync(sopPath, "TW");
                  await uow.CompleteAsync();
                }
              }catch(Exception ex){
                _logger.LogWarning(ex, "取得 SOP 檔案失敗");
              }

              foreach(AuthUserRole assistant in deptAssistants){
                EmployeeInfo employeeInfo = await _employeeInfoRepository.QueryByEmplid(assistant.userkey);
                if(employeeInfo == null){
                  _logger.LogWarning("Employee info not found for assistant: {userkey}", assistant.userkey);
                  continue;
                }else{
                  if(memoryStream == null)
                    _emailHelper.SendEmail("請協助至「ERS個人中心」上傳同仁電子發票載具資料", employeeInfo.email_address_a, "", mailBody);
                  else{
                    byte[] sopBytes = memoryStream.ToArray();
                    _logger.LogInformation("SOP 檔案大小：{size} bytes", sopBytes.Length);
                    MemoryStream attachmentStream =  new MemoryStream(sopBytes);
                    _logger.LogInformation("SendEmail收件者 {email}", employeeInfo.email_address_a);
                    try{ 
                      _emailHelper.SendEmail("請協助至「ERS個人中心」上傳同仁電子發票載具資料", employeeInfo.email_address_a, "", mailBody, file: attachmentStream, fileName: "批次上傳SOP.pdf");                    
                    }catch (Exception ex){
                      _logger.LogError(ex,"寄送郵件失敗，收件者 {email}",employeeInfo.email_address_a);
                    }
                  }
                }
              }
            }else{//寄送通知名冊給appconfig設定人員
              StringBuilder builder = new StringBuilder();
              builder.AppendLine("部門助理編號");
              foreach (AuthUserRole deptAssistant in deptAssistants){
                builder.AppendLine(
                  $"{deptAssistant.userkey}"
                );
              }
              string fileContent=builder.ToString();
              byte[] fileBytes = Encoding.UTF8.GetBytes(fileContent);
              MemoryStream fileStream = new MemoryStream(fileBytes);
              _emailHelper.SendEmail("請協助至「ERS個人中心」上傳同仁電子發票載具資料(測試)", appConfig.value, "", mailBody, file: fileStream, fileName: "employee_list.txt");
            }
        }

        private string BuildDeptAssistantBarcodeMailBody()
        {
          return """
            <html>
            <body>
                <p>同仁您好，</p>        
                <p>
                  為提升未來電子發票處理便利性，如您已蒐集到同仁之電子發票載具資料，請協助透過「ERS個人中心」批次上傳功能完成資料建置。
                </p>        
                <p>
                  公司並非所有情況皆會開立電子發票予員工，惟為避免日後有相關需求時需使用紙本發票，建議預先完成載具資料維護，以利後續作業。
                </p>
                <p>操作說明</p>        
                <ol>
                    <li>
                        前往
                        <a href="https://ers.wistron.com/" target="_blank">
                            ERS 個人中心
                        </a>
                    </li>
                    <li>點擊個人中心，在打開的 Menu 中點擊手機條碼主檔</li>
                    <li>維護手機條碼</li>
                </ol>
            </body>
            </html>
            """;
        }
    }
}