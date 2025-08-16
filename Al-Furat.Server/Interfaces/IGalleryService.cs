using Al_Furat.Server.Dtos;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IGalleryService : IGenericService<GalleryItem, GalleryItemDto>
{
    public Task<GalleryItemDto> AddSubItemAsync(int parentId, GalleryItem subItem);
    public Task<bool> RemoveSubItemAsync(int parentId, int subItemId);
    public Task<GalleryItemDto> AddGalleryItemTranslationAsync(int itemId, GalleryItemTranslation content);
    public Task<bool> RemoveGalleryItemTranslationAsync(int itemId, int contentId);
}
