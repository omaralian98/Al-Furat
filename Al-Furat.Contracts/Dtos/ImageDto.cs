namespace Al_Furat.Contracts.Dtos;

public record ImageDto(
    int Id,
    string Url,
    string? AltText,
    string? ContentType,
    string? Caption
);
