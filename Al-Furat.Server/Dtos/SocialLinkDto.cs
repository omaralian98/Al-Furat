using Al_Furat.Server.Models;

namespace Al_Furat.Server.Dtos;

public record SocialLinkDto(
    string Platform, 
    string Url
)
{
    public static SocialLinkDto Convert(SocialLink socialLink) => new SocialLinkDto(socialLink.Platform.ToString(), socialLink.Url);
}