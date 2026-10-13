using ERS.IDomainServices;
using ERS.Job.Util;
using ERS.UberToERS;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class Uber_UploadEmployeesJob : IJobBase
    {
        private IConfiguration _configuration;
        private IUberToERSRepository _uberToERSRepository;
        private IERSUtilityDomainService _IERSUtilityDomainService;
        public Uber_UploadEmployeesJob(
            IConfiguration Configuration,
            IUberToERSRepository uberToERSRepository,
            IERSUtilityDomainService IERSUtilityDomainService)
        {
            _configuration = Configuration;
            _uberToERSRepository = uberToERSRepository;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }
        public async Task Run()
        {
            try
            {
                // Perform the job logic here
                Console.WriteLine("Running Uber_UploadEmployeesJob...");
                //取得所有員工資料
                IList<ERS.UberToERS.Model.uber_employees> emps = _uberToERSRepository.GetAllEmployees();
                IList<ERS.UberToERS.Model.uber_group> uberGroup = _uberToERSRepository.GetUberGroup();
                if (uberGroup == null)
                {
                    await _IERSUtilityDomainService.SendMessageToTeams("Uber離職員工資料上傳失敗", "No user accounts found in uber_group.", isError: true);
                    throw new InvalidOperationException("No user accounts found in uber_group.");
                }
                string reMoveCsv = _uberToERSRepository.GetEmployeesToCsv(emps, true);

                if (string.IsNullOrEmpty(reMoveCsv))
                {
                    Console.WriteLine("No data to upload for Uber employees.");
                }
                else
                {
                    foreach (ERS.UberToERS.Model.uber_group userAccount in uberGroup)
                    {
                        // 初始化 SFTP 工具
                        SFTPUtil sftpUtil = new SFTPUtil(_configuration, userAccount.sftp);
                        //上傳此次新增的在職員工
                        /*if (!string.IsNullOrEmpty(addCsv))
                        {
                            sftpUtil.UberUpload(SFTPUtil.UberFolder.toUber_EmployeesAdd, addCsv);
                            int addCsvlineCount = addCsv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
                            Console.WriteLine("upload Uber employees add Count: " + addCsvlineCount.ToString());
                        }*/

                        //上傳此次移除的離職員工
                        if (!string.IsNullOrEmpty(reMoveCsv))
                        {
                            sftpUtil.UberUpload(SFTPUtil.UberFolder.toUber_EmployeesRemove, reMoveCsv);
                            int reMoveCsvlineCount = reMoveCsv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
                            Console.WriteLine("upload Uber employees remove Count: " + reMoveCsvlineCount.ToString());
                        }
                        sftpUtil.Disconnect();

                        Console.WriteLine("Scuessfully upload Uber employees for group: " + userAccount.group_name);
                    }
                }
                await _IERSUtilityDomainService.SendMessageToTeams("Uber上傳員工Job執行完成", "");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Uber_UploadEmployeesJob: {ex.Message}");
                await _IERSUtilityDomainService.SendMessageToTeams("Uber上傳員工Job執行失敗", $"Error in Uber_UploadEmployeesJob: {ex.Message} \n" +
                  $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                  $"StackTrace:\n{ex.StackTrace}", isError: true);
            }
        }
    }
}
