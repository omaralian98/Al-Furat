using Al_Furat.Server.Models;

namespace Al_Furat.Server.Dtos;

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
    List<WorkProjectContentBlockDto> ContentBlocks
);

public record WorkProjectContentBlockDto(
    int Id,
    int DisplayOrder,
    string BlockType,
    ImageDto? Image,
    string? Content
);
