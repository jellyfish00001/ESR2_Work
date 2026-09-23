using ERS.Job.Util;
using ERS.UberToERS;

namespace ERS.Job.Jobs.DataSyncJobs
{
    /// <summary>
    ///     Uber 資料轉化為包銷單據  ERS 1.0
    /// </summary>
    /// 
    /// <remarks>
    /// 
    /// 流程說明：
    ///     1. 每日提取 uber_transactional_day 表資料，根據資料生成 ( CASH_FORM_UBER_HEAD,CASH_FORM_UBER_DETAIL .... )。
    ///     2. 每日同步單據的簽核狀態更新到  uber_transactional_day 表。
    /// 
    /// </remarks>
    public class UberToERS_Sign : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;

        public UberToERS_Sign(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var uberDomainService = scope.ServiceProvider.GetRequiredService<IUberToERSRepository>();

                // 新增 Uber 報銷單據 ERS 1.0 
                await uberDomainService.TransactionToSign();

                // 根據 ERS 1.0 單據狀態修改  
                await uberDomainService.SyncSignStatus();
            }
        }
    }
}
