using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    /// <summary>
    /// Minio 連線測試 Job：查詢 PendingApproval 單據，依 cdate 排序取最新資料，逐筆嘗試 Minio 連線並記錄 log，便於偵測超時等錯誤。
    /// </summary>
    public class MinioConnectionTestJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IMobileSignSyncDomainService _mobileSignSyncDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public MinioConnectionTestJob(IServiceProvider serviceProvider,
                                      IMobileSignSyncDomainService mobileSignSyncDomainService,
                                      IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _mobileSignSyncDomainService = mobileSignSyncDomainService;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    _ = await _mobileSignSyncDomainService.MinioConnectionTestJob();
                    await _IERSUtilityDomainService.SendMessageToTeams("MinioConnectionTestJob執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in MinioConnectionTestJob: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("MinioConnectionTestJob執行失敗", $"Error in MinioConnectionTestJob: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
