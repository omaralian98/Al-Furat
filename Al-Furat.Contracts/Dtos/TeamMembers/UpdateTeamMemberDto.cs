using Microsoft.AspNetCore.Http;

namespace Al_Furat.Contracts.Dtos.TeamMembers;

public record UpdateTeamMemberDto(
    int Id,
    string? Email,
    string? Phone,
    IFormFile? ProfileImage,
    List<SocialLinkDto>? SocialLinks,
    List<TeamMemberTranslationDto>? Translations
);