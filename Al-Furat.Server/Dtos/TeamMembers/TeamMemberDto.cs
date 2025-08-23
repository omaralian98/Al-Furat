namespace Al_Furat.Server.Dtos.TeamMembers;

public record TeamMemberDto(
    int Id,
    string? Email,
    string? Phone,
    ImageDto? ProfileImage,
    List<SocialLinkDto> SocialLinks,
    string LanguageCode,
    string? Name,
    string? Role,
    string? Bio
);
