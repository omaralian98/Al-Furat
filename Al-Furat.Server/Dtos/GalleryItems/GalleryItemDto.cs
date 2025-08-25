namespace Al_Furat.Server.Dtos.GalleryItems;

public record GalleryItemDto(
    int Id,
    int? DisplayOrder,
    ImageDto? GalleryImage
);
