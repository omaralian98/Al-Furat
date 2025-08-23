namespace Al_Furat.Server.Dtos.TeamMembers;

public record TeamMemberTranslationDto(
    string? LanguageCode,
    string? Name,
    string? Role,
    string? Bio
);