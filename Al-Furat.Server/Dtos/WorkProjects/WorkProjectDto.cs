using Al_Furat.Server.Models;

namespace Al_Furat.Server.Dtos.WorkProjects;

public record WorkProjectDto(
    int Id,
    DateTime? CompletionDate,
    string? Client,
    string? Dimensions,
    int? DurationInDays,
    ImageDto? MainImage,
    string LanguageCode,
    string Title,
    string? Excerpt,
    string? Description,
    string? Technique,
    string? Materials,
    string? Location,
    List<WorkProjectContentBlockDto> ContentBlocks,
    List<WorkProjectTranslationDto> Translations
);

public record CreateWorkProjectDto(
    DateTime? CompletionDate,
    string? Client,
    string? Dimensions,
    int? DurationInDays,
    ImageUploadDto? MainImage,
    List<CreateWorkProjectTranslationDto> Translations
);

public record UpdateWorkProjectDto(
    int Id,
    DateTime? CompletionDate,
    string? Client,
    string? Dimensions,
    int? DurationInDays,
    ImageDto? MainImage,
    ImageUploadDto? MainImageToReplace,
    List<UpdateWorkProjectTranslationDto> Translations
);