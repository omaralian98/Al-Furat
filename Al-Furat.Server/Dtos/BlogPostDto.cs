using Al_Furat.Server.Models;

namespace Al_Furat.Server.Dtos;

public record BlogPostDto(
    int Id,
    string Author,
    DateTime PublishDate,
    int ReadTimeInMinutes,
    ImageDto? FeaturedImage,
    string LanguageCode,
    string Title,
    string? Excerpt,
    string? Content
);
