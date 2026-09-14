using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Reflection;
using ERS.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ERS.Filter
{
    public class TimeZoneConvertFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // 方法执行前，如果需要做一些预处理，可以在这里实现，但此处不需要。
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // 方法执行后拦截返回结果
            if (context.Result is ObjectResult objectResult && objectResult.Value != null)
            {
                var type = objectResult.Value.GetType();
                // 判断是否有 IgnoreTimeZoneConvertAttribute
                if (type.GetCustomAttribute<IgnoreTimeZoneConvertAttribute>() != null)
                {
                    return;
                }
                // 如果是泛型（如Result<T>），判断T
                if (type.IsGenericType)
                {
                    var genericArgs = type.GetGenericArguments();
                    foreach (var arg in genericArgs)
                    {
                        // 如果是集合，还要判断集合元素类型
                        if (typeof(System.Collections.IEnumerable).IsAssignableFrom(arg) && arg.IsGenericType)
                        {
                            var elementType = arg.GetGenericArguments().FirstOrDefault();
                            if (elementType != null && elementType.GetCustomAttribute<IgnoreTimeZoneConvertAttribute>() != null)
                            {
                                return;
                            }
                        }
                        else if (arg.GetCustomAttribute<IgnoreTimeZoneConvertAttribute>() != null)
                        {
                            return;
                        }
                    }
                }
                // 如果返回值是一个对象，则对其进行时间转换
                var timeZoneOffset = GetTimeZoneOffsetFromHttpContext(context.HttpContext);
                ConvertDatesToTimeZone(objectResult.Value, timeZoneOffset);
            }
        }

        private double GetTimeZoneOffsetFromHttpContext(Microsoft.AspNetCore.Http.HttpContext httpContext)
        {
            var timezoneHeader = httpContext.Request.Headers["Timezone"].FirstOrDefault()?.Trim();
            // 资料库 timestamp 欄位儲存的預設是北京時間 (UTC+8)，所以實際使用偏移量 = 客戶端時區 - 8
            if (!string.IsNullOrEmpty(timezoneHeader))
            {

                var s = timezoneHeader;
                // 先嘗試直接以浮點數解析（例如 "5.5" 或 "5"）
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedDouble))
                {
                    return parsedDouble - 8.0;
                }
                // 支援樣式： "5", "+5", "-5", "5.5", "5,5", "5:30", "+05:30", "UTC+5:30", "GMT-4"
                if (s.StartsWith("UTC", StringComparison.OrdinalIgnoreCase) || s.StartsWith("GMT", StringComparison.OrdinalIgnoreCase))
                {
                    s = s.Substring(3).Trim();
                }

                // 支援小數使用逗號的情況（例如 "5,5"）
                var sNormalized = s.Replace(',', '.');
                if (double.TryParse(sNormalized, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedDouble))
                {
                    return parsedDouble - 8.0;
                }

                // 支援時:分 格式 (例如 "5:30", "+05:30", "-04:15")
                var sign = 1;
                if (s.StartsWith("+") || s.StartsWith("-"))
                {
                    if (s[0] == '-')
                        sign = -1;
                    s = s.Substring(1);
                }

                var parts = s.Split(':');
                if (parts.Length == 2
                    && int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var hours)
                    && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var minutes))
                {
                    var value = sign * (hours + minutes / 60.0);
                    return value - 8.0;
                }
            }

            // 預設：未提供時區標頭時回傳 -8（維持既有邏輯，表示從北京時間轉為 UTC）
            return -8.0;
        }

        private void ConvertDatesToTimeZone(object obj, double timeZoneOffset)
        {
            if (obj == null) return;

            var properties = obj.GetType().GetProperties();
            foreach (var property in properties)
            {
                // 跳过没有setter的属性和索引器属性
                if (!property.CanWrite || property.GetIndexParameters().Length > 0)
                    continue;

                // 属性上标注 IgnoreTimeZoneConvert 时，不做时区转换
                if (property.GetCustomAttribute<IgnoreTimeZoneConvertAttribute>() != null)
                    continue;

                if (property.PropertyType == typeof(DateTime) || property.PropertyType == typeof(DateTime?))
                {
                    var value = property.GetValue(obj) as DateTime?;
                    if (value.HasValue)
                    {
                        double offset = timeZoneOffset;
                        // 检查加减后是否超出 DateTime 范围
                        if (offset < 0 && value.Value <= DateTime.MinValue.AddHours(-offset))
                            continue;
                        if (offset > 0 && value.Value >= DateTime.MaxValue.AddHours(-offset))
                            continue;

                        var convertedTime = value.Value.AddHours(offset);
                        property.SetValue(obj, convertedTime);
                    }
                }
                else if (typeof(IEnumerable).IsAssignableFrom(property.PropertyType) && property.PropertyType != typeof(string))
                {
                    var collection = property.GetValue(obj) as IEnumerable;
                    if (collection != null)
                    {
                        foreach (var item in collection)
                        {
                            ConvertDatesToTimeZone(item, timeZoneOffset);
                        }
                    }
                }
                else if (!property.PropertyType.IsPrimitive && property.PropertyType != typeof(string))
                {
                    var nestedObject = property.GetValue(obj);
                    if (nestedObject != null)
                    {
                        ConvertDatesToTimeZone(nestedObject, timeZoneOffset);
                    }
                }
            }
        }
    }
}

