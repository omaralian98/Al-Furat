using Microsoft.AspNetCore.Http;

namespace Al_Furat.Contracts.Dtos.GalleryItems;

public record UploadGalleryItemDto(
    int Id,
    int? DisplayOrder,
    ImageDto? ExistingImage,
    ImageDto[]? ExistingSubImages,
    IFormFile? ImageToReplace,
    IFormFile[]? SubImagesToAdd,
    List<GalleryItemTranslationDto>? Translations
);
