namespace Al_Furat.Contracts.Dtos.GalleryItems;

public record GalleryItemDto(
    int Id,
    int? DisplayOrder,
    string? Text,
    ImageDto? Image,
    List<ImageDto> SubImages,
    List<GalleryItemTranslationDto> Translations
);
