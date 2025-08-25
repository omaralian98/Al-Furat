using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Dtos.GalleryItems;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class GalleryService(
    ApplicationDbContext context,
    IImageService imageService)
    : IGalleryService
{
    public async Task<PagedResultDto<GalleryItemDto>> GetAllAsync(QueryParametersDto? queryParametersDto = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = QueryParametersDto.Create(queryParametersDto);
        
        var items = await context.GalleryItems
            .Include(g => g.GalleryImage)
            .OrderBy(g => g.DisplayOrder)
            .Select(x => Convert(x))
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var total = await context.GalleryItems.CountAsync(cancellationToken);

        return PagedResultDto<GalleryItemDto>.Create(
            items,
            total,
            parameters.PageNumber,
            parameters.PageSize
        );
    }

    public async Task<GalleryItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetGalleryItem(id, cancellationToken);

        return entity is null ? null : Convert(entity);
    }

    public async Task<GalleryItemDto> CreateAsync(CreateGalleryItemDto createDto,
        CancellationToken cancellationToken = default)
    {
        var entity = new GalleryItem()
        {
            DisplayOrder = createDto.DisplayOrder
        };

        if (createDto.GalleryImage is not null)
        {
            var newProfileImage =
                await imageService.UploadImageAsyncReturnImage(new ImageUploadDto(File: createDto.GalleryImage));
            entity.GalleryImage = newProfileImage;
            entity.GalleryImageId = newProfileImage.Id;
        }

        await context.GalleryItems.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return Convert(entity);
    }

    public async Task<GalleryItemDto> UpdateAsync(UploadGalleryItemDto updateDto,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetGalleryItem(updateDto.Id, cancellationToken);

        if (entity is null)
        {
            throw new ArgumentException("Gallery item not found");
        }

        entity.DisplayOrder = updateDto.DisplayOrder;

        int? imageIdToDelete = null;

        if (updateDto.GalleryImage is not null)
        {
            var newProfileImage =
                await imageService.UploadImageAsyncReturnImage(new ImageUploadDto(File: updateDto.GalleryImage));
            entity.GalleryImage = newProfileImage;
            entity.GalleryImageId = newProfileImage.Id;

            imageIdToDelete = entity.GalleryImage?.Id;
        }

        context.GalleryItems.Update(entity);
        await context.SaveChangesAsync(cancellationToken);

        if (imageIdToDelete.HasValue)
        {
            await imageService.DeleteImageAsync(imageIdToDelete.Value);
        }

        return Convert(entity);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetGalleryItem(id, cancellationToken);

        if (entity is null)
        {
            return false;
        }

        context.GalleryItems.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetGalleryItem(id, cancellationToken);

        return entity is not null;
    }

    private Task<GalleryItem?> GetGalleryItem(int id, CancellationToken cancellationToken = default)
    {
        return context.GalleryItems
            .Include(g => g.GalleryImage)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }


    private static GalleryItemDto Convert(GalleryItem galleryItem)
    {
        return new GalleryItemDto(
            galleryItem.Id,
            galleryItem.DisplayOrder,
            ImageDto.Convert(galleryItem.GalleryImage)
        );
    }


    public async Task<GalleryConfigurationDto?> GetGalleryConfigurationAsync(
        CancellationToken cancellationToken = default)
    {
        var config = await context.GalleryConfigurations.FirstOrDefaultAsync(cancellationToken);
        return config is null
            ? null
            : new GalleryConfigurationDto(
                config.ItemSelector,
                config.ColumnWidth,
                config.Gutter,
                config.PercentPosition,
                config.Stamp,
                config.FitWidth,
                config.OriginLeft,
                config.OriginTop,
                config.ContainerStyle,
                config.Resize,
                config.InitLayout,
                config.HorizontalOrder
            );
    }

    public async Task<GalleryConfigurationDto> SetGalleryConfigurationAsync(
        GalleryConfigurationDto galleryConfigurationDto, CancellationToken cancellationToken = default)
    {
        var config = await context.GalleryConfigurations.FirstOrDefaultAsync(cancellationToken) ?? new GalleryConfiguration();
        config.ItemSelector = galleryConfigurationDto.ItemSelector;
        config.ColumnWidth = galleryConfigurationDto.ColumnWidth;
        config.Gutter = galleryConfigurationDto.Gutter;
        config.PercentPosition = galleryConfigurationDto.PercentPosition;
        config.Stamp = galleryConfigurationDto.Stamp;
        config.FitWidth = galleryConfigurationDto.FitWidth;
        config.OriginLeft = galleryConfigurationDto.OriginLeft;
        config.OriginTop = galleryConfigurationDto.OriginTop;
        config.ContainerStyle = galleryConfigurationDto.ContainerStyle;
        config.Resize = galleryConfigurationDto.Resize;
        config.InitLayout = galleryConfigurationDto.InitLayout;
        config.HorizontalOrder = galleryConfigurationDto.HorizontalOrder;

        context.GalleryConfigurations.Update(config);
        await context.SaveChangesAsync(cancellationToken);

        return new GalleryConfigurationDto(
            config.ItemSelector,
            config.ColumnWidth,
            config.Gutter,
            config.PercentPosition,
            config.Stamp,
            config.FitWidth,
            config.OriginLeft,
            config.OriginTop,
            config.ContainerStyle,
            config.Resize,
            config.InitLayout,
            config.HorizontalOrder
        );
    }
}