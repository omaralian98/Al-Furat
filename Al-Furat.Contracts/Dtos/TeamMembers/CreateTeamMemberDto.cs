using Microsoft.AspNetCore.Http;

namespace Al_Furat.Contracts.Dtos.TeamMembers;

public record CreateTeamMemberDto(
    string? Email,
    string? Phone,
    IFormFile? ProfileImage,
    List<SocialLinkDto>? SocialLinks,
    List<TeamMemberTranslationDto>? Translations
);