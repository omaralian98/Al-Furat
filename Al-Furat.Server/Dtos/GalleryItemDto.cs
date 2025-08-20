namespace Al_Furat.Server.Dtos;

public record GalleryItemDto(
    int Id,
    int? ColumnsCount,
    int? RowsCount,
    int DisplayOrder,
    ImageDto? GalleryImage,
    List<GalleryItemDto> SubItems,
    string LanguageCode,
    string? Text
);
