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
        if (obj is null)
        {
            return;
        }

        var type = obj.GetType();
        if (type == typeof(string))
        {
            return;
        }

        if (obj is ImageDto imageDto)
        {
            var urlProp = imageDto.GetType().GetProperty(nameof(ImageDto.Url));
            if (imageDto?.Url?.Contains(ImageDto.BaseUrlPlaceholder) == true)
            {
                urlProp?.SetValue(imageDto, imageDto.Url.Replace(ImageDto.BaseUrlPlaceholder, baseUrl));
            }
            return;
        }

        if (obj is IEnumerable<object> collection)
        {
            foreach (var item in collection)
            {
                ReplaceBaseUrlRecursive(item, baseUrl);
            }
        }
        else
        {
            foreach (var prop in type.GetProperties()
                .Where(p => p.PropertyType == typeof(ImageDto) || (p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(List<>) &&
               p.PropertyType.GenericTypeArguments[0] == typeof(ImageDto))))
            {
                if (prop.PropertyType == typeof(ImageDto))
                {
                    var value = prop.GetValue(obj) as ImageDto;
                    var urlProp = prop.PropertyType.GetProperty(nameof(ImageDto.Url));
                    if (value?.Url?.Contains(ImageDto.BaseUrlPlaceholder) == true)
                    {
                        urlProp?.SetValue(value, value.Url.Replace(ImageDto.BaseUrlPlaceholder, baseUrl));
                    }
                }
                else if (prop.GetValue(obj) is List<ImageDto> lis)
                {
                    foreach (var item in lis)
                    {
                        ReplaceBaseUrlRecursive(item, baseUrl);
                    }
                }
            }
        }
    }
}
