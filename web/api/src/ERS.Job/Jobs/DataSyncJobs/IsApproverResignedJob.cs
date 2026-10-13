using ERS.Domain.IDomainServices;
using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class IsApproverResignedJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public IsApproverResignedJob(
            IServiceProvider serviceProvider,
            IERSUtilityDomainService IERSUtilityDomainService)
        {
            _IERSUtilityDomainService = IERSUtilityDomainService;
            _serviceProvider = serviceProvider;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var reportDomainService = scope.ServiceProvider.GetRequiredService<IReportDomainService>();
                try
                {
                    await reportDomainService.IsApproverResigned();
                    await _IERSUtilityDomainService.SendMessageToTeams("IsApproverResigned執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in IsApproverResignedJob: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("", $"Error in IsApproverResignedJob: {ex.Message} \n" +
                      $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                      $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
