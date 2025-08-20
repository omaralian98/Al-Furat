using Al_Furat.Server.Models;

namespace Al_Furat.Server.Dtos;

public record WorkProjectDto(
    int Id,
    DateTime? CompletionDate,
    string? Client,
    Dimension? Dimensions,
    int? DurationInDays,
    ImageDto? MainImage,
    List<ImageDto?> GalleryImages,
    string LanguageCode,
    string Title,
    string? Excerpt,
    string? Description,
    string? Technique,
    string? Materials,
    string? Location
);
