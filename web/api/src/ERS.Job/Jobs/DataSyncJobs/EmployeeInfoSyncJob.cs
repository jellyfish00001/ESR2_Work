using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class EmployeeInfoSyncJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IEmployeeDomainService _EmployeeDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public EmployeeInfoSyncJob(IServiceProvider serviceProvider,
                                   IEmployeeDomainService EmployeeDomainService,
                                   IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _EmployeeDomainService = EmployeeDomainService;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    await _EmployeeDomainService.SyncDsp();
                    await _IERSUtilityDomainService.SendMessageToTeams("Employee資料同步執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in Employee Sync: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("Employee資料同步執行失敗", $"Error in Employee Sync: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}