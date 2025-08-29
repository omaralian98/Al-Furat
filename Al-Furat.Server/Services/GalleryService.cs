using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Dtos.GalleryItems;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class GalleryService(
    ApplicationDbContext context,
    IImageService imageService,
    IHttpContextAccessor httpContextAccessor)
    : IGalleryService
{
    public async Task<PagedResultDto<GalleryItemDto>> GetAllAsync(QueryParametersDto? queryParametersDto = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = QueryParametersDto.Create(queryParametersDto);

        var items = await context.GalleryItems
            .Include(g => g.Image)
            .Include(g => g.SubImages)
            .OrderBy(g => g.DisplayOrder)
            .ThenBy(g => g.Id)
            .Select(x => Convert(x, httpContextAccessor))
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
        var entity = await GetGalleryItemByIdOrDefault(id, cancellationToken);

        return entity is null ? null : Convert(entity, httpContextAccessor);
    }

    public async Task<GalleryItemDto> CreateAsync(CreateGalleryItemDto createDto,
        CancellationToken cancellationToken = default)
    {
        var entity = new GalleryItem()
        {
            DisplayOrder = createDto.DisplayOrder
        };

        if (createDto.Image is not null)
        {
            var newProfileImage =
                await imageService.UploadImageAsyncReturnImage(new ImageUploadDto(File: createDto.Image));
            entity.Image = newProfileImage;
            entity.ImageId = newProfileImage.Id;
        }

        if (createDto.SubImages is not null && createDto.SubImages.Length > 0)
        {
            foreach (var subImage in createDto.SubImages)
            {
                var image = await imageService.UploadImageAsyncReturnImage(new ImageUploadDto(File: subImage));
                entity.SubImages.Add(image);
            }
        }
        await context.GalleryItems.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return Convert(entity, httpContextAccessor);
    }

    public async Task<GalleryItemDto> UpdateAsync(UploadGalleryItemDto updateDto,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetGalleryItemByIdOrDefault(updateDto.Id, cancellationToken);

        if (entity is null)
        {
            throw new ArgumentException("Gallery item not found");
        }

        entity.DisplayOrder = updateDto.DisplayOrder;

        entity.GalleryItemTranslations.Clear();
        if (updateDto.Translations is not null && updateDto.Translations.Count > 0)
        {
            foreach (var updateDtoTranslation in updateDto.Translations)
            {
                if (Enum.TryParse(updateDtoTranslation.LanguageCode, ignoreCase: true, out LanguageCode languageCode) == false)
                {
                    continue;
                }

                entity.GalleryItemTranslations.Add(new GalleryItemTranslation()
                {
                    LanguageCode = languageCode,
                    Text = updateDtoTranslation.Text ?? string.Empty
                });
            }
        }

        int? imageIdToDelete = null;
        var subImageIdsToDelete = new List<int>();

        if (updateDto.ImageToReplace is not null)
        {
            var newProfileImage = await imageService.UploadImageAsyncReturnImage(
                new ImageUploadDto(File: updateDto.ImageToReplace));

            if (entity.ImageId.HasValue)
            {
                imageIdToDelete = entity.ImageId.Value;
            }

            entity.Image = newProfileImage;
            entity.ImageId = newProfileImage.Id;
        }
        else if (updateDto.ExistingImage is null && entity.ImageId.HasValue)
        {
            imageIdToDelete = entity.ImageId.Value;
            entity.Image = null;
            entity.ImageId = null;
        }


        if (updateDto.ExistingSubImages != null)
        {
            var dtoExistingSubImages = updateDto.ExistingSubImages.Where(x => true)?.Select(x => x.Id).ToHashSet() ?? [];

            foreach (var subImg in entity.SubImages
                         .Where(subImg => dtoExistingSubImages.Contains(subImg.Id) == false)
                         .ToList()
                     )
            {
                subImageIdsToDelete.Add(subImg.Id);
                entity.SubImages.Remove(subImg);
            }
            
        }

        if (updateDto.SubImagesToAdd is not null && updateDto.SubImagesToAdd.Length > 0)
        {
            foreach (var newFile in updateDto.SubImagesToAdd)
            {
                var uploaded = await imageService.UploadImageAsyncReturnImage(new ImageUploadDto(File: newFile));
                entity.SubImages.Add(uploaded);
            }
        }

        context.GalleryItems.Update(entity);
        await context.SaveChangesAsync(cancellationToken);

        if (imageIdToDelete.HasValue)
        {
            await imageService.DeleteImageAsync(imageIdToDelete.Value);
        }

        if (subImageIdsToDelete.Count > 0)
        {
            foreach (var subImgId in subImageIdsToDelete)
            {
                await imageService.DeleteImageAsync(subImgId);
            }
        }

        return Convert(entity, httpContextAccessor);
    }


    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetGalleryItemByIdOrDefault(id, cancellationToken);

        if (entity is null)
        {
            return false;
        }
        var imageId = entity.ImageId;

        context.GalleryItems.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
        
        if (imageId.HasValue)
        {
            await imageService.DeleteImageAsync(imageId.Value);
        }
        
        return true;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetGalleryItemByIdOrDefault(id, cancellationToken);

        return entity is not null;
    }

    private Task<GalleryItem?> GetGalleryItemByIdOrDefault(int id, CancellationToken cancellationToken = default)
    {
        return context.GalleryItems
            .Include(g => g.Image)
            .Include(g => g.SubImages)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }


    private static GalleryItemDto Convert(GalleryItem galleryItem, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation =
            galleryItem.GalleryItemTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
            galleryItem.GalleryItemTranslations.FirstOrDefault();

        return new GalleryItemDto(
            galleryItem.Id,
            galleryItem.DisplayOrder,
            translation?.Text,
            ImageDto.Convert(galleryItem.Image),
            galleryItem.SubImages
                .Select(ImageDto.Convert)
                .OfType<ImageDto>()
                .ToList(),
            galleryItem.GalleryItemTranslations
                .Select(trans => new GalleryItemTranslationDto(trans.LanguageCode.ToString(), trans.Text))
                .ToList()
        );
    }


    public async Task<GalleryConfigurationDto?> GetGalleryConfigurationAsync(
        CancellationToken cancellationToken = default)
    {
        var config = await context.GalleryConfigurations.FirstOrDefaultAsync(cancellationToken);
        return config is null
            ? null
            : new GalleryConfigurationDto(
                config.PageSize,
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
        var config = await context.GalleryConfigurations.FirstOrDefaultAsync(cancellationToken) ??
                     new GalleryConfiguration();
        config.PageSize = galleryConfigurationDto.PageSize;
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
            config.PageSize,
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