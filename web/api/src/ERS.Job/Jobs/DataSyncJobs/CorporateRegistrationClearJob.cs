﻿namespace ERS.Job.Jobs.DataSyncJobs;

using ERS.IDomainServices;
using ERS.Job.Util;

public class CorporateRegistrationClearJob : IJobBase
{
    public ITaxDataSyncService _taxDataSyncService;
    private readonly IServiceProvider _serviceProvider;
    private readonly IERSUtilityDomainService _IERSUtilityDomainService;
    public CorporateRegistrationClearJob(ITaxDataSyncService taxDataSyncService, IServiceProvider serviceProvider, IERSUtilityDomainService IERSUtilityDomainService)
    {
        _taxDataSyncService = taxDataSyncService;
        _IERSUtilityDomainService = IERSUtilityDomainService;
        _serviceProvider = serviceProvider;
    }

    public async Task Run()
    {

        using (var scope = _serviceProvider.CreateScope())
        {
            try
            {
                var taxDataSyncService = scope.ServiceProvider.GetRequiredService<ITaxDataSyncService>();

                await taxDataSyncService.TruncateTable();

                await _IERSUtilityDomainService.SendMessageToTeams("", "");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CorporateRegistrationClearJob: {ex.Message}");
                await _IERSUtilityDomainService.SendMessageToTeams("", $"Error in CorporateRegistrationClearJob: {ex.Message} \n" +
                  $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                  $"StackTrace:\n{ex.StackTrace}", isError: true);
            }
        }
    }
}
