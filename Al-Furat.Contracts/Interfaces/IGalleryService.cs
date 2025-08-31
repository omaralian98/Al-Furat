using Al_Furat.Contracts.Dtos.GalleryItems;

namespace Al_Furat.Contracts.Interfaces;

public interface IGalleryService : IGenericService<GalleryItemDto, UploadGalleryItemDto, CreateGalleryItemDto>
{
    public Task<GalleryConfigurationDto?> GetGalleryConfigurationAsync(CancellationToken cancellationToken = default);

    public Task<GalleryConfigurationDto> SetGalleryConfigurationAsync(GalleryConfigurationDto galleryConfigurationDto,
        CancellationToken cancellationToken = default);
}