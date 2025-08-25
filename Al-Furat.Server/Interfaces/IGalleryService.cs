using Al_Furat.Server.Dtos.GalleryItems;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IGalleryService : IGenericService<GalleryItem, GalleryItemDto, UploadGalleryItemDto, CreateGalleryItemDto>
{
    public Task<GalleryConfigurationDto?> GetGalleryConfigurationAsync(CancellationToken cancellationToken = default);

    public Task<GalleryConfigurationDto> SetGalleryConfigurationAsync(GalleryConfigurationDto galleryConfigurationDto,
        CancellationToken cancellationToken = default);
}