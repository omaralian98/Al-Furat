namespace Al_Furat.Server.Dtos.TeamMembers;

public record TeamMemberDto(
    int Id,
    string? Name,
    string? Role,
    string? Bio,
    string? Email,
    string? Phone,
    ImageDto? ProfileImage,
    List<SocialLinkDto> SocialLinks,
    List<TeamMemberTranslationDto> Translations
);
