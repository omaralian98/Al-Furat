namespace Al_Furat.Server.Dtos.TeamMembers;

public record CreateTeamMemberDto(
    string? Email,
    string? Phone,
    IFormFile? ProfileImage,
    List<SocialLinkDto>? SocialLinks,
    List<TeamMemberTranslationDto>? Translations
);