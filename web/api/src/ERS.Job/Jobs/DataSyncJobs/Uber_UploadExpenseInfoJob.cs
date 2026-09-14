using System.Text;
using ERS.IDomainServices;
using ERS.Job.Util;
using ERS.UberToERS;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class Uber_UploadExpenseInfoJob : IJobBase
    {
        private IConfiguration _configuration;
        private IUberToERSRepository _uberToERSRepository;

        private IERSUtilityDomainService _IERSUtilityDomainService;
        public Uber_UploadExpenseInfoJob(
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
                Console.WriteLine("Running Uber_UploadExpenseInfoJob...");
                IList<ERS.UberToERS.Model.uber_group> uberGroup = _uberToERSRepository.GetUberGroup();
                if (uberGroup == null)
                {
                    await _IERSUtilityDomainService.SendMessageToTeams("Uber費用代碼上傳失敗", "No user accounts found in uber_group", isError: true);
                    throw new InvalidOperationException("No user accounts found in uber_group.");
                }
                foreach (ERS.UberToERS.Model.uber_group userAccount in uberGroup)
                {
                    //取得所有部門並直接轉換成 CSV 格式
                    string csv = _uberToERSRepository.GetDeptIdToCsv(userAccount.site);


                    //上傳公司目前的部門(直接CSV上傳到Uber的SFTP)
                    if (!string.IsNullOrEmpty(csv))
                    {
                        // 初始化 SFTP 工具
                        SFTPUtil sftpUtil = new SFTPUtil(_configuration, userAccount.sftp);
                        sftpUtil.UberUpload(SFTPUtil.UberFolder.toUber_EexpenseCodes, csv);
                        int csvlineCount = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
                        Console.WriteLine("upload Uber expense info Count: " + csvlineCount.ToString());
                        sftpUtil.Disconnect();
                        Console.WriteLine("Scuessfully upload Uber expense info");
                    }
                    else
                    {
                        Console.WriteLine("No data to upload for Uber expense info.");
                    }
                }
                await _IERSUtilityDomainService.SendMessageToTeams("Uber費用代碼上傳完成", "");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Uber_UploadExpenseInfoJob: {ex.Message}");
                await _IERSUtilityDomainService.SendMessageToTeams("Uber費用代碼上傳失敗", $"Error in Uber_UploadExpenseInfoJob: {ex.Message} \n" +
                  $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                  $"StackTrace:\n{ex.StackTrace}", isError: true);
            }
        }
    }
}
