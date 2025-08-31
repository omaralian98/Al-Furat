using Al_Furat.ApiModel.Data;
using Al_Furat.ApiModel.Enums;
using Al_Furat.ApiModel.Models;
using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Dtos.GalleryItems;
using Al_Furat.Contracts.Interfaces;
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
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var total = await context.GalleryItems.CountAsync(cancellationToken);

        List<GalleryItemDto> itemsDtos = [];

        foreach (var item in items)
        {
            itemsDtos.Add(await ConvertAsync(item));
        }

        
        return PagedResultDto<GalleryItemDto>.Create(
            itemsDtos,
            total,
            parameters.PageNumber,
            parameters.PageSize
        );
    }

    public async Task<GalleryItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetGalleryItemByIdOrDefault(id, cancellationToken);

        return entity is null ? null : await ConvertAsync(entity);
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

            entity.ImageId = newProfileImage.Id;
        }

        if (createDto.SubImages is not null && createDto.SubImages.Length > 0)
        {
            foreach (var subImage in createDto.SubImages)
            {
                var image = await imageService.UploadImageAsyncReturnImage(new ImageUploadDto(File: subImage));
                entity.SubImages.Add(new Image(){ImageId = image.Id});
            }
        }

        await context.GalleryItems.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return await ConvertAsync(entity);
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
                if (Enum.TryParse(updateDtoTranslation.LanguageCode, ignoreCase: true, out LanguageCode languageCode) ==
                    false)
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
            var dtoExistingSubImages =
                updateDto.ExistingSubImages.Where(_ => true)?.Select(x => x.Id).ToHashSet() ?? [];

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
                entity.SubImages.Add(new Image { ImageId = uploaded.Id });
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

        return await ConvertAsync(entity);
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


    public async Task<GalleryItemDto> ConvertAsync(GalleryItem galleryItem)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation =
            galleryItem.GalleryItemTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
            galleryItem.GalleryItemTranslations.FirstOrDefault();

        List<int?> allImageIds = [galleryItem.Image?.ImageId];

        allImageIds.AddRange(galleryItem.SubImages.Select(si => si.ImageId) as IEnumerable<int?> ?? []);


        Dictionary<int, ImageDto?> imagesLookup = await GetImageDtosLookupAsync(allImageIds);

        ImageDto? mainImageDto = galleryItem.Image?.ImageId is { } mainId && imagesLookup.TryGetValue(mainId, out var v)
            ? v
            : null;

        var subImageDtos = galleryItem.SubImages?
            .Select(si => si.ImageId is var id && imagesLookup.TryGetValue(id, out var dto) ? dto : null)
            .OfType<ImageDto>()
            .ToList() ?? [];

        var translationsDto = galleryItem.GalleryItemTranslations
            .Select(trans => new GalleryItemTranslationDto(
                trans.LanguageCode.ToString(),
                trans.Text
            )).ToList();

        return new GalleryItemDto(
            galleryItem.Id,
            galleryItem.DisplayOrder,
            translation?.Text,
            mainImageDto,
            subImageDtos,
            translationsDto
        );
    }

    private async Task<Dictionary<int, ImageDto?>> GetImageDtosLookupAsync(IEnumerable<int?> maybeIds)
    {
        List<int> ids = maybeIds
            .Where(id => id is > 0)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();

        Dictionary<int, ImageDto?> lookup = new Dictionary<int, ImageDto?>();

        if (ids.Count == 0)
        {
            return lookup;
        }

        try
        {
            var infos = await imageService.GetImagesByIdsAsync(ids);
            foreach (var info in infos)
            {
                lookup[info.Id] = new ImageDto(info.Id, info.Url, info.AltText, info.ContentType, info.Caption);
            }

            // ensure any missing ids are present with null
            foreach (var id in ids.Where(id => !lookup.ContainsKey(id)))
            {
                lookup[id] = null;
            }

            return lookup;
        }
        catch
        {
            var tasks = ids.Select(async id =>
            {
                try
                {
                    var info = await imageService.GetImageByIdAsync(id);
                    return (id,
                        info is null
                            ? null
                            : new ImageDto(info.Id, info.Url, info.AltText, info.ContentType, info.Caption));
                }
                catch
                {
                    return (id, null);
                }
            });

            (int id, ImageDto?)[] results = await Task.WhenAll(tasks);
            foreach (var (id, dto) in results)
            {
                lookup[id] = dto;
            }

            return lookup;
        }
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