using Al_Furat.Server.Dtos;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Al_Furat.Server.Filters;

public class ReplaceBaseUrlFilter : IAsyncResultFilter
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ReplaceBaseUrlFilter(IHttpContextAccessor httpContextAccessor) => _httpContextAccessor = httpContextAccessor;

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var baseUrl = $"{_httpContextAccessor.HttpContext!.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}";

        if (context.Result is ObjectResult objectResult)
        {
            ReplaceBaseUrlRecursive(objectResult.Value, baseUrl);
        }

        await next();
    }

    private void ReplaceBaseUrlRecursive(object? obj, string baseUrl)
    {
        if (obj == null) return;

        var type = obj.GetType();
        if (type == typeof(string)) return;

        if (obj is IEnumerable<object> collection)
        {
            foreach (var item in collection)
                ReplaceBaseUrlRecursive(item, baseUrl);
        }
        else
        {
            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (prop.PropertyType == typeof(string) && prop.CanRead && prop.CanWrite)
                {
                    var value = prop.GetValue(obj) as string;
                    if (value?.Contains(ImageDto.BaseUrlPlaceholder) == true)
                    {
                        prop.SetValue(obj, value.Replace(ImageDto.BaseUrlPlaceholder, baseUrl));
                    }
                }
                else if (!prop.PropertyType.IsPrimitive && prop.CanRead)
                {
                    ReplaceBaseUrlRecursive(prop.GetValue(obj), baseUrl);
                }
            }
        }
    }
}
