using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class MinioFilePathRepairJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IERSUtilityDomainService _iERSUtilityDomainService;

        public MinioFilePathRepairJob(IServiceProvider serviceProvider, IERSUtilityDomainService iERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _iERSUtilityDomainService = iERSUtilityDomainService;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    var repairService = scope.ServiceProvider.GetRequiredService<IMinioPathMigrationDomainService>();
                    var result = await repairService.RepairLegacyFilePathsAsync();
                    await TryNotifyTeams("MinioFilePathRepairJob執行完成", result?.data ?? string.Empty);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in MinioFilePathRepairJob: {ex.Message}");
                    await TryNotifyTeams("MinioFilePathRepairJob執行失敗", $"Error in MinioFilePathRepairJob: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                    throw;
                }
            }
        }

        private async Task TryNotifyTeams(string title, string message, bool isError = false)
        {
            try
            {
                await _iERSUtilityDomainService.SendMessageToTeams(title, message, isError);
            }
            catch (Exception notifyEx)
            {
                Console.WriteLine($"MinioFilePathRepairJob Teams notification skipped: {notifyEx.Message}");
            }
        }
    }
}