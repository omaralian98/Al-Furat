namespace Al_Furat.Server.Dtos;

public record ImageInfoDto(
    int Id,
    string FileName,
    string FilePath,
    string Url,
    string? AltText,
    string? Caption,
    string Category,
    long FileSize,
    string ContentType,
    DateTime UploadedAt,
    int? EntityId,
    string? EntityType
);
