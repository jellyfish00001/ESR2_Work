﻿namespace ERS.Job.Jobs.DataSyncJobs;

using ERS.DomainServices;
using ERS.IDomainServices;
using ERS.Job.Util;

public class CorporateRegistrationSyncJob : IJobBase
{
    public ITaxDataSyncService _taxDataSyncService;
    private readonly IServiceProvider _serviceProvider;
    private readonly IERSUtilityDomainService _IERSUtilityDomainService;
    public CorporateRegistrationSyncJob(ITaxDataSyncService taxDataSyncService, IServiceProvider serviceProvider, IERSUtilityDomainService IERSUtilityDomainService)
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

                await taxDataSyncService.DownloadTaxDataAndSync();

                await _IERSUtilityDomainService.SendMessageToTeams("", "");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CorporateRegistrationSyncJob: {ex.Message}");
                await _IERSUtilityDomainService.SendMessageToTeams("", $"Error in CorporateRegistrationSyncJob: {ex.Message} \n" +
                  $"Line: {new System.Diagnostics.StackTrace(ex, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                  $"StackTrace:\n{ex.StackTrace}", isError: true);
            }
        }
    }
}
