namespace Al_Furat.Contracts.Dtos;

public record SocialLinkDto(
    string Platform, 
    string Url
)
{
    // public static SocialLinkDto Convert(SocialLink socialLink) => new SocialLinkDto(socialLink.Platform.ToString(), socialLink.Url);
}