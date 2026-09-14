﻿using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ERS;

public class Program
{
    static IConfiguration Configuration { get; } = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

    public async static Task<int> Main(string[] args)
    {
        try
        {
            if (Configuration.GetSection("ChangeAppsettingsFile").Value == "true")
            {
                string currpath = Directory.GetCurrentDirectory();
                Console.WriteLine(currpath);
                string parpath = Directory.GetParent(currpath).FullName;
                Console.WriteLine(parpath);
                string w1 = Path.Combine(parpath, "mnt", "secrets-store");
                Console.WriteLine(w1);
                Console.WriteLine(Directory.Exists(w1).ToString());
                w1 = Path.Combine(parpath, "mnt", "secrets-store", "appsettings.json");
                Console.WriteLine(w1);
                Console.WriteLine(Directory.Exists(w1).ToString());
                try
                {
                    File.Copy(w1, Path.Combine(currpath, "appsettings.json"), true);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
            Console.WriteLine("Starting ERS.HttpApi.Host.");
            PrepareLog();
            var builder = WebApplication.CreateBuilder(args);
            builder.Host.UseAutofac().UseSerilog();
            builder.Services.AddHealthChecks();
            await builder.AddApplicationAsync<ERSHostModule>();
      
            builder.WebHost.UseKestrel(i => i.Limits.MaxRequestBodySize = null);
            var app = builder.Build();
            var isShuttingDown = false; // ✅ 關機旗標

            var life = app.Services.GetRequiredService<IHostApplicationLifetime>();

            life.ApplicationStopping.Register(() =>
            {
                isShuttingDown = true;
                Log.Information("Application is stopping (SIGTERM received)");
            });

            life.ApplicationStopped.Register(() =>
            {
                Log.Information("Application is gracefully shut down");
            });

            app.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                ResponseWriter = async (context, report) =>
                {
                    if (isShuttingDown)
                    {
                        context.Response.StatusCode = 503;
                        await context.Response.WriteAsync("Shutting down");
                        return;
                    }

                    context.Response.StatusCode = 200;
                    await context.Response.WriteAsync("Ready");
                }
            }).AllowAnonymous();

            await app.InitializeApplicationAsync();
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Host terminated unexpectedly!");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static void PrepareLog()
    {
        Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(Configuration)
        .CreateLogger();
    }
}
