using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class GetOverThreeDaysJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IApprovalFlowDomainService _approvalFlowDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public GetOverThreeDaysJob(IServiceProvider serviceProvider,
                                   IApprovalFlowDomainService approvalFlowDomainService,
                                   IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _approvalFlowDomainService = approvalFlowDomainService;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    await _approvalFlowDomainService.GetOverThreeDays();
                    await _IERSUtilityDomainService.SendMessageToTeams("GetOverThreeDaysJob執行完成", "");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in GetOverThreeDaysJob: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("GetOverThreeDaysJob執行失敗", $"Error in GetOverThreeDaysJob: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
