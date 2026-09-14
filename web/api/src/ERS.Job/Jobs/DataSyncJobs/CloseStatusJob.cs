﻿using ERS.IDomainServices;
using ERS.Job.Util;
using Microsoft.Extensions.DependencyInjection;

namespace ERS.Job.Jobs.DataSyncJobs
{
    public class CloseStatusJob : IJobBase
    {
        private readonly IServiceProvider _serviceProvider;

        public CloseStatusJob(IServiceProvider serviceProvider,
                                IApprovalFlowDomainService ApprovalFlowDomainService,
                                IInsapErsSaPostDomainService InsapErsSaPostDomainService,
                                IERSUtilityDomainService IERSUtilityDomainService)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task Run()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var approvalFlowDomainService = scope.ServiceProvider.GetRequiredService<IApprovalFlowDomainService>();
                var utilityDomainService = scope.ServiceProvider.GetRequiredService<IERSUtilityDomainService>();

                try
                {
                    await approvalFlowDomainService.CloseStatus();
                    await utilityDomainService.SendMessageToTeams("CloseStatus執行成功", $"CloseStatus executed successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in CloseStatus: {ex.Message}");
                    await utilityDomainService.SendMessageToTeams("CloseStatus執行失敗", $"Error in CloseStatus: {ex.Message} \n" +
                        $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                        $"StackTrace:\n{ex.StackTrace}", isError: true);
                }

            }
        }
    }
}
