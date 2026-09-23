﻿using ERS.IDomainServices;
using ERS.Job.Util;

namespace ERS.Job.Jobs.DataSyncJobs
{
    /// <summary>
    ///     Uber 資料轉化為包銷單據  ERS 2.0
    /// </summary>
    ///
    public class Uber_ERSSignJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;

        public Uber_ERSSignJob(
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
                // 新增 Uber 報銷單據
                var uberDomainService = scope.ServiceProvider.GetRequiredService<IUberDomainService>();
                try
                {
                    var result = await uberDomainService.TransactionToSign();

                    if (result.status == 1)
                    {
                        await _IERSUtilityDomainService.SendMessageToTeams("Uber簽核Job執行完成", "");

                        if (result.data != null && result.data.Any())
                        {
                            await _IERSUtilityDomainService.SendMessageToTeams("Uber簽核Job執行完成，有部門尚未在 ERS 系統", string.Join(Environment.NewLine, result.data));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in Uber_ERSSignJob: {ex.Message}");
                    await _IERSUtilityDomainService.SendMessageToTeams("Uber簽核Job執行失敗", $"Error in Uber_ERSSignJob: {ex.Message} \n" +
                      $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                      $"StackTrace:\n{ex.StackTrace}", isError: true);
                }
            }
        }
    }
}
