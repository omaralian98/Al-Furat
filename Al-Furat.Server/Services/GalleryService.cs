using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class GalleryService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    : GenericService<GalleryItem, GalleryItemDto>(context, item => Convert(item, httpContextAccessor)), IGalleryService
{
    private readonly ApplicationDbContext _context = context;

    public override async Task<List<GalleryItemDto>> GetAllAsync()
    {
        return await DbSet
            .Include(g => g.SubItems)
            .ThenInclude(g => g.GalleryImage)
            .Include(g => g.GalleryImage)
            .OrderBy(g => g.DisplayOrder)
            .Select(x => Convert(x, httpContextAccessor))
            .ToListAsync();
    }

    public override async Task<GalleryItemDto?> GetByIdAsync(int id)
    {
        var entity = await DbSet
            .Include(g => g.SubItems)
            .ThenInclude(g => g.GalleryImage)
            .Include(g => g.GalleryImage)
            .FirstOrDefaultAsync(g => g.Id == id);

        return entity is null ? null : Convert(entity, httpContextAccessor);
    }

    public async Task<GalleryItemDto> AddSubItemAsync(int parentId, GalleryItem subItem)
    {
        var parent = await DbSet
            .Include(g => g.SubItems)
            .ThenInclude(g => g.GalleryImage)
            .Include(g => g.GalleryImage)
            .FirstOrDefaultAsync(g => g.Id == parentId);

        if (parent is null)
        {
            throw new ArgumentException("Parent gallery item not found");
        }

        parent.SubItems.Add(subItem);
        await _context.SaveChangesAsync();

        return Convert(subItem, httpContextAccessor);
    }

    public async Task<bool> RemoveSubItemAsync(int parentId, int subItemId)
    {
        var parent = await DbSet
            .Include(g => g.SubItems)
            .Include(g => g.GalleryImage)
            .FirstOrDefaultAsync(g => g.Id == parentId);

        var subItem = parent?.SubItems.FirstOrDefault(s => s.Id == subItemId);
        if (subItem is null)
        {
            return false;
        }

        parent?.SubItems.Remove(subItem);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<GalleryItemDto> AddGalleryItemTranslationAsync(int itemId, GalleryItemTranslation content)
    {
        var item = await DbSet
            .Include(g => g.SubItems)
            .ThenInclude(g => g.GalleryImage)
            .Include(g => g.GalleryImage)
            .FirstOrDefaultAsync(g => g.Id == itemId);

        if (item is null)
        {
            throw new ArgumentException("Gallery item not found");
        }

        item.GalleryItemTranslations.Add(content);
        await _context.SaveChangesAsync();

        return Convert(item, httpContextAccessor);
    }

    public async Task<bool> RemoveGalleryItemTranslationAsync(int itemId, int contentId)
    {
        var item = await DbSet
            .Include(g => g.SubItems)
            .ThenInclude(g => g.GalleryImage)
            .Include(g => g.GalleryImage)
            .FirstOrDefaultAsync(g => g.Id == itemId);

        var content = item?.GalleryItemTranslations.FirstOrDefault(c => c.Id == contentId);
        if (content is null)
        {
            return false;
        }

        item?.GalleryItemTranslations.Remove(content);
        await _context.SaveChangesAsync();
        return true;
    }

    private static GalleryItemDto Convert(GalleryItem galleryItem, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation = galleryItem.GalleryItemTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
                          galleryItem.GalleryItemTranslations.FirstOrDefault();

        return new GalleryItemDto(
            galleryItem.Id,
            galleryItem.ColumnsCount,
            galleryItem.RowsCount,
            galleryItem.DisplayOrder,
            ImageDto.Convert(galleryItem.GalleryImage),
            galleryItem.SubItems.Select(x => Convert(x, httpContextAccessor)).ToList(),
            requestedCultureCode.ToString(),
            translation?.Text
        );
    }
}
