﻿using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ERS.Common;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Volo.Abp.Uow;

namespace ERS.Filter
{
    public class ExceptionFilter : IAsyncExceptionFilter//AbpExceptionFilter
    {
        private readonly ILogger<ExceptionFilter> logger;
        private IErrorLogRepository _errorLogRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private IConfiguration _Configuration;
        private readonly IERSUtilityDomainService _IERSUtilityDomainService;
        public ExceptionFilter(ILogger<ExceptionFilter> logger, IErrorLogRepository errorLogRepository, UnitOfWorkManager unitOfWorkManager, IConfiguration configuration, IERSUtilityDomainService IERSUtilityDomainService)
        {
            this.logger = logger;
            _errorLogRepository = errorLogRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _Configuration = configuration;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }
        public async Task OnExceptionAsync(ExceptionContext context)
        {
            Result<string> result = new();
            result.status = 2;

            // 获取请求的用户
            var user = context.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "userName")?.Value ?? "Anonymous";
            // 获取请求的用户
            var userId = context.HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? "UserId";
            // 获取请求的 API 路径
            var path = context.HttpContext.Request.Path;
            //获取 stack_trace和request_content.
            // 获取 request_content（请求体内容）
            var requestContent = context.HttpContext.Items["ActionArguments"] as string;
            if (string.IsNullOrEmpty(requestContent))
            {
                requestContent = context.HttpContext.Request.QueryString.Value;
            }
            if (context.Exception is ERSBusinessException)
                result.message = context.Exception.Message;
            else
            {
                logger.LogError(new EventId(context.Exception.HResult), context.Exception, context.Exception.Message);
                result.message = "system error!  Please contact ERS_Helpdesk.WHQ.Wistron@wistron.com!";
            }
            // 记录错误日志
            ErrorLog errorLog = new ErrorLog
            {
                cuser = userId,
                cdate = System.DateTime.Now,
                Name = user,
                ApiPath = path,
                ErrorMsg = context.Exception.Message,
                StackTrace = GetFullExceptionInfo(context.Exception),
                RequestContent = requestContent
            };

            var builder = new DbContextOptionsBuilder<ERSLogDbContext>()
                .UseNpgsql(_Configuration.GetSection("ConnectionStrings:Default").Value);
            if (context.Exception.Message.Contains("DIAnalysisFile"))
            {
                await _IERSUtilityDomainService.SendMessageToTeams("DIAnalysisFile 异常", $"Error in DIAnalysisFile Sync: {context.Exception.Message} \n" +
                $"Line: {new System.Diagnostics.StackTrace(context.Exception, true).GetFrame(0)?.GetFileLineNumber() ?? -1}\n" +
                $"StackTrace:\n{context.Exception.StackTrace}", isError: true);
            }
            using (var db = new ERSLogDbContext(builder.Options))
            {
                db.ErrorLog.Add(errorLog);
                await db.SaveChangesAsync();
            }
            context.Result = new JsonResult(result);
            context.ExceptionHandled = true;
        }
        private static IConfigurationRoot BuildConfiguration()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../ERS.DbMigrator/"))
                .AddJsonFile("appsettings.json", optional: false);

            return builder.Build();
        }
        private string GetFullExceptionInfo(Exception ex)
        {
            var sb = new StringBuilder();
            int level = 0;
            while (ex != null)
            {
                sb.AppendLine($"[Level {level}] Type: {ex.GetType().FullName}");
                sb.AppendLine($"Message: {ex.Message}");
                sb.AppendLine($"Source: {ex.Source}");
                sb.AppendLine($"TargetSite: {ex.TargetSite}");
                sb.AppendLine($"StackTrace: {ex.StackTrace}");
                if (ex.Data != null && ex.Data.Count > 0)
                {
                    sb.AppendLine("Data:");
                    foreach (var key in ex.Data.Keys)
                    {
                        sb.AppendLine($"  {key}: {ex.Data[key]}");
                    }
                }
                sb.AppendLine("--------------------------------------------------");
                ex = ex.InnerException;
                level++;
            }
            return sb.ToString();
        }
    }
}
