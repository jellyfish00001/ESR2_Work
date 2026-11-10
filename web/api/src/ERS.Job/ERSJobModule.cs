using Autofac;
using ERS.DTO.AppConfig;
using ERS.EntityFrameworkCore;
using ERS.Job.Jobs;
using ERS.Job.Jobs.DataSyncJobs;
using ERS.Job.Model;
using ERS.Job.Util;
using ERS.Services.Auth;
using Hangfire;
using Hangfire.Dashboard.BasicAuthorization;
using Hangfire.MemoryStorage;
using Volo.Abp;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.Autofac;
using Volo.Abp.Hangfire;
using Volo.Abp.Modularity;

namespace ERS.Job;
[DependsOn(
    typeof(ERSDomainModule),
    typeof(ERSEntityFrameworkCoreModule),
    typeof(ERSApplicationContractsModule),
    typeof(ERSApplicationModule),
    typeof(AbpHangfireModule),
    typeof(AbpAutofacModule),
    typeof(AbpAspNetCoreSerilogModule)
)]
public class ERSJobModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();
        context.Services.AddHangfire(options =>
        {
            options.UseSimpleAssemblyNameTypeSerializer().UseRecommendedSerializerSettings().UseStorage(new MemoryStorage());
        });
        context.Services.Configure<List<JobInfo>>(configuration.GetSection("hangfire:jobs"));
        context.Services.AddScoped(typeof(JobRegister));
        context.Services.AddHttpClient();
        RegisterJob(context.Services);

    }
    IServiceProvider RegisterJob(IServiceCollection services)
    {
        services.AddScoped<IJobBase, DemoJob>();
        services.AddScoped<IJobBase, CorporateRegistrationSyncJob>();
        services.AddScoped<IJobBase, CorporateRegistrationClearJob>();
        services.AddScoped<IJobBase, HandleSapDataJob>();
        services.AddScoped<IJobBase, HandleArSapDataJob>();
        services.AddScoped<IJobBase, SendToSapJob>();
        services.AddScoped<IJobBase, SendArToSapJob>();
        services.AddScoped<IJobBase, UrgeSignatureJob>();
        services.AddScoped<IJobBase, GetOverThreeDaysJob>();
        services.AddScoped<IJobBase, UrgePaperApplicantJob>();
        services.AddScoped<IJobBase, ToSapLogMailJob>();
        services.AddScoped<IJobBase, ReminderSapErrorToAcctJob>();
        services.AddScoped<IJobBase, IsApproverResignedJob>();
        services.AddScoped<IJobBase, Fubon_PaymentInfoJob>();

        //uber
        services.AddScoped<IJobBase, Uber_ERSSignJob>();
        services.AddScoped<IJobBase, Uber_ERSRejectJob>();
        services.AddScoped<IJobBase, Uber_UploadEmployeesJob>();
        services.AddScoped<IJobBase, Uber_UploadExpenseInfoJob>();
        services.AddScoped<IJobBase, Uber_DownloadTransactionByDaillyJob>();
        services.AddScoped<IJobBase, Uber_DownloadTransactionByMonthyJob>();
        services.AddScoped<IJobBase, UberToERS_Sign>();
        services.AddScoped<IJobBase, UberToERS_RejectJob>();
        services.AddScoped<IJobBase, Uber_CheckMonthlyJob>();

        //DSP相關資料
        services.AddScoped<IJobBase, DSPInfoSyncJob>();
        services.AddScoped<IJobBase, SDCustomerSyncJob>();
        services.AddScoped<IJobBase, PubBarcodeSyncJob>();

        //載具設定通知
        services.AddScoped<IJobBase, NotifyNewEmpBarcodeJob>();
        services.AddScoped<IJobBase, NotifyDeptAssistantBarcodeJob>();

        //拋送MCP手機簽核
        services.AddScoped<IJobBase, MobileSignSyncJob>();
        services.AddScoped<IJobBase, MobileReconciliationJob>();

        // Minio 連線測試（偵測超時等錯誤）
        services.AddScoped<IJobBase, MinioConnectionTestJob>();

        // 修復舊版 MinIO filepath 前綴
        services.AddScoped<IJobBase, MinioFilePathRepairJob>();

        // 拋 wishare
        services.AddScoped<IJobBase, SendFileToWiShare>();

        //添加关闭状态的定时任务
        services.AddScoped<IJobBase, CloseStatusJob>();

        services.AddScoped<IJobBase, ARPaymentCheckStatusSyncJob>();

        services.AddScoped<IJobBase, ARPaymentCheckStatusRemidnJob>();

        return services.BuildServiceProvider();
    }

    IServiceProvider RegisterAutofac(IServiceCollection services)
    {
        var builder = services.GetContainerBuilder();
        builder.RegisterModule<AutofacModuleRegister>();
        return services.BuildServiceProvider();
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var configuration = context.GetConfiguration();
        var env = context.GetEnvironment();
        var serviceProvider = context.ServiceProvider;
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        app.UseRouting();
        app.UseHttpsRedirection();

        GlobalConfiguration.Configuration.UseActivator(new HangfireJobActivator(serviceProvider.GetService<IServiceScopeFactory>()));
        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = new[]
                {
                    new BasicAuthAuthorizationFilter(new BasicAuthAuthorizationFilterOptions
                        {
                            SslRedirect = false,          // 是否将所有非SSL请求重定向到SSL URL
                            RequireSsl = false,
                            LoginCaseSensitive = false,   //登录检查是否区分大小写
                            Users = new[]
                            {
                                new BasicAuthAuthorizationUser
                                {
                                    Login =configuration.GetSection("hangfire:login").Value,//用户名
                                    PasswordClear=configuration.GetSection("hangfire:password").Value
                                }
                            }
                        })
                }
        });
        var service = (JobRegister)app.ApplicationServices.GetService(typeof(JobRegister));
        service.RegisterJobsFromConfig();

    }
}
