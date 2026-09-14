﻿using Microsoft.AspNetCore.Mvc.Filters;

namespace ERS.Filter
{
    public class ActionArgumentsLoggingFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var argsJson = Newtonsoft.Json.JsonConvert.SerializeObject(context.ActionArguments);
            context.HttpContext.Items["ActionArguments"] = argsJson;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // 不需要实现
        }
    }
}
