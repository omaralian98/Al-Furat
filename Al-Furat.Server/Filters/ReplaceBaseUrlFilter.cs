using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Al_Furat.Server.Dtos;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Al_Furat.Server.Filters;

public class ReplaceBaseUrlFilter(IHttpContextAccessor httpContextAccessor) : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        // var baseUrl =
        //     $"{httpContextAccessor.HttpContext!.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}";        
        
        var baseUrl =
            $"{httpContextAccessor.HttpContext!.Request.Scheme}://192.168.1.21:{httpContextAccessor.HttpContext.Request.Host.Port}";

        if (context.Result is ObjectResult objectResult)
        {
            ReplaceBaseUrlRecursive(objectResult.Value, baseUrl);
        }

        await next();
    }

    private static void ReplaceBaseUrlRecursive(object? obj, string baseUrl)
    {
        if (obj is null)
        {
            return;
        }

        if (obj is ImageDto imageDto)
        {
            if (string.IsNullOrEmpty(imageDto.Url) == false && imageDto.Url.Contains(ImageDto.BaseUrlPlaceholder))
            {
                var newUrl = imageDto.Url.Replace(ImageDto.BaseUrlPlaceholder, baseUrl);
                var type2 = imageDto.GetType();
                var urlProp = type2.GetProperty(nameof(ImageDto.Url));
                if (urlProp is not null && urlProp.CanWrite)
                {
                    urlProp.SetValue(imageDto, newUrl);
                }
            }

            return;
        }

        var type = obj.GetType();

        if (IsPropertyInValid(type))
        {
            return;
        }

        if (obj is IEnumerable collection)
        {
            foreach (var item in collection)
            {
                ReplaceBaseUrlRecursive(item, baseUrl);
            }

            return;
        }

        foreach (var prop in type
                     .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                     .Where(p => p.CanRead)
                )
        {
            var value = prop.GetValue(obj);
            ReplaceBaseUrlRecursive(value, baseUrl);
        }
    }

    private static bool IsPropertyInValid([NotNullWhen(returnValue: false)] Type? type)
    {
        if (type is null)
        {
            return true;
        }

        var underlying = Nullable.GetUnderlyingType(type) ?? type;

        return underlying.IsPrimitive ||
               underlying == typeof(string) ||
               underlying == typeof(decimal) ||
               underlying == typeof(DateTime) ||
               underlying == typeof(DateTimeOffset);
    }
}