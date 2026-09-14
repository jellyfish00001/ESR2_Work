using ERS.Job.Util;
using ERS.UberToERS;

namespace ERS.Job.Jobs.DataSyncJobs
{
    /// <summary>
    /// 每月五日自動駁回單據。
    /// </summary>
    public class UberToERS_RejectJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;

        public UberToERS_RejectJob(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var uberDomainService = scope.ServiceProvider.GetRequiredService<IUberToERSRepository>();
                await uberDomainService.TransactionToReject();
            }
        }
    }
}
