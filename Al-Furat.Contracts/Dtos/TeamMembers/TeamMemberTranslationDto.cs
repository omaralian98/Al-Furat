namespace Al_Furat.Contracts.Dtos.TeamMembers;

public record TeamMemberTranslationDto(
    string? LanguageCode,
    string? Name,
    string? Role,
    string? Bio
);