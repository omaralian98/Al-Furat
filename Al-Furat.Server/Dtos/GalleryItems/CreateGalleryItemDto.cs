namespace Al_Furat.Server.Dtos.GalleryItems;

public record CreateGalleryItemDto(
    int? DisplayOrder,
    IFormFile? GalleryImage
);
