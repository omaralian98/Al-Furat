namespace Al_Furat.Contracts.Dtos.WorkProjects;

public record WorkProjectTranslationDto(
    string LanguageCode,
    string Title,
    string? Excerpt,
    string? Description,
    string? Technique,
    string? Materials,
    string? Location,
    List<WorkProjectContentBlockDto>? ContentBlocks
);

public record CreateWorkProjectTranslationDto(
    string LanguageCode,
    string Title,
    string? Excerpt,
    string? Description,
    string? Technique,
    string? Materials,
    string? Location,
    List<CreateWorkProjectContentBlockDto>? ContentBlocks
);

public record UpdateWorkProjectTranslationDto(
    string LanguageCode,
    string Title,
    string? Excerpt,
    string? Description,
    string? Technique,
    string? Materials,
    string? Location,
    List<UpdateWorkProjectContentBlockDto>? ContentBlocks
);

