using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Dtos.GalleryItems;

public record CreateGalleryItemDto(
    int? DisplayOrder,
    IFormFile? Image,
    IFormFile[]? SubImages,
    List<GalleryItemTranslationDto>? Translations
);

