using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class ToSapLogMailJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IOutSapMessageDomainService _OutSapMessageDomainService;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public ToSapLogMailJob(IServiceProvider serviceProvider,
                               IOutSapMessageDomainService OutSapMessageDomainService,
                               IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
            _OutSapMessageDomainService = OutSapMessageDomainService;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                try
                {
                    await _OutSapMessageDomainService.ToSapLogMail();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in ToSapLogMailJob: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("ToSapLogMailJob執行失敗", $"Error in ToSapLogMailJob: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
