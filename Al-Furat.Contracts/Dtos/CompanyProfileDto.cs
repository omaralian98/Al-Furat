namespace Al_Furat.Contracts.Dtos;

public record CompanyProfileDto(
    string? Email,
    string? Phone,
    string? Name,
    string? Location,
    List<SocialLinkDto>? SocialLinks,
    List<CompanyProfileTranslationDto>? Translations
);

public record SetCompanyProfileDto(
    string? Email,
    string? Phone,
    List<SocialLinkDto>? SocialLinks,
    List<CompanyProfileTranslationDto>? Translations
);

public record CompanyProfileTranslationDto(
    string LanguageCode,
    string? Name,
    string? Location
);