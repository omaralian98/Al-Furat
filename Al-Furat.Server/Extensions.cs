using Al_Furat.ApiModel.Enums;
using Microsoft.AspNetCore.Localization;

namespace Al_Furat.Server;

public static class Extensions
{

    public static LanguageCode GetLanguageCode(this IHttpContextAccessor httpContextAccessor)
    {
        var cultureAsString = httpContextAccessor.HttpContext?.Request.Headers.AcceptLanguage.FirstOrDefault();

        var tryParse = Enum.TryParse(cultureAsString, ignoreCase: true, out LanguageCode culture);
        return tryParse ? culture : LanguageCode.Ar;
    }
}
