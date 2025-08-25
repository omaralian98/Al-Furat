namespace Al_Furat.Server.Dtos.GalleryItems;

public record UploadGalleryItemDto(
    int Id,
    int? DisplayOrder,
    IFormFile? GalleryImage
);
