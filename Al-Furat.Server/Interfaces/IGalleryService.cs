using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IGalleryService : IGenericService<GalleryItem>
{
    public Task<GalleryItem> AddSubItemAsync(int parentId, GalleryItem subItem);
    public Task<bool> RemoveSubItemAsync(int parentId, int subItemId);
    public Task<GalleryItem> AddLocalizedContentAsync(int itemId, LocalizedContent content);
    public Task<bool> RemoveLocalizedContentAsync(int itemId, int contentId);
}
