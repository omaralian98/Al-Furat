using Microsoft.AspNetCore.Http;

namespace Al_Furat.Contracts.Dtos.GalleryItems;

public record CreateGalleryItemDto(
    int? DisplayOrder,
    IFormFile? Image,
    IFormFile[]? SubImages,
    List<GalleryItemTranslationDto>? Translations
);

