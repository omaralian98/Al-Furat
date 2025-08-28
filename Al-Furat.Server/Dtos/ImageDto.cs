using Al_Furat.Server.Models;

namespace Al_Furat.Server.Dtos;

public record ImageDto(
    int Id,
    string Url,
    string? AltText,
    string? ContentType,
    string? Caption
)
{
    public static readonly string BaseUrlPlaceholder = "{BASE_URL}";

    public static ImageDto? Convert(Image? image) =>
        image is null ? null : new ImageDto(
            image.Id,
            $"{BaseUrlPlaceholder}{image.Url}",
            image.AltText,
            image.ContentType,
            image.Caption
        );
}
