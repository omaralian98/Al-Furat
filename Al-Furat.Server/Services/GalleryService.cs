using Al_Furat.Server.Data;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class GalleryService(ApplicationDbContext context) : GenericService<GalleryItem>(context), IGalleryService
{
    public override async Task<List<GalleryItem>> GetAllAsync()
    {
        return await DbSet
            .Include(g => g.SubItems)
            .Include(g => g.LocalizedContents)
            .OrderBy(g => g.DisplayOrder)
            .ToListAsync();
    }

    public override async Task<GalleryItem?> GetByIdAsync(int id)
    {
        return await DbSet
            .Include(g => g.SubItems)
            .Include(g => g.LocalizedContents)
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<GalleryItem> AddSubItemAsync(int parentId, GalleryItem subItem)
    {
        var parent = await GetByIdAsync(parentId);
        if (parent is null)
        {
            throw new ArgumentException("Parent gallery item not found");
        }

        subItem.ParentId = parentId;
        parent.SubItems.Add(subItem);
        await Context.SaveChangesAsync();
        return subItem;
    }

    public async Task<bool> RemoveSubItemAsync(int parentId, int subItemId)
    {
        var parent = await GetByIdAsync(parentId);

        var subItem = parent?.SubItems.FirstOrDefault(s => s.Id == subItemId);
        if (subItem is null)
        {
            return false;
        }

        parent?.SubItems.Remove(subItem);
        await Context.SaveChangesAsync();
        return true;
    }

    public async Task<GalleryItem> AddLocalizedContentAsync(int itemId, LocalizedContent content)
    {
        var item = await GetByIdAsync(itemId);
        if (item is null)
        {
            throw new ArgumentException("Gallery item not found");
        }

        item.LocalizedContents.Add(content);
        await Context.SaveChangesAsync();
        return item;
    }

    public async Task<bool> RemoveLocalizedContentAsync(int itemId, int contentId)
    {
        var item = await GetByIdAsync(itemId);

        var content = item?.LocalizedContents.FirstOrDefault(c => c.Id == contentId);
        if (content is null)
        {
            return false;
        }

        item?.LocalizedContents.Remove(content);
        await Context.SaveChangesAsync();
        return true;
    }
} 
 
 
 